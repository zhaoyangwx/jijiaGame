namespace Jijia.Core;

// Short-horizon estimates for the player's autopilot. All probes work on copies.
internal sealed class AutopilotTactics(TacticalBattle battle, AiDifficulty opposingDifficulty, CancellationToken cancellation)
{
    private Dictionary<string, int>? baseline;
    private readonly Dictionary<(string Kind, string Unit, string Target, string Skill, int Weapon, bool? Alternate, int X, int Y), int> rescues = [];
    private ForecastResult? holding;
    private readonly Dictionary<TacticalUnit, (int Recovery, int Cap, int Reserve)> budgets = [];

    public double ApPenalty(TacticalUnit unit, int spent)
    {
        if (!budgets.TryGetValue(unit, out var budget))
        {
            var next = unit.PlanningCopy();
            battle.ResetForNextTurn(next);
            var weaponCosts = next.Weapons.Select((slot, i) => (slot, weapon: battle.Weapon(next, i)))
                .Where(p => p.weapon.Type < 9 && p.weapon.Combat != null && battle.EquipmentVisible(next, p.weapon))
                .Select(p => p.slot.AvailableAmmo == 0 ? 2 : p.weapon.ApCost);
            int attack = weaponCosts.DefaultIfEmpty(0).Min();
            int repair = battle.LearnedSkills(next).Select(id => battle.Content.Skills[id].Rule!)
                .Where(r => !r.Passive && r.Effects.Any(e => e.Hook == "hp.add"))
                .Select(r => battle.AbilityCost(next, r)).DefaultIfEmpty(0).Min();
            budget = (battle.Stat(next, 10) + battle.Modifier(next, "ap.regen"), battle.MaxAp(next),
                Math.Max(attack, repair) + (battle.MovementAllowance(next) > 0 ? 1 : 0));
            budgets.Add(unit, budget);
        }
        long Available(int cost) => Math.Clamp((long)Math.Max(0, unit.Ap - cost) + budget.Recovery, 0, budget.Cap);
        long before = Available(0), after = Available(spent);
        return (before - after) * 0.5 + 12 * (Math.Min(before, budget.Reserve) - Math.Min(after, budget.Reserve));
    }

    public double AttackValue(TacticalUnit actor, TacticalUnit target, AttackPreview shot)
    {
        return HitValue(target, shot) - ApPenalty(actor, shot.ApCost);
    }

    internal static double HitValue(TacticalUnit target, AttackPreview shot)
    {
        double damage = Math.Min(target.Hp, ExpectedDamage(shot));
        double kill = shot.Damage <= 0 || (long)shot.Damage * shot.Hits < target.Hp ? 0 :
            Math.Pow(shot.Accuracy / 100.0, Math.Ceiling((double)target.Hp / shot.Damage));
        return damage / 8 + 90 * kill;
    }

    public double RecoveryValue(TacticalUnit target, int healed, bool multipleWounded)
    {
        if (healed <= 0) return 0;
        double risk = Incoming(target);
        double max = battle.MaxHp(target);
        double safeHp = Math.Min(max, Math.Max(max * .7 + risk, risk * 1.2 + 1));
        double useful = Math.Min(healed, Math.Max(0, safeHp - target.Hp));
        return 1 + 200 * useful / Math.Max(1, safeHp) +
            (multipleWounded && target.Hp <= max / 2 ? 65 * Math.Min(1, healed / Math.Max(1, max * .15)) : 0);
    }

    private static double ExpectedDamage(AttackPreview shot) =>
        (double)shot.Damage * shot.Hits * shot.Accuracy / 100 * (1 + shot.Critical / 200.0);

    public double Incoming(TacticalUnit target) =>
        (baseline ??= Forecast(null).Losses).GetValueOrDefault(target.Id);

    public double PositionRisk(TacticalUnit unit, TacticalCommand? move, bool cautious)
    {
        var forecast = move == null ? holding ??= Forecast(null, rounds: 2) : Forecast(move, rounds: 2);
        double incoming = forecast.Losses.GetValueOrDefault(unit.Id);
        double risk = 15 * incoming / unit.Hp + (incoming >= unit.Hp ? 120 : 0);
        if (!cautious) return risk;
        foreach (var ally in battle.State.Units.Where(u => u.Alive && u.Id != unit.Id && !battle.Hostile(unit, u)))
        {
            int loss = forecast.Losses.GetValueOrDefault(ally.Id);
            risk += 8.0 * loss / ally.Hp + (loss >= ally.Hp ? 85 : 0);
        }
        return risk + 5 * forecast.Attackers.Count + 12 * forecast.SplashHits;
    }

    public int RescueValue(TacticalCommand action)
    {
        baseline ??= Forecast(null).Losses;
        if (!battle.State.Units.Any(u => u.Alive && baseline.GetValueOrDefault(u.Id) >= u.Hp)) return 0;
        var key = (action.Kind, action.Unit, action.Target, action.Skill, action.Weapon, action.AlternateMode, action.X, action.Y);
        if (!rescues.TryGetValue(key, out int value))
        {
            var after = Forecast(action).Losses;
            int Deaths(Dictionary<string, int> losses) => battle.State.Units.Count(u => u.Alive && losses.GetValueOrDefault(u.Id) >= u.Hp);
            value = 240 * (Deaths(baseline) - Deaths(after));
            rescues.Add(key, value);
        }
        return value;
    }

    private sealed record ForecastResult(Dictionary<string, int> Losses, HashSet<string> Attackers, int SplashHits);

    private ForecastResult Forecast(TacticalCommand? action, int rounds = 1)
    {
        cancellation.ThrowIfCancellationRequested();
        var simulation = new TacticalBattle(battle.Content, battle.State);
        if (action != null && !simulation.Apply(action).Accepted)
            throw new InvalidOperationException("AI预判指令未通过战斗校验。");
        int team = battle.State.Team;
        var hp = battle.State.Units.Where(u => u.Alive && battle.State.Alliances[u.Team] == battle.State.Alliances[team])
            .ToDictionary(u => u.Id, u => u.Hp);
        var losses = simulation.State.Units.Where(u => hp.ContainsKey(u.Id))
            .ToDictionary(u => u.Id, u => Math.Max(0, hp[u.Id] - u.Hp));
        var ai = new TacticalAi(opposingDifficulty);
        var friendlyAi = new TacticalAi(AiDifficulty.Hard);
        var attackers = new HashSet<string>();
        int splashHits = 0;
        int laps = 0;
        var command = simulation.Command("end-turn");
        while (simulation.State.Winner == null)
        {
            cancellation.ThrowIfCancellationRequested();

            var result = simulation.Apply(command);
            if (!result.Accepted) break;
            if (command.Kind == "attack" && simulation.State.Alliances[command.Team] != simulation.State.Alliances[team])
                attackers.Add(command.Unit);
            splashHits += result.Events.Count(e => e.Impact == ImpactKind.Splash &&
                hp.ContainsKey(e.Target) && !hp.ContainsKey(e.Unit));
            foreach (var unit in simulation.State.Units)
                if (hp.TryGetValue(unit.Id, out int before))
                    losses[unit.Id] = Math.Max(losses.GetValueOrDefault(unit.Id), before - unit.Hp);
            if (simulation.State.Winner != null || !simulation.State.Units.Any(u => u.Team == team && u.Alive) ||
                command.Kind == "end-turn" && simulation.State.Team == team && ++laps >= rounds) break;
            var planner = simulation.State.Team == team ? friendlyAi : ai;
            command = simulation.CanAutoAdvance ? simulation.Command("end-turn") : planner.Plan(simulation);
        }
        return new(losses, attackers, splashHits);
    }
}

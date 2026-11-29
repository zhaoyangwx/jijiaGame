namespace Jijia.Core;

public sealed partial class TacticalAi
{
    private TacticalCommand CompareSkillPlans(TacticalBattle battle, TacticalCommand preferred)
    {
        int team = battle.State.Team, alliance = battle.State.Alliances[team];
        bool practice = battle.Content.Scenarios[battle.State.Scenario].PracticeOrigin != null;
        var party = battle.State.Units.Where(u => u.Alive && u.Team == team).ToArray();
        int lowest = party.Select(battle.UnitLevel).DefaultIfEmpty(1).Min();
        bool recovering = !battle.State.Units.Any(u => u.Alive && battle.State.Alliances[u.Team] != alliance) &&
            party.Any(u => u.Hp < battle.MaxHp(u));
        var used = battle.State.Journal.AsEnumerable().Reverse().TakeWhile(c => c.Kind != "end-turn")
            .Where(c => c.Kind == "skill").Select(c => (c.Unit, c.Skill, c.Target, c.X, c.Y)).ToHashSet();
        var enemyPlanner = new TacticalAi(opposingDifficulty, cancellation: cancellation);
        var allyPlanner = new TacticalAi(AiDifficulty.Hard, cancellation: cancellation);

        IEnumerable<TacticalCommand> Casts()
        {
            foreach (var actor in party.Where(u => !u.Acted))
            foreach (string id in battle.LearnedSkills(actor))
            {
                cancellation.ThrowIfCancellationRequested();
                if (battle.SkillFailure(actor, id) != null) continue;
                var rule = battle.Content.Skills[id].Rule!;
                if (recovering && !rule.Effects.Any(e => e.Hook == "hp.add")) continue;
                // The existing planner already compares these single-purpose original abilities in detail.
                // Custom definitions, multi-purpose effects and unhandled targeting receive a rollout.
                if (id.StartsWith("original:skill:", StringComparison.Ordinal) &&
                    rule.Effects.Count == 1 && rule.Effects[0].Condition == "1" &&
                    (rule.Target == "self" && rule.Effects[0].Hook is ("stationary" or "moveFire" or "alternate" or "alternate.all" or "volleys" or "safeArea" or "preferCounter" or "ignoreShield") ||
                     rule.Target is ("ally" or "all-allies") && rule.Effects[0].Hook == "hp.add")) continue;
                if (rule.Target == "cell")
                {
                    foreach (int cell in battle.AbilityRange(actor, rule).Order())
                    {
                        int x = cell % battle.State.Map.Width, y = cell / battle.State.Map.Width;
                        if (battle.At(x,y) != null || battle.DestructibleKind(x,y) is 1 or 2)
                            yield return battle.Command("skill", actor.Id, x,y, skill:id);
                    }
                }
                else if (rule.Target is "self" or "all-allies" or "all-enemies")
                    yield return battle.Command("skill", actor.Id, skill:id);
                else foreach (var target in battle.State.Units.Where(u => battle.AbilityTarget(actor, rule, u)))
                    yield return battle.Command("skill", actor.Id, target:target.Id, skill:id);
            }
        }

        double Evaluate(TacticalCommand first, TacticalCommand? followup = null)
        {
            var sim = new TacticalBattle(battle.Content, battle.State);
            var command = first;
            bool leftTeam = false;
            double xp = 0, spent = 0;
            // Bound exceptional scripts and long skill chains. Replan after every real command.
            int limit = 8 + 5 * sim.State.Units.Count(u => u.Alive);
            for (int step = 0; step < limit; step++)
            {
                cancellation.ThrowIfCancellationRequested();
                int side = sim.State.Team;
                var result = sim.Apply(command);
                if (!result.Accepted) { if (step == 0 || step == 1 && followup != null) return double.NegativeInfinity; break; }
                foreach (var e in result.Events.Where(e => e.Kind == "experience"))
                {
                    var unit = party.FirstOrDefault(u => u.Id == e.Unit);
                    if (unit != null) xp += Math.Min(100, e.Value) * (practice && battle.UnitLevel(unit) == lowest ? .22 : .035);
                }
                if (side == team && command.Kind == "skill") spent += result.Events.Where(e => e.Kind == "skill").Sum(e => (double)e.Value);
                if (sim.State.Winner != null) break;
                leftTeam |= sim.State.Team != team;
                if (leftTeam && sim.State.Team == team) break;
                if (step == 0 && followup != null)
                {
                    if (sim.State.Team != team) return double.NegativeInfinity;
                    command = sim.Command("skill", followup.Unit, followup.X, followup.Y, followup.Target, skill: followup.Skill);
                    continue;
                }
                command = sim.CanAutoAdvance ? sim.Command("end-turn") :
                    (sim.State.Alliances[sim.State.Team] == alliance ? allyPlanner : enemyPlanner).PlanStandard(sim);
            }
            double value = Math.Min(80, xp) - .25 * spent;
            if (sim.State.Winner is int winner) value += winner == alliance ? 10000 : -10000;
            foreach (var before in battle.State.Units.Where(u => u.Alive))
            {
                var after = sim.State.Units.First(u => u.Id == before.Id);
                bool friendly = battle.State.Alliances[before.Team] == alliance;
                double delta = (after.Hp - (double)before.Hp) / Math.Max(1,battle.MaxHp(before));
                value += (friendly ? 180 : -120) * delta;
                if (after.Hp == 0) value += friendly ? -450 : 180;
                if (friendly) value += .6 * (after.Ap - before.Ap);
            }
            return value;
        }

        var best = preferred;
        double? threshold = null;
        var finalists = new List<(TacticalCommand Cast, double Value)>();
        foreach (var cast in Casts())
        {
            var rule = battle.Content.Skills[cast.Skill].Rule!;
            bool repeatable = rule.Effects.Any(e => e.Hook is "hp.add" or "hp.damage" or "ap.add") && battle.AbilityCost(party.First(u => u.Id == cast.Unit), rule) > 0;
            if (!repeatable && used.Contains((cast.Unit,cast.Skill,cast.Target,cast.X,cast.Y)) ||
                preferred.Kind == "skill" && preferred.Unit == cast.Unit && preferred.Skill == cast.Skill && preferred.Target == cast.Target &&
                preferred.X == cast.X && preferred.Y == cast.Y) continue;
            threshold ??= Evaluate(preferred) + 1;
            double score = Evaluate(cast);
            if (double.IsFinite(score)) finalists.Add((cast, score));
            if (score > threshold) { best = cast; threshold = score; }
        }
        var sequences = finalists.OrderByDescending(entry => entry.Value)
            .DistinctBy(entry => (entry.Cast.Unit, entry.Cast.Skill)).Take(4).ToArray();
        foreach (var first in sequences.Where(entry => !battle.Content.Skills[entry.Cast.Skill].Rule!.EndsAction))
        foreach (var second in sequences.Where(entry => entry.Cast.Unit == first.Cast.Unit && entry.Cast.Skill != first.Cast.Skill))
        {
            double score = Evaluate(first.Cast, second.Cast);
            if (score > threshold) { best = first.Cast; threshold = score; }
        }
        return best;
    }
}

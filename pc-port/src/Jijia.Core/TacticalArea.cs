namespace Jijia.Core;

public sealed partial class TacticalBattle
{
    private void EvaluateVictory()
    {
        if (State.CollectingAfterVictory || State.VictoryConfirmed) return;
        if (EvaluateAuthoredObjectives()) return;
        var scenario = Content.Scenarios[State.Scenario];
        if (scenario.Escort is { } escort)
        {
            var transport = State.Units.Single(unit => unit.Blueprint == escort.Blueprint && unit.Team == 0 && unit.Temporary);
            int ally = State.Alliances[transport.Team];
            if (!transport.Alive) State.ObjectiveWinner = State.Alliances.Values.First(group => group != ally);
            else if (transport.X == escort.Destination.X && transport.Y == escort.Destination.Y) State.ObjectiveWinner = ally;
            return;
        }
        var rules = scenario.Victory;
        if (rules.Count == 0) return;
        foreach (var rule in rules)
        {
            var live = State.Units.Where(unit => unit.Alive).ToArray();
            var context = new Dictionary<string, int> { ["round"] = State.Round, ["turn.team"] = State.Team,
                ["allies.alive"] = live.Count(unit => State.Alliances[unit.Team] == rule.Alliance),
                ["enemies.alive"] = live.Count(unit => State.Alliances[unit.Team] != rule.Alliance) };
            if (RuleExpression.Evaluate(rule.Condition, context) == 0) continue;
            State.ObjectiveWinner = rule.Alliance;
            return;
        }
    }

    private int[] AlternateSlots(TacticalUnit actor, int primary)
    {
        bool all = Modifier(actor, "alternate.all") > 0;
        if (!all && Modifier(actor, "alternate") <= 0) return [];
        var eligible = Enumerable.Range(0, actor.Weapons.Count)
            .Where(slot => slot != primary && Weapon(actor, slot) is { Combat: not null, Type: < 9 });
        return (all ? eligible : eligible.Take(1)).ToArray();
    }

    // The explicitly selected weapon retains its area, including when repeated by a skill.
    private void FireAt(TacticalUnit actor, int slot, GridOffset aim, List<BattleEvent> events, bool? alternateMode)
    {
        var weapon = Weapon(actor, slot, alternateMode);
        if (weapon.Pattern is not { Area.Count: > 0 } pattern)
        {
            if (At(aim.X, aim.Y) is TacticalUnit target && Hostile(actor, target)) Volley(actor, target, slot, events, alternateMode: alternateMode);
            else if (CanAttackObject(actor, aim.X, aim.Y))
            {
                events.Add(new("volley", actor.Id, Weapon: slot, Aim: aim, AlternateMode: alternateMode));
                SpendShot(actor, slot, weapon);
                BreakMapObject(actor, aim.X, aim.Y, events);
            }
            return;
        }
        events.Add(new("volley", actor.Id, Weapon: slot, Aim: aim, AlternateMode: alternateMode));
        SpendShot(actor, slot, weapon);
        var impact = MakeImpactCells(actor, weapon, aim.X, aim.Y);
        foreach (int cell in impact)
        {
            var target = At(cell % State.Map.Width, cell / State.Map.Width);
            if (target == null || target == actor || !Hostile(actor, target) && (!pattern.FriendlyFire || Modifier(actor, "safeArea") > 0)) continue;
            Volley(actor, target, slot, events, aim, alternateMode);
        }
        foreach (int cell in impact)
        {
            int x = cell % State.Map.Width, y = cell / State.Map.Width;
            if (CanAttackObject(actor, x, y)) BreakMapObject(actor, x, y, events);
        }
    }

    private void FireAlternate(TacticalUnit actor, int slot, GridOffset aim, List<BattleEvent> events)
    {
        if (!actor.Alive) return;
        if (At(aim.X, aim.Y) is TacticalUnit target && Hostile(actor, target))
            Volley(actor, target, slot, events);
        else
        {
            events.Add(new("volley", actor.Id, Weapon: slot, Aim: aim));
            SpendShot(actor, slot, Weapon(actor, slot));
        }
    }

    public bool CanAimAt(TacticalUnit actor, int slot, int x, int y, bool? alternateMode = null)
    {
        if (!State.Map.Contains(x, y) || AttackFailure(actor, slot, alternateMode: alternateMode) != null) return false;
        var weapon = Weapon(actor, slot, alternateMode);
        if (!CellInWeaponRange(actor, x, y, weapon)) return false;
        return weapon.Pattern is { Area.Count: > 0 } || At(x, y) is TacticalUnit target && Hostile(actor, target) || CanAttackObject(actor, x, y);
    }

    public string? AttackMenuFailure(TacticalUnit actor, int slot, bool? alternateMode = null)
    {
        string? failure = !State.Units.Contains(actor) || actor.Team != State.Team || State.Winner != null
            ? "当前无法操作此单位" : AttackFailure(actor, slot, alternateMode: alternateMode);
        if (failure != null) return failure;
        if (Weapon(actor, slot, alternateMode).Pattern is { Area.Count: > 0 }) return null;
        return State.Units.Any(target => InRange(actor, target, slot, alternateMode: alternateMode)) ||
            WeaponRange(actor, slot, alternateMode: alternateMode).Any(cell => CanAttackObject(actor, cell % State.Map.Width, cell / State.Map.Width))
            ? null : "射程内没有可攻击目标";
    }

    public IReadOnlyList<int> ImpactCells(TacticalUnit actor, int slot, int x, int y, bool? alternateMode = null)
    {
        if (!CanAimAt(actor, slot, x, y, alternateMode)) return [];
        return MakeImpactCells(actor, Weapon(actor, slot, alternateMode), x, y);
    }

    private IReadOnlyList<int> MakeImpactCells(TacticalUnit actor, WeaponDefinition weapon, int x, int y)
    {
        if (weapon.Pattern is not { Area.Count: > 0 } pattern) return [State.Map.Index(x, y)];
        int direction = !pattern.RotateArea ? 0 : pattern.HorizontalFirst && x != actor.X
            ? (x > actor.X ? 1 : 3) : WeaponPattern.Direction(x - actor.X, y - actor.Y);
        return pattern.Area.Select(cell => WeaponPattern.Rotate(cell, direction))
            .Select(cell => new GridOffset(x + cell.X, y + cell.Y)).Where(cell => State.Map.Contains(cell.X, cell.Y))
            .OrderBy(cell => Math.Abs(cell.X - x) + Math.Abs(cell.Y - y))
            .ThenBy(cell => cell.Y).ThenBy(cell => cell.X).Select(cell => State.Map.Index(cell.X, cell.Y)).ToArray();
    }

    private int SplashDamage(TacticalUnit actor, TacticalUnit target, WeaponDefinition weapon, int damage, GridOffset aim)
    {
        var context = Context(actor, target, weapon.Type);
        context["damage"] = damage;
        context["splash.distance"] = Math.Abs(aim.X - target.X) + Math.Abs(aim.Y - target.Y);
        context["splash.primary"] = context["splash.distance"] == 0 ? 1 : 0;
        return Math.Max(0, RuleExpression.Evaluate(weapon.Pattern!.SplashDamage, context));
    }

    private bool PatternLineClear(TacticalUnit actor, int x, int y, WeaponPattern pattern)
    {
        int cx = actor.X, cy = actor.Y;
        int dx = Math.Abs(x - cx), dy = -Math.Abs(y - cy), error = dx + dy;
        while (cx != x || cy != y)
        {
            int step = 2 * error;
            if (step >= dy) { error += dy; cx += Math.Sign(x - cx); }
            if (step <= dx) { error += dx; cy += Math.Sign(y - cy); }
            if (cx == x && cy == y) return true;
            if (pattern.BlockedByTerrain && Modifier(actor, "ignoreTerrain") <= 0 &&
                (State.Map.Blocked[State.Map.Index(cx, cy)] || TerrainCost(actor, cx, cy) >= 99)) return false;
            if (pattern.BlockedByUnits && At(cx, cy) is TacticalUnit blocker &&
                Modifier(actor, Hostile(actor, blocker) ? "pierce" : "ignoreFriends") <= 0) return false;
        }
        return true;
    }
}

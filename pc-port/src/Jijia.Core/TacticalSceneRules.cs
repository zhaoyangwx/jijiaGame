namespace Jijia.Core;

public sealed partial class TacticalBattle
{
    private ScenarioDefinition StoryScene => Content.Scenarios[State.Scenario];
    private SceneObjectiveSet? ActiveObjective => StoryScene.ObjectiveSets.FirstOrDefault(set => set.Id == State.ActiveObjectiveId);
    public string? SceneObjectiveText => ActiveObjective?.Text;

    internal bool HasRoundPressure
    {
        get
        {
            if (State.CollectingAfterVictory) return false;
            bool UsesRound(string expression) => System.Text.RegularExpressions.Regex.IsMatch(expression, @"(?<![\w.])round(?![\w.])");
            if (ActiveObjective is { } objective)
                return objective.Rules.SelectMany(rule => rule.Clauses)
                    .Any(clause => clause.Kind == "expression" && UsesRound(clause.Expression));
            return StoryScene.Victory.Any(rule => UsesRound(rule.Condition)) ||
                StoryScene.Events.Any(rule => InScope(rule.Scope) && rule.ResultAlliance.HasValue &&
                    State.SceneRuns.GetValueOrDefault(rule.Id) < rule.MaxRuns &&
                    (rule.AtRound >= State.Round || UsesRound(rule.Condition) ||
                        rule.SourceTrigger is { Opcode: 35 } trigger &&
                        unchecked((short)(trigger.Operands[3] * 256 + trigger.Operands[4])) >= State.Round));
        }
    }

    private bool InScope(string scope) => SceneRules.MatchesScope(scope, State.Mode, State.FixedCampaignRoster);


    private IEnumerable<DialogueLine> AuthoredOpeningDialogue() =>
        SceneRules.Dialogue(StoryScene, "opening", State.Mode, State.FixedCampaignRoster);
    public IEnumerable<string> OpeningMessages() => OpeningDialogue().Select(line => line.Text);
    public IEnumerable<DialogueLine> OpeningDialogue() => AuthoredOpeningDialogue().Concat(StoryScene.Events
        .Where(rule => rule.Trigger == "start" && State.FiredSceneEvents.Contains(rule.Id))
        .SelectMany(rule => rule.Effects).Where(effect => effect.Kind is "message" or "mission-briefing").Select(effect => effect.Dialogue ?? new(effect.Text)))
        .Concat(State.LegacyOpeningMessages);

    private TacticalUnit? SceneUnit(string? id) => id == null ? null : State.Units.FirstOrDefault(unit => unit.ScriptId == id);
    private Dictionary<string, int> SceneContext(TacticalUnit? actor = null, int? alliance = null, GridOffset? location = null)
    {
        int side = alliance ?? State.Alliances[State.TurnOrder[0]];
        var context = new Dictionary<string, int>
        {
            ["round"] = State.Round, ["turn.team"] = State.Team, ["objective.winner"] = State.VictoryAlliance ?? -1,
            ["event.team"] = actor?.Team ?? State.Team, ["event.x"] = location?.X ?? actor?.X ?? -1, ["event.y"] = location?.Y ?? actor?.Y ?? -1,
            ["allies.alive"] = State.Units.Count(unit => unit.Alive && State.Alliances[unit.Team] == side),
            ["enemies.alive"] = State.Units.Count(unit => unit.Alive && State.Alliances[unit.Team] != side)
        };
        if (actor != null)
            foreach (var value in Context(actor, includeModifiers: false)) context.TryAdd(value.Key, value.Value);
        foreach (var variable in State.SceneVariables) context.Add("scene." + variable.Key, variable.Value);
        return context;
    }

    private (bool Matches, string Reason) CheckRule(SceneEventRule rule, TacticalUnit? actor, GridOffset? location = null)
    {
        if (!InScope(rule.Scope)) return (false, "当前模式不适用");
        int count = State.SceneRuns.GetValueOrDefault(rule.Id);
        if (count >= rule.MaxRuns) return (false, $"次数已满 {count}/{rule.MaxRuns}");
        if (rule.AtRound is int round && State.Round != round) return (false, $"需要第 {round} 回合，当前第 {State.Round} 回合");
        if (rule.Team is int team && (actor?.Team ?? State.Team) != team) return (false, "等待队伍 " + team);
        if (rule.Unit is string id && actor?.ScriptId != id) return (false, "等待单位 " + id);
        if (rule.Region != null && location == null && (actor == null || !rule.Region.Contains(actor.X, actor.Y))) return (false, "等待进入指定区域");
        return RuleExpression.Evaluate(rule.Condition, SceneContext(actor, location: location)) != 0
            ? (true, "条件满足，等待 " + rule.Trigger)
            : (false, "条件未满足 · " + rule.Condition);
    }

    public IReadOnlyList<SceneRuleStatus> SceneDiagnostics()
    {
        var statuses = new List<SceneRuleStatus>();
        if (ActiveObjective is { } set)
        {
            statuses.Add(new("当前目标", set.Text, true));
            foreach (var rule in set.Rules)
            {
                var matches = rule.Clauses.Select(clause => DescribeClause(clause, rule.Alliance)).ToArray();
                statuses.Add(new(rule.Name, string.Join("；", matches.Select(item => item.Detail)),
                    rule.MatchAll ? matches.All(item => item.Matches) : matches.Any(item => item.Matches)));
            }
        }
        statuses.AddRange(State.SceneVariables.Select(entry => new SceneRuleStatus("scene." + entry.Key, entry.Value.ToString(), true)));
        foreach (var rule in StoryScene.Events)
        {
            var conditions = CheckRule(rule, SceneUnit(rule.Unit));
            string detail = conditions.Reason;
            if (conditions.Matches && rule.SourceTrigger is { } trigger)
            {
                detail = LegacySceneScript.Describe(trigger);
                if (rule.Effects.FirstOrDefault(effect => effect.Source?.Opcode == 30)?.Source is { } flags && !SourceFlagsMatch(flags))
                    detail += " · 等待剧情标记";
            }
            statuses.Add(new(rule.Id, $"{State.SceneRuns.GetValueOrDefault(rule.Id)}/{rule.MaxRuns} · {detail}", conditions.Matches));
        }
        return statuses;
    }

    internal void DispatchSceneEvents(string trigger, TacticalCommand? command, List<BattleEvent>? events = null,
        TacticalUnit? subject = null, GridOffset? previousCell = null, IReadOnlyList<int>? movePath = null)
    {
        var actor = subject ?? State.Units.FirstOrDefault(unit => unit.Id == command?.Unit);
        foreach (var rule in StoryScene.Events)
        {
            if (rule.Trigger != trigger) continue;
            GridOffset? entry = null;
            if (trigger == "move" && rule.Region is { } region && previousCell is { } origin)
            {
                var path = movePath ?? (actor == null ? [] : [State.Map.Index(actor.X, actor.Y)]);
                bool inside = region.Contains(origin.X, origin.Y);
                foreach (int cell in path)
                {
                    int x = cell % State.Map.Width, y = cell / State.Map.Width;
                    bool nextInside = region.Contains(x, y);
                    if (!inside && nextInside) { entry = new(x, y); break; }
                    inside = nextInside;
                }
                if (entry == null) continue;
            }
            if (!CheckRule(rule, actor, entry).Matches) continue;
            if (rule.SourceTrigger is { } source && (command == null || !StoryCondition(source, command) ||
                rule.ResultAlliance.HasValue && State.FixedCampaignRoster && command.Kind == "first-turn")) continue;
            if (rule.Effects.FirstOrDefault(effect => effect.Source?.Opcode == 30)?.Source is { } guard &&
                !SourceFlagsMatch(guard)) continue;
            State.SceneRuns[rule.Id] = State.SceneRuns.GetValueOrDefault(rule.Id) + 1;
            State.SceneEventCount++;
            if (!State.FiredSceneEvents.Contains(rule.Id)) State.FiredSceneEvents.Add(rule.Id);
            for (int i = 0; i < rule.Effects.Count;)
            {
                var effect = rule.Effects[i++];
                if (effect.Parallel == 0) { ApplySceneEffect(effect, events); continue; }
                int start = events?.Count ?? 0;
                ApplySceneEffect(effect, events);
                while (i < rule.Effects.Count && rule.Effects[i].Parallel == effect.Parallel)
                    ApplySceneEffect(rule.Effects[i++], events);
                if (events != null && events.Count - start > 1)
                    events.Insert(start, new("scene-parallel", "", Value: events.Count - start));
            }
            if (rule.ResultAlliance is int team && !State.CollectingAfterVictory && ActiveObjective == null &&
                State.Alliances.TryGetValue(team, out int alliance))
            {
                State.ObjectiveWinner = alliance;
                break;
            }
        }
    }

    private void ApplySceneEffect(SceneEffect effect, List<BattleEvent>? events)
    {
        switch (effect.Kind)
        {
            case "source-step":
                ApplySourceStep(effect.Source!, events);
                break;
            case "message":
            case "mission-briefing":
                var dialogue = effect.Dialogue ?? new(effect.Text);
                events?.Add(new("scene-message", "", dialogue.Text, Dialogue: dialogue));
                break;
            case "set-blocked":
                State.Map.Blocked[State.Map.Index(effect.X, effect.Y)] = effect.Blocked;
                break;
            case "set-variable":
                State.SceneVariables[effect.Text] = effect.Value;
                break;
            case "set-objective":
                State.ActiveObjectiveId = effect.Text;
                State.ScriptedVictory = true;
                if (!State.CollectingAfterVictory && !State.VictoryConfirmed) State.ObjectiveWinner = null;
                if (SceneObjectiveText is { } objective) events?.Add(new("scene-message", "", objective, Dialogue: new(objective)));
                break;
            case "wait":
                events?.Add(new("scene-wait", "", Value: effect.Value));
                break;
            case "camera":
                events?.Add(new("scene-camera", "", Aim: new(effect.X, effect.Y)));
                break;
            case "deploy":
            case "move-unit":
            case "withdraw":
                MoveSceneUnit(effect, events);
                break;
            case "strike":
                if (SceneUnit(effect.Unit) is { Alive: true } attacker && SceneUnit(effect.Target) is { Alive: true } defender)
                {
                    var pose = Pose(defender);
                    int slot = attacker.Weapons.FindIndex(gear => Content.Weapons[gear.Definition] is { Combat: not null, Type: < 9 });
                    int damage = effect.Blocked ? defender.Hp : Math.Min(effect.Value, defender.Hp);
                    defender.Hp -= damage;
                    events?.Add(new("scene-strike", attacker.Id, defender.Id, damage, Weapon: slot,
                        Impact: damage == 0 ? ImpactKind.None : slot >= 0 && Weapon(attacker, slot).Type == 0 ? ImpactKind.Melee : ImpactKind.Ranged,
                        Story: new(pose, Pose(defender))));
                }
                break;
        }
    }

    private void MoveSceneUnit(SceneEffect effect, List<BattleEvent>? events)
    {
        var unit = effect.Unit != null ? SceneUnit(effect.Unit) : State.Units.FirstOrDefault(candidate =>
            candidate.Blueprint == effect.Text && candidate.Dormant && candidate.X == effect.X && candidate.Y == effect.Y);
        if (unit == null || unit.Hp <= 0) return;
        var before = Pose(unit);
        int code;
        if (effect.Kind == "withdraw")
        {
            if (unit.Dormant) return;
            code = 21;
            unit.Dormant = true;
        }
        else
        {
            bool deploy = effect.Kind == "deploy";
            if (unit.Dormant != deploy) return;
            code = deploy ? 19 : 18;
            var requested = deploy ? new GridOffset(unit.X, unit.Y) : new(effect.X, effect.Y);
            if (StoryPlacement(unit, requested) is not { } location) return;
            unit.FacingLeft = location.X == unit.X ? unit.FacingLeft : location.X < unit.X;
            unit.X = location.X;
            unit.Y = location.Y;
            unit.Dormant = false;
            if (deploy && unit.ScriptId != null && !State.DeployedSceneUnits.Contains(unit.ScriptId))
                State.DeployedSceneUnits.Add(unit.ScriptId);
        }
        if (before != Pose(unit))
            events?.Add(new("scene-motion", unit.Id, Value: code, Story: new(before, Pose(unit), Ticks: Math.Max(1, effect.Value))));
    }

    private HashSet<string>? LivingBeforeScene() => StoryScene.Events.Any(rule => rule.Trigger == "unit-destroyed")
        ? State.Units.Where(unit => unit.Hp > 0).Select(unit => unit.Id).ToHashSet(StringComparer.Ordinal) : null;

    private void SceneConsequences(HashSet<string>? livingBefore, TacticalCommand? command, List<BattleEvent> events)
    {
        DispatchLosses();
        EvaluateVictory();
        if (State.SceneVictoryNotified || !StoryScene.Events.Any(rule => rule.Trigger == "objective-achieved")) return;
        int? winner = State.VictoryAlliance;
        if (winner == null && State.FixedCampaignRoster && State.ActiveObjectiveId == null && State.Revision == 0 && command != null &&
            State.Units.Where(unit => unit.Alive).Select(unit => State.Alliances[unit.Team]).Distinct().ToArray() is [int only])
            winner = only;
        if (winner == null) return;
        State.SceneVictoryNotified = true;
        State.ObjectiveWinner ??= winner;
        DispatchSceneEvents("objective-achieved", command, events);
        DispatchLosses();
        EvaluateVictory();
        if (State.VictoryAlliance == null) State.SceneVictoryNotified = false;

        void DispatchLosses()
        {
            if (livingBefore == null) return;
            while (State.Units.FirstOrDefault(unit => unit.Hp <= 0 && livingBefore.Contains(unit.Id)) is { } lost)
            {
                livingBefore.Remove(lost.Id);
                DispatchSceneEvents("unit-destroyed", command, events, lost);
            }
        }
    }

    internal IReadOnlyList<int>? SceneMovePath(TacticalUnit actor, int x, int y) =>
        StoryScene.Events.Any(rule => rule.Trigger == "move" && rule.Region != null) && State.Map.Contains(x, y) &&
        Reachable(actor).TryGetValue(State.Map.Index(x, y), out var route) ? route.Cells : null;

    public IEnumerable<string> LegacyMissionBriefings() => StoryScene.Events
        .Where(rule => InScope(rule.Scope)).SelectMany(rule => rule.Effects)
        .Where(effect => effect.Kind == "mission-briefing").Select(effect => effect.Dialogue?.Text ?? effect.Text);

    private void ValidateSceneState()
    {
        var state = State;
        var ids = state.Units.Select(unit => unit.ScriptId).OfType<string>().ToArray();
        if (state.SourceFlags == null || state.SourceFlags.Count > 256 ||
            state.SourceFlags.Any(entry => entry.Key is < 0 or > 255 || entry.Value is < 0 or > 255) || state.SceneVariables == null || !StoryScene.Variables.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(state.SceneVariables.Keys) ||
            state.SceneVariables.Values.Any(n => n is < -1000000 or > 1000000) ||
            state.SceneRuns == null || state.SceneRuns.Any(run => !StoryScene.Events.Any(rule => rule.Id == run.Key && run.Value > 0 &&
                run.Value <= rule.MaxRuns && InScope(rule.Scope) && state.FiredSceneEvents.Contains(rule.Id))) ||
            state.SceneEventCount != state.SceneRuns.Values.Sum(count => (long)count) ||
            (state.ActiveObjectiveId != null && !StoryScene.ObjectiveSets.Any(set => set.Id == state.ActiveObjectiveId && InScope(set.Scope))) ||
            ids.Distinct(StringComparer.Ordinal).Count() != ids.Length ||
            state.DeployedSceneUnits == null || state.DeployedSceneUnits.Distinct(StringComparer.Ordinal).Count() != state.DeployedSceneUnits.Count ||
            state.DeployedSceneUnits.Any(id => !ids.Contains(id, StringComparer.Ordinal)))
            throw new InvalidDataException("场景脚本状态无效。");
    }

    private (bool Matches, string Detail) DescribeClause(SceneObjectiveClause clause, int alliance)
    {
        var unit = SceneUnit(clause.Unit);
        return clause.Kind switch
        {
            "expression" => (RuleExpression.Evaluate(clause.Expression, SceneContext(alliance: alliance)) != 0, clause.Expression),
            "eliminate" => (!State.Units.Any(actor => actor.Alive && State.Alliances[actor.Team] != alliance) &&
                (clause.WaitFor ?? []).All(id => State.DeployedSceneUnits.Contains(id) || SceneUnit(id) is { Hp: <= 0 }),
                $"敌方剩余 {State.Units.Count(actor => actor.Alive && State.Alliances[actor.Team] != alliance)}；未登场 {string.Join("、", (clause.WaitFor ?? []).Where(id => !State.DeployedSceneUnits.Contains(id)))}"),
            "destroy" => (unit is { Hp: <= 0 }, $"{clause.Unit} HP {unit?.Hp.ToString() ?? "未配置"}"),
            "escort" => (unit is { Alive: true } && clause.Region!.Contains(unit.X, unit.Y),
                $"{clause.Unit} 位置 {unit?.X},{unit?.Y} → ({clause.Region!.X},{clause.Region.Y})–({clause.Region.Right},{clause.Region.Bottom})"),
            "survive" => (State.Round >= clause.Round && State.Units.Any(actor => actor.Alive && State.Alliances[actor.Team] == alliance),
                $"当前第 {State.Round} 回合，需要第 {clause.Round} 回合"),
            _ => (false, "未知条件")
        };
    }

    private bool EvaluateAuthoredObjectives()
    {
        if (ActiveObjective is not { } set) return false;
        var result = set.Rules.OrderByDescending(rule => rule.Priority).ThenByDescending(rule => rule.Defeat).FirstOrDefault(rule =>
            rule.MatchAll ? rule.Clauses.All(clause => DescribeClause(clause, rule.Alliance).Matches)
                : rule.Clauses.Any(clause => DescribeClause(clause, rule.Alliance).Matches));
        if (result != null)
        {
            var alternatives = State.Alliances.Values.Where(alliance => alliance != result.Alliance).Distinct();
            State.ObjectiveWinner = result.Defeat ? alternatives.FirstOrDefault(alliance =>
                State.Units.Any(actor => actor.Alive && State.Alliances[actor.Team] == alliance), alternatives.First()) : result.Alliance;
        }
        return true;
    }
}

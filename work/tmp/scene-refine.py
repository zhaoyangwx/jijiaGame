from pathlib import Path
r=Path('pc-port/src/Jijia.Core')
def edit(name,*pairs):
 p=r/name
 with p.open(encoding='utf-8',newline='') as f:s=f.read()
 nl='\r\n' if '\r\n' in s else '\n'
 s=s.replace('\r\n','\n')
 for a,b in pairs:
  assert a in s,(name,a)
  s=s.replace(a,b)
 with p.open('w',encoding='utf-8',newline=nl) as f:f.write(s)
edit('TacticalSceneRules.cs',
 ('''    private void InitializeScene()
    {
        foreach (var variable in StoryScene.Variables) State.SceneVariables.Add(variable.Key, variable.Value);
        State.ActiveObjectiveId = StoryScene.ObjectiveSets.FirstOrDefault(set => set.Initial && InScope(set.Scope))?.Id;
        if (State.ActiveObjectiveId != null) State.ScriptedVictory = true;
    }
''',''),
 ('private Dictionary<string, int> SceneContext(TacticalUnit? actor = null, int? alliance = null)','private Dictionary<string, int> SceneContext(TacticalUnit? actor = null, int? alliance = null, GridOffset? location = null)'),
 ('["event.team"] = actor?.Team ?? State.Team, ["event.x"] = actor?.X ?? -1, ["event.y"] = actor?.Y ?? -1,','["event.team"] = actor?.Team ?? State.Team, ["event.x"] = location?.X ?? actor?.X ?? -1, ["event.y"] = location?.Y ?? actor?.Y ?? -1,'),
 ('        foreach (var variable in State.SceneVariables)', '        if (actor != null)\n            foreach (var value in Context(actor, includeModifiers: false)) context.TryAdd(value.Key, value.Value);\n        foreach (var variable in State.SceneVariables)'),
 ('CheckRule(SceneEventRule rule, TacticalUnit? actor)', 'CheckRule(SceneEventRule rule, TacticalUnit? actor, GridOffset? location = null)'),
 ('rule.Region != null && (actor == null || !rule.Region.Contains(actor.X, actor.Y))','rule.Region != null && location == null && (actor == null || !rule.Region.Contains(actor.X, actor.Y))'),
 ('RuleExpression.Evaluate(rule.Condition, SceneContext(actor))','RuleExpression.Evaluate(rule.Condition, SceneContext(actor, location: location))'),
 ('bool duplicateLegacyOpening = false, GridOffset? previousCell = null)', 'bool duplicateLegacyOpening = false, GridOffset? previousCell = null, IReadOnlyList<int>? movePath = null)'),
 ('''            if (rule.Trigger != trigger || !CheckRule(rule, actor).Matches) continue;
            if (trigger == "move" && rule.Region != null && command != null &&
                previousCell is { } origin && rule.Region.Contains(origin.X, origin.Y)) continue;''','''            if (rule.Trigger != trigger) continue;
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
            if (!CheckRule(rule, actor, entry).Matches) continue;'''),
 ('''                if (!State.CollectingAfterVictory && !State.VictoryConfirmed) State.ObjectiveWinner = null;
                break;''','''                if (!State.CollectingAfterVictory && !State.VictoryConfirmed) State.ObjectiveWinner = null;
                if (SceneObjectiveText is { } objective) events?.Add(new("scene-message", "", objective, Dialogue: new(objective)));
                break;'''),
 ('''        if (livingBefore != null && StoryScene.Events.Any(rule => rule.Trigger == "unit-destroyed"))
        {
            while (State.Units.FirstOrDefault(unit => unit.Hp <= 0 && livingBefore.Contains(unit.Id)) is { } lost)
            {
                livingBefore.Remove(lost.Id);
                DispatchSceneEvents("unit-destroyed", command, events, lost);
            }
        }
        EvaluateVictory();''','''        DispatchLosses();
        EvaluateVictory();'''),
 ('''        DispatchSceneEvents("objective-achieved", command, events);
        EvaluateVictory();
        if (State.VictoryAlliance == null) State.SceneVictoryNotified = false;
    }''','''        DispatchSceneEvents("objective-achieved", command, events);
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

    public IEnumerable<string> LegacyMissionBriefings() => StoryScene.OpeningCues
        .Concat(StoryScene.StoryThreads.SelectMany(thread => thread.Cues))
        .Where(cue => cue.Instruction.Opcode == 11 && cue.Line != null).Select(cue => cue.Line!.Text);

    private void ValidateSceneState()
    {
        var state = State;
        var ids = state.Units.Select(unit => unit.ScriptId).OfType<string>().ToArray();
        if (state.SceneVariables == null || !StoryScene.Variables.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(state.SceneVariables.Keys) ||
            state.SceneVariables.Values.Any(n => n is < -1000000 or > 1000000) ||
            state.SceneRuns == null || state.SceneRuns.Any(run => !StoryScene.Events.Any(rule => rule.Id == run.Key && run.Value > 0 &&
                run.Value <= rule.MaxRuns && InScope(rule.Scope) && state.FiredSceneEvents.Contains(rule.Id))) ||
            state.SceneEventCount != state.SceneRuns.Values.Sum(count => (long)count) ||
            (state.ActiveObjectiveId != null && !StoryScene.ObjectiveSets.Any(set => set.Id == state.ActiveObjectiveId && InScope(set.Scope))) ||
            ids.Distinct(StringComparer.Ordinal).Count() != ids.Length ||
            state.DeployedSceneUnits == null || state.DeployedSceneUnits.Distinct(StringComparer.Ordinal).Count() != state.DeployedSceneUnits.Count ||
            state.DeployedSceneUnits.Any(id => !ids.Contains(id, StringComparer.Ordinal)))
            throw new InvalidDataException("场景脚本状态无效。");
    }'''))
edit('TacticalBattle.cs',
 ('''        s.ScriptedVictory = scenario.Escort != null || mode == BattleMode.Campaign && scenario.StoryThreads.Any(thread => thread.Wins);''','''        s.ActiveObjectiveId = scenario.ObjectiveSets.FirstOrDefault(set => set.Initial && SceneRules.MatchesScope(set.Scope, mode, fixedCampaignRoster))?.Id;
        s.SceneVariables = new(scenario.Variables, StringComparer.Ordinal);
        s.ScriptedVictory = s.ActiveObjectiveId != null || scenario.Escort != null || mode == BattleMode.Campaign && scenario.StoryThreads.Any(thread => thread.Wins);'''),
 ('        battle.InitializeScene();\n',''),
 ('''            var moved = candidate.MoveFirst(command);
            if (!moved.Accepted) return No(moved.Message);
            var sceneEvents = new List<BattleEvent>();
            var beforeMove = State.Units.First(unit => unit.Id == command.Unit);
            candidate.DispatchSceneEvents("move", command, sceneEvents, previousCell: new(beforeMove.X, beforeMove.Y));''','''            var beforeMove = State.Units.FirstOrDefault(unit => unit.Id == command.Unit && unit.Team == command.Team && unit.Alive);
            var path = beforeMove == null ? null : SceneMovePath(beforeMove,
                command.MoveX < 0 ? command.X : command.MoveX, command.MoveY < 0 ? command.Y : command.MoveY);
            var moved = candidate.MoveFirst(command);
            if (!moved.Accepted || beforeMove == null) return No(moved.Message);
            var sceneEvents = new List<BattleEvent>();
            candidate.DispatchSceneEvents("move", command, sceneEvents, previousCell: new(beforeMove.X, beforeMove.Y), movePath: path);'''),
 ('        GridOffset? previousCell = command.Kind == "move" && u != null ? new(u.X, u.Y) : null;','        GridOffset? previousCell = command.Kind == "move" && u != null ? new(u.X, u.Y) : null;\n        IReadOnlyList<int>? movePath = null;'),
 ('u.FacingLeft = command.X < u.X;','movePath = route.Cells;\n            u.FacingLeft = command.X < u.X;'),
 ('DispatchSceneEvents("move", command, events, previousCell: previousCell);','DispatchSceneEvents("move", command, events, previousCell: previousCell, movePath: movePath);'),
 ('        if (s.Mode == BattleMode.Practice &&', '        ValidateSceneState();\n        if (s.Mode == BattleMode.Practice &&'))
edit('Multiplayer.cs',
 ('beforeAttack.DispatchSceneEvents("move", command, previousCell: new(actor.X, actor.Y));','''beforeAttack.DispatchSceneEvents("move", command, previousCell: new(actor.X, actor.Y),
                    movePath: Battle.SceneMovePath(actor, command.MoveX < 0 ? command.X : command.MoveX,
                        command.MoveY < 0 ? command.Y : command.MoveY));'''))
edit('TacticalOptions.cs',
 ('deployment.Where(spawn => spawn.Team != 0 || spawn.Temporary).ToList()', 'deployment.Where(spawn => spawn.Team != 0 || spawn.Temporary || spawn.Dormant).ToList()'),
 ('spawns.Add(new(unit.Id, 0, cell.X, cell.Y, RosterKey: entry.Key));','spawns.Add(new(unit.Id, 0, cell.X, cell.Y, RosterKey: entry.Key, ScriptId: index < slots.Length ? slot?.ScriptId : null));'),
 ('var spawns = scene.Spawns.Where(s => s.Team != 0 || s.Temporary).ToList();','''var spawns = scene.Spawns.Where(s => s.Team != 0 || s.Temporary || s.Dormant).ToList();
        var deploymentIds = new Queue<string?>(scene.Spawns.Where(s => s.Team == 0 && !s.Temporary && !s.Dormant).Select(s => s.ScriptId));'''),
 ('spawns.Add(new(unit.Id, 0, at.X, at.Y, RosterKey: unit.RecruitKey));','spawns.Add(new(unit.Id, 0, at.X, at.Y, RosterKey: unit.RecruitKey, ScriptId: deploymentIds.TryDequeue(out var id) ? id : null));'))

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
edit('LegacyCampaignFlow.cs',
 ('internal sealed record LegacyStageCue','public sealed record LegacyStageCue'),
 ('internal sealed record LegacyStageThread','public sealed record LegacyStageThread'),
 ('internal static class LegacyCampaignFlow','''public sealed class LegacySceneOverlay
{
    public List<LegacyStageCue> Opening { get; set; } = [];
    public List<LegacyStageThread> Threads { get; set; } = [];
    public List<DialogueLine> Debrief { get; set; } = [];
    public List<DialogueLine>? Ending { get; set; }
}

internal static class LegacyCampaignFlow'''),
 ('            int threadIndex = 0;', '            List<DialogueLine>? ending = null;\n            int threadIndex = 0;'),
 ('if (endingAt >= 0) campaign.Ending =', 'if (endingAt >= 0) ending ='),
 ('''                    thread.Any(op => op.Opcode is 47 or 55), thread.Any(op => op.Opcode == 44)));
            }
        }''','''                    thread.Any(op => op.Opcode is 47 or 55), thread.Any(op => op.Opcode == 44)));
            }
            var imported = scene.ImportedScript = new LegacySceneOverlay
            {
                Opening = scene.OpeningCues, Threads = scene.StoryThreads,
                Debrief = campaign.PostMissionDialogue.GetValueOrDefault(scene.Id) ?? [], Ending = ending
            };
            var effective = scene.LegacyScript ?? imported;
            scene.OpeningCues = effective.Opening;
            scene.StoryThreads = effective.Threads;
            campaign.PostMissionDialogue[scene.Id] = effective.Debrief;
            if (effective.Ending != null) campaign.Ending = effective.Ending;
            if (scene.LegacyScript != null)
            {
                scene.Events.RemoveAll(rule => rule.Id == "opening-dialogue");
                var translated = scene.OpeningCues.Where(cue => cue.Line != null).Select(cue => cue.Line!).ToArray();
                if (translated.Length > 0) scene.Events.Insert(0, new() { Id = "opening-dialogue", Scope = "campaign",
                    Effects = translated.Select(line => new SceneEffect("message", line.Text, Dialogue: line)).ToList() });
            }
        }'''),
 ('if (State.CollectingAfterVictory) continue;', 'if (State.CollectingAfterVictory || ActiveObjective != null) continue;'),
 ('''        var after = Pose(unit);
        if (before != after || op.Opcode == 19)''','''        var after = Pose(unit);
        if (before.Dormant && !after.Dormant && unit.ScriptId != null && !State.DeployedSceneUnits.Contains(unit.ScriptId))
            State.DeployedSceneUnits.Add(unit.ScriptId);
        if (before != after || op.Opcode == 19)'''))
edit('LegacySceneScript.cs',
 ('    public IEnumerable<LegacySceneInstruction> FirstDialogueInstructions()', '''    public static string Describe(LegacySceneInstruction op)
    {
        var b = op.Operands;
        if (op.Opcode == 35 && b.Length == 5) return $"回合比较 {Comparison(b[2])} {Short(3)}";
        if (op.Opcode == 37 && b.Length == 6) return $"存活数（阵营标记 {b[2]}）{Comparison(b[3])} {Short(4)}";
        if (op.Opcode == 33 && b.Length == 7) return $"角色 {b[2]} HP {Comparison(b[4])} {Short(5)}";
        if (op.Opcode == 15 && b.Length == 7) return $"角色 {b[2]} 到达 ({b[3]},{b[4]})–({b[5]},{b[6]})";
        if (op.Opcode == 49 && b.Length == 3) return $"角色 {b[2]} 参与攻击";
        if (op.Opcode == 51 && b.Length == 3) return $"角色 {b[2]} 击毁";
        return op.Opcode switch
        {
            1 => "镜头定位", 2 => "播放姿势", 3 => "剧情攻击", 6 or 7 or 64 => "剧情对话", 10 => "等待",
            11 => "任务目标文字", 14 => "调整部署", 18 or 46 => "移动", 19 => "登场", 21 => "退场",
            24 => "奖励", 25 => "并行开始", 44 => "任务失败", 47 or 55 => "任务成功", 48 => "调整位置",
            52 => "转向", 59 => "播放特效", _ => $"原版指令 {op.Opcode}"
        };
        int Short(int i) => unchecked((short)(b[i] * 256 + b[i + 1]));
        static string Comparison(int code) => code switch { 0 => "等于", 2 => "至少", 5 => "少于", _ => code.ToString() };
    }

    public static bool CanEditOperands(int opcode) => opcode is 1 or 2 or 3 or 10 or 14 or 15 or 18 or 19 or 21 or 33 or 35 or 37 or 46 or 48 or 49 or 51 or 52 or 59;
    internal static bool ValidOperands(LegacySceneInstruction op)
    {
        if (op.Operands == null) return false;
        if (FixedOperands.TryGetValue(op.Opcode, out int size)) return op.Operands.Length == size;
        return op.Opcode switch
        {
            6 or 7 or 8 or 11 or 64 => op.Operands.Length >= 2, 13 => op.Operands.Length is 3 or 7,
            21 => op.Operands is [0, _] || op.Operands.Length == 6 && op.Operands[0] != 0,
            30 => op.Operands.Length >= 4, _ => false
        };
    }

    public IEnumerable<LegacySceneInstruction> FirstDialogueInstructions()'''))
edit('ScenarioEvents.cs',
 ('        var campaign = s.CampaignSpawns ?? s.Spawns;','''        if (s.LegacyScript is { } legacy)
        {
            bool BadCue(LegacyStageCue cue) => cue == null || cue.Instruction == null ||
                !LegacySceneScript.ValidOperands(cue.Instruction) || cue.Line != null && !LineValid(cue.Line);
            if (s.ImportedScript == null || legacy.Opening == null || legacy.Opening.Count > 1024 || legacy.Opening.Any(BadCue) ||
                legacy.Threads == null || legacy.Threads.Count > 256 || legacy.Threads.Any(thread => thread == null ||
                    !IdValid(thread.Id) || thread.Head == null || !LegacySceneScript.ValidOperands(thread.Head) ||
                    thread.Cues == null || thread.Cues.Count > 1024 || thread.Cues.Any(BadCue)) ||
                legacy.Threads.Select(thread => thread.Id).Distinct(StringComparer.Ordinal).Count() != legacy.Threads.Count ||
                legacy.Debrief == null || legacy.Debrief.Any(line => !LineValid(line)) ||
                legacy.Ending?.Any(line => !LineValid(line)) == true)
                throw new InvalidDataException(s.Id + "／原版脚本覆盖的动作、对白或参数无效。");
        }
        var campaign = s.CampaignSpawns ?? s.Spawns;'''))
edit('TacticalSceneRules.cs',
 ('bool duplicateLegacyOpening = false)', 'bool duplicateLegacyOpening = false, GridOffset? previousCell = null)'),
 ('State.SceneMoveOrigin is { } origin','previousCell is { } origin'),
 ('public IEnumerable<DialogueLine> OpeningMessagesWithPortraits()', 'private IEnumerable<DialogueLine> AuthoredOpeningDialogue()'),
 ('OpeningMessagesWithPortraits().Concat', 'AuthoredOpeningDialogue().Concat'),
 ('    private void SceneConsequences','''    private HashSet<string>? LivingBeforeScene() => StoryScene.Events.Any(rule => rule.Trigger == "unit-destroyed")
        ? State.Units.Where(unit => unit.Hp > 0).Select(unit => unit.Id).ToHashSet(StringComparer.Ordinal) : null;

    private void SceneConsequences'''))
edit('TacticalArea.cs',('        var scenario = Content.Scenarios[State.Scenario];','        if (EvaluateAuthoredObjectives()) return;\n        var scenario = Content.Scenarios[State.Scenario];'))
edit('TacticalBattle.cs',
 ('    public string Blueprint { get; set; } = "";','    public string Blueprint { get; set; } = "";\n    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? ScriptId { get; set; }'),
 ('    public int? ObjectiveWinner { get; set; }','''    public int? ObjectiveWinner { get; set; }
    public string? ActiveObjectiveId { get; set; }
    public Dictionary<string, int> SceneVariables { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<string, int> SceneRuns { get; set; } = new(StringComparer.Ordinal);
    public List<string> DeployedSceneUnits { get; set; } = [];
    public int SceneEventCount { get; set; }
    public bool SceneVictoryNotified { get; set; }'''),
 ('|| FixedCampaignRoster && Revision > 0)', '|| FixedCampaignRoster && Revision > 0 && ActiveObjectiveId == null)'),
 ('original-core-v1/2026-11-24.26','original-core-v1/2026-11-24.28'),
 ('Blueprint = b.Id, Team = spawn.Team,','Blueprint = b.Id, ScriptId = spawn.ScriptId, Team = spawn.Team,'),
 ('''        battle.DispatchSceneEvents("start", null);
        var prelude = new List<BattleEvent>();
        if (mode == BattleMode.Campaign && scenario.OpeningCues.Count > 0) battle.ApplyLegacyCues(scenario.OpeningCues, prelude);
        else prelude.AddRange(battle.OpeningDialogue().Select(line => new BattleEvent("scene-message", "", line.Text, Dialogue: line)));
        var opening = new List<BattleEvent>();''','''        battle.InitializeScene();
        var living = battle.LivingBeforeScene();
        var prelude = battle.AuthoredOpeningDialogue().Select(line => new BattleEvent("scene-message", "", line.Text, Dialogue: line)).ToList();
        bool legacyOpening = mode == BattleMode.Campaign && scenario.OpeningCues.Count > 0;
        var startEvents = new List<BattleEvent>();
        battle.DispatchSceneEvents("start", null, startEvents, duplicateLegacyOpening: legacyOpening);
        if (legacyOpening) battle.ApplyLegacyCues(scenario.OpeningCues, prelude);
        prelude.AddRange(startEvents);
        var opening = new List<BattleEvent>();'''),
 ('''        battle.OpeningPresentation = [.. prelude, .. opening];
        battle.EvaluateVictory();''','''        battle.SceneConsequences(living, null, opening);
        battle.OpeningPresentation = [.. prelude, .. opening];'''),
 ('''        if (command.IncludesMove)
        {
            if (command.Kind is not''','''        var living = evaluateVictory ? LivingBeforeScene() : null;
        if (command.IncludesMove)
        {
            if (command.Kind is not'''),
 ('''            var sceneEvents = new List<BattleEvent>();
            candidate.DispatchSceneEvents("move", command, sceneEvents);''','''            var sceneEvents = new List<BattleEvent>();
            var beforeMove = State.Units.First(unit => unit.Id == command.Unit);
            candidate.DispatchSceneEvents("move", command, sceneEvents, previousCell: new(beforeMove.X, beforeMove.Y));'''),
 ('''            candidate.EvaluateVictory();
            var beforeMove = State.Units.First(unit => unit.Id == command.Unit);''','''            candidate.SceneConsequences(living, command, sceneEvents);'''),
 ('candidate.State.FiredSceneEvents.Count == State.FiredSceneEvents.Count','candidate.State.FiredSceneEvents.Count == State.FiredSceneEvents.Count && candidate.State.SceneEventCount == State.SceneEventCount'),
 ('''        if (victoryChoice)
        {''','''        GridOffset? previousCell = command.Kind == "move" && u != null ? new(u.X, u.Y) : null;
        if (victoryChoice)
        {'''),
 ('int firedEvents = State.FiredSceneEvents.Count;', 'int firedEvents = State.FiredSceneEvents.Count, authoredEvents = State.SceneEventCount;'),
 ('if (command.Kind == "move") DispatchSceneEvents("move", command, events);', 'if (command.Kind == "move") DispatchSceneEvents("move", command, events, previousCell: previousCell);'),
 ('''            DispatchSceneEvents("after-command", command, events);
            if (!victoryChoice) DispatchLegacyStory(command, events);
            if (State.FiredSceneEvents.Count != firedEvents)
                State.ReversibleSkillMove = null;
            EvaluateVictory();''','''            if (!victoryChoice)
            {
                DispatchSceneEvents("after-command", command, events);
                DispatchLegacyStory(command, events);
                SceneConsequences(living, command, events);
            }
            if (State.FiredSceneEvents.Count != firedEvents || State.SceneEventCount != authoredEvents)
                State.ReversibleSkillMove = null;'''))
edit('Multiplayer.cs', ('beforeAttack.DispatchSceneEvents("move", command);','beforeAttack.DispatchSceneEvents("move", command, previousCell: new(actor.X, actor.Y));'))
edit('CampaignProgress.cs', ('"original-core-v1/2026-11-24.24" }','"original-core-v1/2026-11-24.24", "original-core-v1/2026-11-24.26" }'))

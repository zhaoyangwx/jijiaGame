namespace Jijia.Core;

public enum BattleMode { Free, Campaign, Practice }

public sealed record SceneRegion(int X, int Y, int Right, int Bottom)
{
    public bool Contains(int x, int y) => x >= X && x <= Right && y >= Y && y <= Bottom;
    internal bool Fits(MapDocument map) => X <= Right && Y <= Bottom && map.Contains(X, Y) && map.Contains(Right, Bottom);
}

public sealed record SceneEffect(string Kind, string Text = "", int X = 0, int Y = 0, bool Blocked = false,
    DialogueLine? Dialogue = null, string? Unit = null, string? Target = null, int Value = 0, int Parallel = 0, LegacySceneInstruction? Source = null);

public sealed class SceneEventRule
{
    public string Id { get; set; } = "";
    public string Trigger { get; set; } = "start";
    public string Scope { get; set; } = "all";
    public string Condition { get; set; } = "1";
    public int? Team { get; set; }
    public int? AtRound { get; set; }
    public string? Unit { get; set; }
    public SceneRegion? Region { get; set; }
    public int MaxRuns { get; set; } = 1;
    public LegacySceneInstruction? SourceTrigger { get; set; }
    public int? ResultAlliance { get; set; }
    public List<SceneEffect> Effects { get; set; } = [];
}

public sealed class SceneConversation
{
    public string Phase { get; set; } = "opening";
    public string Scope { get; set; } = "all";
    public List<DialogueLine> Lines { get; set; } = [];
}

public sealed class SceneObjectiveSet
{
    public string Id { get; set; } = "";
    public string Scope { get; set; } = "all";
    public string Text { get; set; } = "";
    public bool Initial { get; set; } = true;
    public List<SceneObjectiveRule> Rules { get; set; } = [];
}

public sealed class SceneObjectiveRule
{
    public string Name { get; set; } = "";
    public int Alliance { get; set; }
    public bool Defeat { get; set; }
    public int Priority { get; set; }
    public bool MatchAll { get; set; } = true;
    public List<SceneObjectiveClause> Clauses { get; set; } = [];
}

public sealed record SceneObjectiveClause(string Kind = "expression", string Expression = "1", string? Unit = null,
    SceneRegion? Region = null, int Round = 1, string[]? WaitFor = null);

public sealed record SceneRuleStatus(string Name, string Detail, bool Matches);

public static class SceneRules
{
    public static bool MatchesScope(string scope, BattleMode mode, bool replay) => scope switch
    {
        "all" => true,
        "campaign" => mode == BattleMode.Campaign,
        "story" => mode == BattleMode.Campaign && !replay,
        "replay" => replay,
        "practice" => mode == BattleMode.Practice,
        "free" => mode == BattleMode.Free,
        _ => false
    };

    public static IEnumerable<DialogueLine> Dialogue(ScenarioDefinition scene, string phase, BattleMode mode, bool replay) =>
        scene.Conversations.Where(item => item.Phase == phase && MatchesScope(item.Scope, mode, replay)).SelectMany(item => item.Lines);

    private static bool ScopeValid(string scope) => scope is "all" or "campaign" or "story" or "replay" or "practice" or "free";
    private static bool IdValid(string? id) => id != null && id.Length is > 0 and <= 100 &&
        id.All(ch => char.IsAsciiLetterOrDigit(ch) || ch is '_' or '-' or ':' or '.');
    private static bool VariableValid(string id) => IdValid(id) && id.All(ch => char.IsAsciiLetterOrDigit(ch) || ch == '_');
    internal static bool LineValid(DialogueLine? line) => line != null && !string.IsNullOrWhiteSpace(line.Text) &&
        line.Text.Length <= 4096 && (line.Portrait is null or >= 1 and <= 15) && (line.Speaker?.Length ?? 0) <= 100;

    internal static void Validate(ScenarioDefinition s, MapDocument map)
    {
        if (s.LegacyScript is { } legacy)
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
        var campaign = s.CampaignSpawns ?? s.Spawns;
        var deployments = new[] { s.Spawns, campaign };
        foreach (var list in deployments)
        {
            var ids = list.Select(unit => unit.ScriptId).OfType<string>().ToArray();
            if (ids.Any(id => !IdValid(id)) || ids.Distinct(StringComparer.Ordinal).Count() != ids.Length)
                throw new InvalidDataException(s.Id + "／部署：单位脚本 ID 重复或无效。");
        }
        if (s.Variables == null || s.Variables.Count > 64 ||
            s.Variables.Any(pair => !VariableValid(pair.Key) || pair.Value is < -1000000 or > 1000000))
            throw new InvalidDataException(s.Id + "／场景变量无效。");
        if (s.Conversations == null || s.Conversations.Count > 64 ||
            s.Conversations.Any(item => item == null || !ScopeValid(item.Scope) ||
                item.Phase is not ("before-sortie" or "opening" or "success" or "failure" or "prologue" or "ending") ||
                item.Lines == null || item.Lines.Count > 256 || item.Lines.Any(line => !LineValid(line))))
            throw new InvalidDataException(s.Id + "／剧情对话无效。");
        if (s.ObjectiveSets == null || s.ObjectiveSets.Count > 32 ||
            s.ObjectiveSets.Any(set => set == null || !IdValid(set.Id)) ||
            s.ObjectiveSets.Select(set => set.Id).Distinct(StringComparer.Ordinal).Count() != s.ObjectiveSets.Count)
            throw new InvalidDataException(s.Id + "／目标组 ID 重复或无效。");

        var modes = new (BattleMode Mode, bool Replay, List<UnitSpawn> Units)[]
        {
            (BattleMode.Free, false, s.Ready ? s.Spawns : campaign),
            (BattleMode.Practice, false, s.Spawns),
            (BattleMode.Campaign, false, campaign),
            (BattleMode.Campaign, true, campaign)
        };

        bool HasUnit(string? id, string scope, bool dormant = false) => id != null &&
            modes.Where(mode => MatchesScope(scope, mode.Mode, mode.Replay) &&
                  (mode.Mode != BattleMode.Practice || s.PracticeOrigin != null))
                .All(mode => mode.Units.Any(unit => unit.ScriptId == id && (!dormant || unit.Dormant))) &&
            deployments.Any(list => list.Any(unit => unit.ScriptId == id));

        foreach (var set in s.ObjectiveSets)
        {
            string path = s.Id + "／目标组 " + set.Id;
            if (!ScopeValid(set.Scope) || string.IsNullOrWhiteSpace(set.Text) || set.Text.Length > 4096 ||
                set.Rules == null || set.Rules.Count is < 1 or > 32)
                throw new InvalidDataException(path + "：目标说明、模式或规则无效。");
            if (set.Rules.Any(rule => rule == null))
                throw new InvalidDataException(path + "：存在空的胜负规则。");
            if (set.Rules.GroupBy(rule => (rule.Priority, rule.Defeat)).Any(group => group.Select(rule => rule.Alliance).Distinct().Count() > 1))
                throw new InvalidDataException(path + "：不同阵营的同类结果需要不同优先级。");
            foreach (var rule in set.Rules)
            {
                if (string.IsNullOrWhiteSpace(rule.Name) || rule.Name.Length > 100 || rule.Priority is < -1000 or > 1000 ||
                    !modes.Where(mode => MatchesScope(set.Scope, mode.Mode, mode.Replay) &&
                        (mode.Mode != BattleMode.Practice || s.PracticeOrigin != null))
                        .All(mode => mode.Units.Any(unit => s.Alliances.GetValueOrDefault(unit.Team, unit.Team) == rule.Alliance)) ||
                    rule.Clauses == null || rule.Clauses.Count is < 1 or > 32)
                    throw new InvalidDataException(path + "／" + rule.Name + "：阵营、优先级或条件无效。");
                foreach (var clause in rule.Clauses)
                {
                    if (clause == null || (clause.Kind switch
                    {
                        "expression" => false,
                        "eliminate" => clause.WaitFor?.Any(id => !HasUnit(id, set.Scope, dormant: true)) == true,
                        "destroy" => !HasUnit(clause.Unit, set.Scope),
                        "escort" => !HasUnit(clause.Unit, set.Scope) || clause.Region?.Fits(map) != true,
                        "survive" => clause.Round is < 1 or > 10000,
                        _ => true
                    })) throw new InvalidDataException(path + "／" + rule.Name + "：条件引用了无效单位、区域或回合。");
                    if (clause.Kind == "expression") ValidateExpression(clause.Expression, s, path + "／" + rule.Name);
                }
            }
        }
        foreach (var mode in modes)
            if (s.ObjectiveSets.Count(set => set.Initial && MatchesScope(set.Scope, mode.Mode, mode.Replay)) > 1)
                throw new InvalidDataException(s.Id + "／任务目标：同一模式只能有一个初始目标组。");

        foreach (var rule in s.Events)
        {
            string path = s.Id + "／事件 " + rule.Id;
            if (!IdValid(rule.Id) ||
                rule.Trigger is not ("start" or "turn-start" or "move" or "after-command" or "unit-destroyed" or "objective-achieved" or "source-check") ||
                !ScopeValid(rule.Scope) || rule.Team is < 0 or > 3 || rule.AtRound is < 1 or > 10000 || rule.MaxRuns is < 1 or > 1000 ||
                rule.Unit != null && !HasUnit(rule.Unit, rule.Scope) ||
                rule.Region != null && (rule.Trigger != "move" || !rule.Region.Fits(map)) ||
                rule.Effects == null || rule.Effects.Count < 1 || rule.Effects.Count > (s.ImportedScript != null ? 256 : 64) ||
                rule.ResultAlliance is < 0 or > 3 ||
                (rule.Trigger == "source-check") != (rule.SourceTrigger != null) ||
                rule.SourceTrigger != null && (s.ImportedScript == null || !LegacySceneScript.ValidOperands(rule.SourceTrigger)))
                throw new InvalidDataException(path + "：触发时机、单位、区域或次数无效。");
            ValidateExpression(rule.Condition, s, path);
            int index = 0;
            foreach (var effect in rule.Effects)
            {
                index++;
                if (effect == null || effect.Parallel is < 0 or > 64 ||
                    (effect.Parallel > 0 && effect.Kind is not ("deploy" or "withdraw" or "move-unit" or "strike" or "wait" or "camera" or "source-step")) ||
                    (effect.Kind switch
                    {
                        "message" or "mission-briefing" => !LineValid(effect.Dialogue ?? new(effect.Text ?? "")),
                        "source-step" => s.ImportedScript == null || effect.Source == null || !LegacySceneScript.ValidOperands(effect.Source),
                        "set-blocked" or "camera" => !map.Contains(effect.X, effect.Y),
                        "deploy" when effect.Unit == null => !deployments.Any(list => list.Any(unit => unit.Dormant &&
                            unit.Blueprint == effect.Text && unit.X == effect.X && unit.Y == effect.Y)),
                        "deploy" => !HasUnit(effect.Unit, rule.Scope, dormant: true),
                        "withdraw" => !HasUnit(effect.Unit, rule.Scope),
                        "move-unit" => !HasUnit(effect.Unit, rule.Scope) || !map.Contains(effect.X, effect.Y) || effect.Value is < 0 or > 12,
                        "strike" => !HasUnit(effect.Unit, rule.Scope) || !HasUnit(effect.Target, rule.Scope) ||
                            effect.Unit == effect.Target || effect.Value < 0,
                        "wait" => effect.Value is < 1 or > 600,
                        "set-variable" => effect.Text == null || !s.Variables.ContainsKey(effect.Text) || effect.Value is < -1000000 or > 1000000,
                        "set-objective" => !s.ObjectiveSets.Any(set => set.Id == effect.Text &&
                            modes.Where(mode => MatchesScope(rule.Scope, mode.Mode, mode.Replay) &&
                                (mode.Mode != BattleMode.Practice || s.PracticeOrigin != null))
                                .All(mode => MatchesScope(set.Scope, mode.Mode, mode.Replay))),
                        _ => true
                    })) throw new InvalidDataException(path + $"／动作 {index}：参数或引用无效。");
            }
            foreach (var group in rule.Effects.Select((effect, i) => (effect, i)).Where(item => item.effect.Parallel > 0).GroupBy(item => item.effect.Parallel))
            {
                var actors = group.SelectMany(item => new[] { item.effect.Unit, item.effect.Target }).OfType<string>().ToArray();
                if (group.Last().i - group.First().i + 1 != group.Count() || actors.Distinct(StringComparer.Ordinal).Count() != actors.Length)
                    throw new InvalidDataException(path + $"／并行组 {group.Key}：动作须相邻，单位须各不相同。");
            }
        }
    }

    private static void ValidateExpression(string expression, ScenarioDefinition scene, string path)
    {
        try { RuleExpression.ValidateScene(expression, scene.Variables); }
        catch (InvalidDataException error) { throw new InvalidDataException(path + "：" + error.Message, error); }
    }
}


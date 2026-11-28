using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class PackEditor
{
    private sealed record SceneVariableEntry(string Key, int Value);

    private static readonly (string Id, string Name)[] SceneScopes =
        [("all", "所有模式"), ("campaign", "剧情和重玩"), ("story", "剧情首玩"), ("replay", "重玩"),
         ("practice", "演习场"), ("free", "自由模式")];
    private static readonly (string Id, string Name)[] ConversationPhases =
        [("before-sortie", "出击前"), ("opening", "战斗开场"), ("success", "任务完成"), ("failure", "任务失败"),
         ("prologue", "战役序章"), ("ending", "战役结局")];
    private static readonly (string Id, string Name)[] Triggers =
        [("start", "开场"), ("turn-start", "回合开始"), ("move", "移动／进入区域"), ("unit-destroyed", "单位被击毁"),
         ("objective-achieved", "任务目标达成"), ("after-command", "指令完成")];
    private static readonly (string Id, string Name)[] EffectKinds =
        [("message", "播放对话"), ("mission-briefing", "更新任务说明"), ("deploy", "部署候命单位"), ("withdraw", "撤走单位"), ("move-unit", "移动单位"),
         ("strike", "剧情攻击"), ("camera", "镜头定位"), ("wait", "等待"), ("set-blocked", "更改格子阻挡"),
         ("set-variable", "写入场景变量"), ("set-objective", "切换任务目标")];
    private static readonly (string Id, string Name)[] ObjectiveKinds =
        [("eliminate", "歼灭敌军"), ("destroy", "指定单位被击毁"), ("escort", "护送到区域"), ("survive", "坚守到指定回合"),
         ("expression", "自定义表达式")];

    private static string LabelFor((string Id, string Name)[] options, string id) =>
        options.FirstOrDefault(option => option.Id == id).Name ?? id;

    private void AddScenePages(JsonObject document)
    {
        var starting = document.Deserialize<ScenarioDefinition>()!;
        var conversations = starting.Conversations;
        var events = starting.Events;
        var variables = starting.Variables;
        var objectives = starting.ObjectiveSets;
        var dialogue = SceneList(conversations,
            block => $"{LabelFor(ConversationPhases, block.Phase)}  ·  {LabelFor(SceneScopes, block.Scope)}  ·  {block.Lines.Count} 条",
            EditConversation, () => new(), Changed, details: block => string.Join(Environment.NewLine, block.Lines.Select(DescribeLine)));
        ScenePage("剧情对话", dialogue);

        var triggers = SceneList(events, rule => $"{rule.Id}  ·  {DescribeTrigger(rule)}  ·  {rule.Effects.Count} 个动作" +
            (rule.ResultAlliance is int winner ? $"  ·  阵营 {winner} 获胜" : ""),
            rule => EditSceneEvent(rule, objectives, variables), () => new() { Id = NextId("event", events.Select(rule => rule.Id)) }, Changed,
            details: rule => $"{LabelFor(SceneScopes, rule.Scope)}  ·  最多 {rule.MaxRuns} 次  ·  {rule.Condition}" + Environment.NewLine +
                string.Join(Environment.NewLine, rule.Effects.Select(DescribeSceneEffect)));
        var variableButton = new Button { Text = "场景变量", AutoSize = true, Dock = DockStyle.Top };
        variableButton.Click += (_, _) => Guard(() =>
        {
            var draft = variables.Select(pair => new SceneVariableEntry(pair.Key, pair.Value)).ToList();
            using var form = new SceneFields("场景变量", Font);
            form.Row("表达式用法", new Label { Text = "以 scene.变量名 读取。整数和 0／1 标记保存在本场战斗存档中。", AutoSize = true });
            form.Row("变量", SceneList(draft, value => value.Key + " = " + value.Value, EditVariable,
                () => new(NextId("var_", draft.Select(pair => pair.Key)), 0), null));
            if (form.ShowDialog(Form.ActiveForm ?? this) != DialogResult.OK) return;
            if (draft.Any(pair => pair.Key.Length == 0) || draft.Select(pair => pair.Key).Distinct(StringComparer.Ordinal).Count() != draft.Count)
                throw new InvalidDataException("变量名不能为空或重复。");
            variables.Clear();
            foreach (var pair in draft) variables.Add(pair.Key, pair.Value);
            Changed();
        });
        ScenePage("事件脚本", triggers, variableButton);

        var goals = SceneList(objectives, set => $"{set.Id}  ·  {(set.Initial ? "初始" : "脚本切换")}  ·  {set.Text.ReplaceLineEndings(" ")}",
            EditObjectiveSet, () => new() { Id = NextId("objective", objectives.Select(set => set.Id)), Initial = objectives.Count == 0 }, Changed,
            details: set => set.Text + Environment.NewLine + string.Join(Environment.NewLine, set.Rules.Select(rule =>
                $"{(rule.Defeat ? "失败" : "胜利")} · {rule.Name} · {string.Join(rule.MatchAll ? " 且 " : " 或 ", rule.Clauses.Select(clause => LabelFor(ObjectiveKinds, clause.Kind)))}")));
        var escort = new Button { Text = "将现有护送设定转换为目标组", AutoSize = true, Dock = DockStyle.Top, Visible = starting.Escort != null };
        escort.Click += (_, _) => Guard(() =>
        {
            var current = starting.Escort!;
            var spawn = ReadScene().Spawns.FirstOrDefault(unit => unit.Blueprint == current.Blueprint && unit.Temporary);
            if (spawn?.ScriptId is not { } id)
                throw new InvalidDataException("请先在部署页为护送单位填写脚本 ID。");
            if (objectives.Count != 0) throw new InvalidDataException("请先清空目标组，再转换现有护送规则。");
            int ally = starting.Alliances.GetValueOrDefault(spawn.Team, spawn.Team);
            objectives.Add(new()
            {
                Id = "escort", Text = $"护送 {registry.Units[spawn.Blueprint].Name} 抵达 ({current.Destination.X},{current.Destination.Y})",
                Rules = [new() { Name = "护送单位被摧毁", Alliance = ally, Defeat = true, Clauses = [new("destroy", Unit: id)] },
                    new() { Name = "抵达补给区", Alliance = ally, Clauses = [new("escort", Unit: id,
                        Region: new(current.Destination.X, current.Destination.Y, current.Destination.X, current.Destination.Y))] }]
            });
            goals.RefreshRows();
            Changed();
        });
        var goalTools = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        var scriptOutcomes = new Button { Text = "查看事件脚本中的胜负条件", AutoSize = true,
            Visible = events.Any(rule => rule.ResultAlliance.HasValue) };
        scriptOutcomes.Click += (_, _) =>
        {
            if (triggers.SelectRow(rule => rule.ResultAlliance.HasValue)) tabs.SelectedTab = (TabPage)triggers.Parent!;
        };
        goalTools.Controls.AddRange([escort, scriptOutcomes]);
        ScenePage("任务目标", goals, goalTools);
        focusSceneError = message =>
        {
            if (triggers.SelectRow(rule => message.Contains("／事件 " + rule.Id + "／", StringComparison.Ordinal) ||
                message.Contains("／事件 " + rule.Id + "：", StringComparison.Ordinal)))
            {
                tabs.SelectedTab = (TabPage)triggers.Parent!;
                return true;
            }
            if (goals.SelectRow(set => message.Contains("／目标组 " + set.Id + "／", StringComparison.Ordinal) ||
                message.Contains("／目标组 " + set.Id + "：", StringComparison.Ordinal)))
            {
                tabs.SelectedTab = (TabPage)goals.Parent!;
                return true;
            }
            return false;
        };

        writers.Add(draft =>
        {
            draft["Conversations"] = JsonSerializer.SerializeToNode(conversations);
            draft["Events"] = JsonSerializer.SerializeToNode(events);
            draft["Variables"] = JsonSerializer.SerializeToNode(variables);
            draft["ObjectiveSets"] = JsonSerializer.SerializeToNode(objectives);
        });
    }

    private ScenarioDefinition ReadScene() => CollectDraft().Deserialize<ScenarioDefinition>()!;
    private static SceneListControl<T> SceneList<T>(List<T> values, Func<T, string> display, Func<T, T?> edit,
        Func<T>? create, Action? updated, bool reorder = true, Func<T, string>? details = null) =>
        new(values, display, edit, create, updated, reorder, details);

    private void ScenePage(string title, Control body, Control? top = null)
    {
        var tab = new TabPage(title) { Padding = new Padding(8) };
        body.Dock = DockStyle.Fill;
        tab.Controls.Add(body);
        if (top != null) tab.Controls.Add(top);
        tabs.TabPages.Add(tab);
    }

    private static string NextId(string prefix, IEnumerable<string> existing) =>
        prefix + Enumerable.Range(1, 1000).First(i => !existing.Contains(prefix + i, StringComparer.Ordinal));

    private SceneConversation? EditConversation(SceneConversation block)
    {
        using var form = new SceneFields("剧情对话", Font);
        var phase = form.Choice("播放时机", ConversationPhases, block.Phase);
        var scope = form.Choice("适用模式", SceneScopes, block.Scope);
        var lines = block.Lines.ToList();
        form.Row("对话顺序", SceneList(lines, DescribeLine, EditDialogue, () => new(""), null));
        form.Row("", form.Button("按战斗界面预览全部", () => PreviewDialogue(lines)));
        return form.ShowDialog(Form.ActiveForm ?? this) == DialogResult.OK ? new() { Phase = phase(), Scope = scope(), Lines = lines } : null;
    }

    private static string DescribeLine(DialogueLine line) =>
        $"{line.Speaker ?? (line.Portrait.HasValue ? $"头像 {line.Portrait}" : "旁白")}  ·  {LegacyDialogueText.Plain(line.Text).ReplaceLineEndings(" ")}";

    private DialogueLine? EditDialogue(DialogueLine original)
    {
        using var form = new SceneFields("编辑对白", Font);
        var speaker = form.TextBox("说话人", original.Speaker);
        var portraits = new[] { ("0", "无头像") }.Concat(Enumerable.Range(1, 15)
            .Select(i => (i.ToString(CultureInfo.InvariantCulture), $"头像 {i:00}"))).ToArray();
        var portrait = SceneFields.MakeChoice(portraits, (original.Portrait ?? 0).ToString(CultureInfo.InvariantCulture));
        form.Row("头像", portrait);
        var characters = registry.Units.Values.Where(unit => unit.Portrait is >= 1 and <= 15)
            .DistinctBy(unit => (unit.Name, unit.Portrait)).ToArray();
        var actor = SceneFields.MakeChoice(characters.Select(unit => (unit.Id, unit.Name)).ToArray(), "");
        var characterRow = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        actor.Width = 240;
        characterRow.Controls.Add(actor);
        characterRow.Controls.Add(form.Button("使用该角色", () =>
        {
            if (registry.Units.GetValueOrDefault(SceneFields.ReadChoice(actor)) is not { } unit) return;
            speaker.Text = unit.Name;
            portrait.SelectedItem = portrait.Items.Cast<SceneChoice>()
                .First(item => item.Id == unit.Portrait!.Value.ToString(CultureInfo.InvariantCulture));
        }));
        form.Row("从角色选择", characterRow);
        var right = form.Toggle("头像靠右", original.PortraitRight);
        var text = form.TextBox("对白", original.Text, multiline: true);
        var tools = new FlowLayoutPanel { AutoSize = true };
        tools.Controls.Add(form.Button("选中文字上色", () =>
        {
            if (text.SelectionLength == 0) return;
            using var color = new ColorDialog();
            if (color.ShowDialog(form) == DialogResult.OK)
                text.SelectedText = $"/c{color.Color.ToArgb() & 0xffffff}/i{text.SelectedText}/c";
        }));
        tools.Controls.Add(form.Button("预览头像与文字", () => PreviewDialogue([ReadLine()])));
        form.Row("", tools);
        return form.ShowDialog(Form.ActiveForm ?? this) == DialogResult.OK ? ReadLine() : null;

        DialogueLine ReadLine() => new(text.Text, int.Parse(SceneFields.ReadChoice(portrait), CultureInfo.InvariantCulture) is int number && number != 0 ? number : null,
            right.Checked, EmptyAsNull(speaker.Text));
    }

    private void PreviewDialogue(IEnumerable<DialogueLine> lines, ContentRegistry? previewContent = null)
    {
        var messages = lines.Where(line => !string.IsNullOrWhiteSpace(line.Text)).ToArray();
        if (messages.Length == 0) return;
        using var preview = new GameWindow { Text = "对白预览", StartPosition = FormStartPosition.CenterParent, ClientSize = new(700, 260) };
        var body = new InlineDialogue { Dock = DockStyle.Fill, Content = previewContent ?? registry };
        body.Finished += preview.Close;
        preview.Controls.Add(body);
        preview.Shown += (_, _) => body.ShowLines(messages);
        preview.ShowDialog(Form.ActiveForm ?? this);
    }

    private SceneVariableEntry? EditVariable(SceneVariableEntry variable)
    {
        using var form = new SceneFields("编辑场景变量", Font);
        var name = form.TextBox("英文名", variable.Key);
        var value = form.Number("初始值", variable.Value, -1000000, 1000000);
        return form.ShowDialog(Form.ActiveForm ?? this) == DialogResult.OK ? new(name.Text.Trim(), (int)value.Value) : null;
    }

    private SceneEventRule? EditSceneEvent(SceneEventRule rule, List<SceneObjectiveSet> objectives, Dictionary<string, int> variables)
    {
        using var form = new SceneFields("事件脚本", Font);
        form.Row("", form.Button("事件脚本帮助", () => Guard(() => ShowEditorHelp(form, "events"))));
        var name = form.TextBox("事件 ID", rule.Id);
        var scope = form.Choice("适用模式", SceneScopes, rule.Scope);
        var sourceTrigger = rule.SourceTrigger;
        var triggerChoices = sourceTrigger == null ? Triggers : Triggers.Append(("source-check", "导入的剧情条件")).ToArray();
        var trigger = form.Choice("触发时机", triggerChoices, rule.Trigger);
        if (sourceTrigger != null)
        {
            form.Row("已有条件", form.Button(DescribeTrigger(rule), () =>
            {
                if (EditLegacyOperands(sourceTrigger, enabled: true) is { } changed) sourceTrigger = changed;
            }));
        }
        var outcome = form.Number("结算队伍（-1 不结算）", rule.ResultAlliance ?? -1, -1, 3);
        var team = form.Number("队伍（-1 任意）", rule.Team ?? -1, -1, 3);
        var round = form.Number("第几回合（0 任意）", rule.AtRound ?? 0, 0, 10000);
        var unit = UnitField(form, "绑定部署单位", rule.Unit);
        var region = RegionField(form, "进入区域", rule.Region);
        var expression = form.TextBox("条件表达式", rule.Condition);
        form.Row("", new Label { AutoSize = true, Text = "round、turn.team、event.team、event.x、event.y、objective.winner、allies.alive、enemies.alive、scene.变量" });
        var count = form.Number("最多触发次数", rule.MaxRuns, 1, 1000);
        var actions = rule.Effects.ToList();
        form.Row("动作时间线", SceneList(actions, DescribeSceneEffect,
            action => EditSceneEffect(action, objectives, variables), () => new("message"), null));
        return form.ShowDialog(Form.ActiveForm ?? this) == DialogResult.OK ? new() { Id = name.Text.Trim(), Scope = scope(), Trigger = trigger(),
            Team = team.Value >= 0 ? (int)team.Value : null, AtRound = round.Value > 0 ? (int)round.Value : null, Unit = EmptyAsNull(unit()), Region = trigger() == "move" ? region() : null,
            Condition = expression.Text, MaxRuns = (int)count.Value, Effects = actions,
            SourceTrigger = trigger() == "source-check" ? sourceTrigger : null,
            ResultAlliance = outcome.Value >= 0 ? (int)outcome.Value : null } : null;
    }

    private static string DescribeTrigger(SceneEventRule rule) => rule.SourceTrigger == null ? LabelFor(Triggers, rule.Trigger)
        : LegacySceneScript.Describe(rule.SourceTrigger);

    private static string DescribeSceneEffect(SceneEffect action) =>
        $"{(action.Parallel > 0 ? $"并行 {action.Parallel}  ·  " : "")}{(action.Source == null ? LabelFor(EffectKinds, action.Kind) : LegacySceneScript.Describe(action.Source))}  ·  " +
        $"{action.Unit ?? action.Dialogue?.Speaker ?? action.Dialogue?.Text ?? action.Text}";

    private SceneEffect? EditSceneEffect(SceneEffect action, List<SceneObjectiveSet> objectives, Dictionary<string, int> variables)
    {
        if (action.Source is { } instruction)
            return EditLegacyOperands(instruction, enabled: true) is { } edited ? action with { Source = edited } : null;
        using var form = new SceneFields("编辑脚本动作", Font);
        form.Row("", form.Button("动作说明", () => Guard(() => ShowEditorHelp(form, "events"))));
        var kind = form.Choice("动作类型", EffectKinds, action.Kind);
        var unit = UnitField(form, "部署单位", action.Unit);
        var target = UnitField(form, "受击单位", action.Target);
        var point = RegionField(form, "地图格子", new(action.X, action.Y, action.X, action.Y), point: true);
        var parameter = form.Number("数值／等待帧／移动速度", action.Value, -1000000, int.MaxValue);
        var toggle = form.Toggle("设置阻挡／剧情攻击直接击毁", action.Blocked);
        var group = form.Number("并行组号（0 顺序）", action.Parallel, 0, 64);
        var variable = form.Choice("场景变量", variables.Keys.Select(id => (id, id)).ToArray(), action.Text);
        var goal = form.Choice("目标组", objectives.Select(set => (set.Id, set.Id + " · " + set.Text.ReplaceLineEndings(" "))).ToArray(), action.Text);
        var line = action.Dialogue ?? new DialogueLine(action.Kind is "message" or "mission-briefing" ? action.Text : "");
        var editLine = form.Button("编辑对白与头像", () => { if (EditDialogue(line) is { } changed) line = changed; });
        form.Row("对白内容", editLine);
        form.Row("", new Label { AutoSize = true, Text = "同一并行组的动作需相邻，各自使用不同单位。部署使用部署表中的候命位置。" });
        if (action.Kind == "deploy" && action.Unit == null && action.Text.Length > 0)
            form.Row("旧式增援", new Label { Text = $"{action.Text} ({action.X},{action.Y})，可改选部署单位 ID。", AutoSize = true });

        if (form.ShowDialog(Form.ActiveForm ?? this) != DialogResult.OK) return null;
        string selectedKind = kind();
        var position = point()!;
        string text = selectedKind switch { "message" or "mission-briefing" => line.Text, "set-variable" => variable(), "set-objective" => goal(),
            "deploy" => action.Kind == "deploy" ? action.Text : "", _ => "" };
        return new(selectedKind, text, position.X, position.Y, toggle.Checked, selectedKind is "message" or "mission-briefing" ? line : null,
            EmptyAsNull(unit()), EmptyAsNull(target()), (int)parameter.Value, (int)group.Value);
    }

    private SceneObjectiveSet? EditObjectiveSet(SceneObjectiveSet set)
    {
        using var form = new SceneFields("任务目标组", Font);
        form.Row("", form.Button("任务目标帮助", () => Guard(() => ShowEditorHelp(form, "objectives"))));
        var id = form.TextBox("目标组 ID", set.Id);
        var scope = form.Choice("适用模式", SceneScopes, set.Scope);
        var text = form.TextBox("任务目标说明", set.Text, multiline: true);
        var initial = form.Toggle("作为初始目标", set.Initial);
        var rules = set.Rules.ToList();
        form.Row("胜负规则", SceneList(rules, rule => $"{(rule.Defeat ? "失败" : "胜利")}  ·  {rule.Name}  ·  阵营 {rule.Alliance}  ·  优先级 {rule.Priority}",
            EditOutcome, () => new(), null));
        return form.ShowDialog(Form.ActiveForm ?? this) == DialogResult.OK ? new() { Id = id.Text.Trim(), Scope = scope(), Text = text.Text,
            Initial = initial.Checked, Rules = rules } : null;
    }

    private SceneObjectiveRule? EditOutcome(SceneObjectiveRule rule)
    {
        using var form = new SceneFields("胜负规则", Font);
        var name = form.TextBox("显示名称", rule.Name);
        var alliance = form.Number("判定阵营", rule.Alliance, 0, 3);
        var defeat = form.Toggle("满足时该阵营失败", rule.Defeat);
        var priority = form.Number("优先级", rule.Priority, -1000, 1000);
        var all = form.Toggle("全部满足（取消则任一满足）", rule.MatchAll);
        var clauses = rule.Clauses.ToList();
        form.Row("条件组合", SceneList(clauses, clause => LabelFor(ObjectiveKinds, clause.Kind) +
            (clause.Kind == "expression" ? "  ·  " + clause.Expression : clause.Unit is string unit ? "  ·  " + unit : ""),
            EditObjectiveClause, () => new("eliminate"), null));
        return form.ShowDialog(Form.ActiveForm ?? this) == DialogResult.OK ? new() { Name = name.Text, Alliance = (int)alliance.Value, Defeat = defeat.Checked,
            Priority = (int)priority.Value, MatchAll = all.Checked, Clauses = clauses } : null;
    }

    private SceneObjectiveClause? EditObjectiveClause(SceneObjectiveClause clause)
    {
        using var form = new SceneFields("目标条件", Font);
        form.Row("", form.Button("目标条件帮助", () => Guard(() => ShowEditorHelp(form, "objectives"))));
        var kind = form.Choice("模板", ObjectiveKinds, clause.Kind);
        var unit = UnitField(form, "部署单位", clause.Unit);
        var region = RegionField(form, "护送区域", clause.Region);
        var round = form.Number("至少到第几回合", clause.Round, 1, 10000);
        var expression = form.TextBox("自定义表达式", clause.Expression);
        var reserve = new CheckedListBox { Height = 110, CheckOnClick = true };
        foreach (var pair in UnitChoices(dormant: true).Where(pair => pair.Id.Length > 0))
            reserve.Items.Add(new SceneChoice(pair.Id, pair.Name), clause.WaitFor?.Contains(pair.Id, StringComparer.Ordinal) == true);
        form.Row("歼灭前需登场的增援", reserve);
        return form.ShowDialog(Form.ActiveForm ?? this) == DialogResult.OK ? new(kind(), expression.Text, EmptyAsNull(unit()), region(), (int)round.Value,
            reserve.CheckedItems.Cast<SceneChoice>().Select(item => item.Id).ToArray()) : null;
    }

    private Func<string> UnitField(SceneFields form, string label, string? initial)
    {
        var combo = SceneFields.MakeChoice(UnitChoices(), initial ?? "");
        var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        combo.Width = 285;
        row.Controls.Add(combo);
        row.Controls.Add(form.Button("从地图选单位", () => Guard(() =>
        {
            if (PickSceneRegion(form, point: true) is not { } point) return;
            var scene = ReadScene();
            var ids = scene.Spawns.Concat(scene.CampaignSpawns ?? [])
                .Where(unit => unit.X == point.X && unit.Y == point.Y && unit.ScriptId != null)
                .Select(unit => unit.ScriptId).Distinct(StringComparer.Ordinal).ToArray();
            if (ids.Length != 1)
                throw new InvalidDataException("此格没有唯一的脚本单位。请在部署页补充脚本 ID，或直接从列表选择。");
            combo.SelectedItem = combo.Items.Cast<SceneChoice>().First(item => item.Id == ids[0]);
        })));
        form.Row(label, row);
        return () => SceneFields.ReadChoice(combo);
    }

    private (string Id, string Name)[] UnitChoices(bool dormant = false)
    {
        var scene = ReadScene();
        return new[] { ("", "未指定") }.Concat(scene.Spawns.Concat(scene.CampaignSpawns ?? [])
            .Where(unit => !dormant || unit.Dormant).Where(unit => !string.IsNullOrWhiteSpace(unit.ScriptId))
            .DistinctBy(unit => unit.ScriptId).Select(unit => (unit.ScriptId!, $"{unit.ScriptId} · {registry.Units.GetValueOrDefault(unit.Blueprint)?.Name ?? unit.Blueprint}"))).ToArray();
    }

    private Func<SceneRegion?> RegionField(SceneFields form, string caption, SceneRegion? initial, bool point = false)
    {
        var row = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Dock = DockStyle.Fill };
        var values = new[] { initial?.X ?? 0, initial?.Y ?? 0, initial?.Right ?? 0, initial?.Bottom ?? 0 }
            .Select(value => new NumericUpDown { Minimum = 0, Maximum = 255, Width = 56, Value = Math.Clamp(value, 0, 255) }).ToArray();
        var enabled = new CheckBox { Text = "限定区域", Checked = initial != null, AutoSize = true };
        if (!point) row.Controls.Add(enabled);
        for (int i = 0; i < (point ? 2 : 4); i++) row.Controls.Add(values[i]);
        row.Controls.Add(form.Button(point ? "地图选点" : "地图选择两角", () => Guard(() =>
        {
            if (PickSceneRegion(form, point) is not { } selectedRegion) return;
            int[] data = [selectedRegion.X, selectedRegion.Y, selectedRegion.Right, selectedRegion.Bottom];
            for (int i = 0; i < values.Length; i++) values[i].Value = data[i];
            enabled.Checked = true;
        })));
        form.Row(caption, row);
        return () => !point && !enabled.Checked ? null : new((int)values[0].Value, (int)values[1].Value,
            (int)values[point ? 0 : 2].Value, (int)values[point ? 1 : 3].Value);
    }

    private SceneRegion? PickSceneRegion(IWin32Window owner, bool point)
    {
        var scene = ReadScene();
        string root = builtIn ? contentPath : Path.GetDirectoryName(savePath)!;
        var resolved = Path.GetFullPath(scene.Map, root);
        string relative = Path.GetRelativePath(root, resolved);
        if (Path.IsPathRooted(relative) || relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidDataException("地图文件必须位于当前内容目录内。");
        var existing = registry.Scenarios.GetValueOrDefault(scene.Id);
        string? loadedMap = existing?.Map;
        var sourceMap = source?["Map"]?.ToString();
        var map = loadedMap != null && sourceMap == scene.Map ? registry.Maps[loadedMap] : MapDocument.Load(resolved);
        tiles ??= new TileLibrary(contentPath, registry);
        using var picker = new GameWindow { Text = "地图选点", Font = Font, ClientSize = new(785, 615), StartPosition = FormStartPosition.CenterParent };
        var hint = new Label { Dock = DockStyle.Top, Height = Font.Height * 2, Text = point ? "单击目标格" : "单击区域第一个角，再单击对角。中键拖动／滚轮缩放。" };
        var canvas = new MapCanvas(map, tiles) { Grid = true, DragActions = false };
        Point? first = null;
        SceneRegion? result = null;
        canvas.DrawAboveForeground += graphics =>
        {
            foreach (var spawn in scene.Spawns.Concat(scene.CampaignSpawns ?? []).DistinctBy(item => (item.X, item.Y, item.ScriptId))
                         .Where(item => map.Contains(item.X, item.Y)))
            {
                var at = canvas.CellCenter(spawn.X, spawn.Y);
                int size = Math.Max(5, (int)(map.TileSize * canvas.Zoom / 2));
                graphics.FillEllipse(spawn.Team == 0 ? Brushes.DeepSkyBlue : Brushes.OrangeRed, at.X - size / 2, at.Y - size / 2, size, size);
                if (!string.IsNullOrWhiteSpace(spawn.ScriptId))
                    TextRenderer.DrawText(graphics, spawn.ScriptId, Font, new Point(at.X + size / 2, at.Y), Color.White);
            }
            if (first is { } corner)
            {
                var at = canvas.CellCenter(corner.X, corner.Y);
                graphics.DrawRectangle(Pens.Yellow, at.X - 8, at.Y - 8, 16, 16);
            }
        };
        canvas.CellAction += (x, y, button) =>
        {
            if (button != MouseButtons.Left) return;
            if (!point && first == null) { first = new(x, y); hint.Text = $"第一个角 ({x},{y})。请选择对角。"; canvas.Invalidate(); return; }
            var corner = first ?? new Point(x, y);
            result = new(Math.Min(x, corner.X), Math.Min(y, corner.Y), Math.Max(x, corner.X), Math.Max(y, corner.Y));
            picker.DialogResult = DialogResult.OK;
        };
        picker.Controls.Add(canvas); picker.Controls.Add(hint);
        picker.Shown += (_, _) => canvas.Fit();
        return picker.ShowDialog(owner) == DialogResult.OK ? result : null;
    }

    private static string? EmptyAsNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

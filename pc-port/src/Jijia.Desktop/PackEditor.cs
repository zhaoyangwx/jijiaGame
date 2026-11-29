using System.Text.Json;
using System.Text.Json.Nodes;
using System.Runtime.InteropServices;
using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class PackEditor : GameWindow
{
    private sealed record Entry(string Id, string Name)
    {
        public override string ToString() => Name;
    }

    private readonly string project, contentPath, packsPath, savePath, category;
    private readonly bool builtIn;
    private ContentPack pack;
    private ContentRegistry registry;
    private readonly ListBox entries = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly TextBox filter = new() { Dock = DockStyle.Top, PlaceholderText = "搜索名称或 ID" };
    private readonly TabControl tabs;
    private sealed class CharacterEditorTabs : TabControl
    {
        protected override CreateParams CreateParams
        {
            get { var cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } // WS_EX_COMPOSITED paints child controls together.
        }
    }
    internal TabControl EditorTabs => tabs;
    internal int VisibleRecordCount => entries.Items.Count;
    private readonly Label status = new() { Dock = DockStyle.Bottom, Height = 32, TextAlign = ContentAlignment.MiddleLeft };
    private readonly List<Action<JsonObject>> writers = [];
    private JsonObject? source;
    private string? selected;
    private bool changing, dirty;
    private string? preferredTab;
    private Func<string, bool>? focusSceneError;
    private ToolStripButton save = null!, reset = null!, advanced = null!;
    private LegacyBattleArt? battleArt;
    private TileLibrary? tiles;
    private SpriteRenderer? sprites;

    private SkillDefinition? previewSkill;
    private readonly Dictionary<(string Version, string Sheet, int Index), Bitmap> skillImages = [];

    private Bitmap? EditorSkillImage(SkillDefinition? skill)
    {
        if (skill == null) return null;
        var key = (skill.IconAssetVersion, skill.IconSheet, skill.Icon);
        if (skillImages.TryGetValue(key, out var image)) return image;
        try
        {
            image = SkillIconArt.Load(registry, skill);
            if (image != null) skillImages[key] = image;
            return image;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or ArgumentException) { return null; }
    }

    private void DrawSkillRow(DrawItemEventArgs e, string id, string label)
    {
        e.DrawBackground();
        int size = Math.Min(e.Bounds.Height - 4, Math.Max(20, Font.Height));
        if (EditorSkillImage(id == selected ? previewSkill : registry.Skills.GetValueOrDefault(id)) is { } image)
            LegacyBattleArt.Draw(e.Graphics, image, new Rectangle(e.Bounds.Left + 2, e.Bounds.Top + (e.Bounds.Height - size) / 2, size, size));
        var text = Rectangle.FromLTRB(e.Bounds.Left + size + 7, e.Bounds.Top, e.Bounds.Right, e.Bounds.Bottom);
        TextRenderer.DrawText(e.Graphics, label, e.Font, text, e.ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        e.DrawFocusRectangle();
    }

    public PackEditor(string project, string? path, string category, string? initialId = null, string? initialTab = null)
    {
        this.project = project;
        contentPath = Path.Combine(project, "content");
        packsPath = Path.Combine(project, "user-data", "packs");
        builtIn = path == null;
        savePath = path ?? ContentRegistry.OriginalOverridesPath(packsPath);
        this.category = category;
        tabs = category == "角色编辑器" ? new CharacterEditorTabs() : new TabControl();
        tabs.Dock = DockStyle.Fill;
        AutoScaleMode = AutoScaleMode.None;
        registry = ContentRegistry.Load(contentPath, packsPath);
        pack = ReadPack();
        Text = category + " · " + (builtIn ? "默认游戏资源" : pack.Id);
        StartPosition = FormStartPosition.CenterParent;
        var available = Screen.PrimaryScreen!.WorkingArea;
        ClientSize = new(Math.Min(1100, available.Width - 48), Math.Min(740, available.Height - 88));
        MinimumSize = new(700, 465);
        Font = new Font("Microsoft YaHei UI", 9);
        var records = new Panel { Dock = DockStyle.Left, Width = 300, Padding = new Padding(4) };
        if (category == "技能编辑器")
        {
            entries.DrawMode = DrawMode.OwnerDrawFixed;
            entries.FontChanged += (_, _) => entries.ItemHeight = Math.Max(24, entries.Font.Height + 4);
            entries.ItemHeight = Math.Max(24, Font.Height + 4);
            entries.DrawItem += (_, e) =>
            {
                if (e.Index >= 0 && entries.Items[e.Index] is Entry entry) DrawSkillRow(e, entry.Id, entry.Name);
            };
            Disposed += (_, _) => { foreach (var icon in skillImages.Values) icon.Dispose(); };
        }
        records.Controls.Add(entries);
        records.Controls.Add(filter);
        var splitter = new Splitter { Dock = DockStyle.Left, MinSize = 170, MinExtra = 260, Width = 5 };
        var toolbar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
        ToolStripButton Add(string text, Action action)
        {
            var button = new ToolStripButton(text);
            button.Click += (_, _) => Guard(action);
            toolbar.Items.Add(button);
            return button;
        }

        save = Add("校验并保存", SaveRecord);
        if (!builtIn) Add("复制／新建", NewRecord);
        reset = Add(builtIn ? "恢复此条原始值" : "重新读取此条", ResetRecord);
        advanced = Add("高级 JSON", EditJson);
        if (category == "场景编辑器")
        {
            Add("校验草稿", () => { _ = ValidateSceneDraft(); status.Text = "  当前草稿校验通过"; });
            Add("试玩草稿", TestSceneDraft);
            Add("补全单位脚本 ID", FillSceneUnitIds);
        }
        if (category is "场景编辑器" or "武器编辑器" or "技能编辑器" or "物品编辑器")
        {
            var help = new ToolStripDropDownButton("帮助");
            help.DropDownItems.Add("当前页帮助", null, (_, _) => Guard(() => ShowEditorHelp()));
            help.DropDownItems.Add("表达式语法", null, (_, _) => Guard(() => ShowEditorHelp("expression")));
            if (category is "技能编辑器" or "物品编辑器")
                help.DropDownItems.Add("效果钩子", null, (_, _) => Guard(() => ShowEditorHelp("effects")));
            toolbar.Items.Add(help);
        }
        Controls.Add(tabs);
        Controls.Add(splitter);
        Controls.Add(records);
        Controls.Add(status);
        Controls.Add(toolbar);
        filter.TextChanged += (_, _) => RefreshList(selected);
        tabs.SelectedIndexChanged += (_, _) =>
        {
            if (!changing && tabs.SelectedTab is { } page) preferredTab = page.Text;
        };
        entries.SelectedIndexChanged += (_, _) =>
        {
            if (changing || entries.SelectedItem is not Entry entry || entry.Id == selected) return;
            Guard(() =>
            {
                if (CanLeave()) OpenRecord(entry.Id);
                else RefreshList(selected);
            });
        };
        FormClosing += (_, e) => e.Cancel = !CanLeave();
        Disposed += (_, _) => { sprites?.Dispose(); tiles?.Dispose(); battleArt?.Dispose(); };
        RefreshList(null);
        if (entries.Items.Count > 0)
        {
            var initial = entries.Items.Cast<Entry>().FirstOrDefault(entry => entry.Id == initialId) ?? entries.Items.Cast<Entry>().First();
            changing = true;
            entries.SelectedItem = initial;
            changing = false;
            OpenRecord(initial.Id);
            if (initialTab != null && tabs.TabPages.Cast<TabPage>().FirstOrDefault(page => page.Text == initialTab) is { } tab)
                tabs.SelectedTab = tab;
        }
        else SetDirty(false);
    }

    private ContentPack ReadPack() => builtIn
        ? ContentRegistry.ReadOriginalPack(contentPath, File.Exists(savePath) ? File.ReadAllBytes(savePath) : null)
        : ReadEdits();

    private ContentPack ReadEdits() => File.Exists(savePath)
        ? JsonSerializer.Deserialize<ContentPack>(File.ReadAllBytes(savePath)) ?? throw new InvalidDataException("内容包为空。")
        : new() { Id = "original" };

    private IEnumerable<Entry> Records() => category switch
    {
        "机甲编辑器" => registry.Mechs.Where(entry => entry.Key.StartsWith(pack.Id + ":", StringComparison.Ordinal))
            .Select(entry => new Entry(entry.Key, entry.Value.Name + " · " + entry.Value.Career)),
        "角色编辑器" => pack.Units.Select(u => new Entry(u.Id, u.Id.Split(':') is ["original", string scene, "unit", string number]
            ? $"{u.Name} · {scene}/{number}" : u.Name)),
        "场景编辑器" => pack.Scenarios.Select(s => new Entry(s.Id, registry.Scenarios.GetValueOrDefault(s.Id)?.CampaignName ?? s.Name)),
        "技能编辑器" => pack.Skills.Select(s => new Entry(s.Key, s.Value.Name)),
        "物品编辑器" => pack.Weapons.Where(w => w.Value.Item != null).Select(w => new Entry(w.Key, w.Value.Name)),
        _ => pack.Weapons.Where(w => w.Value.Combat != null).Select(w => new Entry(w.Key, w.Value.Name))
    };

    private void RefreshList(string? selection)
    {
        changing = true;
        entries.BeginUpdate();
        try
        {
            string query = filter.Text.Trim();
            entries.Items.Clear();
            entries.Items.AddRange(Records().Where(entry => entry.Id == selection || entry.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                entry.Id.Contains(query, StringComparison.OrdinalIgnoreCase)).Cast<object>().ToArray());
            var matching = entries.Items.Cast<Entry>().FirstOrDefault(entry => entry.Id == selection);
            entries.SelectedItem = matching ?? (selection != null && source != null
                ? AddDraftEntry(selection)
                : null);
        }
        finally { entries.EndUpdate(); changing = false; }
    }

    private Entry AddDraftEntry(string id)
    {
        var entry = new Entry(id, source?["Name"]?.ToString() ?? "草稿");
        entries.Items.Add(entry);
        return entry;
    }

    private void Guard(Action action)
    {
        try { action(); }
        catch (Exception error)
        {
            focusSceneError?.Invoke(error.Message);
            MessageBox.Show(this, error.Message, "编辑失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private bool CanLeave() => !dirty || MessageBox.Show(this, "放弃当前条目的未保存修改？", Text,
        MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK;

    private void SetDirty(bool value)
    {
        dirty = value;
        save.Enabled = reset.Enabled = advanced.Enabled = source != null;
        status.Text = value ? "  有未保存修改" : selected == null ? "  当前没有可编辑条目" :
            builtIn ? "  " + selected + "  ·  保存为用户覆盖" : "  " + selected;
    }

    private void OpenRecord(string id)
    {
        object record = category switch
        {
            "机甲编辑器" => registry.Mechs[id],
            "角色编辑器" => pack.Units.First(u => u.Id == id),
            "场景编辑器" => pack.Scenarios.First(s => s.Id == id),
            "技能编辑器" => pack.Skills[id],
            _ => registry.Weapons[id]
        };
        selected = id;
        var document = JsonSerializer.SerializeToNode(record)!.AsObject();
        if (builtIn && category == "场景编辑器")
        {
            var scene = registry.Scenarios[id];
            document["Pickups"] = JsonSerializer.SerializeToNode(scene.Pickups);
            document["CampaignSpawns"] = JsonSerializer.SerializeToNode(scene.CampaignSpawns);
            document["UseCustomPickups"] = true;
            document["Events"] = JsonSerializer.SerializeToNode(scene.Events);
            document["Conversations"] = JsonSerializer.SerializeToNode(scene.Conversations);
            document["UseSceneScripts"] = scene.UseSceneScripts;
            document.Remove("LegacyScript");
        }
        SetSource(document, false);
    }

    private void SetSource(JsonObject document, bool modified)
    {
        changing = true;
        nint tabHandle = category != "角色编辑器" && tabs.IsHandleCreated && tabs.Visible ? tabs.Handle : 0;
        const uint setRedraw = 0x000B; // WM_SETREDRAW
        if (tabHandle != 0) SendMessage(tabHandle, setRedraw, 0, 0);
        tabs.SuspendLayout();
        try
        {
            var previousPages = tabs.TabPages.Cast<TabPage>().ToArray();
            writers.Clear();
            focusSceneError = null;
            source = document;
            if (category == "角色编辑器")
            {
                var nextPages = new List<TabPage>();
                BuildFields(document, nextPages);
                tabs.TabPages.AddRange(nextPages.ToArray());
                tabs.SelectedTab = nextPages.FirstOrDefault(p => p.Text == preferredTab) ?? nextPages[0];
                foreach (var page in previousPages) page.Dispose();
            }
            else
            {
                foreach (var page in previousPages) page.Dispose();
                BuildFields(document);
                if (preferredTab != null && tabs.TabPages.Cast<TabPage>().FirstOrDefault(page => page.Text == preferredTab) is { } tab)
                    tabs.SelectedTab = tab;
            }
        }
        finally
        {
            try { tabs.ResumeLayout(performLayout: true); }
            finally
            {
                changing = false;
                if (tabHandle != 0) SendMessage(tabHandle, setRedraw, 1, 0);
                tabs.Invalidate(invalidateChildren: true);
            }
        }
        SetDirty(modified);
    }

    [DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern nint SendMessage(nint window, uint message, nint wParam, nint lParam);

    private JsonObject CollectDraft()
    {
        var document = source?.DeepClone().AsObject() ?? throw new InvalidDataException("请先选中条目。");
        foreach (var write in writers) write(document);
        return document;
    }

    private void NewRecord()
    {
        if (!CanLeave()) return;
        using var dialog = new GameWindow { Text = "新条目 ID", StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        var rows = new TableLayoutPanel { ColumnCount = 1, AutoSize = true, Padding = new Padding(8), Dock = DockStyle.Fill };
        var name = new TextBox { Text = pack.Id + ":", Width = 420 };
        var confirm = new Button { Text = "创建草稿", DialogResult = DialogResult.OK, Dock = DockStyle.Fill, AutoSize = true };
        rows.Controls.Add(name, 0, 0);
        rows.Controls.Add(confirm, 0, 1);
        dialog.Controls.Add(rows);
        dialog.AcceptButton = confirm;
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        string id = name.Text.Trim();
        if (!id.StartsWith(pack.Id + ":", StringComparison.Ordinal) || id.Length <= pack.Id.Length + 1 ||
            registry.Mechs.ContainsKey(id) || registry.Units.ContainsKey(id) || registry.Scenarios.ContainsKey(id) || registry.Weapons.ContainsKey(id) || registry.Skills.ContainsKey(id))
            throw new InvalidDataException("请填写本内容包内尚未使用的完整 ID。");
        object initial = category switch
        {
            "机甲编辑器" => new MechModel("新机甲", "自定义机体", pack.Units.FirstOrDefault()?.Id ?? registry.Units.Keys.First()),
            "角色编辑器" => new UnitBlueprint { Id = id, Name = "新角色", Hp = 100, Stats = [1, 1, 4, 1, 1, 1, 1, 1, 1, 12, 4] },
            "场景编辑器" => new ScenarioDefinition { Id = id, Name = "新场景", Ready = false, Map = pack.Scenarios.FirstOrDefault()?.Map ?? "map.json" },
            "技能编辑器" => new SkillDefinition(0, 0, "新技能", "", new int[12], 0, []) { Rule = new() },
            "物品编辑器" => new WeaponDefinition(0, 10, "新物品", "", 1, 0, 1, 0, 0, 0, null, new int[6], 0) { Rule = new() { Duration = "0", Consumable = true } },
            _ => new WeaponDefinition(0, 5, "新武器", "", 4, 2, 1, 0, 0, 0, [45, 90, 1, 5, 1, 4, 4, 0, 0, 0, 0, 0], null, 0)
        };
        var document = source?.DeepClone().AsObject() ?? JsonSerializer.SerializeToNode(initial)!.AsObject();
        document["Name"] = document["Name"] + "（副本）";
        selected = id;
        SetSource(document, true);
        RefreshList(id);
    }

    private void SaveRecord()
    {
        if (selected == null) return;
        string id = selected;
        var draft = CollectDraft();
        T Read<T>() => draft.Deserialize<T>() ?? throw new InvalidDataException("条目为空。");
        var pending = ReadEdits();
        switch (category)
        {
            case "机甲编辑器": pending.Mechs[id] = Read<MechModel>(); break;
            case "角色编辑器": var unit = Read<UnitBlueprint>(); unit.Id = id; pending.Units.RemoveAll(u => u.Id == id); pending.Units.Add(unit); break;
            case "场景编辑器": var scenario = Read<ScenarioDefinition>(); scenario.Id = id; pending.Scenarios.RemoveAll(s => s.Id == id); pending.Scenarios.Add(scenario); break;
            case "技能编辑器": pending.Skills[id] = Read<SkillDefinition>(); break;
            default: pending.Weapons[id] = Read<WeaponDefinition>(); break;
        }
        Commit(pending);
        OpenRecord(id);
        RefreshList(id);
        status.Text = "  已校验并保存 · 新战斗使用更新后的内容";
    }

    private void FillSceneUnitIds()
    {
        if (selected == null) return;
        var draft = CollectDraft();
        var shared = new Dictionary<(string Blueprint, int Team, int X, int Y), string>();
        var occupied = new HashSet<string>(StringComparer.Ordinal);
        var lists = new[] { draft["Spawns"] as JsonArray, draft["CampaignSpawns"] as JsonArray }.OfType<JsonArray>()
            .Select(array => array.OfType<JsonObject>().ToArray()).ToArray();
        foreach (var unit in lists.SelectMany(list => list))
            if (unit["ScriptId"]?.GetValue<string>() is { } id) occupied.Add(id);

        foreach (var list in lists)
        {
            var inList = list.Select(unit => unit["ScriptId"]?.GetValue<string>()).OfType<string>().ToHashSet(StringComparer.Ordinal);
            foreach (var unit in list)
            {
                var key = (unit["Blueprint"]?.GetValue<string>() ?? "", unit["Team"]?.GetValue<int>() ?? 0,
                    unit["X"]?.GetValue<int>() ?? 0, unit["Y"]?.GetValue<int>() ?? 0);
                if (unit["ScriptId"]?.GetValue<string>() is { } known) { shared.TryAdd(key, known); continue; }
                string id = shared.TryGetValue(key, out var same) && !inList.Contains(same) ? same : NextId("unit", occupied);
                occupied.Add(id); inList.Add(id);
                unit["ScriptId"] = id;
                shared.TryAdd(key, id);
            }
        }
        SetSource(draft, true);
    }

    private ContentRegistry ValidateSceneDraft()
    {
        var draft = ReadScene();
        var document = ReadEdits();
        document.Scenarios.RemoveAll(scene => scene.Id == draft.Id);
        document.Scenarios.Add(draft);
        return ContentRegistry.Load(contentPath, packsPath, savePath, JsonSerializer.SerializeToUtf8Bytes(document));
    }

    internal void VerifyScenarioDraft(string expectedId)
    {
        if (selected != expectedId || !ValidateSceneDraft().Scenarios.ContainsKey(expectedId))
            throw new InvalidOperationException("场景编辑器未验证当前选中的草稿。");
    }

    private void TestSceneDraft()
    {
        var preview = ValidateSceneDraft();
        var scene = preview.Scenarios[selected!];
        var options = new List<(string Id, string Name)>();
        if (preview.SupportsFreePlay(scene)) options.Add(("free", "自由模式"));
        if (scene.CampaignSpawns != null || scene.Ready && scene.Spawns.Any(unit => unit.Team == 0)) options.AddRange([("story", "剧情模式"), ("replay", "通关重玩")]);
        if (scene.PracticeOrigin != null) options.Add(("practice", "演习场"));
        if (options.Count == 0) throw new InvalidDataException("请完成部署并启用可玩的模式。");
        using var dialog = new SceneFields("试玩当前草稿", Font);
        var mode = dialog.Choice("测试模式", options.ToArray(), scene.CampaignSpawns != null ? "story" : options[0].Id);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        var battleMode = mode() switch { "practice" => BattleMode.Practice, "free" => BattleMode.Free, _ => BattleMode.Campaign };
        var roster = battleMode != BattleMode.Free && preview.Campaigns.TryGetValue("original:campaign", out var campaign)
            ? CampaignSave.Create(preview, campaign).Roster : null;
        if (battleMode == BattleMode.Campaign && scene.CampaignSpawns == null && mode() != "replay") roster = null;
        bool replay = mode() == "replay";
        var battle = TacticalBattle.Create(preview, scene.Id, 1, battleMode, roster, fixedCampaignRoster: replay);
        PreviewDialogue(SceneRules.Dialogue(scene, "before-sortie", battleMode, replay), preview);
        using var form = new TacticalForm(project, scenarioId: scene.Id, mode: 0, previewContent: preview, preparedBattle: battle, sceneDraft: true);
        form.ShowDialog(this);
        var result = form.CompletedBattle.State;
        if (battleMode != BattleMode.Free && result.Winner is int winner && (result.VictoryConfirmed || winner != result.Alliances.GetValueOrDefault(0)))
            PreviewDialogue(SceneRules.Dialogue(scene, winner == result.Alliances.GetValueOrDefault(0) ? "success" : "failure", battleMode, replay), preview);
    }

    private void Commit(ContentPack pending)
    {
        byte[] document = JsonSerializer.SerializeToUtf8Bytes(pending, MapDocument.JsonOptions);
        var checkedRegistry = ContentRegistry.Load(contentPath, packsPath, savePath, document);
        AtomicFile.Write(savePath, System.Text.Encoding.UTF8.GetString(document));
        registry = checkedRegistry;
        pack = ReadPack();
    }

    private void ResetRecord()
    {
        if (selected == null) return;
        string id = selected;
        if (!builtIn)
        {
            if (!CanLeave()) return;
            if (Records().Any(entry => entry.Id == id)) OpenRecord(id);
            return;
        }
        if (MessageBox.Show(this, "清除此条资源的用户修改并恢复原始值？", Text, MessageBoxButtons.OKCancel,
            MessageBoxIcon.Question) != DialogResult.OK) return;
        var pending = ReadEdits();
        if (category == "机甲编辑器") pending.Mechs.Remove(id);
        else
        {
            pending.Units.RemoveAll(u => u.Id == id);
            pending.Scenarios.RemoveAll(s => s.Id == id);
            pending.Weapons.Remove(id);
            pending.Skills.Remove(id);
        }
        Commit(pending);
        OpenRecord(id);
        RefreshList(id);
    }

    private void EditJson()
    {
        using var dialog = new GameWindow { Text = "高级 JSON · 当前条目", Size = new(760, 600), StartPosition = FormStartPosition.CenterParent };
        var editor = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Both, WordWrap = false,
            Font = new Font("Consolas", 11), Text = CollectDraft().ToJsonString(MapDocument.JsonOptions) };
        var apply = new Button { Text = "应用到草稿", Dock = DockStyle.Bottom, DialogResult = DialogResult.OK };
        dialog.Controls.Add(editor); dialog.Controls.Add(apply);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            SetSource(JsonNode.Parse(editor.Text)?.AsObject() ?? throw new InvalidDataException("条目为空。"), true);
    }
}

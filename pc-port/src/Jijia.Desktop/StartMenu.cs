using System.Text.Json;
using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class StartMenu : GameWindow
{
    internal sealed record Preferences(int Zoom = 2, int Difficulty = 1, Dictionary<GameKeyAction, Keys[]>? Keys = null, bool Music = true, bool UseTimGm = false);
    private readonly LegacyMusic? music;
    private sealed record WorkbenchWindow(int Width, int Height, bool Maximized, int LayoutVersion = 0);
    private readonly string project;
    private List<DialogueLine> storyHistory = [];
    private readonly DialogueZoom dialogueZoom;
    private LegacyMenuPage page = null!;
    private readonly LegacyMenuArt menuArt;
    private readonly string settingsPath;
    private Preferences preferences;
    private Dictionary<GameKeyAction, Keys[]> keyboard;

    public StartMenu(string project, bool smoke = false)
    {
        this.project = project;
        if (smoke)
        {
            string zoomPath = Path.Combine(project, ".local", $"menu-text-zoom-smoke-{Guid.NewGuid():N}.txt");
            dialogueZoom = new(zoomPath);
            Disposed += (_, _) => File.Delete(zoomPath);
        }
        else dialogueZoom = DialogueZoom.ForProject(project);
        menuArt = new(Path.Combine(project, "content", "legacy"));
        settingsPath = Path.Combine(project, "user-data", "settings.json");
        preferences = File.Exists(settingsPath) ? ReadPreferences(settingsPath) : new();
        if (!smoke)
        {
            music = new(project);
            LegacyMusic.SetSoundFont(preferences.UseTimGm);
            LegacyMusic.SetEnabled(preferences.Music);
            void RememberMusic(bool value) => preferences = preferences with { Music = value };
            LegacyMusic.EnabledChanged += RememberMusic;
            Shown += (_, _) => music.Show();
            Disposed += (_, _) => { LegacyMusic.EnabledChanged -= RememberMusic; music.Dispose(); };
        }
        keyboard = GameKeyboard.Bindings(preferences.Keys);
        GameKeyboard.Attach(this, HandleMenuKey);
        Text = "战术作战工作台";
        string windowPath = Path.Combine(project, "user-data", "workbench-window.json");
        var savedWindow = smoke ? null : ReadWorkbenchWindow(windowPath);
        var workingArea = Screen.FromPoint(Cursor.Position).WorkingArea;
        ClientSize = new(980, 700);
        MinimumSize = new(Math.Min(520, workingArea.Width - 16), Math.Min(430, workingArea.Height - 16));
        StartPosition = FormStartPosition.Manual;
        Bounds = WorkbenchBounds(workingArea, MinimumSize, Size, savedWindow);
        if (savedWindow?.Maximized == true) WindowState = FormWindowState.Maximized;
        if (!smoke) FormClosed += (_, _) => SaveWorkbenchWindow(windowPath);
        // Keep the docked page at its current size during an interactive drag.
        ResizeBegin += (_, _) => SuspendLayout();
        ResizeEnd += (_, _) => ResumeLayout(performLayout: true);
        BackColor = Color.FromArgb(24, 34, 46); ForeColor = Color.White;
        Font = new Font("Microsoft YaHei UI", 11);
        Disposed += (_, _) => menuArt.Dispose();
        Home();
        if (smoke) Shown += (_, _) => BeginInvoke((Action)Smoke);
    }

    private static Rectangle WorkbenchBounds(Rectangle area, Size minimum, Size preferred, WorkbenchWindow? saved)
    {
        int height = Math.Clamp(saved?.Height ?? preferred.Height, minimum.Height, area.Height - 16);
        int width = Math.Clamp(saved?.Width ?? Math.Min(preferred.Width, (int)Math.Round(height * 1.4)),
            minimum.Width, area.Width - 16);
        return new(area.Left + (area.Width - width) / 2, area.Top + (area.Height - height) / 2, width, height);
    }

    private static WorkbenchWindow? ReadWorkbenchWindow(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<WorkbenchWindow>(File.ReadAllText(path)) is { Width: > 0, Height: > 0, LayoutVersion: 1 } saved
                ? saved : null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException) { return null; }
    }

    private void SaveWorkbenchWindow(string path)
    {
        Size size = WindowState == FormWindowState.Normal ? Size : RestoreBounds.Size;
        if (size.Width <= 0 || size.Height <= 0) return;
        try
        {
            var state = new WorkbenchWindow(size.Width, size.Height, WindowState == FormWindowState.Maximized, LayoutVersion: 1);
            AtomicFile.Write(path, JsonSerializer.Serialize(state, MapDocument.JsonOptions));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Trace.TraceWarning("无法保存工作台窗口尺寸：{0}", error.Message);
        }
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
            return parameters;
        }
    }

    private void Smoke()
    {
        try
        {
            IEnumerable<Button> Buttons(Control parent) =>
                parent.Controls.OfType<Button>().Concat(parent.Controls.Cast<Control>().Where(child => child is not Button).SelectMany(Buttons));
            void Require(string name)
            {
                if (!Buttons(page).Any(button => button.Text == name)) throw new InvalidOperationException("缺少菜单入口：" + name);
            }
            foreach (string name in new[] { "剧情模式", "自由模式", "数据编辑", "设置" }) Require(name);
            var homeGrid = page.Controls.OfType<TableLayoutPanel>().Single();
            if (homeGrid.ColumnCount != 2 || homeGrid.RowCount != 2 || homeGrid.Top < page.Height / 2)
                throw new InvalidOperationException("首页按钮应在背景图下半部排成两行两列。");
            using var bitmap = new Bitmap(Width, Height);
            DrawToBitmap(bitmap, new Rectangle(0, 0, Width, Height));
            bitmap.Save(Path.Combine(project, "outputs", "start-menu.png"));
            var homePage = page;
            var liveKeys = keyboard;
            keyboard = GameKeyboard.Bindings(null);
            var storyButton = Buttons(page).Single(button => button.Text == "剧情模式");
            float originalFont = storyButton.Font.SizeInPoints;
            HandleMenuKey(Keys.Control | Keys.Add, false);
            if (storyButton.Font.SizeInPoints <= originalFont)
                throw new InvalidOperationException("工作台菜单的字号应随 Ctrl++ 放大。");
            HandleMenuKey(Keys.Control | Keys.Subtract, false);
            Buttons(page).Single(button => button.Text == "剧情模式").Select();
            HandleMenuKey(Keys.NumPad6, false);
            if (GameKeyboard.SelectedControl(page, Buttons(page))?.Text != "自由模式")
                throw new InvalidOperationException("工作台未按小键盘方向切换按钮。");
            HandleMenuKey(Keys.F1, true);
            if (page != homePage) throw new InvalidOperationException("长按确认不应反复操作。");
            HandleMenuKey(Keys.F1, false);
            Require("开始");
            if (!homePage.IsDisposed || Controls.Count != 1 || !page.Visible)
                throw new InvalidOperationException("菜单切换后应只绘制新页面。");
            HandleMenuKey(Keys.Back, false);
            Require("自由模式");
            keyboard = liveKeys;
            Editors(); Require("角色编辑器"); Require("场景编辑器");
            string editorTrace = Path.Combine(project, ".local", "editor-smoke-trace.txt");
            File.WriteAllText(editorTrace, "editors\n");
            foreach (string editorType in new[] { "角色编辑器", "机甲编辑器", "技能编辑器", "物品编辑器", "场景编辑器" })
            {
                File.AppendAllText(editorTrace, editorType + " begin\n");
                using var editor = new PackEditor(project, null, editorType, editorType == "角色编辑器" ? "original:m6:unit:7" : null);
                if (editor.VisibleRecordCount == 0)
                    throw new InvalidOperationException("默认资源编辑器没有载入数据：" + editorType);
                if (editorType == "技能编辑器")
                {
                    var table = editor.EditorTabs.TabPages[0].Controls.OfType<Panel>().Single().Controls.OfType<TableLayoutPanel>().Single();
                    Control Field(string name)
                    {
                        var label = table.Controls.OfType<Label>().Single(l => l.Text == name);
                        return table.GetControlFromPosition(1, table.GetRow(label))!;
                    }
                    var picture = (PictureBox)Field("技能图标");
                    var index = (NumericUpDown)Field("技能图标号");
                    var firstImage = picture.Image;
                    index.Value = index.Value == 0 ? 1 : 0;
                    if (firstImage == null || picture.Image == null || ReferenceEquals(picture.Image, firstImage))
                        throw new InvalidOperationException("更换图标号后技能预览未更新。");
                    var previous = Field("前阶技能");
                    var input = previous.Controls.OfType<ComboBox>().Single();
                    var icon = previous.Controls.OfType<PictureBox>().Single();
                    input.Text = "original:skill:1";
                    if (icon.Image == null) throw new InvalidOperationException("前阶技能未显示图标。");
                    input.Text = "test:unknown";
                    if (icon.Image != null) throw new InvalidOperationException("未知技能仍显示旧图标。");
                }
                if (editorType == "角色编辑器")
                {
                    editor.Show(this);
                    var records = editor.Controls.OfType<Panel>().SelectMany(panel => panel.Controls.OfType<ListBox>()).Single();
                    int helicopter = records.SelectedIndex;
                    editor.EditorTabs.SelectedIndex = 1;
                    for (int i = 0; i < 5; i++)
                    {
                        records.SelectedIndex = i;
                        editor.Update();
                        if (editor.EditorTabs.SelectedTab?.Text != "属性") throw new InvalidOperationException("切换角色时属性页丢失。");
                    }
                    records.SelectedIndex = helicopter;
                    editor.EditorTabs.SelectedIndex = 0;
                    using var frame = new Bitmap(editor.Width, editor.Height);
                    editor.DrawToBitmap(frame, new Rectangle(Point.Empty, frame.Size));
                    frame.Save(Path.Combine(project, "outputs", "unit-editor-preview.png"));
                    editor.Close();
                }
                if (editorType == "机甲编辑器")
                {
                    editor.Show(this);
                    editor.EditorTabs.SelectedIndex = 1;
                    var list = editor.Controls.OfType<Panel>().SelectMany(panel => panel.Controls.OfType<ListBox>()).Single();
                    list.SelectedIndex = 1;
                    if (editor.EditorTabs.SelectedTab?.Text != "机体模板") throw new InvalidOperationException("切换机型时丢失外观预览。");
                    using var frame = new Bitmap(editor.Width, editor.Height);
                    editor.DrawToBitmap(frame, new Rectangle(Point.Empty, frame.Size));
                    frame.Save(Path.Combine(project, "outputs", "mech-editor.png"));
                    editor.Close();
                }
                File.AppendAllText(editorTrace, editorType + " ready\n");
            }
            File.AppendAllText(editorTrace, "weapon begin\n");
            using (var weaponEditor = new PackEditor(project, null, "武器编辑器", "original:weapon:16"))
            {
                File.AppendAllText(editorTrace, "weapon show\n");
                weaponEditor.Load += (_, _) => File.AppendAllText(editorTrace, "weapon load\n");
                weaponEditor.HandleCreated += (_, _) => File.AppendAllText(editorTrace, "weapon handle\n");
                weaponEditor.VisibleChanged += (_, _) => File.AppendAllText(editorTrace, "weapon visibility\n");
                weaponEditor.Show(this);
                File.AppendAllText(editorTrace, "weapon shown\n");
                var editorTabs = weaponEditor.EditorTabs;
                editorTabs.SelectedTab = editorTabs.TabPages.Cast<TabPage>().Single(tab => tab.Text == "作用格");
                var records = weaponEditor.Controls.OfType<Panel>().SelectMany(panel => panel.Controls.OfType<ListBox>()).Single();
                int originalIndex = records.SelectedIndex;
                records.SelectedIndex = (originalIndex + 1) % records.Items.Count;
                if (editorTabs.SelectedTab?.Text != "作用格") throw new InvalidOperationException("换武器时丢失当前标签页。");
                records.SelectedIndex = originalIndex;
                File.AppendAllText(editorTrace, "weapon area selected\n");
                if (editorTabs.SelectedTab?.Text != "作用格" || !editorTabs.SelectedTab.Controls.OfType<MapCanvas>().Any())
                    throw new InvalidOperationException("作用格没有显示在编辑器战术画布。");
                using var editorFrame = new Bitmap(weaponEditor.Width, weaponEditor.Height);
                weaponEditor.DrawToBitmap(editorFrame, new Rectangle(Point.Empty, editorFrame.Size));
                editorFrame.Save(Path.Combine(project, "outputs", "weapon-area-editor.png"));
                editorTabs.SelectedIndex--;
                weaponEditor.DrawToBitmap(editorFrame, new Rectangle(Point.Empty, editorFrame.Size));
                editorFrame.Save(Path.Combine(project, "outputs", "weapon-range-editor.png"));
                weaponEditor.VerifyWeaponDrag();
                weaponEditor.Close();
            }
            using (var stageEditor = new PackEditor(project, null, "场景编辑器", "original:m1"))
            {
                stageEditor.Show(this);
                stageEditor.VerifyScenarioDraft("original:m1");
                var stageTabs = stageEditor.EditorTabs;
                foreach (string tab in new[] { "剧情对话", "事件脚本", "任务目标" })
                    if (!stageTabs.TabPages.Cast<TabPage>().Any(page => page.Text == tab))
                        throw new InvalidOperationException("场景编辑器缺少 " + tab);
                if (stageTabs.TabPages.Cast<TabPage>().Any(page => page.Text == "原版脚本"))
                    throw new InvalidOperationException("原版脚本应从统一事件页编辑。");
                stageTabs.SelectedTab = stageTabs.TabPages.Cast<TabPage>().Single(page => page.Text == "事件脚本");
                var records = stageEditor.Controls.OfType<Panel>().SelectMany(panel => panel.Controls.OfType<ListBox>()).Single();
                int originalIndex = records.SelectedIndex;
                records.SelectedIndex = (originalIndex + 1) % records.Items.Count;
                if (stageTabs.SelectedTab?.Text != "事件脚本") throw new InvalidOperationException("换场景时丢失事件脚本标签页。");
                records.SelectedIndex = originalIndex;
                stageEditor.VerifyEditorHelp();
                using var image = new Bitmap(stageEditor.Width, stageEditor.Height);
                stageEditor.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                image.Save(Path.Combine(project, "outputs", "scene-editor-default-story.png"));
                stageEditor.Close();
            }
            string practicePack = Path.Combine(project, "user-data", "packs", "practice-8", "pack.json");
            if (File.Exists(practicePack))
            {
                using var stageEditor = new PackEditor(project, practicePack, "场景编辑器", "practice8:broken-bridge");
                stageEditor.Show(this);
                stageEditor.VerifyScenarioDraft("practice8:broken-bridge");
                foreach (var (tab, name) in new[] { ("剧情对话", "dialogue"), ("事件脚本", "events"), ("任务目标", "objectives") })
                {
                    var stageTabs = stageEditor.EditorTabs;
                    stageTabs.SelectedTab = stageTabs.TabPages.Cast<TabPage>().Single(page => page.Text == tab);
                    using var image = new Bitmap(stageEditor.Width, stageEditor.Height);
                    stageEditor.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                    image.Save(Path.Combine(project, "outputs", "scene-editor-" + name + ".png"));
                }
                stageEditor.Close();
            }
            Settings(); Require("导入设置"); Require("导出设置"); Require("键位设置");
            var settingsFields = page.Controls.OfType<Panel>().Single();
            if (settingsFields.Controls.OfType<ComboBox>().Count() != 3 ||
                !settingsFields.Controls.OfType<Label>().Select(label => label.Text).SequenceEqual(["默认画面倍率", "AI 难度", "MIDI 音色"]))
                throw new InvalidOperationException("设置项缺少左侧标签。");
            var alternates = GameKeyboard.Bindings(new() { [GameKeyAction.Confirm] = [Keys.Control | Keys.K, Keys.Enter] });
            var configured = new Preferences(Keys: alternates);
            var restored = JsonSerializer.Deserialize<Preferences>(JsonSerializer.Serialize(configured))!;
            if (GameKeyboard.Find(GameKeyboard.Bindings(restored.Keys), Keys.Control | Keys.K) != GameKeyAction.Confirm ||
                GameKeyboard.Find(alternates, Keys.F1) != null || GameKeyboard.Find(alternates, Keys.K) != null)
                throw new InvalidOperationException("自定义多键或组合键未正确保存和匹配。");
            Campaign(); Require("新游戏"); Require("读取存档");
            page.Controls.OfType<Button>().Single(button => button.Text == "新游戏").PerformClick();
            var intro = page.Controls.OfType<Panel>().Single();
            var narrative = intro.Controls.OfType<LegacyDialogueText>().Single();
            var initialSize = ClientSize;
            var initialBounds = narrative.Bounds;
            var initialPanelSize = intro.ClientSize;
            ClientSize = new(initialSize.Width + 120, initialSize.Height + 100);
            if (narrative.Left != initialBounds.Left || narrative.Top != initialBounds.Top ||
                narrative.Width != initialBounds.Width + intro.ClientSize.Width - initialPanelSize.Width ||
                narrative.Height != initialBounds.Height + intro.ClientSize.Height - initialPanelSize.Height ||
                narrative.Width <= initialBounds.Width || narrative.Height <= initialBounds.Height)
                throw new InvalidOperationException("背景介绍需要随窗体宽度和高度伸缩。");
            ClientSize = initialSize;
            DrawToBitmap(bitmap, new Rectangle(0, 0, Width, Height));
            bitmap.Save(Path.Combine(project, "outputs", "campaign-intro.png"));
            intro.Controls.OfType<Button>().Single(button => button.Text == "进入序章").PerformClick();
            var opening = page.Controls.OfType<InlineDialogue>().Single();
            if (!opening.Visible) throw new InvalidOperationException("序章对话未嵌入工作台。");
            VerifyPageResize(opening.Controls.OfType<LegacyDialogueText>().Single(), opening.Next.Parent!,
                "workstation-dialogue.png", "序章对话框");
            var registry = Registry(); var definition = registry.Campaigns["original:campaign"];
            foreach (string line in definition.Opening.Where(line => !string.IsNullOrWhiteSpace(line))) opening.Next.PerformClick();
            Require("出击"); Require("机甲库");
            var debrief = definition.PostMissionDialogue[definition.Stages[0]];
            bool returned = false;
            ShowCampaignLines(registry, "任务结束", debrief, () => returned = true);
            var report = page.Controls.OfType<InlineDialogue>().Single();
            foreach (var line in debrief)
            {
                if (storyHistory[^1] != line) throw new InvalidOperationException("战后对话未按原版顺序显示。");
                report.Next.PerformClick();
            }
            if (!returned) throw new InvalidOperationException("战后对话没有完成。");
            var save = CampaignSave.Create(registry, definition);
            CampaignHub(registry, save, null); Require("人物属性／加点"); Require("出击");
            var campaignBody = page.Controls.OfType<TableLayoutPanel>().Single();
            var party = campaignBody.GetControlFromPosition(0, 0)!.Controls.OfType<ListBox>().Single();
            if (Buttons(campaignBody.GetControlFromPosition(1, 0)!).All(button => button.Text != "出击"))
                throw new InvalidOperationException("出击应位于整备页右列。");
            VerifyPageResize(party, party.Parent!.Controls.OfType<LegacyMenuButton>().First(),
                "campaign-hub.png", "整备角色列表");
            if (party.SelectedIndex != 0) throw new InvalidOperationException("调整窗口后应保留已选角色。");
            var back = Buttons(page).Single(button => button.Text == "返回剧情菜单");
            back.PerformClick();
            if (leavePrompt == null || page.Enabled) throw new InvalidOperationException("应在整备页内确认返回。");
            HandleMenuKey(keyboard[GameKeyAction.Cancel][0], false);
            if (leavePrompt != null || !page.Enabled || party.SelectedIndex != 0)
                throw new InvalidOperationException("取消返回应保留整备状态。");
            back.PerformClick();
            Buttons(leavePrompt!).Single(button => button.Text == "确认返回").PerformClick();
            Require("读取存档");
            save.Stage = 1;
            CampaignHub(registry, save, null);
            var sortieButtons = Buttons(page.Controls.OfType<TableLayoutPanel>().Single().GetControlFromPosition(1, 0)!).ToArray();
            if (!sortieButtons.Any(button => button.Text == "出击") || !sortieButtons.Any(button => button.Text == "演习场"))
                throw new InvalidOperationException("出击与演习场应同时位于整备页右列。");
            save.Stage = 0;
            CaptureSortie(definition.Stages[0], "sortie-loading.png", practice: false);
            CaptureSortie(definition.Stages[1], "sortie-loading-mission2.png", practice: false);
            CaptureSortie("original:m50", "sortie-loading-practice1.png", practice: true);
            if (registry.Scenarios.ContainsKey("practice8:broken-bridge"))
                CaptureSortie("practice8:broken-bridge", "sortie-loading-practice8.png", practice: true);
            if (registry.Scenarios.ContainsKey("practice8:training-range"))
                CaptureSortie("practice8:training-range", "sortie-loading-practice9.png", practice: true);

            void CaptureSortie(string id, string filename, bool practice)
            {
                using var loading = CreateSortieLoadingScreen(registry, registry.Scenarios[id], practice);
                if (loading.HasMap == practice) throw new InvalidOperationException("出击画面选错了地图布局。");
                loading.Report(100);
                loading.Size = ClientSize;
                using var frame = new Bitmap(loading.Width, loading.Height);
                loading.DrawToBitmap(frame, new Rectangle(Point.Empty, frame.Size));
                frame.Save(Path.Combine(project, "outputs", filename));
            }
            var first = registry.Units[registry.Scenarios[definition.Stages[0]].Spawns.First(spawn => spawn.Team == 0).Blueprint];
            var progress = save.Roster[CampaignSave.CharacterKey(first)].Copy(); progress.GainExperience(100);
            progress.Equipment = ["original:weapon:15", "original:weapon:51", "original:weapon:55", "original:weapon:9"];
            progress.Upgrades = [new(2, 3), new(0, 0), new(0, 0), new(0, 0)];
            progress.ConsumableCounts = [null, null, 1, null];
            using var panel = new CharacterPanel(registry, first, progress, editable: true);
            panel.Show(this);
            using var profile = new Bitmap(panel.Width, panel.Height);
            panel.DrawToBitmap(profile, new Rectangle(0, 0, panel.Width, panel.Height));
            profile.Save(Path.Combine(project, "outputs", "character-progression.png"));
            var characterTabs = panel.Controls.OfType<TabControl>().Single();
            var statsGrid = characterTabs.TabPages[0].Controls.OfType<DataGridView>().Single();
            var plusCell = statsGrid.Rows[7].Cells["plus"];
            statsGrid.CurrentCell = plusCell;
            var growth = panel.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<CheckBox>().Single();
            growth.Checked = true;
            growth.Checked = false;
            if (!ReferenceEquals(statsGrid.CurrentCell, plusCell)) throw new InvalidOperationException("刷新加点按钮后丢失了当前属性行。");
            characterTabs.SelectedIndex = 2;
            var equipmentTab = characterTabs.SelectedTab!;
            var inventory = equipmentTab.Controls.OfType<ListBox>().Single();
            var details = equipmentTab.Controls.OfType<LegacyDialogueText>().Single();
            var shotgun = registry.Weapons[progress.Equipment[0]];
            int[] combat = shotgun.Combat!;
            string upgraded = $"攻 {shotgun.Damage + 2 * combat[8]}x{combat[2]}　命 {combat[1] + 15}";
            if (!details.Text.StartsWith(upgraded, StringComparison.Ordinal) || !details.Text.Contains("装填 3") ||
                details.Top < inventory.Bottom || details.Bottom > equipmentTab.ClientSize.Height)
                throw new InvalidOperationException("武器说明栏没有显示改造后的参数或布局越界。");
            equipmentTab.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().Single(b => b.Text == "下移").PerformClick();
            if (inventory.SelectedIndex != 1 || !details.Text.StartsWith(upgraded, StringComparison.Ordinal))
                throw new InvalidOperationException("重排装备后说明栏没有跟随选中的武器。");
            inventory.SelectedIndex = 0;
            if (!details.Text.StartsWith("装甲+4", StringComparison.Ordinal))
                throw new InvalidOperationException("盾牌说明没有显示原版属性加成。");
            inventory.SelectedIndex = 3;
            if (!details.Text.Contains("装填 --")) throw new InvalidOperationException("免装填武器应显示原版的双横线。");
            inventory.SelectedIndex = 2;
            if (!details.Text.StartsWith("数量 1", StringComparison.Ordinal) || !details.Text.Contains("回复自身200HP"))
                throw new InvalidOperationException("物品说明没有显示剩余数量和原版描述。");
            inventory.SelectedIndex = 1;
            panel.DrawToBitmap(profile, new Rectangle(0, 0, panel.Width, panel.Height));
            profile.Save(Path.Combine(project, "outputs", "character-equipment.png"));
            panel.Close();
            var deployed = new TacticalUnit
            {
                Hp = first.Hp,
                Weapons = [new() { Definition = progress.Equipment[0], Ammo = 2, DamageUpgrade = 2, AccuracyUpgrade = 3 }]
            };
            using (var inspection = new CharacterPanel(registry, first, progress, editable: false, deployed))
            {
                var inspectionTabs = inspection.Controls.OfType<TabControl>().Single();
                var selectedGear = inspectionTabs.TabPages[2].Controls.OfType<LegacyDialogueText>().Single().Text;
                if (!selectedGear.Contains("装填 2") || !selectedGear.StartsWith(upgraded, StringComparison.Ordinal))
                    throw new InvalidOperationException("战斗属性面板没有显示当前弹药和改造参数。");
            }
            deployed.Weapons[0].UnlimitedMagazine = true;
            using (var inspection = new CharacterPanel(registry, first, progress, editable: false, deployed))
            {
                var tabs = inspection.Controls.OfType<TabControl>().Single();
                var detailsText = tabs.TabPages[2].Controls.OfType<LegacyDialogueText>().Single().Text;
                if (!detailsText.Contains("装填 ∞")) throw new InvalidOperationException("连供应显示无限弹药符号。");
            }
            save.Warehouse.Add(new("original:weapon:63", Upgrade: new(3, 4)));
            using var shop = new CampaignShopForm(registry, save, first);
            shop.Show(this);
            using var shopFrame = new Bitmap(shop.Width, shop.Height);
            var shopTabs = shop.Controls.OfType<TabControl>().Single();
            var shopOffers = shopTabs.TabPages[0].Controls.OfType<ListBox>().Single();
            int blockedOffer = Array.FindIndex(shopOffers.Items.Cast<LegacyPanelStyle.EquipmentRow>().ToArray(),
                row => row.Foreground == Color.Red);
            if (blockedOffer < 0) throw new InvalidOperationException("机甲库未显示红字的不可购买装备。");
            shopOffers.SelectedIndex = blockedOffer;
            long beforeBlockedPurchase = save.Money;
            var blocked = (LegacyPanelStyle.EquipmentRow)shopOffers.SelectedItem!;
            var reason = save.BuyFailure(registry, first, CampaignSave.ShopStock(registry), blocked.Id);
            Buttons(shopTabs.TabPages[0]).Single(button => button.Text == "购买并装备").PerformClick();
            if (reason == null || !shop.Controls.OfType<Label>().Any(label => label.Text == reason) || save.Money != beforeBlockedPurchase)
                throw new InvalidOperationException("不可购买的装备未显示失败原因，或错误扣除了资金。");
            shop.DrawToBitmap(shopFrame, new Rectangle(0, 0, shop.Width, shop.Height));
            shopFrame.Save(Path.Combine(project, "outputs", "campaign-shop-blocked.png"));
            if (shopOffers.Items.Count > 0) shopOffers.SelectedIndex = 0;
            shop.DrawToBitmap(shopFrame, new Rectangle(0, 0, shop.Width, shop.Height));
            shopFrame.Save(Path.Combine(project, "outputs", "campaign-shop.png"));
            var beforeUpgrade = save.Money;
            shopTabs.SelectedIndex = 1;
            var weaponUpgrades = shopTabs.SelectedTab!.Controls.OfType<TableLayoutPanel>().Single();
            var powerFive = Buttons(weaponUpgrades).Single(button => button.Text.StartsWith("威力 +5", StringComparison.Ordinal));
            var accuracyFive = Buttons(weaponUpgrades).Single(button => button.Text.StartsWith("命中 +5", StringComparison.Ordinal));
            if (powerFive.Enabled || accuracyFive.Enabled) throw new InvalidOperationException("资金不足时仍可连续改造。");
            shop.DrawToBitmap(shopFrame, new Rectangle(0, 0, shop.Width, shop.Height));
            shopFrame.Save(Path.Combine(project, "outputs", "campaign-weapon-upgrade.png"));
            weaponUpgrades.Controls.OfType<CheckBox>().Single().Checked = true;
            powerFive.PerformClick();
            accuracyFive.PerformClick();
            var shopProfile = save.Roster[CampaignSave.CharacterKey(first)];
            if (shopProfile.Upgrades![0] != new WeaponUpgrade(first.Upgrade + 5, first.Upgrade + 5) || save.Money != beforeUpgrade)
                throw new InvalidOperationException("武器的两种连续改造没有实际应用。");

            shopTabs.TabPages[0].Controls.OfType<CheckBox>().Single().Checked = true;
            shopTabs.SelectedIndex = 2;
            var warehouse = shopTabs.SelectedTab!;
            var stored = (ListBox)warehouse.Controls.OfType<TableLayoutPanel>().Single().GetControlFromPosition(1, 1)!;
            stored.SelectedIndex = 0;
            if (stored.SelectedItem is not LegacyPanelStyle.EquipmentRow { Foreground: { } ink } || ink != Color.Red ||
                string.IsNullOrWhiteSpace(shop.Controls.OfType<LegacyDialogueText>().Single().Text))
                throw new InvalidOperationException("仓库没有显示装备参数或限制颜色。");
            var withdraw = Buttons(warehouse).Single(button => button.Text == "取出选中物品");
            withdraw.PerformClick();
            if (save.Warehouse.Count != 1) throw new InvalidOperationException("购买作弊影响了仓库取用限制。");
            warehouse.Controls.OfType<CheckBox>().Single().Checked = true;
            shop.DrawToBitmap(shopFrame, new Rectangle(0, 0, shop.Width, shop.Height));
            shopFrame.Save(Path.Combine(project, "outputs", "campaign-warehouse.png"));
            withdraw.PerformClick();
            if (save.Warehouse.Count != 0 || shopProfile.Equipment![^1] != "original:weapon:63" || shopProfile.Upgrades[^1] != new WeaponUpgrade(3, 4))
                throw new InvalidOperationException("仓库解除装备限制未生效。");

            shopTabs.SelectedIndex = 3;
            shopTabs.SelectedTab!.Controls.OfType<ComboBox>().Single().SelectedIndex = 1;
            shop.DrawToBitmap(shopFrame, new Rectangle(0, 0, shop.Width, shop.Height));
            shopFrame.Save(Path.Combine(project, "outputs", "campaign-machine.png"));
            if (save.Roster[CampaignSave.CharacterKey(first)].Palette != 1) throw new InvalidOperationException("涂装未写入角色。");
            shop.Close();
            CampaignArtwork(registry, "通关", string.Join("\r\n\r\n", definition.Ending.Select(line => line.Text)),
                "返回整备", () => CampaignHub(registry, save, null), ending: true);
            DrawToBitmap(bitmap, new Rectangle(0, 0, Width, Height));
            bitmap.Save(Path.Combine(project, "outputs", "campaign-ending.png"));
            save.Stage = definition.Stages.Count;
            CampaignHub(registry, save, null);
            Require("免费购买新机体");
            Require("选关重打");
            Require("演习场");
            using (var clearedFrame = new Bitmap(Width, Height))
            {
                DrawToBitmap(clearedFrame, new Rectangle(Point.Empty, clearedFrame.Size));
                clearedFrame.Save(Path.Combine(project, "outputs", "campaign-cleared-hub.png"));
            }
            using (var recruit = new RecruitForm(registry, save, menuArt))
            {
                recruit.Show(this);
                var fields = recruit.Controls.OfType<TableLayoutPanel>().Single();
                var careers = (ComboBox)fields.GetControlFromPosition(1, 2)!;
                var models = (ComboBox)fields.GetControlFromPosition(1, 3)!;
                var names = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < careers.Items.Count; i++)
                {
                    careers.SelectedIndex = i;
                    foreach (var model in models.Items.Cast<object>()) names.Add(model.ToString()!);
                }
                if (!names.Contains("M56-银轰") || !names.Contains("SN8-逆刺") || !names.Contains("SD02-翔焰"))
                    throw new InvalidOperationException("招募机甲没有沿用主版型号名称。");
                careers.SelectedItem = "导弹兵";
                models.SelectedItem = models.Items.Cast<object>().First(model => model.ToString() == "M56-银轰");
                using var frame = new Bitmap(recruit.Width, recruit.Height);
                recruit.DrawToBitmap(frame, new Rectangle(Point.Empty, frame.Size));
                frame.Save(Path.Combine(project, "outputs", "recruit.png"));
                recruit.Close();
            }
            Buttons(page).Single(button => button.Text == "选关重打").PerformClick();
            var replayList = page.Controls.OfType<ListBox>().Single();
            if (replayList.Items.Count != definition.Stages.Count || replayList.SelectedIndex != 0)
                throw new InvalidOperationException("通关后选关没有列出所有剧情关卡。");
            Require("出击"); Require("返回整备");
            DrawToBitmap(bitmap, new Rectangle(0, 0, Width, Height));
            bitmap.Save(Path.Combine(project, "outputs", "campaign-replay.png"));
            File.WriteAllText(Path.Combine(project, "outputs", "menu-smoke.txt"), "PASS: keyboard menu and binding round trip; editor tab retention, contextual help and blue/red grid previews; recruitment, shop, character allocation and campaign page resize.");

            void VerifyPageResize(Control content, Control below, string imageName, string description)
            {
                var originalSize = content.Size;
                int originalBelow = below.Top;
                ClientSize = new(initialSize.Width + 240, initialSize.Height + 160);
                if (content.Width <= originalSize.Width || content.Height != originalSize.Height + 160 ||
                    below.Top != originalBelow + 160)
                    throw new InvalidOperationException($"{description}应随窗口拉宽和拉高，下方按钮应同步下移。");
                using (var image = new Bitmap(Width, Height))
                {
                    DrawToBitmap(image, new Rectangle(0, 0, Width, Height));
                    image.Save(Path.Combine(project, "outputs", imageName));
                }
                ClientSize = initialSize;
                if (content.Size != originalSize || below.Top != originalBelow)
                    throw new InvalidOperationException($"{description}应随窗口恢复到原尺寸（{originalSize} → {content.Size}，{originalBelow} → {below.Top}）。");
            }
        }
        catch (Exception error) { File.WriteAllText(Path.Combine(project, "outputs", "menu-smoke-error.txt"), error.ToString()); Environment.ExitCode = 1; }
        Close();
    }

    private PageUpdate Begin(string? label, MenuArtwork artwork = MenuArtwork.None, bool retainPrevious = false)
    {
        var previous = page;
        page = new(menuArt) { Artwork = artwork, Size = ClientSize };
        var next = page;
        Font? scaledFont = null;
        void UpdateFont()
        {
            var old = scaledFont;
            scaledFont = new Font(Font.FontFamily, Font.SizeInPoints * dialogueZoom.Factor, Font.Style);
            next.Font = scaledFont;
            old?.Dispose();
        }
        UpdateFont();
        dialogueZoom.Changed += UpdateFont;
        next.Disposed += (_, _) => { dialogueZoom.Changed -= UpdateFont; scaledFont?.Dispose(); };
        page.SuspendLayout();
        page.MouseClick += (sender, e) =>
        {
            if (e.Button == MouseButtons.Left && sender is LegacyMenuPage clicked)
                clicked.Controls.OfType<InlineDialogue>().FirstOrDefault(c => c.Visible)?.Next.PerformClick();
        };
        if (label != null)
            page.Controls.Add(new Label { Text = label, AutoSize = true, BackColor = Color.Transparent, ForeColor = Color.FromArgb(226, 238, 190),
                Margin = new Padding(3, 3, 3, 14) });
        return new(this, page, previous, retainPrevious);
    }

    private sealed class PageUpdate(StartMenu window, LegacyMenuPage next, LegacyMenuPage? previous, bool retainPrevious) : IDisposable
    {
        public void Dispose()
        {
            window.SuspendLayout();
            try
            {
                next.Hide();
                window.Controls.Add(next);
                next.ResumeLayout(performLayout: true);
                next.BringToFront();
                next.Show();
                if (retainPrevious) previous?.Hide();
                else previous?.Dispose();
            }
            finally
            {
                window.ResumeLayout(performLayout: true);
            }
            next.Invalidate(invalidateChildren: true);
        }
    }

    private LegacyMenuButton CreateButton(string label, Action action) => CreateButton(label, () => { action(); return Task.CompletedTask; });

    private LegacyMenuButton CreateButton(string label, Func<Task> action)
    {
        var button = new LegacyMenuButton(menuArt) { Text = label, Width = LegacyMenuPage.ItemWidth, Height = 50,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 4, 0) };
        if (page.Artwork != MenuArtwork.Title)
        {
            button.FontChanged += (_, _) =>
            {
                button.MinimumSize = new(0, Math.Max(50, button.Font.Height + 14));
                if (button.Dock == DockStyle.None)
                    button.Size = new(Math.Max(LegacyMenuPage.ItemWidth, button.GetPreferredSize(Size.Empty).Width), button.MinimumSize.Height);
            };
        }
        button.Click += async (_, _) =>
        {
            try { await action(); }
            catch (Exception error) { if (!IsDisposed) MessageBox.Show(this, error.Message, "操作失败"); }
        };
        return button;
    }

    private void Add(string label, Action action) => page.Controls.Add(CreateButton(label, action));
    private void AddAsync(string label, Func<Task> action) => page.Controls.Add(CreateButton(label, action));

    private bool HandleMenuKey(Keys key, bool repeated)
    {
        if (GameKeyboard.Find(keyboard, key) is not { } action) return false;
        if (leavePrompt != null)
        {
            if (action == GameKeyAction.Cancel)
            {
                if (!repeated) stayButton?.PerformClick();
            }
            else GameKeyboard.NavigateMenu(leavePrompt, action, repeated, stayButton);
            return true;
        }
        if (!page.Visible || !page.Enabled) return false;
        if (action is GameKeyAction.TextSmaller or GameKeyAction.TextLarger)
        {
            dialogueZoom.ApplyWheel(action == GameKeyAction.TextLarger ? 120 : -120);
            return true;
        }
        if (GameKeyboard.EditingText(this)) return false;
        var dialogue = page.Controls.OfType<InlineDialogue>().FirstOrDefault(control => control.Visible);
        if (action == GameKeyAction.Cancel)
        {
            if (repeated) return true;
            if (GameKeyboard.MenuControls(page).OfType<ComboBox>().FirstOrDefault(combo => combo.DroppedDown) is { } combo)
                combo.DroppedDown = false;
            else GameKeyboard.MenuControls(page).OfType<Button>().FirstOrDefault(button =>
                button.Text.StartsWith("返回", StringComparison.Ordinal) || button.Text == "取消出击")?.PerformClick();
            return true;
        }
        return GameKeyboard.NavigateMenu(page, action, repeated, dialogue?.Next);
    }

    private ComboBox Choice(IEnumerable<object> values, int selection = 0, Control? container = null)
    {
        var choice = new ComboBox { Width = LegacyMenuPage.ItemWidth, DropDownStyle = ComboBoxStyle.DropDownList };
        choice.Items.AddRange(values.ToArray());
        if (choice.Items.Count > 0) choice.SelectedIndex = Math.Clamp(selection, 0, choice.Items.Count - 1);
        if (container != null) container.Controls.Add(choice);
        else
        {
            // ComboBox can grow past the preferred height reported to FlowLayoutPanel after a font change.
            var row = new Panel { Width = choice.Width, Margin = choice.Margin, BackColor = Color.Transparent };
            choice.Margin = Padding.Empty;
            choice.Dock = DockStyle.Top;
            void ReserveRow() => row.Height = choice.Height;
            choice.SizeChanged += (_, _) => ReserveRow();
            row.Controls.Add(choice);
            page.Controls.Add(row);
            ReserveRow();
        }
        return choice;
    }

    private string Packs => Path.Combine(project, "user-data", "packs");
    private ContentRegistry Registry() => ContentRegistry.Load(Path.Combine(project, "content"), Packs);
    private void Home()
    {
        music?.Select("title");
        using var update = Begin(null, MenuArtwork.Title);
        var host = page;
        host.AutoScroll = false;
        var grid = new TableLayoutPanel { ColumnCount = 2, RowCount = 2, Margin = Padding.Empty, BackColor = Color.Transparent };
        grid.ColumnStyles.Add(new(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new(SizeType.Percent, 50));
        grid.RowStyles.Add(new(SizeType.Percent, 50));
        grid.RowStyles.Add(new(SizeType.Percent, 50));
        (string Label, Action Open)[] actions = [("剧情模式", Campaign), ("自由模式", FreePlay), ("数据编辑", Editors), ("设置", Settings)];
        for (int i = 0; i < actions.Length; i++)
        {
            var button = CreateButton(actions[i].Label, actions[i].Open);
            button.Dock = DockStyle.Fill;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.Padding = Padding.Empty;
            grid.Controls.Add(button, i % 2, i / 2);
        }
        void PositionButtons()
        {
            float scale = host.DeviceDpi / 96f;
            int gap = Math.Max(4, (int)Math.Round(5 * scale));
            int width = grid.Controls.OfType<Button>().Max(button => button.GetPreferredSize(Size.Empty).Width);
            width = Math.Min(Math.Max((int)(110 * scale), width + 2 * gap), Math.Max(1, (host.ClientSize.Width - 24) / 2));
            int height = Math.Max((int)(34 * scale), host.Font.Height + 12);
            grid.Size = new(2 * width, 2 * (height + 2 * gap));
            foreach (Control button in grid.Controls) button.Margin = new Padding(gap);
            int desiredTop = Math.Max(host.ClientSize.Height / 2, (int)(host.ClientSize.Height * .80) - grid.Height / 2);
            int top = Math.Clamp(desiredTop, 0, Math.Max(0, host.ClientSize.Height - grid.Height - gap));
            host.Padding = new Padding(Math.Max(0, (host.ClientSize.Width - grid.Width) / 2), top, 0, 0);
        }
        host.Controls.Add(grid);
        host.ClientSizeChanged += (_, _) => PositionButtons();
        host.DpiChangedAfterParent += (_, _) => PositionButtons();
        host.FontChanged += (_, _) => PositionButtons();
        PositionButtons();
    }

    private void Campaign()
    {
        music?.Select("title");
        using var update = Begin("剧情模式");
        var registry = Registry();
        var definitions = registry.Campaigns.Values.ToArray();
        var selection = Choice(definitions.Select(campaign => (object)campaign.Name));
        Add("新游戏", () =>
        {
            if (selection.SelectedIndex < 0) throw new InvalidOperationException("没有可用战役。");
            var definition = definitions[selection.SelectedIndex];
            var save = CampaignSave.Create(registry, definition);
            storyHistory = save.StoryHistory;
            void Prologue()
            {
                ShowCampaignLines(registry, "序章", definition.OpeningDialogue ?? definition.Opening.Select(text => new DialogueLine(text)),
                    () => CampaignHub(registry, save, null));
            }
            if (definition.Id == "original:campaign")
            {
                storyHistory.Add(new(OriginalIntroText));
                CampaignArtwork(registry, "装甲特战队", OriginalIntroText, "进入序章", Prologue);
            }
            else Prologue();
        });
        Add("读取存档", () =>
        {
            using var dialog = new OpenFileDialog { Filter = "游戏存档|*.campaign.json;*.battle.json|所有 JSON 存档|*.json", InitialDirectory = Path.Combine(project, "user-data") };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            if (BattleCheckpoint.IsBattleFile(dialog.FileName)) { ResumeCheckpoint(registry, dialog.FileName, true); return; }
            CampaignSave save;
            try
            {
                save = CampaignSave.Load(registry, dialog.FileName, () => MessageBox.Show(this,
                    "存档依赖的资源或内容包版本已变化。是否忽略版本差异并使用当前资源继续？消耗品数量将按当前设定调整。",
                    "读取战役存档", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);
            }
            catch (OperationCanceledException) { return; }
            storyHistory = save.StoryHistory;
            CampaignHub(registry, save, dialog.FileName);
        });
        Add("返回", Home);
    }

    private void ShowDialogueHistory(ContentRegistry content, List<DialogueLine>? historyLines = null)
    {
        using var history = new DialogueHistoryForm(content, historyLines ?? storyHistory, dialogueZoom);
        history.ShowWithKeyboard(this, keyboard);
    }

    private void ShowCampaignLines(ContentRegistry content, string heading, IEnumerable<DialogueLine> lines, Action after,
        List<DialogueLine>? history = null, Action? cancel = null)
    {
        var messages = lines.Where(line => !string.IsNullOrWhiteSpace(line.Text)).ToArray();
        if (messages.Length == 0) { after(); return; }
        using var update = Begin(heading, retainPrevious: cancel != null);
        var dialogue = new InlineDialogue { Content = content, Font = Font };
        dialogue.BindZoom(dialogueZoom);
        page.Controls.Add(dialogue);
        if (cancel != null) Add("取消出击", cancel);
        FitPageContent(dialogue, 150);
        var historyLines = history ?? storyHistory;
        dialogue.LineShown += historyLines.Add;
        dialogue.HistoryRequested += () => ShowDialogueHistory(content, historyLines);
        dialogue.Finished += after;
        dialogue.ShowLines(messages);
    }

    private async Task<bool> ShowBeforeSortie(ContentRegistry content, ScenarioDefinition scene, BattleMode mode, bool replay,
        List<DialogueLine>? historyOverride = null)
    {
        var lines = SceneRules.Dialogue(scene, "before-sortie", mode, replay).ToArray();
        if (lines.Length == 0) return true;
        var completed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Canceled(object? _, FormClosedEventArgs __) => completed.TrySetResult(false);
        FormClosed += Canceled;
        try
        {
            var previous = page;
            ShowCampaignLines(content, scene.CampaignName ?? scene.Name, lines, () => completed.TrySetResult(true), historyOverride,
                () => completed.TrySetResult(false));
            if (!await completed.Task)
            {
                if (!IsDisposed)
                {
                    var cancelled = page;
                    page = previous;
                    page.Show();
                    page.BringToFront();
                    cancelled.Dispose();
                }
                return false;
            }
            previous.Dispose();
            var cancelButton = page.Controls.OfType<Button>().SingleOrDefault(button => button.Text == "取消出击");
            cancelButton?.Hide();
            return true;
        }
        finally { FormClosed -= Canceled; }
    }

    private void ResumeCheckpoint(ContentRegistry content, string path, bool storyEntry)
    {
        var checkpoint = BattleCheckpoint.Load(path);
        var battle = checkpoint.Restore(content, storyEntry);
        var campaign = battle.State.Mode == BattleMode.Free ? null : checkpoint.Campaign;
        var history = checkpoint.History;
        if (campaign != null)
        {
            storyHistory = campaign.StoryHistory;
            if (campaign.Stage < content.Campaigns[campaign.Campaign].Stages.Count)
            {
                campaign.StoryHistory = history;
                storyHistory = history;
            }
        }
        using var game = new TacticalForm(project, scenarioId: battle.State.Scenario, mode: checkpoint.Controller,
            aiDifficulty: checkpoint.Difficulty, initialZoom: preferences.Zoom, campaign: campaign, history: history,
            practice: battle.State.Mode == BattleMode.Practice, replay: battle.State.FixedCampaignRoster,
            preparedBattle: battle, resumed: true, checkpointView: checkpoint);
        game.ShowDialog(this);
        if (campaign != null) FinishSortie(content, campaign, null, game.CompletedBattle);
        else FreePlay();
    }

    private void FreePlay()
    {
        using var update = Begin("自由模式 · 选择场景与游玩模式");
        var content = Registry();
        var scenarios = content.Scenarios.Values.Where(content.SupportsFreePlay).ToArray();
        var scenario = Choice(scenarios.Select(s => (object)(s.CampaignName ?? s.Name)));
        var mode = Choice(["本机轮流操作", "与 AI 对战", "局域网 · 创建或加入房间"], 1);
        var difficulty = Choice(["简单", "普通", "困难"], preferences.Difficulty);
        CampaignSave? deployment = null;
        var rosterSource = new Label { Text = "出战队伍：地图默认", AutoSize = true, BackColor = Color.Transparent };
        page.Controls.Add(rosterSource);
        Add("读取战斗进度", () =>
        {
            using var file = new OpenFileDialog { Filter = TacticalForm.BattleFileFilter, InitialDirectory = Path.Combine(project, "user-data") };
            if (file.ShowDialog(this) == DialogResult.OK) ResumeCheckpoint(content, file.FileName, false);
        });
        Add("选择出战存档", () =>
        {
            using var file = new OpenFileDialog { Filter = "战役存档|*.campaign.json", InitialDirectory = Path.Combine(project, "user-data") };
            if (file.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                deployment = CampaignSave.Load(content, file.FileName, () => MessageBox.Show(this,
                    "存档的内容版本已变化。是否使用当前资源加载队伍？", "选择出战存档",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);
                rosterSource.Text = "出战队伍：" + Path.GetFileNameWithoutExtension(file.FileName);
            }
            catch (OperationCanceledException) { }
        });
        Add("使用地图默认队伍", () => { deployment = null; rosterSource.Text = "出战队伍：地图默认"; });
        AddAsync("开始", async () =>
        {
            if (scenario.SelectedIndex < 0) throw new InvalidOperationException("没有可用场景");
            var scene = scenarios[scenario.SelectedIndex];
            int controller = mode.SelectedIndex, aiLevel = difficulty.SelectedIndex;
            var localHistory = new List<DialogueLine>();
            var optionsPage = page;
            if (!await ShowBeforeSortie(content, scene, BattleMode.Free, replay: false, localHistory)) return;
            using var game = new TacticalForm(project, scenarioId: scene.Id, mode: controller, aiDifficulty: aiLevel,
                initialZoom: preferences.Zoom, freeRoster: deployment?.Roster, history: localHistory);
            game.ShowDialog(this);
            if (!ReferenceEquals(page, optionsPage)) FreePlay();
        });
        Add("返回", Home);
    }

    private void Editors()
    {
        using var update = Begin("数据编辑 · 选择内容包");
        var files = Directory.Exists(Packs) ? Directory.GetFiles(Packs, "pack.json", SearchOption.AllDirectories).Order().ToArray() : [];
        var choice = Choice(new object[] { "默认游戏资源" }.Concat(files.Select(path => (object)Path.GetRelativePath(Packs, path))));
        foreach (string category in new[] { "角色编辑器", "机甲编辑器", "武器编辑器", "技能编辑器", "物品编辑器", "场景编辑器" })
            Add(category, () =>
            {
                using var editor = new PackEditor(project, choice.SelectedIndex <= 0 ? null : files[choice.SelectedIndex - 1], category);
                editor.ShowDialog(this);
            });
        Add("地图编辑器", () => { using var editor = new MainForm(project, false); editor.ShowDialog(this); });
        Add("返回", Home);
    }

    internal static Preferences ReadPreferences(string path)
    {
        var value = JsonSerializer.Deserialize<Preferences>(File.ReadAllText(path)) ?? throw new InvalidDataException("设置文件为空");
        if (value.Zoom is not (1 or 2 or 4) || value.Difficulty is < 0 or > 2) throw new InvalidDataException("设置文件中的倍率或难度无效");
        _ = GameKeyboard.Bindings(value.Keys);
        return value;
    }

    private void SavePreferences(Preferences value)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);
        AtomicFile.Write(settingsPath, JsonSerializer.Serialize(value, MapDocument.JsonOptions));
        preferences = value;
        if (music != null)
        {
            LegacyMusic.SetSoundFont(value.UseTimGm);
            LegacyMusic.SetEnabled(value.Music);
        }
        keyboard = GameKeyboard.Bindings(value.Keys);
    }

    private void Settings()
    {
        using var update = Begin("设置");
        int[] scales = [1, 2, 4];
        var fields = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2, RowCount = 4, BackColor = Color.Transparent };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var zoom = AddOption(0, "默认画面倍率", scales.Select(value => (object)(value + "×")), Array.IndexOf(scales, preferences.Zoom));
        var difficulty = AddOption(1, "AI 难度", ["简单", "普通", "困难"], preferences.Difficulty);
        var soundFont = AddOption(2, "MIDI 音色", ["Windows GM", "TimGM6mb"], preferences.UseTimGm ? 1 : 0);
        var toggle = new CheckBox { Text = "背景音乐", Checked = preferences.Music, AutoSize = true, BackColor = Color.Transparent };
        fields.Controls.Add(toggle, 1, 3);
        toggle.CheckedChanged += (_, _) => SavePreferences(preferences with { Music = toggle.Checked });
        soundFont.SelectedIndexChanged += (_, _) => SavePreferences(preferences with { UseTimGm = soundFont.SelectedIndex == 1 });
        page.Controls.Add(fields);

        ComboBox AddOption(int row, string label, IEnumerable<object> choices, int selected)
        {
            fields.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 0, 10, 0), BackColor = Color.Transparent }, 0, row);
            var input = Choice(choices, selected, fields);
            input.ForeColor = SystemColors.WindowText;
            input.Dock = DockStyle.Fill;
            fields.SetCellPosition(input, new TableLayoutPanelCellPosition(1, row));
            void ResizeInput() => input.MinimumSize = new Size(input.Items.Cast<object>()
                .Max(item => TextRenderer.MeasureText(item.ToString(), input.Font).Width) + SystemInformation.VerticalScrollBarWidth + 16, 0);
            input.FontChanged += (_, _) => ResizeInput();
            ResizeInput();
            return input;
        }
        Add("保存设置", () => SavePreferences(preferences with { Zoom = scales[zoom.SelectedIndex], Difficulty = difficulty.SelectedIndex }));
        Add("键位设置", () =>
        {
            using var dialog = new KeyBindingsForm(preferences.Keys) { Font = Font };
            if (GameKeyboard.ShowDialog(dialog, this, keyboard) == DialogResult.OK)
                SavePreferences(preferences with { Zoom = scales[zoom.SelectedIndex], Difficulty = difficulty.SelectedIndex, Keys = dialog.Bindings });
        });
        Add("恢复默认设置", () => { SavePreferences(new()); Settings(); });
        Add("导入设置", () =>
        {
            using var dialog = new OpenFileDialog { Filter = "配置 JSON|*.json" };
            if (dialog.ShowDialog(this) == DialogResult.OK) { SavePreferences(ReadPreferences(dialog.FileName)); Settings(); }
        });
        Add("导出设置", () =>
        {
            using var dialog = new SaveFileDialog { Filter = "配置 JSON|*.json", FileName = "settings.json", InitialDirectory = Path.GetDirectoryName(settingsPath) };
            if (dialog.ShowDialog(this) == DialogResult.OK) AtomicFile.Write(dialog.FileName, JsonSerializer.Serialize(preferences, MapDocument.JsonOptions));
        });
        Add("安装示例内容包", () =>
        {
            string destination = Path.Combine(Packs, "terrain-lab");
            if (Directory.Exists(destination)) { MessageBox.Show(this, "示例内容包已存在"); return; }
            Directory.CreateDirectory(destination);
            foreach (string name in new[] { "map.json", "pack.json" }) File.Copy(Path.Combine(project, "examples", "terrain-lab", name), Path.Combine(destination, name));
            MessageBox.Show(this, "示例内容包已安装");
        });
        Add("返回", Home);
    }
}

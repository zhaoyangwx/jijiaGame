using Jijia.Core;
using System.Text.Json;

namespace Jijia.Desktop;

public sealed class MainForm : GameWindow
{
    private readonly string project, userData;
    private readonly TileLibrary tiles;
    private readonly MapCanvas canvas;
    private readonly TilePalette palette;
    private readonly ComboBox maps = new() { Width = 225, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox layer = new() { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox tool = new() { Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label status = new() { Dock = DockStyle.Bottom, Height = 32, Padding = new Padding(12, 7, 0, 0), BackColor = Color.FromArgb(32, 42, 53), ForeColor = Color.White };
    private readonly Label summary = new() { Dock = DockStyle.Top, Height = 100, Padding = new Padding(8), ForeColor = Color.White };
    private readonly Label tileLabel = new() { AutoSize = true, ForeColor = Color.White, Padding = new Padding(4, 7, 0, 0), Text = "图块 4" };
    private readonly PropertyGrid properties = new() { Dock = DockStyle.Fill, HelpVisible = false, ToolbarVisible = false };
    private readonly TextBox log = new() { Multiline = true, ReadOnly = true, Dock = DockStyle.Bottom, Height = 98, ScrollBars = ScrollBars.Vertical, BackColor = Color.FromArgb(25, 34, 43), ForeColor = Color.FromArgb(160, 195, 216) };
    private readonly Button mode = new() { Text = "测试当前地图", AutoSize = true };
    private readonly CheckBox grid = new() { Text = "网格", Checked = true, AutoSize = true, ForeColor = Color.White };
    private ContentRegistry content;
    private readonly ScenarioDefinition[] mapEntries;
    private MapHistory history = new();
    private bool mapDirty, battleDirty, strokeCaptured, changing;
    private int currentMapIndex;
    private string? mapPath;
    private string? currentScenario;
    private Unit? draft;
    private readonly bool smoke;
    private readonly LegacyCatalog catalog;
    private readonly ComboBox terrainChoice = new() { Width = 245, DropDownWidth = 480, DropDownStyle = ComboBoxStyle.DropDownList };
    public MainForm(string project, bool smoke)
    {
        this.project = project; this.smoke = smoke; userData = Path.Combine(project, "user-data");
        Directory.CreateDirectory(userData);
        AutoScaleDimensions = new SizeF(96, 96); AutoScaleMode = AutoScaleMode.Dpi;
        Text = "装甲 · 地图编辑器"; Width = 1340; Height = 920; MinimumSize = new Size(850, 560);
        StartPosition = FormStartPosition.CenterScreen; WindowState = FormWindowState.Maximized; Font = new Font("Microsoft YaHei UI", 9);
        BackColor = Color.FromArgb(32, 42, 53); KeyPreview = true;
        content = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(userData, "packs"));
        tiles = new TileLibrary(content.ContentDirectory, content);
        catalog = JsonSerializer.Deserialize<LegacyCatalog>(File.ReadAllText(Path.Combine(project, "content", "catalog.json")))!;
        mapEntries = content.Scenarios.Values.ToArray();
        currentScenario = mapEntries[0].Id;
        var initial = content.Maps[mapEntries[0].Map].Clone();
        canvas = new(initial, tiles) { Grid = grid.Checked }; palette = new(initial, tiles);
        var sidebar = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10), BackColor = Color.FromArgb(37, 48, 59) };
        var workspace = new SplitContainer { Dock = DockStyle.Fill, Width = 1300, SplitterDistance = 960, Panel1MinSize = 200,
            Panel2MinSize = 170, FixedPanel = FixedPanel.Panel2 };
        workspace.Panel1.Controls.Add(canvas);
        workspace.Panel2.Controls.Add(sidebar);
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var paintTab = new TabPage("地图素材"); var dataTab = new TabPage("单位数据");
        var palettePanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = BackColor };
        palettePanel.Controls.Add(palette); paintTab.Controls.Add(palettePanel);
        var layerVisibility = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        for (int index = 0; index < 3; index++)
        {
            int selectedLayer = index;
            var visible = new CheckBox { Text = $"显示 {index + 1} 层", Checked = true, AutoSize = true };
            visible.CheckedChanged += (_, _) =>
            {
                canvas.LayerVisibility[selectedLayer] = visible.Checked;
                canvas.Invalidate();
            };
            layerVisibility.Controls.Add(visible);
        }
        var objectsOnly = new CheckBox { Text = "油桶／箱子图块", AutoSize = true };
        objectsOnly.CheckedChanged += (_, _) =>
        {
            palette.ObjectsOnly = objectsOnly.Checked;
            if (objectsOnly.Checked) layer.SelectedIndex = 1;
            palette.RefreshSize();
        };
        layerVisibility.Controls.Add(objectsOnly);
        var drops = new Button { Text = "编辑场景掉落", AutoSize = true };
        drops.Click += (_, _) => Safe(EditMapDrops);
        var showDrops = new CheckBox { Text = "标记掉落", AutoSize = true };
        showDrops.CheckedChanged += (_, _) => canvas.Invalidate();
        layerVisibility.Controls.Add(drops);
        layerVisibility.Controls.Add(showDrops);
        var dropIcon = new Bitmap(content.ResolveAsset("primary", "flicon.png"));
        Disposed += (_, _) => dropIcon.Dispose();
        canvas.DrawAboveForeground += graphics =>
        {
            if (!showDrops.Checked || canvas.Battle != null || currentScenario == null) return;
            int size = Math.Max(1, (int)Math.Round(canvas.Zoom * dropIcon.Width));
            foreach (var pickup in content.Scenarios[currentScenario].Pickups)
            {
                var point = canvas.CellCenter(pickup.X, pickup.Y);
                LegacyBattleArt.Draw(graphics, dropIcon, new(point.X - size / 2, point.Y - size / 2, size, size));
            }
        };
        paintTab.Controls.Add(layerVisibility);
        var apply = new Button { Text = "应用单位数值（仅扩展演练）", Dock = DockStyle.Bottom, Height = 36 };
        apply.Click += (_, _) => Safe(ApplyUnit);
        dataTab.Controls.Add(properties); dataTab.Controls.Add(apply); tabs.TabPages.Add(paintTab); tabs.TabPages.Add(dataTab);
        sidebar.Controls.Add(tabs); sidebar.Controls.Add(summary);
        var commands = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(8, 4, 0, 4), WrapContents = true };
        commands.Controls.Add(maps);
        Button Add(string title, Action action) { var b = new Button { Text = title, AutoSize = true, Height = 29 }; b.Click += (_, _) => Safe(action); commands.Controls.Add(b); return b; }
        Add("新建", NewMap); Add("打开", OpenMap); Add("保存地图", SaveMap); Add("撤销", Undo); Add("重做", Redo);
        commands.Controls.Add(mode); mode.Click += (_, _) => Safe(TestCurrentMap);
        Add("地图设置", EditMapSettings);
        Add("应用到游戏", ApplyMapOverride);
        var sandboxActions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 38 };
        foreach (var (label, action) in new (string, Action)[] { ("结束回合", EndTurn), ("保存演练", SaveBattle), ("读取演练", LoadBattle) })
        {
            var button = new Button { Text = label, AutoSize = true };
            button.Click += (_, _) => Safe(action);
            sandboxActions.Controls.Add(button);
        }
        dataTab.Controls.Add(sandboxActions);
        var tools = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(8, 2, 0, 4), WrapContents = true };
        layer.Items.AddRange(["第 1 层 · 地表", "第 2 层 · 叠加", "第 3 层 · 叠加", "第 4 层 · 地形"]); layer.SelectedIndex = 0;
        tool.Items.AddRange(["画笔", "填充", "擦除", "阻挡", "地形笔刷", "地形填充", "吸管"]); tool.SelectedIndex = 0;
        tools.Controls.Add(layer); tools.Controls.Add(tool); tools.Controls.Add(tileLabel);
        terrainChoice.Items.AddRange(catalog.Terrains.Select(t => (object)$"{t.Name} [{t.Id}] · 防御 {t.Defense} · 回避 {t.Evasion} · 恢复 {t.HpPercent}% · 6 类移动代价 {string.Join('/', t.Values.Skip(3).Select(cost => cost >= 99 ? "禁" : cost.ToString()))}").ToArray()); terrainChoice.SelectedIndex = 0;
        terrainChoice.DropDown += (_, _) => terrainChoice.DropDownWidth = terrainChoice.Items.Cast<string>()
            .Max(label => TextRenderer.MeasureText(label, terrainChoice.Font).Width) + SystemInformation.VerticalScrollBarWidth + 12;
        tools.Controls.Add(terrainChoice);
        var movementChoice = new ComboBox { Width = 175, DropDownStyle = ComboBoxStyle.DropDownList };
        movementChoice.Items.AddRange(Enumerable.Range(0, 6).Select(i => (object)$"移动 {i} · {catalog.Machines.FirstOrDefault(m => m.MovementType == i)?.Name ?? "自定义"}").ToArray()); movementChoice.SelectedIndex = 1;
        movementChoice.SelectedIndexChanged += (_, _) => { canvas.MovementTypeForPreview = movementChoice.SelectedIndex; canvas.Invalidate(); }; tools.Controls.Add(movementChoice);
        grid.CheckedChanged += (_, _) => { canvas.Grid = grid.Checked; canvas.Invalidate(); }; tools.Controls.Add(grid);
        var information = new CheckBox { Text = "显示地形文字", AutoSize = true, ForeColor = Color.White };
        information.CheckedChanged += (_, _) => { canvas.Information = information.Checked; canvas.Invalidate(); }; tools.Controls.Add(information);
        var fit = new Button { Text = "适应窗口", AutoSize = true }; fit.Click += (_, _) => canvas.Fit(); tools.Controls.Add(fit);
        foreach (int scale in new[] { 1, 2, 4 })
        {
            var scaleButton = new Button { Text = scale + "×", AutoSize = true }; scaleButton.Click += (_, _) => canvas.SetScale(scale); tools.Controls.Add(scaleButton);
        }
        tools.Controls.Add(new Label { Text = "最近邻 · 中键拖动 · 右键擦除", AutoSize = true, ForeColor = Color.Silver, Padding = new Padding(8, 6, 0, 0) });
        Controls.Add(workspace); Controls.Add(log); Controls.Add(status); Controls.Add(tools); Controls.Add(commands);
        summary.Height = Font.Height * 5 + 16; log.Height = Font.Height * 2 + 12; status.Height = Font.Height + 16;
        layer.Width = TextRenderer.MeasureText("第 4 层 · 地形", Font).Width + 35;
        tool.Width = TextRenderer.MeasureText("地形填充", Font).Width + 55;
        foreach (var strip in new[] { commands, tools }) foreach (var button in strip.Controls.OfType<Button>())
        {
            button.BackColor = Color.FromArgb(55, 74, 89); button.ForeColor = Color.White; button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(87, 112, 132); button.Padding = new Padding(3, 2, 3, 2);
        }
        layer.SelectedIndexChanged += (_, _) =>
        {
            bool editingTerrain = layer.SelectedIndex == 3;
            if (layer.SelectedIndex != 1) objectsOnly.Checked = false;
            palette.Visible = !editingTerrain; tileLabel.Visible = !editingTerrain;
            if (!editingTerrain) { palette.Layer = layer.SelectedIndex; palette.SelectTile(0); palette.RefreshSize(); }
            information.Checked = editingTerrain;
            if (editingTerrain && tool.SelectedIndex < 3) tool.SelectedIndex = 4;
            if (!editingTerrain && tool.SelectedIndex is 4 or 5) tool.SelectedIndex = 0;
        };
        palette.Chosen += i => tileLabel.Text = "图块 " + i;
        canvas.StrokeStart += () => strokeCaptured = false;
        canvas.CellAction += (x, y, button) => Safe(() => CellAction(x, y, button));
        canvas.Hover += (x, y) => RefreshHover(x, y);
        maps.Width = 280;
        maps.Items.AddRange(mapEntries.Select(scene => (object)$"{scene.Id.Split(':')[^1]} · {scene.CampaignName ?? scene.Name}").ToArray());
        maps.SelectedIndex = 0;
        maps.SelectedIndexChanged += (_, _) => Safe(() =>
        {
            if (changing || maps.SelectedIndex < 0) return;
            if (!CanLeave()) { changing = true; maps.SelectedIndex = currentMapIndex; changing = false; return; }
            currentMapIndex = maps.SelectedIndex;
            SelectMap(mapEntries[currentMapIndex]);
        });
        KeyDown += (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.S) { e.SuppressKeyPress = true; Safe(() => { if (canvas.Battle == null) SaveMap(); else SaveBattle(); }); }
            if (e.Control && e.KeyCode == Keys.Z && !properties.ContainsFocus) { e.SuppressKeyPress = true; Undo(); }
            if (e.Control && e.KeyCode == Keys.Y && !properties.ContainsFocus) { e.SuppressKeyPress = true; Redo(); }
            if (e.KeyCode == Keys.F2) { e.SuppressKeyPress = true; canvas.SetScale(2); UpdateSummary(); }
            if (e.KeyCode == Keys.F4 && !e.Alt) { e.SuppressKeyPress = true; canvas.SetScale(4); UpdateSummary(); }
            if (e.KeyCode == Keys.F5) { e.SuppressKeyPress = true; Safe(TestCurrentMap); }
            if (e.KeyCode == Keys.Escape) { canvas.Selected = null; properties.SelectedObject = null; canvas.Invalidate(); }
        };
        FormClosing += (_, e) => { if (!this.smoke && !CanLeave()) e.Cancel = true; };
        FormClosed += (_, _) => { tiles.Dispose(); };
        Shown += (_, _) => { palette.RefreshSize(); canvas.Fit(); UpdateSummary(); if (this.smoke) BeginInvoke(() => Safe(Smoke)); };
        WriteLog("左键编辑，右键擦除，中键拖动。按 F5 测试当前地图。");
    }
    private void Safe(Action action) { try { action(); } catch (Exception ex) { WriteLog("操作失败：" + ex.Message); if (!smoke) MessageBox.Show(this, ex.Message, "无法完成操作"); else { Environment.ExitCode = 1; Close(); } } }
    private void WriteLog(string text) { log.AppendText(text + Environment.NewLine); UpdateSummary(); }
    private void UpdateSummary()
    {
        var b = canvas.Battle;
        summary.Text = b == null ? $"地图编辑\n{canvas.Map.Name}\n{canvas.Map.Width} × {canvas.Map.Height} · {canvas.Map.TileSize}px · {canvas.Map.Atlas}\n阻挡独立编辑；事件尾部保留。" :
            $"扩展规则演练（双人轮流操作）\n第 {b.Round} 轮 · {(b.Team == 0 ? "蓝" : "红")}队行动\n{(canvas.Selected == null ? "点击本方单位，再点击蓝格移动或敌人攻击" : $"{canvas.Selected.Name}  HP {canvas.Selected.Hp}/{canvas.Selected.MaxHp}\n移动 {canvas.Selected.Move} · 射程 {canvas.Selected.Range}")}";
        mode.Text = b == null ? "测试当前地图" : "返回编辑";
        grid.Enabled = b == null;
    }
    private bool ConfirmSave(bool dirty, string label, Func<bool> save)
    {
        if (!dirty) return true;
        var answer = MessageBox.Show(this, label + "有未保存修改。是否保存？", "未保存修改", MessageBoxButtons.YesNoCancel);
        return answer == DialogResult.No || (answer == DialogResult.Yes && save());
    }
    private bool CanLeave() => ConfirmSave(battleDirty, "演练", SaveBattleFile) && ConfirmSave(mapDirty, "地图", SaveMapFile);
    private void SetMap(MapDocument map, string? path)
    {
        if (map.Atlas == "original" && map.Terrain.Source == "authored-flat") map.Terrain = TerrainRules.From(catalog);
        canvas.Map = map; canvas.Battle = null; canvas.Selected = null; canvas.Fit(); palette.Map = map; palette.RefreshSize();
        history = new(); mapPath = path; mapDirty = false; battleDirty = false; properties.SelectedObject = null; UpdateSummary();
    }

    private void SelectMap(ScenarioDefinition scene)
    {
        currentScenario = scene.Id;
        SetMap(content.Maps[scene.Map].Clone(), null);
    }

    private void RefreshHover(int x, int y)
    {
        var map = canvas.Map;
        string detail = "地图外";
        if (map.Contains(x, y))
        {
            int index = map.Index(x, y);
            int tileId = map.Layers[1][index];
            var overlay = map.Terrain.Tiles.FirstOrDefault(tile => tile.Id == tileId);
            var surface = overlay?.Surface == 1 ? overlay : map.Terrain.Tiles.FirstOrDefault(tile => tile.Id == map.Layers[0][index]);
            string destructible = surface?.Destroyed?[0] switch { 1 => " · 物资箱", 2 => " · 油桶", _ => "" };
            int pickups = currentScenario == null ? 0 : content.Scenarios[currentScenario].Pickups.Count(p => p.X == x && p.Y == y);
            detail = $"{map.Terrain.At(map, x, y)?.Name ?? "未配置地形"} · 移动代价 {map.Terrain.Cost(map, x, y, canvas.Selected?.MovementType ?? canvas.MovementTypeForPreview)}" +
                destructible + (pickups > 0 ? $" · 场景掉落 {pickups}" : "");
        }
        status.Text = $"{map.Name} · ({x}, {y}) · {canvas.Zoom:P0} · {detail}" + (mapDirty ? " · 未保存" : "");
    }

    private void EditMapSettings()
    {
        if (canvas.Battle != null) return;
        var map = canvas.Map;
        using var dialog = new GameWindow { Text = "地图设置", ClientSize = new(390, 180), StartPosition = FormStartPosition.CenterParent };
        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
        var name = new TextBox { Text = map.Name, Dock = DockStyle.Fill };
        var width = new NumericUpDown { Minimum = 1, Maximum = 256, Value = map.Width };
        var height = new NumericUpDown { Minimum = 1, Maximum = 256, Value = map.Height };
        width.Enabled = height.Enabled = currentScenario == null;
        fields.Controls.Add(new Label { Text = "地图名称", AutoSize = true }, 0, 0); fields.Controls.Add(name, 1, 0);
        fields.Controls.Add(new Label { Text = "宽度", AutoSize = true }, 0, 1); fields.Controls.Add(width, 1, 1);
        fields.Controls.Add(new Label { Text = "高度", AutoSize = true }, 0, 2); fields.Controls.Add(height, 1, 2);
        var confirm = new Button { Text = "应用", Dock = DockStyle.Bottom, DialogResult = DialogResult.OK };
        dialog.Controls.Add(fields); dialog.Controls.Add(confirm); dialog.AcceptButton = confirm;
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        string label = name.Text.Trim();
        if (label.Length == 0) throw new InvalidDataException("请输入地图名称。");
        int w = (int)width.Value, h = (int)height.Value;
        if (label == map.Name && w == map.Width && h == map.Height) return;
        history.Capture(map);
        if (w != map.Width || h != map.Height)
        {
            var resized = MapDocument.Create(w, h, map.Atlas);
            var terrain = map.Terrain;
            resized.AssetVersion = map.AssetVersion;
            resized.TransparentColor = map.TransparentColor;
            resized.Terrain = new() { Source = terrain.Source, Tiles = terrain.Tiles, Types = terrain.Types };
            for (int y = 0; y < Math.Min(h, map.Height); y++)
            for (int x = 0; x < Math.Min(w, map.Width); x++)
            {
                int source = map.Index(x, y), target = resized.Index(x, y);
                for (int l = 0; l < 4; l++) resized.Layers[l][target] = map.Layers[l][source];
                resized.Blocked[target] = map.Blocked[source];
                if (terrain.Overrides.TryGetValue(source, out int id)) resized.Terrain.Overrides[target] = id;
            }
            canvas.Map = palette.Map = map = resized;
            canvas.Fit();
        }
        map.Name = label;
        mapDirty = true;
        canvas.Invalidate();
        UpdateSummary();
    }

    private void SetIndependentMap(MapDocument map, string? path)
    {
        currentScenario = null;
        changing = true;
        maps.SelectedIndex = -1;
        currentMapIndex = -1;
        changing = false;
        SetMap(map, path);
    }

    private ContentRegistry? CurrentMapPreview()
    {
        if (currentScenario == null) return null;
        var scene = content.Scenarios[currentScenario];
        if (!scene.Ready && scene.CampaignSpawns == null && scene.PracticeOrigin == null) return null;
        return ContentRegistry.Load(content.ContentDirectory, Path.Combine(userData, "packs"),
            previewMap: scene.Map, preview: canvas.Map);
    }

    private void TestCurrentMap()
    {
        if (canvas.Battle != null || CurrentMapPreview() is not { } preview) { ToggleMode(); return; }
        using var game = new TacticalForm(project, scenarioId: currentScenario, previewContent: preview);
        game.ShowDialog(this);
    }

    private void ApplyMapOverride()
    {
        if (canvas.Battle != null || currentScenario == null || !currentScenario.StartsWith("original:", StringComparison.Ordinal))
            throw new InvalidOperationException("请选中原版场景后应用。独立地图可保存为 JSON。");
        var packs = Path.Combine(userData, "packs");
        var scene = content.Scenarios[currentScenario];
        _ = ContentRegistry.Load(content.ContentDirectory, packs, previewMap: scene.Map, preview: canvas.Map);
        string path = Path.Combine(ContentRegistry.MapOverridesDirectory(packs), Path.GetFileName(scene.Map));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        canvas.Map.Save(path);
        content = ContentRegistry.Load(content.ContentDirectory, packs);
        mapDirty = false;
        WriteLog("地图已应用，新对局和剧情出击将加载此版本。");
    }

    private void EditMapDrops()
    {
        if (canvas.Battle != null || currentScenario == null)
            throw new InvalidOperationException("请先选择一个绑定场景的地图。");
        string packs = Path.Combine(userData, "packs");
        string? path = null;
        if (!currentScenario.StartsWith("original:", StringComparison.Ordinal))
        {
            string packId = currentScenario.Split(':')[0];
            path = Directory.GetFiles(packs, "pack.json", SearchOption.AllDirectories).First(file =>
                JsonSerializer.Deserialize<ContentPack>(File.ReadAllBytes(file))?.Id == packId);
        }
        using var editor = new PackEditor(project, path, "场景编辑器", currentScenario, "地图掉落");
        editor.ShowDialog(this);
        content = ContentRegistry.Load(content.ContentDirectory, packs);
        canvas.Invalidate();
    }
    private void OpenMap()
    {
        if (!CanLeave()) return;
        using var d = new OpenFileDialog { Filter = "地图 JSON / demo XML|*.json;*.xml", InitialDirectory = userData };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        string full = Path.GetFullPath(d.FileName);
        string originalMaps = Path.Combine(content.ContentDirectory, "maps") + Path.DirectorySeparatorChar;
        var scene = full.StartsWith(originalMaps, StringComparison.OrdinalIgnoreCase) ?
            mapEntries.FirstOrDefault(entry => entry.Map == "original:map:maps/" + Path.GetFileName(full)) : null;
        if (scene != null)
        {
            changing = true;
            maps.SelectedIndex = currentMapIndex = Array.IndexOf(mapEntries, scene);
            changing = false;
            SelectMap(scene);
            return;
        }
        bool writable = Path.GetExtension(full).Equals(".json", StringComparison.OrdinalIgnoreCase) &&
            !full.StartsWith(content.ContentDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        SetIndependentMap(MapDocument.Load(full), writable ? full : null);
    }
    private string? PickSave(string title, string fileName)
    {
        using var d = new SaveFileDialog { Title = title, Filter = "JSON 文件|*.json", InitialDirectory = userData, FileName = fileName, AddExtension = true };
        if (d.ShowDialog(this) != DialogResult.OK) return null;
        string p = Path.GetFullPath(d.FileName);
        // Content is reproducible import output. Edits belong in user-data or a user-chosen file.
        string content = Path.GetFullPath(Path.Combine(project, "content")) + Path.DirectorySeparatorChar;
        if (p.StartsWith(content, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("请保存到 user-data，导入资源目录不能保存用户编辑。");
        return p;
    }
    private bool SaveMapFile()
    {
        string? path = mapPath ?? PickSave("保存地图", "map.json"); if (path == null) return false;
        canvas.Map.Save(path); mapPath = path; mapDirty = false; WriteLog("地图已保存：" + path); return true;
    }
    private void SaveMap() { SaveMapFile(); }
    private void NewMap()
    {
        if (!CanLeave()) return;
        using var d = new GameWindow { Text = "新建地图", Size = new Size(310, 190), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
        var w = new NumericUpDown { Minimum = 2, Maximum = 256, Value = 24, Location = new Point(90, 20) };
        var h = new NumericUpDown { Minimum = 2, Maximum = 256, Value = 20, Location = new Point(90, 55) };
        var ok = new Button { Text = "创建", DialogResult = DialogResult.OK, Location = new Point(90, 95) };
        d.Controls.AddRange([new Label { Text = "宽度", Location = new Point(20, 23) }, new Label { Text = "高度", Location = new Point(20, 58) }, w, h, ok]); d.AcceptButton = ok;
        if (d.ShowDialog(this) == DialogResult.OK) { SetIndependentMap(MapDocument.Create((int)w.Value, (int)h.Value, "original"), null); mapDirty = true; }
    }
    private void Undo() { if (canvas.Battle != null || !history.CanUndo) return; canvas.Map = history.Undo(canvas.Map); palette.Map = canvas.Map; mapDirty = true; canvas.Invalidate(); UpdateSummary(); }
    private void Redo() { if (canvas.Battle != null || !history.CanRedo) return; canvas.Map = history.Redo(canvas.Map); palette.Map = canvas.Map; mapDirty = true; canvas.Invalidate(); UpdateSummary(); }
    private void CellAction(int x, int y, MouseButtons button)
    {
        if (canvas.Battle is Battle battle)
        {
            var target = battle.At(x, y);
            if (button == MouseButtons.Right) { canvas.Selected = null; properties.SelectedObject = null; }
            else if (target != null && target.Team == battle.Team) SelectUnit(target);
            else if (canvas.Selected is Unit selected)
            {
                WriteLog(target == null ? battle.MoveTo(selected, x, y) : battle.Fire(selected, target)); battleDirty = true; SelectUnit(selected);
            }
            canvas.Invalidate(); UpdateSummary(); return;
        }
        if (button != MouseButtons.Left && button != MouseButtons.Right) return;
        var m = canvas.Map; int i = m.Index(x, y), l = layer.SelectedIndex;
        if (tool.SelectedIndex == 6)
        {
            if (l == 3)
            {
                int id = m.Terrain.At(m, x, y)?.Id ?? -1;
                int index = catalog.Terrains.FindIndex(t => t.Id == id);
                if (index >= 0) terrainChoice.SelectedIndex = index;
            }
            else if (m.Layers[l][i] >= 0) palette.SelectTile(m.Layers[l][i]);
            return;
        }
        if (tool.SelectedIndex is 4 or 5 || l == 3 && tool.SelectedIndex != 3)
        {
            Capture(); m.Terrain.Types = catalog.Terrains;
            void Assign(int index) { if (button == MouseButtons.Right || tool.SelectedIndex == 2) m.Terrain.Overrides.Remove(index); else m.Terrain.Overrides[index] = catalog.Terrains[terrainChoice.SelectedIndex].Id; }
            if (tool.SelectedIndex is not (1 or 5)) Assign(i);
            else
            {
                var q = new Queue<int>(); var seen = new HashSet<int>(); var region = new List<int>(); int? old = TerrainKey(i); q.Enqueue(i);
                while (q.Count > 0)
                {
                    int cell = q.Dequeue(); if (!seen.Add(cell) || TerrainKey(cell) != old) continue; region.Add(cell);
                    int xx = cell % m.Width, yy = cell / m.Width;
                    foreach (var p in new[] { (xx - 1, yy), (xx + 1, yy), (xx, yy - 1), (xx, yy + 1) }) if (m.Contains(p.Item1, p.Item2)) q.Enqueue(m.Index(p.Item1, p.Item2));
                }
                foreach (int cell in region) Assign(cell);
                int? TerrainKey(int cell) => l == 3 ? m.Terrain.At(m, cell % m.Width, cell / m.Width)?.Id : m.Layers[l][cell];
            }
        }
        else if (tool.SelectedIndex == 3)
        {
            bool value = button == MouseButtons.Left; if (m.Blocked[i] == value) return;
            Capture(); m.Blocked[i] = value;
        }
        else
        {
            int value = button == MouseButtons.Right || tool.SelectedIndex == 2 ? -1 : palette.Selected;
            if (value >= tiles.Count(m.Atlas, l == 3) || m.Layers[l][i] == value) return;
            Capture();
            if (tool.SelectedIndex == 1) MapHistory.Flood(m, l, x, y, value); else m.Layers[l][i] = value;
        }
        mapDirty = true; canvas.Invalidate();
        RefreshHover(x, y);
        void Capture() { if (!strokeCaptured) { history.Capture(m); strokeCaptured = true; } }
    }
    private void ToggleMode()
    {
        if (canvas.Battle == null) { canvas.Battle = Battle.Create(canvas.Map); battleDirty = false; WriteLog("进入双人轮流演练：移动后仍可攻击；每单位每回合各一次。此规则不代表原版。 "); }
        else
        {
            if (!ConfirmSave(battleDirty, "演练", SaveBattleFile)) return;
            canvas.Battle = null; canvas.Selected = null; properties.SelectedObject = null; battleDirty = false;
        }
        canvas.Invalidate(); UpdateSummary();
    }
    private void SelectUnit(Unit unit)
    {
        canvas.Selected = unit; draft = JsonSerializer.Deserialize<Unit>(JsonSerializer.Serialize(unit))!; properties.SelectedObject = draft; UpdateSummary();
    }
    private void ApplyUnit()
    {
        if (canvas.Battle is not Battle b || canvas.Selected is not Unit selected || draft == null) return;
        properties.Refresh(); int i = b.Units.IndexOf(selected); b.Units[i] = draft;
        try { b.Validate(); } catch { b.Units[i] = selected; throw; }
        SelectUnit(draft); battleDirty = true; canvas.Invalidate(); WriteLog("单位数值已应用。原始游戏数据未修改。");
    }
    private void EndTurn() { if (canvas.Battle == null) return; canvas.Battle.EndTurn(); canvas.Selected = null; properties.SelectedObject = null; battleDirty = true; canvas.Invalidate(); WriteLog("切换行动队伍。"); }
    private bool SaveBattleFile()
    {
        if (canvas.Battle == null) return true;
        string? path = PickSave("保存扩展演练", "battle.json"); if (path == null) return false;
        canvas.Battle.Save(path); battleDirty = false; WriteLog("演练存档已保存：" + path); return true;
    }
    private void SaveBattle() { SaveBattleFile(); }
    private void LoadBattle()
    {
        if (!CanLeave()) return;
        using var d = new OpenFileDialog { Filter = "扩展演练 JSON|*.json", InitialDirectory = userData };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        var b = Battle.Load(d.FileName); SetIndependentMap(b.Map.Clone(), null); canvas.Battle = b;
        palette.Map = canvas.Map; canvas.Fit(); WriteLog("演练存档已加载。");
    }
    private void Smoke()
    {
        string output = Path.Combine(project, "outputs"); Directory.CreateDirectory(output);
        // Verify nearest-neighbor drawing at both requested integer scales against 1x pixel colors.
        var sampleMap = canvas.Map;
        using (var source = new Bitmap(24, 24))
        {
            using (var g = Graphics.FromImage(source)) tiles.Draw(g, sampleMap, 0, new Rectangle(0, 0, 24, 24), 0);
            foreach (int scale in new[] { 2, 4 })
            {
                using var enlarged = new Bitmap(24 * scale, 24 * scale);
                using (var g = Graphics.FromImage(enlarged))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                    tiles.Draw(g, sampleMap, 0, new Rectangle(0, 0, enlarged.Width, enlarged.Height), 0);
                }
                for (int y = 0; y < enlarged.Height; y++) for (int x = 0; x < enlarged.Width; x++)
                    if (enlarged.GetPixel(x, y).ToArgb() != source.GetPixel(x / scale, y / scale).ToArgb())
                        throw new Exception($"Nearest neighbor {scale}x pixel mismatch at {x},{y}");
            }
        }
        foreach (var scene in mapEntries) { SelectMap(scene); using var image = new Bitmap(canvas.Width, canvas.Height); canvas.DrawToBitmap(image, canvas.ClientRectangle); }
        SelectMap(mapEntries[0]);
        if (!canvas.DisplaysGrid) throw new InvalidOperationException("编辑网格默认未显示。");
        grid.Checked = false;
        if (canvas.DisplaysGrid) throw new InvalidOperationException("关闭编辑网格无效。");
        grid.Checked = true;
        var before = canvas.Map.Layers[0][0]; palette.Selected = before == 4 ? 5 : 4; strokeCaptured = false;
        CellAction(0, 0, MouseButtons.Left); Undo(); if (canvas.Map.Layers[0][0] != before) throw new Exception("UI undo failed"); Redo(); Undo();
        layer.SelectedIndex = 3;
        terrainChoice.SelectedIndex = 6;
        strokeCaptured = false;
        CellAction(0, 0, MouseButtons.Left);
        if (!canvas.Information || canvas.Map.Terrain.At(canvas.Map, 0, 0)?.Id != 6 || !terrainChoice.Text.Contains("恢复 10%"))
            throw new InvalidOperationException("第 4 层没有显示或编辑实际地形。");
        using (var image = new Bitmap(Width, Height)) { DrawToBitmap(image, new Rectangle(0, 0, Width, Height)); image.Save(Path.Combine(output, "map-terrain.png")); }
        Undo();
        layer.SelectedIndex = 0;
        tool.SelectedIndex = 0;
        canvas.Fit(); using (var image = new Bitmap(Width, Height)) { DrawToBitmap(image, new Rectangle(0, 0, Width, Height)); image.Save(Path.Combine(output, "map-workbench.png")); }
        canvas.SetScale(2); if (canvas.Zoom != 2) throw new Exception("2x zoom failed");
        using (var image = new Bitmap(Width, Height)) { DrawToBitmap(image, new Rectangle(0, 0, Width, Height)); image.Save(Path.Combine(output, "map-2x.png")); }
        canvas.SetScale(4); if (canvas.Zoom != 4) throw new Exception("4x zoom failed");
        using (var image = new Bitmap(Width, Height)) { DrawToBitmap(image, new Rectangle(0, 0, Width, Height)); image.Save(Path.Combine(output, "map-4x.png")); }
        canvas.Fit(); ToggleMode(); SelectUnit(canvas.Battle!.Units[0]); canvas.Invalidate();
        if (canvas.DisplaysGrid || grid.Enabled) throw new InvalidOperationException("演练不应显示或启用网格。");
        using (var image = new Bitmap(Width, Height)) { DrawToBitmap(image, new Rectangle(0, 0, Width, Height)); image.Save(Path.Combine(output, "battle-sandbox.png")); }
        ToggleMode();
        if (!canvas.DisplaysGrid || !grid.Enabled) throw new InvalidOperationException("返回编辑器后应恢复网格设置。");
        SelectMap(content.Scenarios["original:m1"]);
        canvas.Map.Blocked[0] = !canvas.Map.Blocked[0];
        var preview = CurrentMapPreview() ?? throw new InvalidOperationException("第二关没有测试场景。");
        var tested = TacticalBattle.Create(preview, currentScenario!, 1, BattleMode.Campaign);
        if (tested.State.Scenario != "original:m1" || tested.State.Map.Blocked[0] != canvas.Map.Blocked[0])
            throw new InvalidOperationException("测试场景没有加载当前关卡和地图草稿。");
        File.WriteAllText(Path.Combine(output, "desktop-smoke.txt"), $"PASS: rendered {mapEntries.Length} scenarios; editor paint/undo/redo; editor-only grid; current scenario preview with unsaved edits; sandbox creation; 2x/4x nearest-neighbor per-pixel checks."); Close();
    }
}

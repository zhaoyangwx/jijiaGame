using System.Text.Json;
using System.Text.Json.Nodes;
using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class PackEditor
{
    internal void VerifyWeaponDrag()
    {
        const System.Reflection.BindingFlags mouseMethods = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        int center = WeaponPattern.MaskRadius;
        foreach (string tab in new[] { "射程格", "作用格" })
        {
            tabs.SelectedTab = tabs.TabPages.Cast<TabPage>().Single(page => page.Text == tab);
            var canvas = tabs.SelectedTab.Controls.OfType<MapCanvas>().Single();
            tabs.SelectedTab.Controls.OfType<FlowLayoutPanel>().SelectMany(panel => panel.Controls.OfType<Button>())
                .Single(button => button.Text == "清空格子").PerformClick();
            var start = canvas.CellCenter(center, center);
            var middle = canvas.CellCenter(center + 4, center + 2);
            var end = canvas.CellCenter(center + 6, center + 3);
            void Drag(MouseButtons button)
            {
                Send("OnMouseDown", start);
                Send("OnMouseMove", middle);
                Send("OnMouseUp", end);
                void Send(string method, Point point) => typeof(MapCanvas).GetMethod(method, mouseMethods)!
                    .Invoke(canvas, [new MouseEventArgs(button, 1, point.X, point.Y, 0)]);
            }
            List<GridOffset> ReadMask()
            {
                var pattern = CollectDraft()["Pattern"]!.Deserialize<WeaponPattern>()!;
                return tab == "射程格" ? pattern.Range : pattern.Area;
            }
            GridOffset[] expected = [new(0, 0), new(1, 0), new(1, 1), new(2, 1), new(3, 1),
                new(3, 2), new(4, 2), new(5, 2), new(5, 3), new(6, 3)];
            Drag(MouseButtons.Left);
            if (!ReadMask().ToHashSet().SetEquals(expected))
                throw new InvalidOperationException(tab + "拖动涂格遗漏了线段经过的格子。");
            Drag(MouseButtons.Right);
            if (ReadMask().Count != 0) throw new InvalidOperationException(tab + "拖动擦除遗漏了格子。");
        }
        OpenRecord(selected!);
    }

    private void AddWeaponMasks(JsonObject document, Action<JsonObject, string, JsonNode?> put)
    {
        var weapon = document.Deserialize<WeaponDefinition>()!;
        var combat = weapon.Combat!;
        var initial = weapon.Pattern ?? new WeaponPattern { UseOriginalRange = true, CanFireAfterMove = combat[9] != 1 };
        var controls = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6), WrapContents = true };
        var areaControls = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6), WrapContents = true };
        CheckBox Toggle(FlowLayoutPanel panel, string label, bool value)
        {
            var check = new CheckBox { Text = label, AutoSize = true, Checked = value };
            check.CheckedChanged += (_, _) => Changed();
            panel.Controls.Add(check);
            return check;
        }
        var useOriginal = Toggle(controls, "沿用原版射程规则", initial.UseOriginalRange);
        var afterMove = Toggle(controls, "可移动后开火", initial.CanFireAfterMove);
        var terrain = Toggle(controls, "地形遮挡", initial.BlockedByTerrain);
        var units = Toggle(controls, "单位遮挡", initial.BlockedByUnits);
        void SyncObstruction() => terrain.Enabled = units.Enabled = !useOriginal.Checked;
        useOriginal.CheckedChanged += (_, _) => SyncObstruction();
        SyncObstruction();
        var rotate = Toggle(areaControls, "随开火方向旋转", initial.RotateArea);
        var friendlyFire = Toggle(areaControls, "可误伤友军", initial.FriendlyFire);
        var splash = new TextBox { Text = initial.SplashDamage, Width = 395 };
        splash.TextChanged += (_, _) => Changed();
        areaControls.Controls.Add(new Label { Text = "溅射表达式", AutoSize = true, Margin = new Padding(6, 6, 0, 0) });
        areaControls.Controls.Add(splash);

        // Pattern movement handling is used only for area/custom patterns. The original flag is retained for plain weapons.
        writers.Add(draft =>
        {
            if (draft["Combat"] is JsonArray values && afterMove.Checked != (combat[9] != 1))
                values[9] = afterMove.Checked ? 0 : 1;
        });

        const int radius = WeaponPattern.MaskRadius;
        var fallback = Enumerable.Range(-radius, 2 * radius + 1)
            .SelectMany(y => Enumerable.Range(-radius, 2 * radius + 1).Select(x => new GridOffset(x, y)))
            .Where(offset =>
            {
                int distance = Math.Abs(offset.X) + Math.Abs(offset.Y);
                return distance >= combat[4] && distance <= combat[5] &&
                    (!weapon.HasFlag(3) || offset.X == 0 || offset.Y == 0);
            }).ToArray();

        Func<List<GridOffset>>? range = null, area = null;
        AddMask("射程格", JsonSerializer.SerializeToNode(initial.Range), false, false, get => range = get,
            () => useOriginal.Checked, () => useOriginal.Checked = false, fallback);
        tabs.TabPages[^1].Controls.Add(controls);
        AddMask("作用格", JsonSerializer.SerializeToNode(initial.Area), true, false, get => area = get);
        tabs.TabPages[^1].Controls.Add(areaControls);
        writers.Add(draft =>
        {
            var rangeCells = range!();
            var areaCells = area!();
            if (weapon.Pattern == null && useOriginal.Checked && areaCells.Count == 0 &&
                !terrain.Checked && !units.Checked && !rotate.Checked && !friendlyFire.Checked && splash.Text == "damage") return;
            var updated = new WeaponPattern
            {
                Range = rangeCells, Area = areaCells, UseOriginalRange = useOriginal.Checked, CanFireAfterMove = afterMove.Checked,
                BlockedByTerrain = terrain.Checked, BlockedByUnits = units.Checked, RotateArea = rotate.Checked,
                FriendlyFire = friendlyFire.Checked, SplashDamage = splash.Text,
                HorizontalFirst = initial.HorizontalFirst
            };
            put(draft, "Pattern", JsonSerializer.SerializeToNode(updated));
        });
    }

    private void AddMask(string name, JsonNode? cells, bool area, bool ability, Action<Func<List<GridOffset>>> saveMask,
        Func<bool>? original = null, Action? activateCustom = null, GridOffset[]? fallback = null)
    {
        const int center = WeaponPattern.MaskRadius;
        var mask = (cells?.Deserialize<List<GridOffset>>() ?? []).ToHashSet();
        battleArt ??= new LegacyBattleArt(registry);
        tiles ??= new TileLibrary(contentPath, registry);
        sprites ??= new SpriteRenderer(registry);
        var field = MapDocument.Create(center * 2 + 1, center * 2 + 1, "original");
        var preview = registry.Units.Values.First(unit => unit.Kind == 0);
        var canvas = new MapCanvas(field, tiles) { Grid = true, ShowBlocked = false, InterpolateDragCells = !ability };
        var page = new TabPage(name);
        var tools = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true };
        var info = new Label { AutoSize = true, Margin = new Padding(10, 6, 2, 3) };
        void Status(int? x = null, int? y = null) => info.Text =
            (x.HasValue ? $"({x}, {y})  ·  " : "") + $"{(original?.Invoke() == true ? fallback?.Length ?? 0 : mask.Count)} 格";
        void Button(string label, Action action)
        {
            var button = new Button { AutoSize = true, Text = label };
            button.Click += (_, _) => action();
            tools.Controls.Add(button);
        }
        Button("回到中心", () => canvas.CenterOn(center, center));
        Button("清空格子", () => { mask.Clear(); activateCustom?.Invoke(); Status(); canvas.Invalidate(); Changed(); });
        if (fallback != null)
            Button("复制原版射程", () => { mask.Clear(); mask.UnionWith(fallback); activateCustom?.Invoke(); Status(); canvas.Invalidate(); Changed(); });
        tools.Controls.Add(info);
        var legend = new Label { Text = (area ? "红格为波及范围，准星为瞄准格" : ability ? "蓝格为可选目标" : "蓝格为武器射程") +
            "\n左键涂格／右键擦除  ·  中键拖动／滚轮缩放",
            Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(6) };
        canvas.DrawAboveForeground += graphics =>
        {
            float size = field.TileSize * canvas.Zoom;
            Rectangle Bounds(GridOffset offset)
            {
                var point = canvas.CellCenter(offset.X + center, offset.Y + center);
                return new((int)(point.X - size / 2), (int)(point.Y - size / 2), (int)Math.Round(size), (int)Math.Round(size));
            }
            IEnumerable<GridOffset> drawn = original?.Invoke() == true ? fallback ?? [] : mask;
            foreach (var offset in drawn)
            {
                var bounds = Bounds(offset);
                if (canvas.ClientRectangle.IntersectsWith(bounds))
                    LegacyBattleArt.Draw(graphics, area ? battleArt.RangeRed : battleArt.RangeBlue, bounds);
            }
            if (area) LegacyBattleArt.Draw(graphics, battleArt.Cursor[0], Bounds(new(0, 0)));
            var actor = Bounds(new(0, area ? 2 : 0));
            sprites.Draw(graphics, preview.Sprite, preview.Actions.GetValueOrDefault("idle"), 0,
                actor.X + actor.Width / 2f, actor.Y + actor.Height, canvas.Zoom, profile: preview.AssetVersion, loop: false);
            TextRenderer.DrawText(graphics, "↑", Font, actor, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding);
        };
        canvas.CellAction += (x, y, button) =>
        {
            if (button != MouseButtons.Left && button != MouseButtons.Right) return;
            var offset = new GridOffset(x - center, y - center);
            if (original?.Invoke() == true)
            {
                if (mask.Count == 0 && fallback != null) mask.UnionWith(fallback);
                activateCustom?.Invoke();
            }
            if (button == MouseButtons.Right) mask.Remove(offset);
            else if (!ability || mask.Count < AbilityRule.MaxRangeCells) mask.Add(offset);
            else if (!mask.Contains(offset))
            {
                Status(offset.X, offset.Y);
                info.Text += $" · 已达 {AbilityRule.MaxRangeCells} 格上限";
                canvas.Invalidate();
                Changed();
                return;
            }
            Status(offset.X, offset.Y);
            canvas.Invalidate();
            Changed();
        };
        canvas.Hover += (x, y) => Status(x - center, y - center);
        page.Controls.Add(canvas);
        page.Controls.Add(legend);
        page.Controls.Add(tools);
        tabs.TabPages.Add(page);
        bool centered = false;
        void InitializeViewport()
        {
            if (centered || canvas.Width < 100 || canvas.Height < 100) return;
            centered = true;
            canvas.SetScale(1);
            canvas.CenterOn(center, center);
        }
        canvas.Resize += (_, _) => InitializeViewport();
        page.VisibleChanged += (_, _) =>
        {
            if (!page.Visible) return;
            InitializeViewport();
            Status();
            canvas.Invalidate();
        };
        Status();
        saveMask(() => mask.OrderBy(cell => cell.Y).ThenBy(cell => cell.X).ToList());
    }
}

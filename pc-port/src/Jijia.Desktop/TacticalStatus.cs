using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class TacticalForm
{
    private sealed class StatusText : Control
    {
        private const TextFormatFlags LineFlags = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix |
            TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;

        public StatusText()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            AccessibleRole = AccessibleRole.StaticText;
            TabStop = false;
        }

        public int LineHeight => TextRenderer.MeasureText("状态", Font, Size.Empty, LineFlags).Height;

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int width = ClientSize.Width - Padding.Horizontal;
            if (width <= 0) return;
            var lines = Text.Split('\n', 2);
            int height = LineHeight;
            int y = Math.Max(Padding.Top, (ClientSize.Height - lines.Length * height) / 2);
            foreach (string line in lines)
            {
                TextRenderer.DrawText(e.Graphics, line.ReplaceLineEndings(" "), Font,
                    new Rectangle(Padding.Left, y, width, height), ForeColor, LineFlags);
                y += height;
            }
        }
    }

    private float battleInterfaceScale = 1f;
    private Font? battleInterfaceFont;

    private int StatusPixels(int pixels) => (int)Math.Round(pixels * info.DeviceDpi / 96f * battleInterfaceScale);

    private void ConfigureBattleInterfaceZoom(FlowLayoutPanel top, Panel footer)
    {
        var inputs = top.Controls.Cast<Control>().Where(control => control is ComboBox or TextBox or NumericUpDown)
            .Select(control => (Control: control, Width: control.Width)).ToArray();
        void FitToolbarInputs()
        {
            int availableWidth = Math.Max(1, ClientSize.Width - top.Padding.Horizontal - 8);
            top.SuspendLayout();
            foreach (var (control, width) in inputs)
                control.Width = Math.Min(availableWidth, StatusPixels(width));
            top.ResumeLayout(true);
        }
        void ApplyZoom()
        {
            ApplyBattleInterfaceZoom(top, footer, dialogueZoom.Factor);
            FitToolbarInputs();
        }
        dialogueZoom.Changed += ApplyZoom;
        FontChanged += (_, _) => ApplyZoom();
        ClientSizeChanged += (_, _) => FitToolbarInputs();
        canvas.DpiChangedAfterParent += (_, _) => ApplyZoom();
        canvas.ClientSizeChanged += (_, _) => { if (commandMenu.Visible) LayoutCommandMenu(); };
        canvas.ZoomChanged += () => { if (ShowingForecast) LayoutCommandMenu(); };
        canvas.ZoomInterface = dialogueZoom.ApplyWheel;
        info.MouseWheel += (_, e) =>
        {
            if ((ModifierKeys & Keys.Control) == 0) return;
            if (e is HandledMouseEventArgs handled) handled.Handled = true;
            dialogueZoom.ApplyWheel(e.Delta);
        };
        Disposed += (_, _) =>
        {
            dialogueZoom.Changed -= ApplyZoom;
            battleInterfaceFont?.Dispose();
        };
        ApplyZoom();
    }

    private void ApplyBattleInterfaceZoom(FlowLayoutPanel top, Panel footer, float factor)
    {
        battleInterfaceScale = factor;
        var oldFont = battleInterfaceFont;
        battleInterfaceFont = new Font(Font.FontFamily, Font.SizeInPoints * factor, Font.Style);
        top.Font = footer.Font = commandMenu.Font = counterPrompt.Font = victoryPrompt.Font = cheatMenu.Font = battleInterfaceFont;
        missionResult.Controls.OfType<Button>().Single().Font = battleInterfaceFont;
        LayoutMissionResult();
        oldFont?.Dispose();
        info.Padding = new Padding(StatusPixels(135), 10, 10, 10);
        footer.Height = Math.Max(StatusPixels(36), info.LineHeight * 2 + info.Padding.Vertical);
        info.Invalidate();
        if (commandMenu.Visible) LayoutCommandMenu();
    }

    private void DrawStatusPreview(object? sender, PaintEventArgs e)
    {
        if (hoveredAttackRow != null && attackRows.TryGetValue(hoveredAttackRow, out var row) && battleArt.ItemIcon(row.Weapon.Type) is { } icon)
        {
            int height = StatusPixels(icon.Height);
            LegacyBattleArt.Draw(e.Graphics, icon, new(StatusPixels(4), (info.Height - height) / 2, StatusPixels(icon.Width), height));
            return;
        }
        Point? active = hoverCell ?? (Selected() is { } selected ? new Point(selected.X, selected.Y) : null);
        if (active is not Point cell || !View.State.Map.Contains(cell.X, cell.Y)) return;
        int x = StatusPixels(4);
        if (View.At(cell.X, cell.Y) is { } unit)
        {
            var blueprint = View.Blueprint(unit);
            int size = Math.Min(StatusPixels(32), info.Height - StatusPixels(4));
            sprites.DrawThumbnail(e.Graphics, blueprint, new(x, (info.Height - size) / 2, size, size),
                blueprint.Kind == 1 && unit.Team == 0 ? 1 : 0, unit.Progress?.Palette ?? blueprint.Palette, blueprint.AssetVersion);
            x += StatusPixels(36);
            DrawGauge(e.Graphics, battleArt.Hp, DisplayHealth(unit, watch.ElapsedMilliseconds), View.MaxHp(unit), x, info.Height / 2 - StatusPixels(12), false);
            DrawGauge(e.Graphics, battleArt.Ap, unit.Ap, View.MaxAp(unit), x, info.Height / 2 + StatusPixels(2), true);
            return;
        }
        var map = View.State.Map;
        int index = map.Index(cell.X, cell.Y);
        int tileSize = StatusPixels(24);
        var preview = new Rectangle(x, (info.Height - tileSize) / 2, tileSize, tileSize);
        for (int layer = 0; layer < 3; layer++) tiles.Draw(e.Graphics, map, DisplayMapTile(cell.X, cell.Y, layer) ?? map.Layers[layer][index], preview, layer);
    }

    private readonly SolidBrush gaugeBackgroundBrush = new(Color.FromArgb(55, 50, 29));
    private readonly SolidBrush gaugeInteriorBrush = new(Color.FromArgb(57, 89, 89));
    private readonly SolidBrush gaugeHpBrush = new(Color.FromArgb(194, 232, 18));
    private readonly SolidBrush gaugeApBrush = new(Color.FromArgb(255, 168, 0));

    private void DrawGauge(Graphics graphics, Bitmap icon, float current, int maximum, int x, int y, bool ap)
    {
        LegacyBattleArt.Draw(graphics, icon, new(x, y, StatusPixels(icon.Width), StatusPixels(icon.Height)));
        x += StatusPixels(icon.Width + 2);
        int barY = y + StatusPixels(icon.Height - 7) / 2;
        var fill = ap ? gaugeApBrush : gaugeHpBrush;
        int inset = StatusPixels(1);
        graphics.FillRectangle(gaugeBackgroundBrush, x, barY, StatusPixels(24), StatusPixels(7));
        graphics.FillRectangle(gaugeInteriorBrush, x + inset, barY + inset, StatusPixels(22), StatusPixels(5));
        int width = maximum > 0 && current > 0 ? Math.Max(1, (int)Math.Clamp(current * 22 / maximum, 0, 22)) : 0;
        graphics.FillRectangle(fill, x + inset, barY + inset, StatusPixels(width), StatusPixels(5));
        var font = CachedFont(StatusPixels(9), FontStyle.Regular);
        TextRenderer.DrawText(graphics, $"{(int)current}/{maximum}", font, new Point(x + StatusPixels(26), y - inset), Color.White, TextFormatFlags.NoPadding);
    }
}

using Jijia.Core;

namespace Jijia.Desktop;

internal sealed class BufferedDataGridView : DataGridView
{
    public BufferedDataGridView() => DoubleBuffered = true;
}

internal static class LegacyPanelStyle
{
    private static readonly Color Parchment = Color.FromArgb(240, 247, 201);
    private static readonly Color Alternate = Color.FromArgb(225, 218, 191);
    private static readonly Color Highlight = Color.FromArgb(255, 168, 0);
    private static readonly Color Ink = Color.FromArgb(24, 24, 16);
    private static readonly Color Ground = Color.FromArgb(35, 58, 56);
    private static readonly Color Caption = Color.FromArgb(242, 245, 224);

    public static void Apply(Form form, TabControl tabs, LegacyMenuArt art)
    {
        form.BackColor = Ground;
        form.ForeColor = Caption;
        form.Paint += (_, e) => art.DrawGround(e.Graphics, form.ClientRectangle, Scale(form));
        form.Disposed += (_, _) => art.Dispose();
        tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabs.Padding = new Point(13, 7);
        tabs.DrawItem += (_, e) =>
        {
            if (e.Index < 0) return;
            bool selected = e.Index == tabs.SelectedIndex;
            art.DrawButton(e.Graphics, e.Bounds, Scale(tabs), true, selected, false);
            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, tabs.Font, e.Bounds,
                selected ? Color.FromArgb(255, 250, 171) : Caption,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            e.DrawFocusRectangle();
        };
        foreach (TabPage page in tabs.TabPages)
        {
            page.UseVisualStyleBackColor = false;
            page.BackColor = Ground;
            page.ForeColor = Caption;
            page.Padding = new Padding(6);
        }
    }

    public static void Apply(ListBox list)
    {
        list.BackColor = Parchment;
        list.ForeColor = Ink;
        list.BorderStyle = BorderStyle.FixedSingle;
        list.IntegralHeight = false;
        list.DrawMode = DrawMode.OwnerDrawFixed;
    }

    public sealed record EquipmentRow(string Id, string Display, Color? Foreground = null)
    {
        public override string ToString() => Display;
    }

    public static void ApplyEquipment(Form form, ContentRegistry content, params ListBox[] lists)
    {
        var icons = new Dictionary<int, Bitmap>();
        form.Disposed += (_, _) => { foreach (var icon in icons.Values) icon.Dispose(); };
        foreach (var list in lists)
        {
            Apply(list);
            void SizeRows() => list.ItemHeight = Math.Max(list.Font.Height, 13 * Scale(list)) + 8 * Scale(list);
            SizeRows();
            list.FontChanged += (_, _) => SizeRows();
            list.DpiChangedAfterParent += (_, _) => SizeRows();
            list.DrawItem += (_, e) =>
            {
                if (e.Index < 0 || list.Items[e.Index] is not EquipmentRow row) return;
                int type = content.Weapons[row.Id].Type;
                int scale = Scale(list);
                int left = e.Bounds.X + 6 * scale;
                Bitmap? icon = null;
                if (type is >= 0 and <= 10)
                {
                    if (!icons.TryGetValue(type, out icon))
                        icons[type] = icon = new Bitmap(content.ResolveAsset("primary", $"item{type}.png"));
                    left += (icon.Width + 6) * scale;
                }
                DrawRow(e, row.Display, Rectangle.FromLTRB(left, e.Bounds.Top, e.Bounds.Right, e.Bounds.Bottom), list.Font, row.Foreground);
                if (icon != null)
                {
                    int width = icon.Width * scale, height = icon.Height * scale;
                    LegacyBattleArt.Draw(e.Graphics, icon, new(e.Bounds.X + 6 * scale, e.Bounds.Y + (e.Bounds.Height - height) / 2, width, height));
                }
                e.DrawFocusRectangle();
            };
        }
    }

    public static void DrawRow(DrawItemEventArgs e, string text, Rectangle textBounds, Font font, Color? foreground = null)
    {
        bool selected = (e.State & DrawItemState.Selected) != 0;
        using var background = new SolidBrush(selected ? Highlight : e.Index % 2 == 0 ? Parchment : Alternate);
        e.Graphics.FillRectangle(background, e.Bounds);
        if (textBounds.Width > 0)
            TextRenderer.DrawText(e.Graphics, text, font, textBounds, foreground ?? Ink, TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
    }

    public static void Apply(DataGridView grid, LegacyMenuArt art)
    {
        grid.BackgroundColor = Parchment;
        grid.GridColor = Color.FromArgb(154, 186, 117);
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Ground;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Caption;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Ground;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Caption;
        grid.DefaultCellStyle.BackColor = Parchment;
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.DefaultCellStyle.SelectionBackColor = Highlight;
        grid.DefaultCellStyle.SelectionForeColor = Ink;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Alternate;

        grid.CellPainting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex] is not DataGridViewButtonColumn ||
                e.Graphics is not { } graphics) return;
            e.PaintBackground(e.ClipBounds, true);
            if (e.FormattedValue is string { Length: > 0 } text)
            {
                Rectangle bounds = Rectangle.Inflate(e.CellBounds, -2, -2);
                bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
                art.DrawButton(graphics, bounds, Scale(grid), true, selected, false);
                TextRenderer.DrawText(graphics, text, grid.Font, bounds, Caption,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Focus);
            e.Handled = true;
        };
    }

    private static int Scale(Control control) => Math.Max(1, control.DeviceDpi / 96);
}

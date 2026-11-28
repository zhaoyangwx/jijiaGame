using System.Drawing.Drawing2D;
using Jijia.Core;

namespace Jijia.Desktop;

internal enum MenuArtwork { None, Title }

internal sealed class LegacyMenuArt : IDisposable
{
    private readonly Bitmap ground, green, title, campaign;
    private readonly Bitmap[] frame;

    public LegacyMenuArt(string legacyDirectory) : this(name => Path.Combine(legacyDirectory, name)) { }
    public LegacyMenuArt(ContentRegistry content) : this(name => content.ResolveAsset("primary", name)) { }

    private LegacyMenuArt(Func<string, string> asset)
    {
        Bitmap Load(string name) => new(asset(name + ".png"));
        ground = Load("ground");
        green = Load("msgbar6");
        title = Load("splash");
        campaign = Load("world0");
        frame = Enumerable.Range(0, 9).Select(index => Load($"menu_{index:00}")).ToArray();
    }

    public void DrawGround(Graphics graphics, Rectangle bounds, int scale)
    {
        DrawTiled(graphics, ground, bounds, scale);
    }

    public void DrawTitleBackground(Graphics graphics, Rectangle bounds)
    {
        if (bounds.Width > 0 && bounds.Height > 0) LegacyBattleArt.Draw(graphics, title, bounds);
    }

    public void DrawMissionBanner(Graphics graphics, Rectangle bounds, int scale) => DrawTiled(graphics, green, bounds, scale);

    public void DrawCampaignArtwork(Graphics graphics, Rectangle area)
    {
        if (area.Width < 132 || area.Height < 110) return;
        // Leave the baked-in J2ME hub buttons out of the illustration.
        var source = new Rectangle(86, 1, 143, 103);
        float fit = Math.Min((area.Width - 14f) / source.Width, (area.Height - 14f) / source.Height);
        float scale = fit >= 1 ? MathF.Floor(fit) : fit;
        int width = (int)(source.Width * scale), height = (int)(source.Height * scale);
        var destination = new Rectangle(area.X + (area.Width - width) / 2, area.Y + (area.Height - height) / 2, width, height);
        DrawFrame(graphics, Rectangle.Inflate(destination, 5, 5), 1);
        LegacyBattleArt.Draw(graphics, campaign, destination, source);
    }

    public void DrawButton(Graphics graphics, Rectangle bounds, int scale, bool enabled, bool selected, bool pressed)
    {
        DrawTiled(graphics, selected && enabled ? green : frame[8], bounds, scale);
        using var shade = new SolidBrush(Color.FromArgb(pressed ? 105 : !enabled ? 155 : selected ? 115 : 89, 12, 25, 22));
        graphics.FillRectangle(shade, bounds);
        DrawFrame(graphics, bounds, scale);
        if (!selected || !enabled) return;
        int inset = 3 * scale;
        if (bounds.Width <= inset * 2 || bounds.Height <= inset * 2) return;
        using var border = new Pen(pressed ? Color.FromArgb(235, 177, 80) : Color.FromArgb(255, 250, 171));
        graphics.DrawRectangle(border, bounds.X + inset, bounds.Y + inset, bounds.Width - inset * 2 - 1, bounds.Height - inset * 2 - 1);
    }

    private static void DrawTiled(Graphics graphics, Bitmap image, Rectangle bounds, int scale)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;
        // TextureBrush uses the source texels repeatedly, even when the viewport is enlarged.
        using var brush = new TextureBrush(image);
        brush.ScaleTransform(scale, scale);
        brush.TranslateTransform(bounds.X, bounds.Y, MatrixOrder.Append);
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        graphics.FillRectangle(brush, bounds);
    }

    private void DrawFrame(Graphics graphics, Rectangle bounds, int scale)
    {
        int edge = Math.Min(4 * scale, Math.Min(bounds.Width, bounds.Height) / 2);
        if (edge <= 0) return;
        int x = bounds.X, y = bounds.Y, right = bounds.Right - edge, bottom = bounds.Bottom - edge;
        int width = bounds.Width - 2 * edge, height = bounds.Height - 2 * edge;
        void Part(int index, Rectangle destination, Rectangle source)
        {
            if (destination.Width > 0 && destination.Height > 0) LegacyBattleArt.Draw(graphics, frame[index], destination, source);
        }
        Part(0, new(x, y, edge, edge), new(0, 0, 4, 4));
        Part(1, new(x + edge, y, width, edge), new(0, 0, 16, 4));
        Part(2, new(right, y, edge, edge), new(12, 0, 4, 4));
        Part(3, new(x, y + edge, edge, height), new(0, 0, 4, 16));
        Part(4, new(right, y + edge, edge, height), new(12, 0, 4, 16));
        Part(5, new(x, bottom, edge, edge), new(0, 12, 4, 4));
        Part(6, new(x + edge, bottom, width, edge), new(0, 12, 16, 4));
        Part(7, new(right, bottom, edge, edge), new(12, 12, 4, 4));
    }

    // a.a(Graphics,...) tiles the 16-pixel menu sprites and then overlays the corners.
    public void DrawLabelFrame(Graphics graphics, Rectangle box, float scale, bool sides)
    {
        int step = Math.Max(1, (int)Math.Round(frame[0].Width * scale));
        var state = graphics.Save();
        graphics.SetClip(box, CombineMode.Intersect);
        void Tile(int id, int x, int y) => LegacyBattleArt.Draw(graphics, frame[id], new(x, y, step, step));
        int inset = sides ? step : 0;
        for (int x = box.Left + inset; x < box.Right - inset; x += step)
        {
            Tile(1, x, box.Top);
            Tile(6, x, box.Bottom - step);
        }
        if (sides)
        {
            for (int y = box.Top + step; y < box.Bottom - step; y += step)
            {
                Tile(3, box.Left, y);
                Tile(4, box.Right - step, y);
            }
            if (box.Width > step && box.Height > step)
            {
                Tile(0, box.Left, box.Top); Tile(2, box.Right - step, box.Top);
                Tile(5, box.Left, box.Bottom - step); Tile(7, box.Right - step, box.Bottom - step);
            }
        }
        graphics.Restore(state);
    }

    public void Dispose()
    {
        ground.Dispose();
        green.Dispose();
        title.Dispose();
        campaign.Dispose();
        foreach (var tile in frame) tile.Dispose();
    }
}

internal sealed class LegacyMenuButton : Button
{
    private readonly LegacyMenuArt art;
    private bool hot, pressed;
    internal Image? MenuIcon;

    public LegacyMenuButton(LegacyMenuArt art)
    {
        this.art = art;
        FlatStyle = FlatStyle.Flat;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        ForeColor = Color.FromArgb(247, 249, 229);
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var size = base.GetPreferredSize(proposedSize);
        int textWidth = TextRenderer.MeasureText(Text, Font).Width;
        size.Width = Math.Max(size.Width, textWidth + Padding.Horizontal + 16 * Math.Max(1, DeviceDpi / 96));
        return size;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        int scale = Math.Max(1, DeviceDpi / 96);
        art.DrawButton(e.Graphics, ClientRectangle, scale, Enabled, hot || Focused, pressed);
        var bounds = Rectangle.FromLTRB(Padding.Left + 8 * scale, Padding.Top, Width - Padding.Right - 8 * scale, Height - Padding.Bottom);
        if (MenuIcon is Bitmap icon)
        {
            var iconBounds = new Rectangle(bounds.Left, (Height - icon.Height) / 2, icon.Width, icon.Height);
            LegacyBattleArt.Draw(e.Graphics, icon, iconBounds);
            bounds.X += icon.Width + 6 * scale;
            bounds.Width -= icon.Width + 6 * scale;
        }
        if (bounds.Width > 0)
        {
            var alignment = TextAlign == ContentAlignment.MiddleLeft ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
            var color = !Enabled ? Color.FromArgb(156, 168, 154) : hot || Focused ? Color.FromArgb(255, 250, 171) : ForeColor;
            TextRenderer.DrawText(e.Graphics, Text, Font, bounds, color, alignment | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        if (Focused && ShowFocusCues && Width > 12 && Height > 12)
            ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(ClientRectangle, -6, -6));
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hot = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hot = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) pressed = true; base.OnMouseDown(e); Invalidate(); }
    protected override void OnMouseUp(MouseEventArgs e) { pressed = false; base.OnMouseUp(e); Invalidate(); }
    protected override void OnMouseCaptureChanged(EventArgs e) { if (!Capture) pressed = false; base.OnMouseCaptureChanged(e); Invalidate(); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); pressed = false; Invalidate(); }
}

internal sealed class LegacyMenuPage : FlowLayoutPanel
{
    private readonly LegacyMenuArt art;
    internal MenuArtwork Artwork;
    internal const int ItemWidth = 400;

    public LegacyMenuPage(LegacyMenuArt art)
    {
        this.art = art;
        Dock = DockStyle.Fill;
        FlowDirection = FlowDirection.TopDown;
        WrapContents = false;
        AutoScroll = true;
        Padding = new Padding(24);
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (Artwork == MenuArtwork.Title)
        {
            art.DrawTitleBackground(e.Graphics, ClientRectangle);
            return;
        }
        art.DrawGround(e.Graphics, ClientRectangle, Math.Max(1, DeviceDpi / 96));
    }
}

using Jijia.Core;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Jijia.Desktop;

internal sealed class DialoguePortrait : Panel
{
    private DialogueZoom? zoom;
    private Bitmap? image;

    internal bool HasPortrait => image != null;
    internal int ImageSize => (int)Math.Round(36 * DeviceDpi / 96f * (zoom?.Factor ?? 1f));

    public DialoguePortrait()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Dock = DockStyle.Left;
        Margin = Padding.Empty;
        Visible = false;
        ApplyLayout();
    }

    internal void BindZoom(DialogueZoom settings)
    {
        zoom = settings;
        zoom.Changed += ApplyLayout;
        ApplyLayout();
    }

    internal void Present(ContentRegistry? content, DialogueLine line)
    {
        image?.Dispose();
        image = Load(content, line.Portrait);
        Dock = line.PortraitRight ? DockStyle.Right : DockStyle.Left;
        Visible = HasPortrait;
        Invalidate();
    }

    internal void Reset()
    {
        image?.Dispose();
        image = null;
        Hide();
    }

    private void ApplyLayout()
    {
        Width = ImageSize + (int)Math.Round(9 * DeviceDpi / 96f);
        Invalidate();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        ApplyLayout();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (image == null) return;
        int size = Math.Min(ImageSize, Math.Min(Width, Height));
        if (size <= 0) return;
        Draw(e.Graphics, image, new Rectangle(0, 0, Width, size));
    }

    internal static Bitmap? Load(ContentRegistry? content, int? portrait) => portrait is >= 1 and <= 15 && content != null
        ? new Bitmap(content.ResolveAsset("primary", $"portraits_{portrait:00}.png")) : null;

    internal static void Draw(Graphics graphics, Bitmap image, Rectangle bounds)
    {
        float scale = Math.Min((float)bounds.Width / image.Width, (float)bounds.Height / image.Height);
        int width = Math.Max(1, (int)Math.Round(image.Width * scale));
        int height = Math.Max(1, (int)Math.Round(image.Height * scale));
        var state = graphics.Save();
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        using var edges = new ImageAttributes();
        edges.SetWrapMode(WrapMode.TileFlipXY);
        graphics.DrawImage(image, new Rectangle(bounds.Left + (bounds.Width - width) / 2, bounds.Top, width, height),
            0, 0, image.Width, image.Height, GraphicsUnit.Pixel, edges);
        graphics.Restore(state);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (zoom != null) zoom.Changed -= ApplyLayout;
            image?.Dispose();
        }
        base.Dispose(disposing);
    }
}

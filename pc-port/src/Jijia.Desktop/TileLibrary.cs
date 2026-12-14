using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Jijia.Core;

namespace Jijia.Desktop;

public sealed class TileLibrary : IDisposable
{
    private readonly Bitmap demo, info, infoKeyed;
    private readonly Dictionary<int, Bitmap> original = new();
    private readonly Dictionary<int, ImageAttributes> colorKeys = new();
    private readonly ContentRegistry? registry;
    private readonly Dictionary<string, List<Bitmap>> variants = new();
    public TileLibrary(string content, ContentRegistry? registry = null)
    {
        this.registry = registry;
        demo = Load(Path.Combine(content, "demo", "element.png"));
        using var rawInfo = new Bitmap(Path.Combine(content, "demo", "element_gt.png"));
        info = ToPArgb(rawInfo);
        infoKeyed = CreateColorKeyed(rawInfo, rawInfo.GetPixel(0, 0).ToArgb());
        foreach (string f in Directory.GetFiles(Path.Combine(content, "tiles"), "*.png"))
            original.Add(int.Parse(Path.GetFileNameWithoutExtension(f)), Load(f));
    }
    internal static Bitmap ToPArgb(Bitmap source)
    {
        var dest = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppPArgb);
        using var g = Graphics.FromImage(dest);
        g.CompositingMode = CompositingMode.SourceCopy;
        g.DrawImageUnscaled(source, 0, 0);
        return dest;
    }
    private static Bitmap CreateColorKeyed(Bitmap source, int keyArgb)
    {
        var dest = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppPArgb);
        for (int y = 0; y < source.Height; y++)
            for (int x = 0; x < source.Width; x++)
            {
                var p = source.GetPixel(x, y);
                dest.SetPixel(x, y, p.ToArgb() == keyArgb ? Color.FromArgb(0, 0, 0, 0) : p);
            }
        return dest;
    }
    private static Bitmap Load(string path) { using var source = new Bitmap(path); return ToPArgb(source); }
    public int Count(string atlas, bool information) => information ? info.Width / 32 * (info.Height / 32) : atlas == "original" ? original.Count : demo.Width / 32 * (demo.Height / 32);
    public void Draw(Graphics g, MapDocument map, int tile, Rectangle dest, int layer)
    {
        if (tile < 0) return;
        if (layer == 3 || map.Atlas == "demo")
        {
            var image = layer == 3 ? infoKeyed : demo;
            int cols = image.Width / 32;
            if (tile >= cols * (image.Height / 32)) return;
            var source = new Rectangle(tile % cols * 32, tile / cols * 32, 32, 32);
            if (layer is 0 or 3) g.DrawImage(image, dest, source, GraphicsUnit.Pixel);
            else
            {
                int key = ColorValue(map.TransparentColor).ToArgb();
                if (!colorKeys.TryGetValue(key, out var attr))
                {
                    attr = new ImageAttributes(); attr.SetColorKey(Color.FromArgb(key), Color.FromArgb(key)); colorKeys[key] = attr;
                }
                g.DrawImage(image, dest, source.X, source.Y, source.Width, source.Height, GraphicsUnit.Pixel, attr);
            }
        }
        else
        {
            string profile = map.AssetVersion;
            Bitmap? png = null;
            if (profile == "primary") original.TryGetValue(tile, out png);
            else
            {
                if (registry == null) throw new InvalidDataException("当前编辑器未加载素材版本注册表。");
                if (!variants.TryGetValue(profile, out var images))
                {
                    var bytes = LegacyResources.ReadTilePack(File.ReadAllBytes(registry.ResolveAsset(profile, "m.p")));
                    if (bytes.Count != original.Count) throw new InvalidDataException("替代地图图集的索引数量不兼容。");
                    images = bytes.Select(b => { using var s = new MemoryStream(b); using var source = new Bitmap(s); return ToPArgb(source); }).ToList(); variants.Add(profile, images);
                }
                if (tile < images.Count) png = images[tile];
            }
            if (png != null) g.DrawImage(png, dest, 0, 0, png.Width, png.Height, GraphicsUnit.Pixel);
        }
    }
    public static Color ColorValue(int v) => v is >= 0 and <= 0xFFFFFF ? Color.FromArgb(v & 255, (v >> 8) & 255, (v >> 16) & 255) : Color.FromArgb(v);
    public void Dispose() { demo.Dispose(); info.Dispose(); infoKeyed.Dispose(); foreach (var b in original.Values) b.Dispose(); foreach (var a in colorKeys.Values) a.Dispose(); foreach (var images in variants.Values) foreach (var image in images) image.Dispose(); }
}

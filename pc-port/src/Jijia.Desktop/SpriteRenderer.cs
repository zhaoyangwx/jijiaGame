using Jijia.Core;
using System.Buffers.Binary;
using System.Drawing.Drawing2D;

namespace Jijia.Desktop;

public sealed class SpriteRenderer(ContentRegistry content) : IDisposable
{
    private sealed class CachedSprite
    {
        public LegacySprite Raw { get; }
        public Dictionary<int, (SpriteAction Action, int TotalTicks)> ActionMap { get; }
        public (SpriteAction Action, int TotalTicks) FallbackAction { get; }

        public CachedSprite(LegacySprite raw)
        {
            Raw = raw;
            ActionMap = new Dictionary<int, (SpriteAction, int)>(raw.Actions.Count);
            foreach (var a in raw.Actions)
            {
                int total = 0;
                foreach (var k in a.Keys) total += k.Ticks;
                ActionMap.TryAdd(a.Code, (a, total));
            }
            var first = raw.Actions[0];
            int firstTotal = 0;
            foreach (var k in first.Keys) firstTotal += k.Ticks;
            FallbackAction = (first, firstTotal);
        }

        public (SpriteAction Action, int TotalTicks) ResolveAction(int code) =>
            ActionMap.TryGetValue(code, out var entry) ? entry : FallbackAction;
    }

    private readonly Dictionary<(string Profile, string Name), CachedSprite> sprites = new();
    private readonly Dictionary<(string Profile, bool Movie), List<SpriteRegion>> regions = new();
    private readonly Dictionary<(string Profile, int Sheet, int Palette), Bitmap> images = new();
    public LegacySprite Sprite(string name, string profile = "primary") => Cached(name, profile).Raw;
    private CachedSprite Cached(string name, string profile)
    {
        var key = (profile, name);
        if (!sprites.TryGetValue(key, out var cached))
        {
            bool movie = name.StartsWith("mov", StringComparison.Ordinal);
            var raw = LegacySprite.Read(File.ReadAllBytes(content.ResolveAsset(profile, name + ".spr")), Regions(profile, movie).Count, movie);
            sprites[key] = cached = new CachedSprite(raw);
        }
        return cached;
    }
    private List<SpriteRegion> Regions(string profile, bool movie)
    {
        var key = (profile, movie);
        if (!regions.TryGetValue(key, out var list)) regions[key] = list = LegacySprite.ReadRegions(File.ReadAllBytes(content.ResolveAsset(profile, movie ? "mov.fr" : "all.fr")));
        return list;
    }
    public Bitmap Image(int sheet, int palette, string profile)
    {
        if (sheet == 401) sheet = 1; if (sheet == 601) sheet = 201;
        var key = (profile, sheet, palette);
        if (images.TryGetValue(key, out var image)) return image;
        byte[] bytes = File.ReadAllBytes(content.ResolveAsset(profile, sheet + ".png"));
        if (palette > 0 && sheet is 0 or 200) bytes = ReplacePalette(bytes, File.ReadAllBytes(content.ResolveAsset(profile, palette + ".pl")));
        using var stream = new MemoryStream(bytes); using var source = new Bitmap(stream); images[key] = image = TileLibrary.ToPArgb(source); return image;
    }
    public static byte[] ReplacePalette(byte[] png, byte[] palette)
    {
        byte[] copy = png.ToArray(); int p = 8;
        while (p + 12 <= copy.Length)
        {
            int n = BinaryPrimitives.ReadInt32BigEndian(copy.AsSpan(p, 4)); if (n < 0 || n > copy.Length - p - 12) throw new InvalidDataException("PNG 块越界。");
            if (copy.AsSpan(p + 4, 4).SequenceEqual("PLTE"u8))
            {
                if (palette.Length < n) throw new InvalidDataException("调色板长度不足。");
                palette.AsSpan(0, n).CopyTo(copy.AsSpan(p + 8, n));
                uint crc = 0xFFFFFFFF;
                foreach (byte b in copy.AsSpan(p + 4, n + 4)) { crc ^= b; for (int i = 0; i < 8; i++) crc = (crc >> 1) ^ ((crc & 1) != 0 ? 0xEDB88320u : 0u); }
                BinaryPrimitives.WriteUInt32BigEndian(copy.AsSpan(p + 8 + n, 4), ~crc); return copy;
            }
            p += n + 12;
        }
        throw new InvalidDataException("PNG 缺少 PLTE。");
    }

    internal void DrawThumbnail(Graphics graphics, UnitBlueprint unit, Rectangle target, int bank, int palette, string profile)
    {
        var cached = Cached(unit.Sprite, profile);
        var sprite = cached.Raw;
        int idle = unit.Actions.GetValueOrDefault("idle", 0);
        var action = cached.ResolveAction(idle).Action;
        var table = Regions(profile, unit.Sprite.StartsWith("mov", StringComparison.Ordinal));
        Rectangle bounds = Rectangle.Empty;
        foreach (var part in sprite.Frames[action.Keys[0].Frame].Parts)
        {
            var region = table[part.Region];
            if (bank == 1 && region.Image is not (1 or 14)) continue;
            var piece = new Rectangle(part.X, part.Y, region.Width, region.Height);
            bounds = bounds.IsEmpty ? piece : Rectangle.Union(bounds, piece);
        }
        if (bounds.Width <= 0 || bounds.Height <= 0) return;
        float scale = Math.Min((float)target.Width / bounds.Width, (float)target.Height / bounds.Height);
        if (scale >= 1) scale = MathF.Floor(scale);
        float x = target.Left + (target.Width - bounds.Width * scale) / 2 - bounds.Left * scale;
        float y = target.Top + (target.Height - bounds.Height * scale) / 2 - bounds.Top * scale;
        Draw(graphics, unit.Sprite, idle, 0, x, y, scale, bank: bank, palette: palette, profile: profile, loop: false);
    }

    public void Draw(Graphics g, string name, int actionCode, long ticks, float anchorX, float anchorY, float scale, bool left = false, int bank = 0, int palette = 0, string profile = "primary", bool loop = true, float opacity = 1f)
    {
        if (opacity <= 0) return;
        using var fade = opacity < 1 ? new System.Drawing.Imaging.ImageAttributes() : null;
        fade?.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix { Matrix33 = opacity });
        var cached = Cached(name, profile); var sprite = cached.Raw;
        var table = Regions(profile, name.StartsWith("mov", StringComparison.Ordinal));
        var (action, total) = cached.ResolveAction(actionCode);
        long phase = loop ? Math.Max(0, ticks) % total : Math.Min(total - 1, Math.Max(0, ticks));
        int frame = action.Keys[^1].Frame;
        foreach (var key in action.Keys) { if (phase < key.Ticks) { frame = key.Frame; break; } phase -= key.Ticks; }
        g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
        foreach (var part in sprite.Frames[frame].Parts)
        {
            var r = table[part.Region]; bool mirrored = left && r.Image is not (2 or 18 or 12 or 11);
            int sheet = r.Image + (mirrored ? 200 : 0) + bank * 400;
            // n.c in the main JAR only populates 401/414/601/614 for bank 1.
            // Other bank-1 image slots are null and z.a deliberately skips those parts.
            if (bank == 1 && sheet is not (401 or 414 or 601 or 614)) continue;
            var image = Image(sheet, palette, profile);
            int sx = mirrored ? image.Width - r.X - r.Width : r.X;
            if (sx < 0 || r.Y < 0 || sx + r.Width > image.Width || r.Y + r.Height > image.Height) throw new InvalidDataException($"{name} 的图像片段超出 {sheet}.png。");
            float x = left ? -part.X - r.Width : part.X;
            var dest = new Rectangle((int)Math.Round(anchorX + x * scale), (int)Math.Round(anchorY + part.Y * scale), (int)Math.Round(r.Width * scale), (int)Math.Round(r.Height * scale));
            if (fade == null) g.DrawImage(image, dest, sx, r.Y, r.Width, r.Height, GraphicsUnit.Pixel);
            else g.DrawImage(image, dest, sx, r.Y, r.Width, r.Height, GraphicsUnit.Pixel, fade);
        }
    }
    public void Dispose() { foreach (var image in images.Values) image.Dispose(); }
}

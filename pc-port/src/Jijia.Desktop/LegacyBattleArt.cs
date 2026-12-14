using Jijia.Core;
using System.Drawing.Drawing2D;

namespace Jijia.Desktop;

internal sealed class LegacyBattleArt : IDisposable
{
    private readonly record struct Atlas(Bitmap Image, Rectangle[] Digits);
    private readonly Atlas normal, critical;
    private readonly Dictionary<int, Bitmap> itemIcons = [];
    private readonly ContentRegistry content;
    public Bitmap Miss { get; }
    public Bitmap Spent { get; }
    public Bitmap TurnCornerStart { get; }
    public Bitmap TurnCornerEnd { get; }
    public Bitmap RangeBlue { get; }
    public Bitmap RangeRed { get; }
    public Bitmap Hp { get; }
    public Bitmap Ap { get; }
    public Bitmap ForecastIcons { get; }
    public Bitmap PickupMarker { get; }
    public Bitmap[] Cursor { get; }
    public string LevelTitle { get; }
    public string PickupTitle { get; }
    public string MoneySuffix { get; }
    public string MissionComplete { get; }
    public string AllyTurn { get; }
    public string EnemyTurn { get; }
    public string RoundFormat { get; }

    public LegacyBattleArt(ContentRegistry content)
    {
        this.content = content;
        Bitmap LoadRaw(string name) => new(content.ResolveAsset("primary", name + ".png"));
        Bitmap Load(string name) { using var raw = LoadRaw(name); return TileLibrary.ToPArgb(raw); }
        Atlas Digits(string name)
        {
            var sheet = Load(name);
            var table = File.ReadAllBytes(content.ResolveAsset("primary", name + ".sp"));
            if (table.Length < 33 || table[0] < 10 || table[1] == 0 || table[2] == 0)
                throw new InvalidDataException($"Invalid digit atlas: {name}");
            int width = table[1], height = table[2], columns = sheet.Width / width;
            if (columns == 0) throw new InvalidDataException($"Digit atlas has no columns: {name}");
            int glyphCount = name == "lchars" ? 15 : 10;
            if (table[0] < glyphCount || table.Length < 3 + glyphCount * 2)
                throw new InvalidDataException($"Incomplete digit atlas: {name}");
            var digits = Enumerable.Range(0, glyphCount).Select(slot =>
            {
                int image = table[3 + slot * 2];
                var region = new Rectangle(image % columns * width, image / columns * height, width, height);
                if (table[4 + slot * 2] != 0 || region.Bottom > sheet.Height)
                    throw new InvalidDataException($"Unsupported digit frame: {name}/{slot}");
                return region;
            }).ToArray();
            return new(sheet, digits);
        }
        normal = Digits("lchars");
        critical = Digits("chars");
        Miss = Load("miss");
        Spent = Load("equip");
        TurnCornerStart = Load("corner_00");
        TurnCornerEnd = Load("corner_03");
        using var rawRangeBlue = LoadRaw("alpha");
        using var rawRangeRed = new Bitmap(rawRangeBlue.Width, rawRangeBlue.Height);
        for (int y = 0; y < rawRangeBlue.Height; y++)
        for (int x = 0; x < rawRangeBlue.Width; x++)
        {
            var pixel = rawRangeBlue.GetPixel(x, y);
            rawRangeRed.SetPixel(x, y, pixel.R == pixel.G && pixel.G == pixel.B ? pixel :
                Color.FromArgb(pixel.A, pixel.B, pixel.R, pixel.R));
        }
        RangeBlue = TileLibrary.ToPArgb(rawRangeBlue);
        RangeRed = TileLibrary.ToPArgb(rawRangeRed);
        Hp = Load("hp"); Ap = Load("ap");
        ForecastIcons = Load("atc");
        PickupMarker = Load("flicon");
        Cursor = Enumerable.Range(0, 4).Select(i => Load($"cursor_{i:00}")).ToArray();
        var table = new JavaData(File.ReadAllBytes(content.ResolveAsset("primary", "t.bin")));
        int count = table.I32();
        if (count is < 52 or > 4096) throw new InvalidDataException("Invalid original string table.");
        var messages = new string[count];
        for (int i = 0; i < count; i++) messages[i] = table.Utf();
        RoundFormat = messages[43];
        AllyTurn = messages[50];
        EnemyTurn = messages[51];
        LevelTitle = messages[41];
        PickupTitle = messages[32];
        MoneySuffix = messages[33];
        MissionComplete = messages[45];
    }

    public Bitmap? ItemIcon(int type)
    {
        if (type is < 0 or > 10) return null;
        if (!itemIcons.TryGetValue(type, out var icon))
        {
            using var raw = new Bitmap(content.ResolveAsset("primary", $"item{type}.png"));
            itemIcons[type] = icon = TileLibrary.ToPArgb(raw);
        }
        return icon;
    }

    public void DrawNumber(Graphics g, string text, bool isCritical, float x, float bottom, int scale)
    {
        var atlas = isCritical ? critical : normal;
        int width = atlas.Digits[0].Width * scale;
        int height = atlas.Digits[0].Height * scale;
        int left = (int)Math.Round(x) - text.Length * width / 2;
        int top = (int)Math.Round(bottom) - height;
        for (int i = 0; i < text.Length; i++)
            Draw(g, atlas.Image, new(left + i * width, top, width, height), atlas.Digits[Glyph(text[i])]);
    }

    // l.x[0] maps the normal digit atlas and its punctuation frames.
    private static int Glyph(char c) => c switch
    {
        '0' => 9, '/' => 10, '+' => 11, '-' => 12, '.' => 13, '*' => 14, _ => c - '1'
    };

    public void DrawForecastValue(Graphics g, string text, Rectangle bounds, float scale, bool alignRight)
    {
        int width = Math.Max(1, Math.Min((int)(normal.Digits[0].Width * scale), bounds.Width / text.Length));
        int height = width * normal.Digits[0].Height / normal.Digits[0].Width;
        int left = alignRight ? bounds.Right - text.Length * width : bounds.Left;
        int top = bounds.Top + (bounds.Height - height) / 2;
        for (int i = 0; i < text.Length; i++)
            Draw(g, normal.Image, new(left + width * i, top, width, height), normal.Digits[Glyph(text[i])]);
    }

    public static void Draw(Graphics g, Bitmap image, Rectangle destination, Rectangle? source = null)
    {
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.DrawImage(image, destination, source ?? new(Point.Empty, image.Size), GraphicsUnit.Pixel);
    }

    public void Dispose()
    {
        normal.Image.Dispose(); critical.Image.Dispose(); Miss.Dispose(); Spent.Dispose(); TurnCornerStart.Dispose(); TurnCornerEnd.Dispose();
        RangeBlue.Dispose(); RangeRed.Dispose(); Hp.Dispose(); Ap.Dispose(); ForecastIcons.Dispose();
        foreach (var icon in itemIcons.Values) icon.Dispose();
        PickupMarker.Dispose();
        foreach (var cursor in Cursor) cursor.Dispose();
    }
}

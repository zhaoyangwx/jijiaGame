using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace Jijia.Core;

public sealed class MapDocument
{
    public int Version { get; set; } = 1;
    public string Name { get; set; } = "新地图";
    public int Width { get; set; }
    public int Height { get; set; }
    public int TileSize { get; set; } = 32;
    public string Atlas { get; set; } = "demo";
    public string AssetVersion { get; set; } = "primary";
    public int TransparentColor { get; set; } = 16777215;
    public string Source { get; set; } = "";
    public int[][] Layers { get; set; } = [];
    // Independent of the legacy information layer: its movement semantics are not yet verified.
    public bool[] Blocked { get; set; } = [];
    public TerrainRules Terrain { get; set; } = new();
    public byte[] OriginalTrailer { get; set; } = [];
    [JsonIgnore] public int TileCount => Atlas == "original" ? 205 : 256;

    public static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    public bool Contains(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
    public int Index(int x, int y) => Contains(x, y) ? y * Width + x : throw new ArgumentOutOfRangeException(nameof(x));
    public void Validate()
    {
        if (Version != 1 || Width < 1 || Height < 1 || Width > 256 || Height > 256)
            throw new InvalidDataException("地图版本或尺寸无效（1…256）。");
        if (Atlas != "original" && Atlas != "demo") throw new InvalidDataException("未知图集。");
        if (TileSize != (Atlas == "original" ? 24 : 32)) throw new InvalidDataException("图块尺寸不匹配。");
        if (Layers == null || Layers.Length != 4 || Layers.Any(l => l == null || l.Length != Width * Height) || Blocked == null || Blocked.Length != Width * Height || OriginalTrailer == null)
            throw new InvalidDataException("地图必须包含四层及独立阻挡数据。");
        if (Layers.Take(3).Any(l => l.Any(v => v < -1 || v >= TileCount)) || Layers[3].Any(v => v < -1 || v > 255))
            throw new InvalidDataException("图块索引超出图集范围。");
        if (Terrain == null) throw new InvalidDataException("地图缺少地形配置。");
        Terrain.Validate(this);
    }
    public MapDocument Clone() => JsonSerializer.Deserialize<MapDocument>(JsonSerializer.Serialize(this, JsonOptions))!;
    public static MapDocument Create(int w, int h, string atlas = "demo")
    {
        var m = new MapDocument { Width = w, Height = h, Atlas = atlas, TileSize = atlas == "original" ? 24 : 32 };
        if (w is < 1 or > 256 || h is < 1 or > 256) throw new InvalidDataException("地图尺寸无效。");
        m.Layers = Enumerable.Range(0, 4).Select(l => Enumerable.Repeat(l == 0 ? 4 : -1, w * h).ToArray()).ToArray();
        m.Blocked = new bool[w * h];
        return m;
    }
    public static MapDocument Load(string path)
    {
        var m = Path.GetExtension(path).Equals(".xml", StringComparison.OrdinalIgnoreCase) ? ReadLegacy(path) :
            JsonSerializer.Deserialize<MapDocument>(File.ReadAllText(path), JsonOptions) ?? throw new InvalidDataException("地图为空。");
        m.Validate();
        return m;
    }
    public void Save(string path) { Validate(); AtomicFile.Write(path, JsonSerializer.Serialize(this, JsonOptions)); }

    public static MapDocument ReadLegacy(string path)
    {
        var root = XDocument.Load(path).Root ?? throw new InvalidDataException("缺少地图根节点。");
        if (root.Name != "Map") throw new InvalidDataException("不是 demo 地图。");
        var info = root.Element("MapInfo") ?? throw new InvalidDataException("缺少 MapInfo。");
        int Read(string name) => int.Parse(info.Element(name)?.Value ?? "", CultureInfo.InvariantCulture);
        var m = Create(Read("MapWidth"), Read("MapHeight"));
        m.Terrain.Source = "legacy-demo-unmapped";
        m.Name = Path.GetFileNameWithoutExtension(path);
        m.Source = path;
        m.TransparentColor = Read("TransColor");
        if (Path.GetFileName(info.Element("ElementFile")?.Value) != "element.png")
            throw new InvalidDataException("该地图引用了尚未导入的图集。");
        for (int l = 0; l < 4; l++)
        {
            var layer = root.Element("Layer" + (l + 1)) ?? throw new InvalidDataException("缺少图层。");
            if (layer.Elements().Count() != m.Width * m.Height) throw new InvalidDataException("图层单元数量错误。");
            for (int i = 0; i < m.Width * m.Height; i++)
                m.Layers[l][i] = int.Parse(layer.Element("_" + i)?.Value ?? throw new InvalidDataException("缺少单元。"), CultureInfo.InvariantCulture);
        }
        m.Validate(); return m;
    }

    public static MapDocument ReadOriginal(string name, byte[] bytes)
    {
        if (bytes.Length < 3) throw new InvalidDataException("J2ME 地图头被截断。");
        int layers = bytes[0], w = bytes[1], h = bytes[2];
        if (layers is < 1 or > 3 || w > 127 || h > 127 || bytes.Length < 3 + layers * w * h)
            throw new InvalidDataException("J2ME 地图数据无效。");
        var m = Create(w, h, "original");
        m.Name = "J2ME · " + name; m.Source = name;
        for (int l = 0; l < layers; l++)
            for (int i = 0; i < w * h; i++)
                m.Layers[l][i] = bytes[3 + l * w * h + i] == 255 ? -1 : bytes[3 + l * w * h + i];
        m.OriginalTrailer = bytes[(3 + layers * w * h)..];
        m.Validate(); return m;
    }
}

public static class AtomicFile
{
    public static void Write(string path, string text)
    {
        var full = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        var temp = full + ".tmp";
        File.WriteAllText(temp, text);
        File.Move(temp, full, true);
    }
}

public sealed class MapHistory
{
    private readonly Stack<MapDocument> undo = new(), redo = new();
    public bool CanUndo => undo.Count > 0;
    public bool CanRedo => redo.Count > 0;
    public void Capture(MapDocument m) { undo.Push(m.Clone()); redo.Clear(); }
    public MapDocument Undo(MapDocument current) { if (!CanUndo) return current; redo.Push(current.Clone()); return undo.Pop(); }
    public MapDocument Redo(MapDocument current) { if (!CanRedo) return current; undo.Push(current.Clone()); return redo.Pop(); }
    public static void Flood(MapDocument m, int layer, int x, int y, int tile)
    {
        int old = m.Layers[layer][m.Index(x, y)];
        if (old == tile) return;
        var q = new Queue<(int x, int y)>(); q.Enqueue((x, y));
        while (q.Count > 0)
        {
            var p = q.Dequeue();
            if (!m.Contains(p.x, p.y) || m.Layers[layer][m.Index(p.x, p.y)] != old) continue;
            m.Layers[layer][m.Index(p.x, p.y)] = tile;
            q.Enqueue((p.x - 1, p.y)); q.Enqueue((p.x + 1, p.y)); q.Enqueue((p.x, p.y - 1)); q.Enqueue((p.x, p.y + 1));
        }
    }
}

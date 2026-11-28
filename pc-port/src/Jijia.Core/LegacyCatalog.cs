using System.Buffers.Binary;
using System.Text;

namespace Jijia.Core;

public sealed class JavaData(byte[] data)
{
    public int Position { get; private set; }
    public int Remaining => data.Length - Position;
    public int U8() => Bytes(1)[0];
    public int I8() => unchecked((sbyte)U8());
    public int I16() => BinaryPrimitives.ReadInt16BigEndian(Bytes(2));
    public int I32() => BinaryPrimitives.ReadInt32BigEndian(Bytes(4));
    public byte[] Bytes(int count)
    {
        if (count < 0 || count > Remaining) throw new InvalidDataException("Java 二进制数据被截断。");
        var result = data.AsSpan(Position, count).ToArray(); Position += count; return result;
    }
    public int[] Signed(int count) => Bytes(count).Select(b => (int)unchecked((sbyte)b)).ToArray();
    public string Utf()
    {
        int n = unchecked((ushort)I16()); var raw = Bytes(n); var chars = new List<char>();
        for (int i = 0; i < n;)
        {
            int a = raw[i++], value;
            if (a is > 0 and < 128) value = a;
            else if ((a & 0xE0) == 0xC0 && i < n && (raw[i] & 0xC0) == 0x80) value = ((a & 31) << 6) | (raw[i++] & 63);
            else if ((a & 0xF0) == 0xE0 && i + 1 < n && (raw[i] & 0xC0) == 0x80 && (raw[i + 1] & 0xC0) == 0x80)
                value = ((a & 15) << 12) | ((raw[i++] & 63) << 6) | (raw[i++] & 63);
            else throw new InvalidDataException("无效 Java modified UTF-8。");
            chars.Add((char)value);
        }
        return new string(chars.ToArray());
    }
}

public sealed record MachineDefinition(int Id, int Reserved, int Flags, int MovementType, int[] Skills, string Name);
public sealed record SkillDefinition(int Id, int Icon, string Name, string Description, int[] Values, int Flags, int[] WeaponTypes)
{
    public AbilityRule? Rule { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? UpgradeFrom { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool UniversallyLearnable { get; set; }
    public string IconSheet { get; set; } = "skill";
    public string IconAssetVersion { get; set; } = "primary";
}
public sealed record WeaponDefinition(int Id, int Type, string Name, string Description, int Count, int ApCost, int Level, int Price,
    int Attribute, int Bonus, int[]? Combat, int[]? Item, int Flags)
{
    public AbilityRule? Rule { get; set; }
    public int Damage => Combat == null ? 0 : Combat[0] & 255;
    public WeaponPattern? Pattern { get; set; }
    public bool HasFlag(int bit) => (Flags & (1 << bit)) != 0;
}
public sealed record CharacterDefinition(int Id, string Name, string Description, int Portrait, int Kind);
public sealed record TileDefinition(int Id, int Terrain, int Surface, int Attribute, int[]? Destroyed);
public sealed record TerrainDefinition(int Id, int[] Values)
{
    [System.Text.Json.Serialization.JsonIgnore]
    public string Name => Id switch
    {
        0 => "平地", 1 => "仅浮空可越", 2 => "高障碍", 3 => "粗糙地", 4 => "低机动地",
        5 => "油桶", 6 => "修复地", 7 => "掩护地", 8 => "不利地形", 9 => "供给箱",
        10 => "补给地", 11 => "轻掩护", 12 => "特殊地形", _ => $"地形 {Id}"
    };
    public int Defense => Values[0];
    public int Evasion => Values[1];
    public int HpPercent => Values[2];
    public int Cost(int movementType) => movementType >= 0 && movementType + 3 < Values.Length && Values[movementType + 3] >= 0 ? Values[movementType + 3] : 1000;
}
public sealed record ShopDefinition(int Id, int Stock, string Name);

public sealed class LegacyCatalog
{
    public string Source { get; set; } = "装甲特战队.jar:fe";
    public List<MachineDefinition> Machines { get; set; } = [];
    public List<SkillDefinition> Skills { get; set; } = [];
    public List<WeaponDefinition> Weapons { get; set; } = [];
    public List<TileDefinition> Tiles { get; set; } = [];
    public Dictionary<int, int[]> Stocks { get; set; } = [];
    public List<CharacterDefinition> Characters { get; set; } = [];
    public List<TerrainDefinition> Terrains { get; set; } = [];
    public List<ShopDefinition> Shops { get; set; } = [];
    public byte[] UnreadTrailer { get; set; } = [];
    public static LegacyCatalog Read(byte[] bytes)
    {
        var r = new JavaData(bytes); var c = new LegacyCatalog();
        void ReadMany(Action read) { int n = r.U8(); for (int i = 0; i < n; i++) read(); }
        ReadMany(() => { int id = r.U8(), reserved = r.I8(), flags = r.I16(), move = r.I8(); int[] skills = r.Signed(r.U8()); c.Machines.Add(new(id, reserved, flags, move, skills, r.Utf())); });
        ReadMany(() => { int id = r.U8(), icon = r.I8(); string name = r.Utf(), description = r.Utf(); c.Skills.Add(new(id, icon, name, description, r.Signed(12), r.I32(), r.Signed(r.U8()))); });
        ReadMany(() =>
        {
            int id = r.U8(), type = r.I8(); string name = r.Utf(), desc = r.Utf();
            int count = r.I8(), ap = r.I8(), level = r.I8(), price = r.I16(), attribute = r.I8(), bonus = r.I8(), kind = r.I8();
            int[]? combat = kind == 0 ? r.Signed(12) : null; int[]? item = kind != 0 ? r.Signed(6) : null;
            c.Weapons.Add(new(id, type, name, desc, count, ap, level, price, attribute, bonus, combat, item, r.U8()));
        });
        ReadMany(() => { int id = r.U8(), terrain = r.I8(), surface = r.I8(), attribute = r.I8(); int[]? destroy = r.I8() == 0 ? null : r.Signed(2); c.Tiles.Add(new(id, terrain, surface, attribute, destroy)); });
        ReadMany(() => { int id = r.U8(); c.Stocks.Add(id, r.Signed(r.U8())); });
        var names = new List<string>(); ReadMany(() => names.Add(r.Utf()));
        ReadMany(() => { int id = r.U8(), name = r.U8(), desc = r.U8(), portrait = r.I8(), kind = r.I8(); c.Characters.Add(new(id, names[name], names[desc], portrait, kind)); });
        ReadMany(() => { int id = r.U8(); c.Terrains.Add(new(id, r.Signed(r.U8()))); });
        ReadMany(() => c.Shops.Add(new(r.U8(), r.I8(), r.Utf())));
        c.UnreadTrailer = r.Bytes(r.Remaining); // The original loader also stops after shops; preserve unknown trailing bytes.
        return c;
    }
}

public sealed class TerrainRules
{
    public string Source { get; set; } = "authored-flat";
    public List<TileDefinition> Tiles { get; set; } = [];
    public List<TerrainDefinition> Types { get; set; } = [];
    // Cell override uses terrain IDs; -1 means use the tile mapping. Independent of graphic layer 4.
    public Dictionary<int, int> Overrides { get; set; } = [];
    public static TerrainRules From(LegacyCatalog catalog) => new() { Source = "legacy-fe", Tiles = catalog.Tiles, Types = catalog.Terrains };
    public TerrainDefinition? At(MapDocument map, int x, int y)
    {
        int index = map.Index(x, y);
        if (Overrides.TryGetValue(index, out int assigned)) return Types.FirstOrDefault(t => t.Id == assigned);
        if (Source != "legacy-fe") return null;
        var baseTile = Tiles.FirstOrDefault(t => t.Id == map.Layers[0][index]);
        var overlay = Tiles.FirstOrDefault(t => t.Id == map.Layers[1][index]);
        int terrain = overlay?.Surface == 1 ? overlay.Terrain : baseTile?.Terrain ?? -1;
        return Types.FirstOrDefault(t => t.Id == terrain);
    }
    public int Cost(MapDocument map, int x, int y, int movementType)
    {
        if (!map.Contains(x, y) || map.Blocked[map.Index(x, y)]) return 1000;
        var terrain = At(map, x, y);
        if (terrain != null) return terrain.Cost(movementType);
        if (Source == "authored-flat" && map.Atlas != "original") return 1;
        return 1000; // Unknown imported terrain fails closed rather than silently walking on water.
    }
    public void Validate(MapDocument map)
    {
        if (Tiles == null || Types == null || Overrides == null || Types.Any(t => t.Values == null || t.Values.Length < 3) ||
            Types.GroupBy(t => t.Id).Any(g => g.Count() != 1) || Tiles.GroupBy(t => t.Id).Any(g => g.Count() != 1) ||
            Overrides.Any(o => o.Key < 0 || o.Key >= map.Width * map.Height || !Types.Any(t => t.Id == o.Value)))
            throw new InvalidDataException("地图地形配置无效。");
    }
}

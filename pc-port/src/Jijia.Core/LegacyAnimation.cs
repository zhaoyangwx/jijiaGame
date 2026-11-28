namespace Jijia.Core;

public sealed record SpriteRegion(int X, int Y, int Width, int Height, int Image);
public sealed record SpritePart(int Region, int X, int Y);
public sealed record SpriteFrame(List<SpritePart> Parts);
public sealed record AnimationKey(int Frame, int Ticks);
public sealed record SpriteAction(int Code, int Metadata, List<AnimationKey> Keys);
public sealed class LegacySprite
{
    // Main z.a(ab, phase=3) selects a code, then looks it up in the current machine's SPR.
    public static int WeaponAction(int type) => type switch
    {
        0 => 2, 1 or 2 => 3, 3 => 5, 4 => 9, 5 => 10, 6 => 4, 7 => 7, 8 => 6, 9 => 11, _ => -1
    };
    public int AttackFor(int type, int mask, bool mismatched, bool area)
    {
        int direct = WeaponAction(type);
        bool HasAction(int action) => Actions.Any(a => a.Code == action);
        if (!mismatched && HasAction(direct)) return direct;
        if (!mismatched) return -1;
        int[] preference = area ? [7, 4, 3, 5, 8, 1, 6, 0] : [8, 6, 1, 2, 7, 0, 3, 4, 5];
        foreach (int candidate in preference)
            if ((mask & (1 << candidate)) != 0 && HasAction(WeaponAction(candidate))) return WeaponAction(candidate);
        return HasAction(direct) ? direct : Actions.FirstOrDefault(a => a.Code is >= 2 and <= 10)?.Code ?? -1;
    }
    public List<SpriteFrame> Frames { get; set; } = [];
    public List<SpriteAction> Actions { get; set; } = [];
    public byte[] UnreadTrailer { get; set; } = [];
    public static List<SpriteRegion> ReadRegions(byte[] bytes)
    {
        if (bytes.Length % 5 != 0) throw new InvalidDataException("FR 表长度不是 5 的倍数。");
        var r = new JavaData(bytes); var regions = new List<SpriteRegion>();
        while (r.Remaining > 0) regions.Add(new(r.U8(), r.U8(), r.U8(), r.U8(), r.U8()));
        if (regions.Any(p => p.Width < 1 || p.Height < 1)) throw new InvalidDataException("无效图像片段尺寸。");
        return regions;
    }
    public static LegacySprite Read(byte[] bytes, int regionCount, bool wideOffsets = false)
    {
        var r = new JavaData(bytes); var sprite = new LegacySprite(); int frames = r.U8();
        if (frames == 0) throw new InvalidDataException("精灵没有帧。");
        for (int i = 0; i < frames; i++)
        {
            var parts = new List<SpritePart>(); int n = r.U8();
            for (int j = 0; j < n; j++)
            {
                int region = unchecked((ushort)r.I16()), x = wideOffsets ? r.I16() : r.I8(), y = wideOffsets ? r.I16() : r.I8();
                if (region >= regionCount) throw new InvalidDataException("精灵引用不存在的图像片段。");
                parts.Add(new(region, x, y));
            }
            sprite.Frames.Add(new(parts));
        }
        int actions = r.U8();
        for (int i = 0; i < actions; i++)
        {
            int count = r.U8(), code = r.I8(), metadata = r.I8(); var keys = new List<AnimationKey>();
            for (int j = 0; j < count; j++)
            {
                int frame = r.U8(), ticks = r.U8(); if (frame >= frames) throw new InvalidDataException("动作引用不存在的帧。");
                keys.Add(new(frame, Math.Max(1, ticks)));
            }
            if (count == 0) throw new InvalidDataException("空动作序列。");
            sprite.Actions.Add(new(code, metadata, keys));
        }
        sprite.UnreadTrailer = r.Bytes(r.Remaining);
        return sprite;
    }
}

public sealed class AnimationPlayer
{
    public SpriteAction Action { get; private set; }
    public int Key { get; private set; }
    public int Frame => Action.Keys[Key].Frame;
    public bool Completed { get; private set; }
    private int ticks;
    public AnimationPlayer(SpriteAction action) { Action = action; }
    public void Select(SpriteAction action) { Action = action; Key = 0; ticks = 0; Completed = false; }
    public void Tick(bool loop = true)
    {
        if (Completed) return;
        if (++ticks < Action.Keys[Key].Ticks) return;
        ticks = 0;
        if (Key + 1 < Action.Keys.Count) Key++;
        else if (loop) Key = 0;
        else Completed = true;
    }
}

public sealed record Deployment(int RecordKind, int CharacterId, int MachineId, int[] Stats, int Hp, int Upgrade, int Level, int Team,
    int AiMode, int Flag, int WeaponChoice, int[] Weapons, int Skill, int SpecialWeapon, int X, int Y, int[][] Zones);
public static class LegacyDeployment
{
    public static List<Deployment> Read(byte[] bytes)
    {
        var r = new JavaData(bytes); int count = r.U8(); var list = new List<Deployment>();
        for (int i = 0; i < count; i++)
        {
            int kind = r.I8(), machine = r.U8(); int[] stats = kind == 0 ? r.Signed(11) : [];
            int character = r.U8(), hp = r.I16(), upgrade = r.I8(), level = r.I8(), team = r.I8(), ai = r.I8(), flag = r.I8();
            int choice = r.I8(); int[] weapons = r.Signed(2); int skill = r.I8(), special = r.I8(), n = r.U8(), x = -1, y = -1;
            var zones = new List<int[]>();
            if (n == 0) { x = r.I8(); y = r.I8(); } else for (int j = 0; j < n; j++) zones.Add(r.Signed(4));
            list.Add(new(kind, character, machine, stats, hp, upgrade, level, team, ai, flag, choice, weapons, skill, special, x, y, zones.ToArray()));
        }
        if (r.Remaining != 0) throw new InvalidDataException("部署数据尾部有未解析内容。");
        return list;
    }
}

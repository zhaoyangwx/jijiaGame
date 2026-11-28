using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jijia.Core;

public sealed class Unit
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "机甲";
    public int Team { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int MaxHp { get; set; } = 100;
    public int Hp { get; set; } = 100;
    public int Move { get; set; } = 4;
    public int MovementType { get; set; } = 1;
    public int Attack { get; set; } = 35;
    public int Defense { get; set; } = 5;
    public int Range { get; set; } = 3;
    public bool Moved { get; set; }
    public bool Attacked { get; set; }
}

// Explicitly an extension sandbox, not a reconstruction of the J2ME combat formula or AI.
public sealed class Battle
{
    public int Version { get; set; } = 1;
    public string RuleSet { get; set; } = "pc-sandbox-v1";
    public MapDocument Map { get; set; } = MapDocument.Create(8, 8);
    public List<Unit> Units { get; set; } = [];
    public int Team { get; set; }
    public int Round { get; set; } = 1;
    [JsonIgnore] public int? Winner => Units.Any(u => u.Hp > 0 && u.Team == 0) ?
        (Units.Any(u => u.Hp > 0 && u.Team == 1) ? null : 0) : 1;
    public Unit? At(int x, int y) => Units.FirstOrDefault(u => u.Hp > 0 && u.X == x && u.Y == y);

    public static Battle Create(MapDocument map)
    {
        var b = new Battle { Map = map.Clone() };
        var free = Enumerable.Range(0, map.Width * map.Height).Where(i => map.Terrain.Cost(map, i % map.Width, i / map.Width, 1) < 99).ToList();
        if (free.Count < 2) throw new InvalidDataException("演练至少需要两格可通行区域。");
        int n = Math.Min(2, free.Count / 2);
        for (int t = 0; t < 2; t++) for (int j = 0; j < n; j++)
        {
            int i = t == 0 ? free[j] : free[free.Count - 1 - j];
            b.Units.Add(new Unit { Name = (t == 0 ? "蓝队 " : "红队 ") + (j + 1), Team = t, X = i % map.Width, Y = i / map.Width });
        }
        return b;
    }
    public Dictionary<int, int> Reachable(Unit unit)
    {
        var dist = new Dictionary<int, int>();
        if (!Units.Contains(unit) || unit.Hp <= 0 || unit.Team != Team || unit.Moved || Winner != null) return dist;
        dist[Map.Index(unit.X, unit.Y)] = 0;
        if (unit.Move <= 0) return dist;
        var q = new PriorityQueue<(int x, int y), int>();
        q.Enqueue((unit.X, unit.Y), 0);
        while (q.Count > 0)
        {
            var p = q.Dequeue(); int d = dist[Map.Index(p.x, p.y)];
            if (d > unit.Move) continue;
            foreach (var n in new[] { (x: p.x - 1, y: p.y), (x: p.x + 1, y: p.y), (x: p.x, y: p.y - 1), (x: p.x, y: p.y + 1) })
            {
                if (!Map.Contains(n.x, n.y)) continue;
                int i = Map.Index(n.x, n.y);
                int cost = Map.Terrain.Cost(Map, n.x, n.y, unit.MovementType);
                int next = d + cost;
                if (cost >= 99 || next > unit.Move || At(n.x, n.y) != null || (dist.TryGetValue(i, out int old) && old <= next)) continue;
                dist[i] = next; q.Enqueue(n, next);
            }
        }
        return dist;
    }
    public string MoveTo(Unit u, int x, int y)
    {
        if (!Map.Contains(x, y) || (x == u.X && y == u.Y) || !Reachable(u).ContainsKey(Map.Index(x, y))) return "目标不可达或本回合已移动。";
        u.X = x; u.Y = y; u.Moved = true; return u.Name + "完成移动。";
    }
    public string Fire(Unit u, Unit target)
    {
        if (!Units.Contains(u) || !Units.Contains(target) || Winner != null || u.Hp <= 0 || target.Hp <= 0 || u.Team != Team || u.Attacked || u.Team == target.Team)
            return "当前无法攻击。";
        if (Math.Abs(u.X - target.X) + Math.Abs(u.Y - target.Y) > u.Range) return "目标超出射程。";
        int damage = Math.Max(1, u.Attack - target.Defense);
        target.Hp = Math.Max(0, target.Hp - damage); u.Attacked = true;
        return $"{u.Name} → {target.Name}：{damage} 点伤害。" + (Winner is int winner ? $" {(winner == 0 ? "蓝" : "红")}队获胜。" : "");
    }
    public void EndTurn()
    {
        if (Winner != null) return;
        Team = 1 - Team; if (Team == 0) Round++;
        foreach (var u in Units.Where(u => u.Team == Team)) { u.Moved = false; u.Attacked = false; }
    }
    public void Validate()
    {
        if (Map == null || Units == null || Units.Any(u => u == null)) throw new InvalidDataException("演练地图或单位为空。");
        Map.Validate();
        if (Version != 1 || RuleSet != "pc-sandbox-v1" || Team is < 0 or > 1 || Round < 1 || Units.Count < 2 || Units.Count > 256)
            throw new InvalidDataException("演练存档结构无效。");
        if (Units.Any(u => string.IsNullOrWhiteSpace(u.Id) || string.IsNullOrWhiteSpace(u.Name) || u.Team is < 0 or > 1 || !Map.Contains(u.X, u.Y) ||
            u.MaxHp is < 1 or > 100000 || u.Hp < 0 || u.Hp > u.MaxHp || u.Move is < 0 or > 64 || u.Range is < 1 or > 64 ||
            u.Attack is < 1 or > 10000 || u.Defense is < 0 or > 10000 || u.MovementType is < 0 or > 5 || (u.Hp > 0 && Map.Terrain.Cost(Map, u.X, u.Y, u.MovementType) >= 99)))
            throw new InvalidDataException("单位数值或位置无效。");
        if (Units.Select(u => u.Id).Distinct().Count() != Units.Count || Units.Where(u => u.Hp > 0).GroupBy(u => (u.X, u.Y)).Any(g => g.Count() > 1))
            throw new InvalidDataException("单位 ID 或位置重复。");
    }
    public void Save(string path) { Validate(); AtomicFile.Write(path, JsonSerializer.Serialize(this, MapDocument.JsonOptions)); }
    public static Battle Load(string path)
    {
        var b = JsonSerializer.Deserialize<Battle>(File.ReadAllText(path)) ?? throw new InvalidDataException("空存档。");
        b.Validate(); return b;
    }
}

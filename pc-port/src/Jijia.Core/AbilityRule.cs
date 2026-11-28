namespace Jijia.Core;

public sealed record RuleEffect(string Hook, string Value, string Condition = "1");
public sealed class AbilityRule
{
    public string RequiredLevel { get; set; } = "1";
    public string Cost { get; set; } = "0";
    public string Range { get; set; } = "0";
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public int TargetRadius { get; set; }
    public string Duration { get; set; } = "1";
    public string Condition { get; set; } = "1";
    public string Target { get; set; } = "self";
    public const int MaxRangeCells = 1024;
    public List<GridOffset> RangeCells { get; set; } = [];
    public bool Passive { get; set; }
    public bool Consumable { get; set; }
    public bool EndsAction { get; set; }
    public string UnavailableReason { get; set; } = "";
    public List<RuleEffect> Effects { get; set; } = [];
    public static readonly HashSet<string> Hooks = ["turn.magazineCapacity", "hp.add", "hp.damage", "ap.add", "movement.add", "ap.max", "ap.regen", "accuracy.add", "critical.add", "hits.add", "volleys", "alternate", "alternate.all", "firstStrike", "moveFire", "stationary", "ignoreShield", "counter.percent", "preferCounter", "onHit.suppressCounter", "onHit.root", "survive", "root", "silence", "disarm", "ignoreFriends", "ignoreTerrain", "pierce", "safeArea"];
    public void Validate()
    {
        if (Target is not ("self" or "ally" or "enemy" or "cell" or "all-enemies" or "all-allies") || Effects == null || Effects.Count > 64) throw new InvalidDataException("效果规则无效。");
        if (RangeCells is { Count: > MaxRangeCells })
            throw new InvalidDataException($"技能或物品的作用格最多可选择 {MaxRangeCells} 格。");
        if (TargetRadius is < 0 or > 999 || TargetRadius > 0 && Target is not ("ally" or "enemy"))
            throw new InvalidDataException("目标周围半径须为0至999，仅指定友军或敌军时可设置正半径。");
        WeaponPattern.ValidateMask(RangeCells);
        foreach (string expression in new[] { RequiredLevel, Cost, Range, Duration, Condition }) RuleExpression.Validate(expression);
        foreach (var e in Effects) { if (!Hooks.Contains(e.Hook)) throw new InvalidDataException("未知效果钩子：" + e.Hook); RuleExpression.Validate(e.Value); RuleExpression.Validate(e.Condition); }
    }
}

// Binary format adapter only: runtime never branches on original skill IDs.
public static class OriginalAbilityRules
{
    public static AbilityRule Skill(SkillDefinition s)
    {
        var v = s.Values; var rule = new AbilityRule { RequiredLevel = v[1].ToString(), Cost = v[0].ToString(), Duration = Math.Max(0, v[2]).ToString(), Passive = v[2] == -1, Range = v[9].ToString(), Target = v[9] == 0 ? "self" : v[8] == 1 ? "enemy" : "ally", EndsAction = (s.Flags & (8192 | 16384 | 32768)) != 0 };
        void Add(string hook, int value, string condition = "1") { if (value != 0) rule.Effects.Add(new(hook, value.ToString(), condition)); }
        if (s.Id is >= 36 and <= 38) rule.EndsAction = true;
        string filter = (s.Flags & 16) == 0 ? "1" : string.Join(" || ", s.WeaponTypes.Select(t => "weapon.type == " + t)); if (filter == "") filter = "0";
        Add("hits.add", v[5], filter); Add("accuracy.add", v[6], filter); Add("critical.add", v[7], filter);
        if (v[3] == 2) Add("movement.add", v[4]); if (v[3] == 9) Add("ap.max", v[4]); if (v[3] == 10) Add("ap.regen", v[4]);
        if (v[10] != 0) Add("hp.add", v[10] * 10);
        string[] flags = ["safeArea", "volleys", "alternate", "firstStrike", "", "moveFire", "stationary", "ignoreShield", "preferCounter", "preferCounter", "onHit.suppressCounter", "onHit.root", "survive", "root", "silence", "disarm", "", "", "ignoreFriends", "ignoreTerrain", "pierce"];
        for (int bit = 0; bit < flags.Length; bit++) if ((s.Flags & (1 << bit)) != 0 && flags[bit] != "") Add(flags[bit], bit == 1 ? 2 : 1);
        if ((s.Flags & 256) != 0) Add("counter.percent", 50); if ((s.Flags & 512) != 0) Add("counter.percent", 100);
        if ((s.Flags & (65536 | 131072)) != 0) rule.UnavailableReason = "探索依赖尚未迁移的战役事件";
        return rule;
    }
    public static AbilityRule Item(WeaponDefinition w)
    {
        int hp = (w.Item?[2] ?? 0) * 10, ap = w.Item?[5] ?? 0;
        return new() { Cost = w.ApCost.ToString(), Duration = "0", Consumable = true, EndsAction = true,
            Condition = hp > 0 ? "target.hp < target.maxHp" : ap > 0 ? "target.ap < target.maxAp" : "0",
            Effects = hp > 0 ? [new("hp.add", hp.ToString())] : ap > 0 ? [new("ap.add", ap.ToString())] : [] };
    }
}

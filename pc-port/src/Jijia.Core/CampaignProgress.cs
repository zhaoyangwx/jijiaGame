using System.Text.Json;

namespace Jijia.Core;

public sealed record RecruitIdentity(string Id, string Name, int? Portrait, string Career, string Model);

public sealed class CharacterProgress
{
    public int Level { get; set; } = 1;
    public long Experience { get; set; }
    public long Points { get; set; }
    public int[] Allocated { get; set; } = [0, 0, 0, 0];
    public List<string>? Skills { get; set; }
    public List<string>? Equipment { get; set; }
    public List<int?>? ConsumableCounts { get; set; }
    public List<WeaponUpgrade>? Upgrades { get; set; }
    public MachineUpgrade Machine { get; set; } = new();
    public int? Palette { get; set; }
    public string? HomeBlueprint { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public RecruitIdentity? Recruit { get; set; }
    public int?[]? StatOverrides { get; set; }
    public int? HpOverride { get; set; }
    public int ValueHp(UnitBlueprint unit) => HpOverride ?? Machine.Endurance(unit.Hp);
    public int ValueStat(UnitBlueprint unit, int index) => StatOverrides?[index] ??
        (int)Math.Min(int.MaxValue, (long)Machine.Stat(index, unit.Stats[index]) + (index is >= 5 and <= 8 ? Allocated[index - 5] : 0));

    private static decimal ExactThreshold(int level) => (decimal)level * (200 + 25m * (level - 1)) / 2;
    public static long LevelThreshold(int level) => (long)Math.Min(long.MaxValue, ExactThreshold(level));
    public static CharacterProgress From(UnitBlueprint unit) => new() { Level = unit.Level, Experience = LevelThreshold(unit.Level - 1), HomeBlueprint = unit.Id };
    public CharacterProgress Copy() => new() { Level = Level, Experience = Experience, Points = Points, Allocated = [.. Allocated],
        Skills = Skills == null ? null : [.. Skills], Equipment = Equipment == null ? null : [.. Equipment],
        ConsumableCounts = ConsumableCounts == null ? null : [.. ConsumableCounts], Upgrades = Upgrades == null ? null : [.. Upgrades], Machine = Machine, Palette = Palette,
        HomeBlueprint = HomeBlueprint, Recruit = Recruit, StatOverrides = StatOverrides?.ToArray(), HpOverride = HpOverride };

    public bool GainExperience(int amount)
    {
        if (amount <= 0) return false;
        Experience += Math.Min(amount, long.MaxValue - Experience);
        int oldLevel = Level;
        int min = Level - 1, max = Level;
        while (ExactThreshold(max) <= Experience && max < int.MaxValue) max = (int)Math.Min(int.MaxValue, max * 2L);
        while (max - min > 1)
        {
            int middle = min + (max - min) / 2;
            if (ExactThreshold(middle) <= Experience) min = middle; else max = middle;
        }
        Level = Math.Max(Level, min + 1);
        Points += Math.Min((Level - oldLevel) * 5L, long.MaxValue - Points);
        return Level != oldLevel;
    }

    public bool Allocate(UnitBlueprint unit, int stat, bool free = false)
    {
        if (stat is < 5 or > 8 || !free && Points <= 0 || ValueStat(unit, stat) == int.MaxValue ||
            Allocated[stat - 5] == int.MaxValue) return false;
        Allocated[stat - 5]++;
        if (StatOverrides?[stat] is int edited) StatOverrides[stat] = edited + 1;
        if (!free) Points--;
        return true;
    }

    public string? LearnFailure(ContentRegistry content, UnitBlueprint unit, string id, bool free = false)
    {
        if (!content.Skills.TryGetValue(id, out var skill) || (!free && !skill.UniversallyLearnable && !unit.SkillPool.Contains(id))) return "此机体无法习得";
        var learned = Skills ?? unit.Skills;
        if (learned.Contains(id)) return "已习得";
        if (free) return null;
        if (CoveredByHigherSkill(content, unit, id)) return "已习得更高阶技能";
        if (Level < skill.Values[1]) return "等级不足";
        if (PreviousSkill(skill) is string predecessor && !learned.Contains(predecessor)) return "需要前一阶技能";
        if (!AvailableSkills(content, unit).Contains(id)) return "尚未解锁";
        if (Points < Math.Max(0, skill.Values[11])) return "剩余点数不足";
        return null;
    }

    private const int SkillUpgradeFlag = 1 << 22;

    private static string? PreviousSkill(SkillDefinition skill) =>
        skill.UpgradeFrom ?? ((skill.Flags & SkillUpgradeFlag) != 0 ? $"original:skill:{skill.Id - 1}" : null);

    public IEnumerable<string> AvailableSkills(ContentRegistry content, UnitBlueprint unit)
    {
        var learned = Skills ?? unit.Skills;
        var originalLevelNotices = new HashSet<int>();
        foreach (string id in unit.SkillPool.Union(content.Skills.Where(entry => entry.Value.UniversallyLearnable).Select(entry => entry.Key)))
        {
            var skill = content.Skills[id];
            if (skill.Values[1] > Level) continue;
            // c.a(true) reports the first entry scheduled for that original level. A rank can
            // also be offered after its predecessor is learned, as in c.a(g).
            bool first = skill.UniversallyLearnable || !id.StartsWith("original:skill:", StringComparison.Ordinal) || originalLevelNotices.Add(skill.Values[1]);
            string? previous = PreviousSkill(skill);
            if (learned.Contains(id) || CoveredByHigherSkill(content, unit, id)) continue;
            if (previous == null ? first : learned.Contains(previous)) yield return id;
        }
    }

    public bool UnlockedSkillOnPromotion(ContentRegistry content, UnitBlueprint unit, int previousLevel) =>
        AvailableSkills(content, unit).Any(id => content.Skills[id].Values[1] > previousLevel);

    public bool CoveredByHigherSkill(ContentRegistry content, UnitBlueprint unit, string id)
    {
        var learned = Skills ?? unit.Skills;
        foreach (string higher in learned)
        {
            var visited = new HashSet<string>(StringComparer.Ordinal);
            for (string? previous = higher; previous != null && visited.Add(previous) && content.Skills.TryGetValue(previous, out var rank);
                 previous = PreviousSkill(rank))
                if (previous == id && previous != higher) return true;
        }
        return false;
    }

    public bool Learn(ContentRegistry content, UnitBlueprint unit, string id, bool free = false)
    {
        if (LearnFailure(content, unit, id, free) != null) return false;
        var skill = content.Skills[id];
        Skills ??= [.. unit.Skills];
        if (!free)
        {
            Points -= Math.Max(0, skill.Values[11]);
            var visited = new HashSet<string>(StringComparer.Ordinal) { id };
            for (string? previous = PreviousSkill(skill); previous != null && visited.Add(previous) &&
                 content.Skills.TryGetValue(previous, out var lower); previous = PreviousSkill(lower))
            {
                Skills.Remove(previous);
            }
        }
        Skills.Add(id);
        Skills.Sort((left, right) =>
        {
            int order = content.Skills[left].Id.CompareTo(content.Skills[right].Id);
            return order != 0 ? order : StringComparer.Ordinal.Compare(left, right);
        });
        return true;
    }

    public void Validate(ContentRegistry content)
    {
        if (Recruit is { } recruit &&
            (string.IsNullOrWhiteSpace(recruit.Id) || !recruit.Id.StartsWith("pc:recruit:", StringComparison.Ordinal) ||
             string.IsNullOrWhiteSpace(recruit.Name) || recruit.Name.Length > 40 || string.IsNullOrWhiteSpace(recruit.Career) ||
             string.IsNullOrWhiteSpace(recruit.Model) || recruit.Portrait is < 1 or > 15 ||
             HomeBlueprint == null || !content.Units.ContainsKey(HomeBlueprint)))
            throw new InvalidDataException("招募队员资料无效。");
        if (Level < 1 || Experience < 0 || Points < 0 || Allocated == null || Allocated.Length != 4 || Allocated.Any(n => n < 0)
            || Skills?.Distinct().Count() != Skills?.Count || Equipment is { Count: > 64 }
            || Skills?.Any(id => !content.Skills.ContainsKey(id)) == true || Equipment?.Any(id => !content.Weapons.ContainsKey(id)) == true)
            throw new InvalidDataException("角色成长数据无效。");
        if (Machine == null || Machine.Hp < 0 || Machine.Armor < 0 || Machine.Speed < 0 || Machine.Weight < 0 || Palette is < 0 or > 4 ||
            HpOverride is < 1 || StatOverrides is { } values && (values.Length != 11 || values.Any(value => value is < 0)))
            throw new InvalidDataException("机体改造或涂装数据无效。");
        if (Upgrades != null && (Equipment == null || Equipment.Count != Upgrades.Count || Upgrades.Any(u => u == null || u.Damage < 0 || u.Accuracy < 0)))
            throw new InvalidDataException("武器改造数据无效。");
        if (ConsumableCounts != null && (Equipment == null || Equipment.Count != ConsumableCounts.Count ||
            ConsumableCounts.Where((n, i) => n.HasValue && (content.Weapons[Equipment[i]].Item == null || n < -1 || n > content.Weapons[Equipment[i]].Count || n == -1 && content.Weapons[Equipment[i]].Count != -1)).Any()))
            throw new InvalidDataException("战役物品数量无效。");
    }
}

public sealed class CampaignDefinition
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<string> Stages { get; set; } = [];
    public List<string> Opening { get; set; } = [];
    public List<DialogueLine>? OpeningDialogue { get; set; }
    public List<DialogueLine> Ending { get; set; } = [];
    [System.Text.Json.Serialization.JsonIgnore]
    public Dictionary<string, List<DialogueLine>> PostMissionDialogue { get; } = [];
}

public sealed partial class CampaignSave
{
    public string Campaign { get; set; } = "";
    public string ContentHash { get; set; } = "";
    public int Stage { get; set; }
    public long Money { get; set; } = 5000;
    public HashSet<string> SettledPractice { get; set; } = new(StringComparer.Ordinal);
    public HashSet<string> SettledReplays { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<string, CharacterProgress> TemporaryProfiles { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<string, CharacterProgress> Roster { get; set; } = new(StringComparer.Ordinal);
    public List<DialogueLine> StoryHistory { get; set; } = [];

    public static string CharacterKey(UnitBlueprint unit) => unit.RecruitKey ??
        (unit.CharacterId is int id ? "original:character:" + id : unit.Id);

    public string RecruitMember(ContentRegistry content, string blueprintId, string name, int? portrait, string career, string model)
    {
        if (!content.Campaigns.TryGetValue(Campaign, out var campaign) || Stage < campaign.Stages.Count ||
            !content.Units.TryGetValue(blueprintId, out var blueprint) || Roster.Count >= 256)
            throw new InvalidOperationException("当前无法购买新机体。");
        string key = "pc:recruit:" + Guid.NewGuid().ToString("N");
        var profile = CharacterProgress.From(blueprint);
        profile.Recruit = new(key, name.Trim(), portrait, career, model);
        profile.Validate(content);
        Roster.Add(key, profile);
        return key;
    }
    public static CampaignSave Create(ContentRegistry content, CampaignDefinition definition)
    {
        var save = new CampaignSave { Campaign = definition.Id, ContentHash = content.CampaignFingerprint };
        var scene = content.Scenarios[definition.Stages[0]];
        foreach (var unit in (scene.CampaignSpawns ?? scene.Spawns).Where(spawn => spawn.Team == 0 && !spawn.Temporary).Select(spawn => content.Units[spawn.Blueprint]))
            save.Roster.TryAdd(CharacterKey(unit), CharacterProgress.From(unit));
        return save;
    }

    public void FinishStage(TacticalBattle battle)
    {
        var scenario = battle.Content.Campaigns[Campaign];
        if (battle.Content.CampaignFingerprint != ContentHash || battle.State.FixedCampaignRoster || Stage >= scenario.Stages.Count || scenario.Stages[Stage] != battle.State.Scenario || battle.State.Mode != BattleMode.Campaign ||
            battle.State.Winner != battle.State.Alliances[0] || battle.CanChooseCollection(0)) return;
        SettleBattle(battle);
        TemporaryProfiles.Clear();
        Stage++;
    }

    public bool FinishPractice(TacticalBattle battle)
    {
        if (battle.Content.CampaignFingerprint != ContentHash || battle.State.Mode != BattleMode.Practice || battle.State.Winner != battle.State.Alliances[0] ||
            battle.CanChooseCollection(0) || !SettledPractice.Add($"{battle.State.Scenario}/{battle.State.InitialSeed}")) return false;
        SettleBattle(battle);
        return true;
    }

    public bool FinishReplay(TacticalBattle battle)
    {
        var stages = battle.Content.Campaigns[Campaign].Stages;
        if (Stage < stages.Count || !battle.State.FixedCampaignRoster || !stages.Contains(battle.State.Scenario) ||
            battle.Content.CampaignFingerprint != ContentHash || battle.State.Winner != battle.State.Alliances[0] ||
            battle.CanChooseCollection(0) || !SettledReplays.Add($"{battle.State.Scenario}/{battle.State.InitialSeed}")) return false;
        SettleBattle(battle);
        return true;
    }

    private void SettleBattle(TacticalBattle battle)
    {
        foreach (var unit in battle.State.Units.Where(u => u.Team == 0 && !u.Temporary && u.Progress != null))
        {
            string key = CharacterKey(battle.Blueprint(unit));
            if (battle.State.FixedCampaignRoster && !Roster.ContainsKey(key)) continue;
            var progress = unit.Progress!.Copy();
            var kept = unit.Weapons.Where(slot => battle.Content.Weapons[slot.Definition].Item == null || slot.Ammo != 0).ToArray();
            progress.Upgrades = kept.Select(slot => new WeaponUpgrade(slot.DamageUpgrade, slot.AccuracyUpgrade)).ToList();
            progress.Equipment = kept
                .Select(slot => slot.Definition).ToList();
            progress.ConsumableCounts = kept
                .Select(slot => battle.Content.Weapons[slot.Definition].Item != null ? (int?)slot.Ammo : null).ToList();
            Roster[key] = progress;
        }
        var scenario = battle.Content.Scenarios[battle.State.Scenario];
        Credit(battle.State.FoundMoney); Credit(scenario.VictoryMoney);
        Warehouse.AddRange(battle.State.FoundEquipment);
        Warehouse.AddRange(scenario.VictoryItems.Select(id => new StoredEquipment(id,
            battle.Content.Weapons[id].Item == null ? null : battle.Content.Weapons[id].Count)));
    }

    public void Validate(ContentRegistry content)
    {
        if (ContentHash != content.CampaignFingerprint || !content.Campaigns.TryGetValue(Campaign, out var definition) || Stage < 0 || Stage > definition.Stages.Count
            || Money < 0 || Roster == null || Roster.Count is < 1 or > 256 || TemporaryProfiles == null ||
            StoryHistory == null || StoryHistory.Any(line => line == null || line.Text == null) ||
            TemporaryProfiles.Keys.Any(id => !content.Units.ContainsKey(id)) || SettledPractice == null || SettledReplays == null || Warehouse == null ||
            Warehouse.Any(item => item == null || !content.Weapons.TryGetValue(item.Item, out var definition) ||
                item.Count is int count && (definition.Item == null || count < -1 || count > definition.Count) ||
                item.Upgrade is { } upgrade && (upgrade.Damage < 0 || upgrade.Accuracy < 0)))
            throw new InvalidDataException("战役存档或内容版本无效。");
        foreach (var (key, profile) in Roster)
        {
            profile.Validate(content);
            if (profile.Recruit is { } recruit && recruit.Id != key) throw new InvalidDataException("招募队员编号与名册不一致。");
        }
        foreach (var profile in TemporaryProfiles.Values) profile.Validate(content);
    }

    public void Save(ContentRegistry content, string path) { Validate(content); AtomicFile.Write(path, JsonSerializer.Serialize(this, MapDocument.JsonOptions)); }
    public static CampaignSave Load(ContentRegistry content, string path, Func<bool>? ignoreContentVersion = null)
    {
        var save = JsonSerializer.Deserialize<CampaignSave>(File.ReadAllText(path)) ?? throw new InvalidDataException("战役存档为空。");
        if (new[] { "original-core-v1/2026-11-18.11", "original-core-v1/2026-11-18.12", "original-core-v1/2026-11-18.13" }
            .Any(rules => save.ContentHash == content.FingerprintWithRules(rules, includeEditorOverrides: false)))
        {
            save.ContentHash = content.CampaignFingerprint;
            if (save.Campaign == "original:campaign")
                foreach (string key in new[] { "original:character:10", "original:character:11" })
                    if (save.Roster.TryGetValue(key, out var profile) && TacticalBattle.RosterBlueprint(content, key, profile) is not { Kind: 0 })
                        save.Roster.Remove(key);
        }
        else if (new[] { "original-core-v1/2026-11-18.14", "original-core-v1/2026-11-18.15", "original-core-v1/2026-11-18.16", "original-core-v1/2026-11-19.17", "original-core-v1/2026-11-19.18", "original-core-v1/2026-11-19.19", "original-core-v1/2026-11-19.20", "original-core-v1/2026-11-19.21", "original-core-v1/2026-11-19.22", "original-core-v1/2026-11-19.23", "original-core-v1/2026-11-24.24", "original-core-v1/2026-11-24.26", "original-core-v1/2026-11-24.28" }
            .Any(rules => save.ContentHash == content.FingerprintWithRules(rules, includeEditorOverrides: false)))
            save.ContentHash = content.CampaignFingerprint;
        if (save.ContentHash != content.CampaignFingerprint)
        {
            if (ignoreContentVersion == null) throw new InvalidDataException("战役存档的内容版本与当前资源不同。");
            if (!ignoreContentVersion()) throw new OperationCanceledException();
            save.ContentHash = content.CampaignFingerprint;
            save.ReconcileItemCounts(content);
        }
        save.Validate(content);
        save.RemoveDepletedConsumables(content);
        return save;
    }

    private void RemoveDepletedConsumables(ContentRegistry content)
    {
        foreach (var profile in Roster.Values.Concat(TemporaryProfiles.Values))
        {
            if (profile.Equipment is not { } equipment || profile.ConsumableCounts is not { } counts) continue;
            for (int i = counts.Count - 1; i >= 0; i--)
            {
                if (counts[i] != 0 || content.Weapons[equipment[i]].Rule is not { Consumable: true }) continue;
                equipment.RemoveAt(i);
                counts.RemoveAt(i);
                profile.Upgrades?.RemoveAt(i);
            }
        }
        Warehouse.RemoveAll(item => item.Count == 0 && content.Weapons[item.Item].Rule is { Consumable: true });
    }

    private void ReconcileItemCounts(ContentRegistry content)
    {
        int? Count(string id, int? previous)
        {
            if (previous is not int count || count < -1 || !content.Weapons.TryGetValue(id, out var weapon)) return previous;
            if (weapon.Item == null) return null;
            if (weapon.Count == -1) return -1;
            return count == -1 ? weapon.Count : Math.Min(count, weapon.Count);
        }
        foreach (var profile in (Roster?.Values.AsEnumerable() ?? []).Concat(TemporaryProfiles?.Values.AsEnumerable() ?? []))
        {
            if (profile?.Equipment is not { } equipment || profile.ConsumableCounts is not { } counts || equipment.Count != counts.Count) continue;
            for (int i = 0; i < counts.Count; i++) counts[i] = Count(equipment[i], counts[i]);
        }
        if (Warehouse == null) return;
        for (int i = 0; i < Warehouse.Count; i++)
            if (Warehouse[i] is { } item) Warehouse[i] = item with { Count = Count(item.Item, item.Count) };
    }
}

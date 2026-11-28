using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Jijia.Core;

public sealed class UnitBlueprint
{
    public const int MaxBaseHp = 10000;
    [System.Text.Json.Serialization.JsonIgnore] public string? RecruitKey { get; private set; }
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public int? CharacterId { get; set; }
    public int? Portrait { get; set; }
    public int MachineId { get; set; }
    public int Kind { get; set; }
    public int[] Stats { get; set; } = [];
    public int Hp { get; set; }
    public int Level { get; set; } = 1;
    public int MovementType { get; set; }
    public int WeaponMask { get; set; } = 1023;
    public string Sprite { get; set; } = "100";
    public string AssetVersion { get; set; } = "primary";
    public int Palette { get; set; }
    public List<string> Weapons { get; set; } = [];
    public List<string> Skills { get; set; } = [];
    public List<string> SkillPool { get; set; } = [];
    public int Upgrade { get; set; }
    public string? CarriedReward { get; set; }
    public Dictionary<string, int> Actions { get; set; } = new() { ["idle"] = 0, ["move"] = 1, ["melee"] = 2, ["ranged"] = 3, ["hit"] = 11, ["death"] = 12 };

    internal UnitBlueprint WithRecruit(RecruitIdentity recruit)
    {
        var unit = (UnitBlueprint)MemberwiseClone();
        unit.RecruitKey = recruit.Id;
        unit.Name = $"{recruit.Name} / {recruit.Model}";
        unit.Portrait = recruit.Portrait;
        unit.CharacterId = null;
        unit.CarriedReward = null;
        return unit;
    }
}
public sealed record UnitSpawn(string Blueprint, int Team, int X, int Y, int OriginalTeam = 0,
    bool RosterOnly = false, bool Temporary = false, GridOffset? SlideFrom = null, bool Dormant = false,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] string? RosterKey = null, string? ScriptId = null);
public sealed class ScenarioDefinition
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Map { get; set; } = "";
    public string? CampaignName { get; set; }
    public List<UnitSpawn> Spawns { get; set; } = [];
    public string Notes { get; set; } = "仅原始部署与基础战斗；剧情/事件未接入。";
    public bool Ready { get; set; } = true;
    public Dictionary<int, int> Alliances { get; set; } = [];
    public List<VictoryRule> Victory { get; set; } = [];
    public List<SceneEventRule> Events { get; set; } = [];
    public List<SceneConversation> Conversations { get; set; } = [];
    public Dictionary<string, int> Variables { get; set; } = new(StringComparer.Ordinal);
    public List<SceneObjectiveSet> ObjectiveSets { get; set; } = [];
    public LegacySceneOverlay? LegacyScript { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool UseSceneScripts { get; set; }
    public List<FieldPickup> Pickups { get; set; } = [];
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool UseCustomPickups { get; set; }
    public long VictoryMoney { get; set; }
    public List<string> VictoryItems { get; set; } = [];
    public GridOffset? PracticeOrigin { get; set; }
    public EscortObjective? Escort { get; set; }
    public Dictionary<int, List<string>> DeathRewards { get; set; } = [];
    public List<UnitSpawn>? CampaignSpawns { get; set; }
    internal List<UnitSpawn>? ImportedSpawns;
    internal List<LegacyStageThread> StoryThreads = [];
    internal List<LegacyStageCue> OpeningCues = [];
    [System.Text.Json.Serialization.JsonIgnore]
    public LegacySceneOverlay? ImportedScript { get; internal set; }
}
public sealed record EscortObjective(string Blueprint, GridOffset Destination);
public sealed record VictoryRule(int Alliance, string Condition);
public sealed record MechModel(string Name, string Career, string Blueprint);

public sealed class ContentPack
{
    public Dictionary<string, LegacySceneScript> StorySources { get; set; } = new(StringComparer.Ordinal);
    public string Id { get; set; } = "";
    public string Version { get; set; } = "1.0.0";
    public Dictionary<string, string> Assets { get; set; } = [];
    public Dictionary<string, string> AssetBases { get; set; } = [];
    public Dictionary<string, WeaponDefinition> Weapons { get; set; } = [];
    public Dictionary<string, MechModel> Mechs { get; set; } = [];
    public Dictionary<string, SkillDefinition> Skills { get; set; } = [];
    public List<CampaignDefinition> Campaigns { get; set; } = [];
    public List<UnitBlueprint> Units { get; set; } = [];
    public List<ScenarioDefinition> Scenarios { get; set; } = [];
}

public sealed class ContentRegistry
{
    public Dictionary<string, MechModel> Mechs { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, UnitBlueprint> Units { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, WeaponDefinition> Weapons { get; } = new(StringComparer.Ordinal);
    internal Dictionary<string, string> AlternateModes { get; } = new(StringComparer.Ordinal);
    internal Dictionary<string, string> PrimaryModes { get; } = new(StringComparer.Ordinal);
    public string CanonicalWeapon(string id) => PrimaryModes.GetValueOrDefault(id, id);
    public string? AlternateWeapon(string id) => AlternateModes.GetValueOrDefault(CanonicalWeapon(id));
    public Dictionary<string, SkillDefinition> Skills { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, CampaignDefinition> Campaigns { get; } = new(StringComparer.Ordinal);
    internal Dictionary<string, LegacySceneScript> StorySources { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, ScenarioDefinition> Scenarios { get; } = new(StringComparer.Ordinal);
    public bool SupportsFreePlay(ScenarioDefinition scene) => scene.Ready ||
        scene.Id.StartsWith("original:m", StringComparison.Ordinal) &&
        (scene.CampaignSpawns is { Count: > 0 } ||
         scene.PracticeOrigin != null && Campaigns.ContainsKey("original:campaign"));
    public Dictionary<string, MapDocument> Maps { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> Assets { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> AssetBases { get; } = new(StringComparer.Ordinal);
    public List<string> Versions { get; } = [];
    public string Fingerprint { get; private set; } = "";
    public string ContentDirectory { get; private set; } = "";
    private readonly SortedDictionary<string, string> hashes = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> assetHashes = new(StringComparer.OrdinalIgnoreCase);
    public static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal string FingerprintWithRules(string rules, bool includeEditorOverrides = true)
    {
        var identity = new SortedDictionary<string, string>(hashes, StringComparer.Ordinal) { ["engine/rules"] = rules };
        if (!includeEditorOverrides)
            foreach (string key in identity.Keys.Where(key => key.StartsWith("editor/", StringComparison.Ordinal)).ToArray())
                identity.Remove(key);
        return Hash(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(identity)));
    }
    public string CampaignFingerprint { get; private set; } = "";
    public static string OriginalOverridesPath(string customPacks) =>
        Path.Combine(Path.GetDirectoryName(Path.GetFullPath(customPacks))!, "original-overrides.json");
    public static string MapOverridesDirectory(string customPacks) =>
        Path.Combine(Path.GetDirectoryName(Path.GetFullPath(customPacks))!, "map-overrides");

    public static ContentRegistry Load(string content, string? customPacks = null, string? draftPath = null, byte[]? draft = null,
        string? previewMap = null, MapDocument? preview = null, bool recompileOriginalStory = false)
    {
        var registry = new ContentRegistry { ContentDirectory = Path.GetFullPath(content) };
        bool IsDraft(string path) => string.Equals(Path.GetFullPath(path), draftPath, StringComparison.OrdinalIgnoreCase);
        string? overrides = customPacks == null ? null : OriginalOverridesPath(customPacks);
        byte[]? originalEdits = overrides == null ? null : IsDraft(overrides) ? draft : File.Exists(overrides) ? File.ReadAllBytes(overrides) : null;
        var catalog = LegacyCatalog.Read(File.ReadAllBytes(Path.Combine(content, "legacy", "fe")));
        registry.LoadPack(catalog, Path.Combine(content, "original.pack.json"), originalEdits: originalEdits,
            mapOverrides: customPacks == null ? null : MapOverridesDirectory(customPacks));
        if (customPacks != null && Directory.Exists(customPacks))
            foreach (string f in Directory.GetFiles(customPacks, "pack.json", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
                registry.LoadPack(catalog, f, IsDraft(f) ? draft : null);
        if (recompileOriginalStory)
        {
            foreach (var scene in registry.Scenarios.Values.Where(scene => scene.Id.StartsWith("original:", StringComparison.Ordinal)))
            {
                if (!scene.UseSceneScripts) continue;
                scene.UseSceneScripts = false;
                scene.Conversations.RemoveAll(block => block.Phase is "prologue" or "before-sortie" or "success" or "ending");
            }
        }
        LegacyScenarioData.Attach(registry);
        if (preview != null)
        {
            if (previewMap == null || !registry.Maps.ContainsKey(previewMap)) throw new InvalidDataException("当前地图未绑定场景。");
            preview.Validate();
            registry.Maps[previewMap] = preview.Clone();
            registry.hashes["editor/preview-map"] = Hash(JsonSerializer.SerializeToUtf8Bytes(preview));
        }
        registry.Validate();
        registry.Fingerprint = registry.FingerprintWithRules(TacticalBattle.Compatibility);
        registry.CampaignFingerprint = registry.FingerprintWithRules(TacticalBattle.Compatibility, includeEditorOverrides: false);
        return registry;
    }
    public static ContentPack ReadOriginalPack(string content, byte[]? overrides = null)
    {
        return MergeOriginal(File.ReadAllBytes(Path.Combine(content, "original.pack.json")), overrides,
            LegacyCatalog.Read(File.ReadAllBytes(Path.Combine(content, "legacy", "fe"))));
    }

    private static ContentPack MergeOriginal(byte[] bytes, byte[]? overrides, LegacyCatalog catalog)
    {
        var pack = JsonSerializer.Deserialize<ContentPack>(bytes) ?? throw new InvalidDataException("空内容包。");
        // Older packs describe their recruitable models through unit templates.
        // Materialise the same default entries on every load, before applying user edits.
        var machines = catalog.Machines.ToDictionary(m => m.Id);
        var characters = catalog.Characters.ToDictionary(c => c.Id);
        var candidates = pack.Units.Select(unit =>
        {
            string career = machines.GetValueOrDefault(unit.MachineId)?.Name ?? "自定义机体";
            string? designation = unit.CharacterId is int id ? characters.GetValueOrDefault(id)?.Description : null;
            string name = pack.Id == "original" ? string.IsNullOrWhiteSpace(designation) ? career : designation : unit.Name;
            return (unit, model: new MechModel(name, career, unit.Id));
        });
        foreach (var group in candidates.GroupBy(entry => (entry.unit.MachineId, entry.model.Name)))
        {
            var entry = group.OrderBy(e => e.unit.Level).ThenBy(e => e.unit.Kind != 0).ThenBy(e => e.unit.Id, StringComparer.Ordinal).First();
            pack.Mechs.TryAdd(entry.unit.Id + ":model", entry.model);
        }
        if (overrides == null) return pack;
        var edits = JsonSerializer.Deserialize<ContentPack>(overrides) ?? throw new InvalidDataException("默认资源覆盖文件为空。");
        if (edits.Id != pack.Id || edits.Assets.Count != 0 || edits.AssetBases.Count != 0 || edits.Campaigns.Count != 0 || edits.StorySources.Count != 0)
            throw new InvalidDataException("默认资源覆盖文件无效。");

        void Replace<T>(Dictionary<string, T> target, string id, T value)
        {
            if (!target.ContainsKey(id)) throw new InvalidDataException("无法覆盖未导入的 ID：" + id);
            target[id] = value;
        }
        void ReplaceList<T>(List<T> target, List<T> changes, Func<T, string> id)
        {
            if (changes.Select(id).Distinct(StringComparer.Ordinal).Count() != changes.Count)
                throw new InvalidDataException("默认资源覆盖 ID 重复。");
            foreach (var value in changes)
            {
                var index = target.FindIndex(entry => id(entry) == id(value));
                if (index < 0) throw new InvalidDataException("无法覆盖未导入的 ID：" + id(value));
                target[index] = value;
            }
        }

        foreach (var entry in edits.Mechs) Replace(pack.Mechs, entry.Key, entry.Value);
        foreach (var entry in edits.Weapons) Replace(pack.Weapons, entry.Key, entry.Value);
        foreach (var entry in edits.Skills) Replace(pack.Skills, entry.Key, entry.Value);
        ReplaceList(pack.Units, edits.Units, u => u.Id);
        foreach (var scenario in edits.Scenarios)
            scenario.ImportedSpawns = pack.Scenarios.FirstOrDefault(entry => entry.Id == scenario.Id)?.Spawns;
        ReplaceList(pack.Scenarios, edits.Scenarios, s => s.Id);
        return pack;
    }

    private void LoadPack(LegacyCatalog catalog, string path, byte[]? draft = null, byte[]? originalEdits = null, string? mapOverrides = null)
    {
        byte[] bytes = draft ?? File.ReadAllBytes(path);
        var pack = MergeOriginal(bytes, originalEdits, catalog);
        if (string.IsNullOrWhiteSpace(pack.Id) || !pack.Id.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_') || string.IsNullOrWhiteSpace(pack.Version) || Versions.Any(v => v.StartsWith(pack.Id + "@", StringComparison.Ordinal)))
            throw new InvalidDataException("内容包标识无效或重复。");
        Versions.Add(pack.Id + "@" + pack.Version); hashes.Add(pack.Id + "/manifest", Hash(bytes));
        if (originalEdits != null) hashes.Add("editor/original-overrides", Hash(originalEdits));
        string root = Path.GetDirectoryName(Path.GetFullPath(path))!;
        if ((new DirectoryInfo(root).Attributes & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("内容包根目录不能是链接。");
        string Resolve(string relative)
        {
            LegacyResources.ValidateName(relative);
            string full = Path.GetFullPath(Path.Combine(root, relative));
            if (!full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("内容包路径越界。");
            var p = new FileInfo(full);
            for (FileSystemInfo? node = p; node != null && node.FullName != root; node = node is FileInfo fi ? fi.Directory : ((DirectoryInfo)node).Parent)
                if ((node.Attributes & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("内容包不能通过链接访问外部资源。");
            byte[] data = File.ReadAllBytes(full); string hash = Hash(data); hashes[pack.Id + "/file/" + relative] = hash; assetHashes[full] = hash; return full;
        }
        void Scoped(string id) { if (!id.StartsWith(pack.Id + ":", StringComparison.Ordinal)) throw new InvalidDataException("新增 ID 必须使用内容包命名空间。"); }
        foreach (var e in pack.Mechs) { Scoped(e.Key); if (!Mechs.TryAdd(e.Key, e.Value)) throw new InvalidDataException("重名机甲 ID。"); }
        foreach (var e in pack.Weapons) { Scoped(e.Key); if (!Weapons.TryAdd(e.Key, e.Value)) throw new InvalidDataException("重名武器 ID。"); }
        foreach (var e in pack.Skills) { Scoped(e.Key); if (!Skills.TryAdd(e.Key, e.Value)) throw new InvalidDataException("重名技能 ID。"); }
        if (pack.StorySources.Count != 0)
        {
            if (pack.Id != "original") throw new InvalidDataException("原始脚本资料只由默认内容包提供。");
            foreach (var story in pack.StorySources) StorySources.Add(story.Key, story.Value);
        }
        foreach (var campaign in pack.Campaigns) { Scoped(campaign.Id); if (!Campaigns.TryAdd(campaign.Id, campaign)) throw new InvalidDataException("重名战役 ID。"); }
        foreach (var u in pack.Units) { Scoped(u.Id); if (!Units.TryAdd(u.Id, u)) throw new InvalidDataException("重名角色 ID。"); }
        foreach (var e in pack.Assets) { Scoped(e.Key); if (!Assets.TryAdd(e.Key, Resolve(e.Value))) throw new InvalidDataException("重名素材版本 ID。"); }
        foreach (var e in pack.AssetBases) { Scoped(e.Key); if (!AssetBases.TryAdd(e.Key, e.Value)) throw new InvalidDataException("重名素材版本。"); }
        foreach (var scenario in pack.Scenarios)
        {
            Scoped(scenario.Id); string mapKey = pack.Id + ":map:" + scenario.Map;
            if (!Maps.ContainsKey(mapKey))
            {
                string imported = Resolve(scenario.Map);
                var map = MapDocument.Load(imported);
                if (mapOverrides != null)
                {
                    string edited = Path.Combine(mapOverrides, Path.GetFileName(imported));
                    if (File.Exists(edited))
                    {
                        if ((File.GetAttributes(edited) & FileAttributes.ReparsePoint) != 0 ||
                            (File.GetAttributes(mapOverrides) & FileAttributes.ReparsePoint) != 0)
                            throw new InvalidDataException("地图覆盖文件不能通过链接加载。");
                        byte[] editedBytes = File.ReadAllBytes(edited);
                        var replacement = JsonSerializer.Deserialize<MapDocument>(editedBytes) ?? throw new InvalidDataException("地图覆盖文件为空。");
                        replacement.Validate();
                        if (replacement.Width != map.Width || replacement.Height != map.Height || replacement.Atlas != map.Atlas)
                            throw new InvalidDataException("地图覆盖的尺寸或图集与原始场景不一致。");
                        replacement.OriginalTrailer = map.OriginalTrailer;
                        map = replacement;
                        hashes.Add("editor/map/" + scenario.Map, Hash(editedBytes));
                    }
                }
                Maps.Add(mapKey, map);
            }
            scenario.Map = mapKey;
            if (!Scenarios.TryAdd(scenario.Id, scenario)) throw new InvalidDataException("重名关卡 ID。");
        }
        // Original sprite dictionaries are interpreted from these files; pin their actual bytes as part of the match identity.
        if (pack.Id == "original")
            foreach (string f in Directory.GetFiles(Path.Combine(root, "legacy")).Order(StringComparer.Ordinal))
            { string hash = Hash(File.ReadAllBytes(f)); hashes[pack.Id + "/legacy/" + Path.GetFileName(f)] = hash; assetHashes[Path.GetFullPath(f)] = hash; }
    }
    public void Validate()
    {
        if (Units.Count == 0 || Scenarios.Count == 0) throw new InvalidDataException("内容包没有角色或关卡。");
        foreach (var (id, model) in Mechs)
            if (model == null || string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.Career) ||
                string.IsNullOrWhiteSpace(model.Blueprint) || !Units.ContainsKey(model.Blueprint))
                throw new InvalidDataException("机甲型号、职业或机体模板无效：" + id);
        foreach (var u in Units.Values)
        {
            if (string.IsNullOrWhiteSpace(u.Name) || u.Stats == null || u.Weapons == null || u.Skills == null || u.Actions == null || u.Stats.Length != 11 || u.Stats.Any(n => n is < 0 or > 99) || u.Hp is < 1 or > UnitBlueprint.MaxBaseHp ||
                u.MovementType is < 0 or > 5 || u.Palette is < 0 or > 4 || u.Level is < 1 or > 99 || u.Upgrade is < 0 or > 99 || u.Weapons.Any(w => !Weapons.ContainsKey(w)) || u.Skills.Any(s => !Skills.ContainsKey(s)) || u.SkillPool == null || u.SkillPool.Any(s => !Skills.ContainsKey(s)))
                throw new InvalidDataException("角色定义无效：" + u.Id);
            string asset = u.AssetVersion + ":" + u.Sprite + ".spr";
            if (!File.Exists(ResolveAsset(u.AssetVersion, u.Sprite + ".spr"))) throw new InvalidDataException("缺少显式素材版本：" + asset);
        }
        foreach (var w in Weapons.Values)
            if (w.Type is < 0 or > 10 || w.Count is < -1 or > 99 || w.ApCost is < 0 or > 99 || w.Combat is { Length: not 12 } || w.Item is { Length: not 6 } || (w.Combat == null) == (w.Item == null)) throw new InvalidDataException("武器定义无效。");
        foreach (var w in Weapons.Values) w.Pattern?.Validate();
        foreach (var s in Skills.Values)
            if (s.Values == null || s.Values.Length != 12 || s.WeaponTypes == null || s.Values[0] is < 0 or > 99) throw new InvalidDataException("技能定义无效。");
        foreach (var skill in Skills.Values) { if (skill.Rule == null) throw new InvalidDataException("技能缺少表达式规则。"); skill.Rule.Validate();
            if (skill.UpgradeFrom is string predecessor && !Skills.ContainsKey(predecessor)) throw new InvalidDataException("技能的前阶不存在：" + predecessor);
            byte[] icon = File.ReadAllBytes(ResolveAsset(skill.IconAssetVersion, skill.IconSheet + ".sp"));
            if (icon.Length < 3 || skill.Icon < 0 || skill.Icon >= icon[0] || icon.Length < 3 + icon[0] * 2 || icon[1] == 0 || icon[2] == 0) throw new InvalidDataException("技能图标定义无效。");
            ResolveAsset(skill.IconAssetVersion, skill.IconSheet + ".png");
        }
        foreach (var item in Weapons.Values.Where(w => w.Item != null)) { if (item.Rule == null) throw new InvalidDataException("物品缺少表达式规则。"); item.Rule.Validate(); }
        foreach (var s in Scenarios.Values)
        {
            var map = Maps[s.Map];
            if (s.Pickups == null || s.Pickups.Count > 256 || s.Pickups.Any(p => p == null || string.IsNullOrWhiteSpace(p.Id)
                || !map.Contains(p.X, p.Y) || p.Item != null && !Weapons.ContainsKey(p.Item) || p.MinimumMoney < 0 || p.MaximumMoney is int max && max < p.MinimumMoney
                || p.Choices?.Any(choice => choice.Chance < 0 || choice.Item != null && !Weapons.ContainsKey(choice.Item)) == true)
                || s.Pickups.Select(p => p.Id).Distinct(StringComparer.Ordinal).Count() != s.Pickups.Count)
                throw new InvalidDataException("场景拾取物无效：" + s.Id);
            if (s.VictoryMoney < 0 || s.VictoryItems.Any(id => !Weapons.ContainsKey(id)) || s.DeathRewards.Values.Any(ids => ids.Any(id => !Weapons.ContainsKey(id))) ||
                s.PracticeOrigin is { } origin && !map.Contains(origin.X, origin.Y)) throw new InvalidDataException("场景奖励或演习部署无效：" + s.Id);
            if (s.Events == null || s.Events.Count > 256 || s.Events.Any(e => e == null) || s.Events.Select(e => e.Id).Distinct(StringComparer.Ordinal).Count() != s.Events.Count)
                throw new InvalidDataException("场景事件重复或无效：" + s.Id);
            SceneRules.Validate(s, map);
            if (map.Atlas == "original") ResolveAsset(map.AssetVersion, "m.p");
            if (s.ImportedSpawns != null && s.CampaignSpawns?.Any(spawn => spawn.Team is < 0 or > 3 ||
                !Units.ContainsKey(spawn.Blueprint) || !map.Contains(spawn.X, spawn.Y) || spawn.RosterKey != null) == true)
                throw new InvalidDataException("剧情部署无效：" + s.Id);
            if (!s.Ready) continue;
            if (s.Spawns.Count < 2 || s.Spawns.Select(p => p.Team).Distinct().Count() is < 2 or > 4 || s.Spawns.Any(p => p.Team is < 0 or > 3 || !Units.ContainsKey(p.Blueprint) || !map.Contains(p.X, p.Y)) || s.Spawns.GroupBy(p => (p.X, p.Y)).Any(g => g.Count() > 1))
                throw new InvalidDataException("关卡部署无效：" + s.Id);
            if (s.Spawns.Select(p => s.Alliances.GetValueOrDefault(p.Team, p.Team)).Distinct().Count() < 2) throw new InvalidDataException("关卡至少需要两个敌对阵营。");
            var alliances = s.Spawns.Select(p => s.Alliances.GetValueOrDefault(p.Team, p.Team)).ToHashSet();
            if (s.Victory == null || s.Victory.Count > 32 || s.Victory.Any(rule => rule == null || !alliances.Contains(rule.Alliance)))
                throw new InvalidDataException("关卡胜利条件的阵营无效：" + s.Id);
            if (s.Escort is { } escort && (escort.Destination == null || !map.Contains(escort.Destination.X, escort.Destination.Y)
                || s.Spawns.Count(spawn => spawn.Blueprint == escort.Blueprint && spawn.Team == 0 && spawn.Temporary && !spawn.Dormant) != 1
                || map.Terrain.Cost(map, escort.Destination.X, escort.Destination.Y, Units[escort.Blueprint].MovementType) >= 99))
                throw new InvalidDataException("护送目标无效：" + s.Id);
            foreach (var rule in s.Victory) RuleExpression.Validate(rule.Condition);
        }
        foreach (string profile in AssetBases.Keys) ResolveAsset(profile, "all.fr");
        foreach (var campaign in Campaigns.Values)
            if (string.IsNullOrWhiteSpace(campaign.Name) || campaign.Stages.Count is < 1 or > 256 || campaign.Opening.Count > 256 ||
                campaign.Stages.Any(id => !Scenarios.TryGetValue(id, out var scenario) ||
                    (scenario.CampaignSpawns is not { Count: > 0 } && (!scenario.Ready || !scenario.Spawns.Any(spawn => spawn.Team == 0)))))
                throw new InvalidDataException("战役定义无效：" + campaign.Id);
    }
    public string ResolveAsset(string profile, string name)
    {
        LegacyResources.ValidateName(name); var seen = new HashSet<string>();
        while (profile != "primary")
        {
            if (!seen.Add(profile)) throw new InvalidDataException("素材版本继承循环。");
            if (Assets.TryGetValue(profile + ":" + name, out string? path)) return Pinned(path);
            if (!AssetBases.TryGetValue(profile, out string? parent)) throw new InvalidDataException("素材版本缺少资源且未声明继承：" + profile + ":" + name);
            profile = parent;
        }
        string file = Path.Combine(ContentDirectory, "legacy", name);
        if (!File.Exists(file)) throw new InvalidDataException("缺少原始素材：" + name); return Pinned(file);
    }
    private string Pinned(string path)
    {
        string full = Path.GetFullPath(path);
        if (!assetHashes.TryGetValue(full, out string? expected) || Hash(File.ReadAllBytes(full)) != expected) throw new InvalidDataException("素材在对局加载后发生变化，请重新加载内容包。");
        return full;
    }
}

using System.Text.Json;

namespace Jijia.Core;

public static class OriginalPackBuilder
{
    public static void CompileSceneScripts(string contentDirectory)
    {
        string path = Path.Combine(contentDirectory, "original.pack.json");
        var original = JsonSerializer.Deserialize<ContentPack>(File.ReadAllBytes(path)) ??
            throw new InvalidDataException("默认内容包为空。");
        var registry = ContentRegistry.Load(contentDirectory, recompileOriginalStory: true);
        foreach (var scene in original.Scenarios)
        {
            var compiled = registry.Scenarios[scene.Id];
            scene.UseSceneScripts = compiled.UseSceneScripts;
            scene.Events = compiled.Events;
            scene.Conversations = compiled.Conversations;
        }
        AtomicFile.Write(path, JsonSerializer.Serialize(original, MapDocument.JsonOptions));
    }

    public static ContentPack Build(LegacyCatalog catalog, Dictionary<string, ResourceBlob> resources, Dictionary<string, MapDocument> maps, LegacyCatalog? auxiliary = null)
    {
        var pack = new ContentPack { Id = "original", Version = "3.2-port.5" };
        foreach (var entry in resources.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            if (entry.Key == "world.e" || entry.Key.StartsWith("ev", StringComparison.Ordinal) &&
                entry.Key.Length > 2 && entry.Key[2..].All(char.IsAsciiDigit))
                pack.StorySources.Add(entry.Key, LegacySceneScript.Read(entry.Value.Data));
        foreach (var w in catalog.Weapons) pack.Weapons.Add("original:weapon:" + w.Id, w with { Rule = w.Item == null ? null : OriginalAbilityRules.Item(w) });
        foreach (var s in catalog.Skills) pack.Skills.Add("original:skill:" + s.Id, s with { Rule = OriginalAbilityRules.Skill(s) });
        // Keep both satellite variants as explicit item definitions; primary remains the canonical ID.
        var satellite = pack.Weapons["original:weapon:60"] with { Description = "对指定格子造成400固定伤害" };
        pack.Weapons["original:weapon:60"] = satellite;
        satellite.Rule = new AbilityRule { Target = "cell", Range = "99", Duration = "0", Consumable = true, EndsAction = true, Effects = [new("hp.damage", ((satellite.Item?[2] ?? 40) * 10).ToString())] };
        pack.Weapons.Add("original:item:satellite-all", (auxiliary?.Weapons.FirstOrDefault(w => w.Id == 60) ?? satellite) with { Description = "敌方全体剩余 HP 降为 1", Rule = new AbilityRule { Target = "all-enemies", Range = "99", Duration = "0", Consumable = true, EndsAction = true, Effects = [new("hp.damage", "max(0, target.hp - 1)")] } });
        var initial = LegacyDeployment.Read(resources["p0"].Data);
        foreach (var entry in resources.Values.Where(r => r.Name.Length > 1 && r.Name[0] == 'p' && r.Name[1..].All(char.IsAsciiDigit)).OrderBy(r => int.Parse(r.Name[1..])))
        {
            string mapKey = "m" + entry.Name[1..]; if (!maps.TryGetValue(mapKey, out var map)) continue;
            var deployed = LegacyDeployment.Read(entry.Data); var used = new HashSet<int>();
            var scenario = new ScenarioDefinition { Id = "original:" + mapKey, Name = "原始部署 · " + mapKey, Map = "maps/original-" + mapKey + ".json" };
            int serial = 0;
            foreach (var d in deployed)
            {
                if (d.RecordKind != 0 || d.Hp <= 0)
                {
                    scenario.Ready = false;
                    scenario.Notes = "此关包含依赖战役存档或事件初始化的角色；禁止用猜测属性开局。原始部署已保留，待事件/战役迁移后启用。";
                    continue;
                }
                var original = d.Stats.Length == 11 ? d : initial.FirstOrDefault(t => t.CharacterId == d.CharacterId && t.Stats.Length == 11);
                if (original == null) throw new InvalidDataException("缺少继承角色的基础属性：" + d.CharacterId);
                var character = catalog.Characters.First(c => c.Id == d.CharacterId); var machine = catalog.Machines.First(m => m.Id == d.MachineId);
                int sprite = d.Team == 2 ? (character.Portrait is >= 12 and <= 15 ? character.Portrait + 300 : machine.Id + 200) : character.Kind == 0 ? machine.Id + 100 : machine.Id + 200;
                int x = d.X, y = d.Y;
                if (d.Zones.Length > 0)
                {
                    var candidates = d.Zones.SelectMany(z => Enumerable.Range(z[1], z[3] - z[1] + 1).SelectMany(yy => Enumerable.Range(z[0], z[2] - z[0] + 1).Select(xx => (x: xx, y: yy))))
                        .Where(p => map.Contains(p.x, p.y) && !used.Contains(map.Index(p.x, p.y)) && map.Terrain.Cost(map, p.x, p.y, machine.MovementType) < 99).OrderBy(p => p.y).ThenBy(p => p.x).ToArray();
                    if (candidates.Length == 0) throw new InvalidDataException("部署区域没有可用位置。");
                    (x, y) = candidates[0];
                }
                if (!map.Contains(x, y) || !used.Add(map.Index(x, y))) throw new InvalidDataException("部署越界或重叠。");
                var unit = new UnitBlueprint { Id = "original:" + mapKey + ":unit:" + serial++, Name = character.Name + " / " + machine.Name,
                    CharacterId = character.Id, Portrait = character.Portrait >= 0 ? character.Portrait : null, MachineId = machine.Id, Kind = character.Kind, Stats = original.Stats, Hp = d.Hp > 0 ? d.Hp : original.Hp,
                    Level = Math.Max(1, d.Level), MovementType = machine.MovementType, WeaponMask = machine.Flags, Sprite = sprite.ToString(), Palette = 0,
                    Weapons = d.Weapons.Where(w => w >= 0).Take(d.WeaponChoice == 1 ? 1 : 2).Select(w => "original:weapon:" + w).ToList(), Upgrade = d.Upgrade,
                    SkillPool = machine.Skills.Select(id => "original:skill:" + id).ToList() };
                if (d.Skill >= 0 && catalog.Weapons.Any(w => w.Id == d.Skill)) unit.Weapons.Add("original:weapon:" + d.Skill);
                foreach (int id in machine.Skills)
                {
                    var skill = catalog.Skills.First(s => s.Id == id);
                    if (skill.Values[1] > unit.Level) continue;
                    if ((skill.Flags & (1 << 22)) != 0) unit.Skills.Remove("original:skill:" + (id - 1));
                    unit.Skills.Add("original:skill:" + id);
                }
                pack.Units.Add(unit); scenario.Spawns.Add(new(unit.Id, d.Team == 2 ? 1 : 0, x, y, d.Team));
            }
            if (scenario.Spawns.Select(s => s.Team).Distinct().Count() < 2)
            {
                scenario.Ready = false;
                scenario.Notes = "此部署只含一方，依赖战役队伍进入或事件初始化；保留数据，暂不作为独立对局启用。";
            }
            pack.Scenarios.Add(scenario);
        }
        if (pack.Scenarios.FirstOrDefault(s => s.Id == "original:m0" && s.Ready) is ScenarioDefinition first)
        {
            var opening = LegacySceneScript.Read(resources["world.e"].Data).FirstDialogueRun();
            var briefing = LegacySceneScript.Read(resources["ev0"].Data).FirstDialogueRun();
            if (briefing.Count > 0) first.Events.Add(new SceneEventRule { Id = "opening-dialogue", Scope = "campaign",
                Effects = briefing.Select(text => new SceneEffect("message", text)).ToList() });
            pack.Campaigns.Add(new CampaignDefinition { Id = "original:campaign", Name = "装甲特战队 · 序章移植", Opening = opening, Stages = [first.Id] });
        }
        pack.Skills.Add("original:skill:49", new SkillDefinition(49, 0, "连供", "被动。己方回合开始时，所有攻击武器自动供弹，无需手动装填。",
            [0, 23, -1, 0, 0, 0, 0, 0, 0, 0, 0, 4], 0, [])
        {
            UniversallyLearnable = true, IconSheet = "feed", IconAssetVersion = "original:extensions",
            Rule = new AbilityRule { Passive = true, Effects = [new("turn.magazineCapacity", "-1")] }
        });
        pack.AssetBases.Add("original:extensions", "primary");
        pack.Assets.Add("original:extensions:feed.png", "skills/feed.png");
        pack.Assets.Add("original:extensions:feed.sp", "skills/feed.sp");
        AddFourthRanks(pack);
        ConfigureExploration(pack);
        return pack;
    }

    private static void ConfigureExploration(ContentPack pack)
    {
        const string first = "original:skill:45", second = "original:skill:46";
        foreach (string id in new[] { first, second })
        {
            var skill = pack.Skills[id];
            var values = skill.Values.ToArray();
            values[0] = id == first ? 4 : 5;
            values[1] = id == first ? 30 : 42;
            values[2] = 2;
            values[9] = 10;
            var rule = new AbilityRule { RequiredLevel = values[1].ToString(), Cost = values[0].ToString(),
                Range = "10", Duration = "2", Condition = "distance <= 10", Target = "all-enemies" };
            if (id == second) rule.Effects.Add(new("root", "1"));
            rule.Effects.Add(new("disarm", "1"));
            pack.Skills[id] = skill with { Values = values, Rule = rule, Description = id == first ?
                "自身周围10格内敌方不能攻击或反击，持续1回合" : "自身周围10格内敌方不能攻击或反击，也不能移动，持续1回合" };
        }
        foreach (var unit in pack.Units.Where(u => u.Id is "original:m0:unit:1" or "original:m1:unit:4"))
            foreach (string id in new[] { first, second })
                if (!unit.SkillPool.Contains(id)) unit.SkillPool.Add(id);
    }

    public static void AddFourthRanks(ContentPack pack)
    {
        var interaction = pack.Skills["original:skill:12"];
        var values = interaction.Values.ToArray();
        values[1] = 33;
        var fourth = interaction with { Id = 47, Name = "交互4", Values = values, UpgradeFrom = "original:skill:12",
            Description = "装备的每把攻击武器依次攻击1次。必杀+20，命中+20。" };
        fourth.Rule = OriginalAbilityRules.Skill(fourth);
        fourth.Rule.Effects.RemoveAll(effect => effect.Hook == "alternate");
        fourth.Rule.Effects.Add(new("alternate.all", "1"));
        pack.Skills["original:skill:47"] = fourth;

        var repair = pack.Skills["original:skill:38"];
        values = repair.Values.ToArray();
        values[1] = 31;
        values[9] = 3;
        values[10] = 160;
        var areaRepair = repair with { Id = 48, Name = "修理4", Values = values, UpgradeFrom = "original:skill:38",
            Description = "选择自身3格内的一名友军（可选自己），为距该目标2格内的所有友军回复1600 HP。使用后可继续行动。" };
        areaRepair.Rule = OriginalAbilityRules.Skill(areaRepair);
        areaRepair.Rule.Target = "ally";
        areaRepair.Rule.TargetRadius = 2;
        pack.Skills["original:skill:48"] = areaRepair;
        foreach (var unit in pack.Units)
        {
            var skills = unit.SkillPool.Concat(unit.Skills);
            if (!unit.SkillPool.Contains("original:skill:47") && skills.Any(s => s is "original:skill:10" or "original:skill:11" or "original:skill:12"))
                unit.SkillPool.Add("original:skill:47");
            if (!unit.SkillPool.Contains("original:skill:48") && skills.Any(s => s is "original:skill:36" or "original:skill:37" or "original:skill:38"))
                unit.SkillPool.Add("original:skill:48");
        }
    }
}

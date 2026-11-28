namespace Jijia.Core;

public sealed record WeightedLoot(string? Item, int Chance);
public sealed record FieldPickup(string Id, string? Item, int X, int Y, int MinimumMoney = 0, int? MaximumMoney = null, bool Legacy = false, WeightedLoot[]? Choices = null);

public sealed partial class TacticalBattle
{
    public static UnitBlueprint? RosterBlueprint(ContentRegistry content, string key, CharacterProgress progress)
    {
        if (progress.HomeBlueprint is string saved && content.Units.TryGetValue(saved, out var stored))
        {
            if (progress.Recruit is { } recruit && recruit.Id == key) return stored.WithRecruit(recruit);
            if (CampaignSave.CharacterKey(stored) == key) return stored;
        }
        return content.Units.Values.FirstOrDefault(unit => unit.Kind == 0 && CampaignSave.CharacterKey(unit) == key);
    }

    private static List<UnitSpawn> ResolveCampaignDeployment(ContentRegistry content, ScenarioDefinition scene, MapDocument map, IReadOnlyDictionary<string, CharacterProgress>? roster, bool fixedRoster)
    {
        var spawns = new List<UnitSpawn>();
        var used = scene.CampaignSpawns!.Where(s => s.Team != 0 && !s.Dormant).Select(s => (s.X, s.Y)).ToHashSet();
        var placedOpponents = new HashSet<(int X, int Y)>();
        foreach (var entry in scene.CampaignSpawns!)
        {
            var spawn = entry;
            var blueprint = content.Units[spawn.Blueprint];
            string key = CampaignSave.CharacterKey(blueprint);
            if (spawn.Team != 0)
            {
                if (!spawn.Dormant && !placedOpponents.Add((spawn.X, spawn.Y)))
                {
                    var requested = new GridOffset(spawn.X, spawn.Y);
                    var cell = NearestDeployCell(map, requested, blueprint.MovementType, used);
                    if (cell == null) continue;
                    used.Add((cell.X, cell.Y));
                    placedOpponents.Add((cell.X, cell.Y));
                    spawn = spawn with { X = cell.X, Y = cell.Y, SlideFrom = requested };
                }
                spawns.Add(spawn);
                continue;
            }
            if (spawn.RosterOnly && roster != null && !roster.ContainsKey(key)) continue;
            if (fixedRoster && !roster!.ContainsKey(key)) spawn = spawn with { Temporary = true };
            if (!spawn.Temporary && roster?.GetValueOrDefault(key) is { } profile && RosterBlueprint(content, key, profile) is { } savedBlueprint)
            {
                blueprint = savedBlueprint;
                spawn = spawn with { Blueprint = blueprint.Id };
            }
            if (spawn.Dormant) { spawns.Add(spawn); continue; }
            var original = new GridOffset(spawn.X, spawn.Y);
            var destination = NearestDeployCell(map, original, blueprint.MovementType, used);
            if (destination == null) continue;
            used.Add((destination.X, destination.Y));
            spawns.Add(spawn with { X = destination.X, Y = destination.Y, SlideFrom = destination != original && map.Contains(original.X, original.Y) ? original : null });
        }
        if (roster == null) return spawns;
        var deployed = spawns.Where(s => s.Team == 0 && !s.Temporary).Select(s => CampaignSave.CharacterKey(content.Units[s.Blueprint])).ToHashSet();
        foreach (var entry in roster.Where(entry => !deployed.Contains(entry.Key)).OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            if (RosterBlueprint(content, entry.Key, entry.Value) is not UnitBlueprint blueprint) continue;
            var teammate = spawns.FirstOrDefault(s => s.Team == 0 && !s.Dormant);
            var anchor = teammate == null ? new GridOffset(map.Width / 2, map.Height / 2) : new(teammate.X, teammate.Y);
            var destination = NearestDeployCell(map, anchor, blueprint.MovementType, used);
            if (destination == null) throw new InvalidDataException($"找不到 {blueprint.Name} 的可通行部署格。");
            used.Add((destination.X, destination.Y));
            spawns.Add(new(blueprint.Id, 0, destination.X, destination.Y, RosterKey: blueprint.RecruitKey));
        }
        return spawns;
    }

    private static GridOffset? NearestDeployCell(MapDocument map, GridOffset origin, int movementType, HashSet<(int X, int Y)> used) =>
        Enumerable.Range(0, map.Width * map.Height).Select(cell => new GridOffset(cell % map.Width, cell / map.Width))
            .Where(cell => !used.Contains((cell.X, cell.Y)) && map.Terrain.Cost(map, cell.X, cell.Y, movementType) < 99)
            .OrderBy(cell => Math.Abs(cell.X - origin.X) + Math.Abs(cell.Y - origin.Y)).ThenBy(cell => cell.Y).ThenBy(cell => cell.X).FirstOrDefault();

    private static int Draw(ref ulong state, int bound) => Math.Max(0, JavaRandom48.Bounded(ref state, bound));

    private static void InitializeFieldPickups(ScenarioDefinition scenario, TacticalState state)
    {
        ulong random = state.RandomState;
        foreach (var pickup in scenario.Pickups)
        {
            string? item = pickup.Item;
            int money = pickup.MinimumMoney;
            if (pickup.Choices is { } choices)
            {
                int roll = Draw(ref random, 100);
                foreach (var choice in choices)
                {
                    if (roll < choice.Chance) { item = choice.Item; break; }
                    roll -= choice.Chance;
                }
            }
            if (pickup.MaximumMoney is int max) money += Draw(ref random, max - money + 1);
            state.FieldPickups.Add(pickup with { Item = item, MinimumMoney = money, Choices = null, MaximumMoney = null });
        }
        state.RandomState = random;
    }

    private static List<UnitSpawn> FreePlaySpawns(ContentRegistry content, ScenarioDefinition scene, TacticalState state)
    {
        if (scene.PracticeOrigin != null)
        {
            var defaults = CampaignSave.Create(content, content.Campaigns["original:campaign"]);
            return PracticeSpawns(content, scene, state, defaults.Roster);
        }

        var deployment = scene.CampaignSpawns!;
        var activeTeams = deployment.Where(spawn => !spawn.Dormant).Select(spawn => spawn.Team).ToHashSet();
        var spawns = new List<UnitSpawn>();
        var used = new HashSet<(int X, int Y)>();
        // With story triggers disabled, activate the initial reserves only for sides that would otherwise be absent.
        foreach (var spawn in deployment.Where(spawn => !spawn.Dormant || !activeTeams.Contains(spawn.Team)).OrderBy(spawn => spawn.Dormant))
        {
            var blueprint = content.Units[spawn.Blueprint];
            var origin = new GridOffset(spawn.X, spawn.Y);
            var cell = NearestDeployCell(state.Map, origin, blueprint.MovementType, used) ??
                throw new InvalidDataException($"找不到 {blueprint.Name} 的自由模式部署格。");
            used.Add((cell.X, cell.Y));
            spawns.Add(spawn with { X = cell.X, Y = cell.Y, Dormant = false, Temporary = false, SlideFrom = null });
        }
        return spawns;
    }

    private static List<UnitSpawn> ApplyFreeRoster(ContentRegistry content, TacticalState state,
        List<UnitSpawn> deployment, IReadOnlyDictionary<string, CharacterProgress> roster)
    {
        var slots = deployment.Where(spawn => spawn.Team == 0 && !spawn.Temporary && !spawn.Dormant).ToArray();
        var spawns = deployment.Where(spawn => spawn.Team != 0 || spawn.Temporary || spawn.Dormant).ToList();
        var used = spawns.Select(spawn => (spawn.X, spawn.Y)).ToHashSet();
        int index = 0;
        foreach (var entry in roster.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            if (RosterBlueprint(content, entry.Key, entry.Value) is not { } unit) continue;
            var slot = slots.Length == 0 ? null : slots[Math.Min(index, slots.Length - 1)];
            var origin = slot == null ? new GridOffset(state.Map.Width / 2, state.Map.Height / 2) : new(slot.X, slot.Y);
            var cell = NearestDeployCell(state.Map, origin, unit.MovementType, used) ??
                throw new InvalidDataException($"找不到 {unit.Name} 的自由模式部署格。");
            used.Add((cell.X, cell.Y));
            spawns.Add(new(unit.Id, 0, cell.X, cell.Y, RosterKey: entry.Key, ScriptId: index < slots.Length ? slot?.ScriptId : null));
            index++;
        }
        if (index == 0) throw new InvalidDataException("存档中没有可部署的角色。");
        return spawns.OrderBy(spawn => spawn.Team).ToList();
    }

    private static List<UnitSpawn> PracticeSpawns(ContentRegistry content, ScenarioDefinition scene, TacticalState state,
        IReadOnlyDictionary<string, CharacterProgress> roster)
    {
        var spawns = scene.Spawns.Where(s => s.Team != 0 || s.Temporary || s.Dormant).ToList();
        var deploymentIds = new Queue<string?>(scene.Spawns.Where(s => s.Team == 0 && !s.Temporary && !s.Dormant).Select(s => s.ScriptId));
        var origin = scene.PracticeOrigin!;
        var positions = Enumerable.Range(origin.X, 5).SelectMany(x => Enumerable.Range(origin.Y, 5).Select(y => new GridOffset(x, y)))
            .Where(p => state.Map.Contains(p.X, p.Y) && !spawns.Any(s => s.X == p.X && s.Y == p.Y)).ToList();
        var candidates = roster.OrderBy(entry => entry.Key, StringComparer.Ordinal)
            .Select(entry => RosterBlueprint(content, entry.Key, entry.Value)).OfType<UnitBlueprint>();
        ulong random = state.RandomState;
        foreach (var unit in candidates)
        {
            var legal = positions.Where(p => state.Map.Terrain.Cost(state.Map, p.X, p.Y, unit.MovementType) < 99).ToArray();
            var at = legal.Length > 0 ? legal[Draw(ref random, legal.Length)] :
                NearestDeployCell(state.Map, origin, unit.MovementType, spawns.Select(s => (s.X, s.Y)).ToHashSet()) ??
                throw new InvalidDataException("演习部署区没有可通行的空格。");
            positions.Remove(at);
            spawns.Add(new(unit.Id, 0, at.X, at.Y, RosterKey: unit.RecruitKey, ScriptId: deploymentIds.TryDequeue(out var id) ? id : null));
        }
        state.RandomState = random;
        return spawns.OrderBy(s => s.Team).ToList();
    }
    public bool CanFinishVictory(int team) => State.VictoryAlliance is int winner && !State.VictoryConfirmed &&
        State.Alliances.GetValueOrDefault(team, -1) == winner &&
        (State.CollectingAfterVictory || State.Units.Any(u => u.Team == team && u.Alive));

    public bool CanChooseCollection(int team) => !State.CollectingAfterVictory && CanFinishVictory(team);

    private string? ApplyGrowth(TacticalUnit unit, TacticalCommand command)
    {
        var profile = unit.Progress?.Copy();
        var allocated = command.Allocation ?? [];
        var skills = command.Learn ?? [];
        if (command.SkillOverride is { } replacement &&
            (!command.FreeGrowth || replacement.Length > Content.Skills.Count || replacement.Distinct(StringComparer.Ordinal).Count() != replacement.Length ||
             replacement.Any(id => string.IsNullOrEmpty(id) || !Content.Skills.ContainsKey(id))))
            return "技能清单无效。";
        if (profile == null || allocated.Length != 4 || skills.Length > Content.Skills.Count || allocated.Any(n => n < 0) ||
            !command.FreeGrowth && (unit.Temporary || command.StatOverrides != null || command.HpOverride != null || allocated.Sum(n => (long)n) > profile.Points) ||
            command.HpOverride is < 1 || command.StatOverrides is { } values && (values.Length != 11 || values.Any(value => value is < 0)))
            return "分配的属性点无效。";
        for (int i = 0; i < 4; i++)
        {
            if ((long)profile.Allocated[i] + allocated[i] > int.MaxValue ||
                (long)profile.ValueStat(Blueprint(unit), i + 5) + allocated[i] > int.MaxValue) return "属性值过大。";
            profile.Allocated[i] += allocated[i]; if (!command.FreeGrowth) profile.Points -= allocated[i];
            if (profile.StatOverrides?[i + 5] is int edited) profile.StatOverrides[i + 5] = edited + allocated[i];
        }
        if (command.SkillOverride is { } selectedSkills)
            profile.Skills = selectedSkills.OrderBy(id => Content.Skills[id].Id).ThenBy(id => id, StringComparer.Ordinal).ToList();
        foreach (string skill in skills)
            if (!profile.Learn(Content, Blueprint(unit), skill, command.FreeGrowth)) return "无法习得所选技能。";
        int oldMaxHp = MaxHp(unit);
        if (command.FreeGrowth)
        {
            profile.StatOverrides = command.StatOverrides?.ToArray() ?? profile.StatOverrides;
            profile.HpOverride = command.HpOverride ?? profile.HpOverride;
        }
        unit.Progress = profile;
        unit.Hp = unit.Hp == oldMaxHp ? MaxHp(unit) : Math.Min(unit.Hp, MaxHp(unit));
        unit.Ap = Math.Min(unit.Ap, MaxAp(unit));
        return null;
    }

    private string? UseCheat(TacticalCommand command, List<BattleEvent> events)
    {
        if (command.Target is not ("ap" or "hp" or "reload" or "actions" or "satellite" or "weapons")) return "未知作弊指令。";
        int alliance = State.Alliances[command.Team];
        bool unlockWeapons = !State.Units.Any(u => u.Team == command.Team && u.FreeWeapons);
        foreach (var unit in State.Units.Where(u => u.Alive || command.Target == "weapons" || command.Target == "hp" && !u.Dormant))
        {
            bool friendly = State.Alliances[unit.Team] == alliance;
            if (command.Target == "satellite" && !friendly)
            {
                int damage = unit.Hp - 1;
                unit.Hp = 1;
                events.Add(new("hit", unit.Id, unit.Id, damage, Impact: ImpactKind.Ability));
                events.Add(new("satellite-impact", unit.Id));
            }
            else if (friendly || command.Target == "reload") switch (command.Target)
            {
                case "ap": unit.Ap = MaxAp(unit); break;
                case "hp":
                    if (unit.Hp == 0)
                    {
                        var origin = new GridOffset(unit.X, unit.Y);
                        if (StoryPlacement(unit, origin) is not { } cell) break;
                        unit.X = cell.X;
                        unit.Y = cell.Y;
                        events.Add(new("revive", unit.Id, Aim: origin));
                    }
                    int gained = MaxHp(unit) - unit.Hp;
                    unit.Hp += gained;
                    if (gained > 0) events.Add(new("heal", unit.Id, Value: gained, Impact: ImpactKind.Recovery));
                    break;
                case "reload":
                    foreach (var slot in unit.Weapons)
                        if (Content.Weapons[slot.Definition].Combat is int[] combat && combat[6] >= 0) slot.Ammo = combat[6];
                    break;
                case "actions": unit.Acted = false; unit.Moved = false; unit.FreeFireAfterMove = true; break;
                case "weapons": unit.FreeWeapons = unlockWeapons; break;
            }
        }
        events.Add(command.Target == "weapons" ? new("weapon-cheat", "", Value: unlockWeapons ? 1 : 0) : new("cheat", "", Target: command.Target));
        return null;
    }

    private void CollectAt(TacticalUnit unit, List<BattleEvent> events)
    {
        foreach (var pickup in State.FieldPickups.Where(p => p.X == unit.X && p.Y == unit.Y))
        {
            if (State.CollectedPickups.Contains(pickup.Id)) continue;
            if (pickup.Legacy)
            {
                if (unit.Team != 0 || DestructibleKind(pickup.X, pickup.Y) == 1) continue;
                if (pickup.Item != null) StoreReward(pickup.Item);
            }
            else if (pickup.Item is string item)
            {
                if (unit.Weapons.Count >= 64) continue;
                var definition = Content.Weapons[item];
                unit.Weapons.Add(new WeaponState { Definition = item, Ammo = definition.Combat?[6] ?? definition.Count });
            }
            if (pickup.MinimumMoney > 0) { State.FoundMoney += pickup.MinimumMoney; events.Add(new("money", unit.Id, Value: pickup.MinimumMoney)); }
            State.CollectedPickups.Add(pickup.Id);
            if (pickup.Item != null) events.Add(new("pickup", unit.Id, pickup.Item));
        }
    }

    private void StoreReward(string id)
    {
        id = Content.CanonicalWeapon(id);
        var item = Content.Weapons[id];
        State.FoundEquipment.Add(new(id, item.Item == null ? null : item.Count));
    }

    public int DestructibleKind(int x, int y)
    {
        var map = State.Map;
        if (!map.Contains(x, y) || map.Terrain.Source != "legacy-fe") return 0;
        int cell = map.Index(x, y);
        var overlay = map.Terrain.Tiles.FirstOrDefault(tile => tile.Id == map.Layers[1][cell]);
        var surface = overlay?.Surface == 1 ? overlay : map.Terrain.Tiles.FirstOrDefault(tile => tile.Id == map.Layers[0][cell]);
        return surface?.Destroyed?[0] ?? 0;
    }

    private bool CanAttackObject(TacticalUnit actor, int x, int y) =>
        actor.OriginalTeam != 2 && At(x, y) == null && DestructibleKind(x, y) is 1 or 2;

    private void BreakMapObject(TacticalUnit actor, int x, int y, List<BattleEvent> events)
    {
        var map = State.Map;
        int cell = map.Index(x, y);
        int[] previousTiles = map.Layers.Take(3).Select(layer => layer[cell]).ToArray();
        bool explosive = false;
        foreach (var layer in map.Layers.Take(3))
        {
            var tile = map.Terrain.Tiles.FirstOrDefault(t => t.Id == layer[cell]);
            if (tile?.Destroyed is not [int kind, int replacement] || kind is 0 or 4) continue;
            layer[cell] = replacement == -1 ? -1 : replacement & 255;
            explosive |= kind == 2;
        }
        events.Add(new("tile-break", actor.Id, Aim: new(x, y), PreviousTiles: previousTiles));
        if (!explosive) return;
        foreach (var target in State.Units.Where(u => u.Alive && Math.Abs(x - u.X) + Math.Abs(y - u.Y) <= 1))
        {
            int damage = Math.Min(200, target.Hp);
            target.Hp -= damage;
            events.Add(new("hit", actor.Id, target.Id, damage, Impact: ImpactKind.Ability, Aim: new(x, y)));
        }
    }

    private void AwardCarriedLoot(List<BattleEvent> events)
    {
        foreach (var attack in events.Where(e => e.Kind == "hit" && e.Value > 0).GroupBy(e => e.Target).Select(group => group.Last()).ToArray())
        {
            var target = State.Units.FirstOrDefault(u => u.Id == attack.Target);
            var actor = State.Units.FirstOrDefault(u => u.Id == attack.Unit);
            if (actor?.Team != 0 || target is not { Hp: 0 } || !Hostile(actor, target) || State.LootedUnits.Contains(target.Id)) continue;
            var blueprint = Blueprint(target);
            var items = new List<string>();
            if (blueprint.CarriedReward is string carried) items.Add(carried);
            if (State.Mode == BattleMode.Campaign && blueprint.CharacterId is int character &&
                Content.Scenarios[State.Scenario].DeathRewards.TryGetValue(character, out var scripted)) items.AddRange(scripted);
            if (items.Count == 0) continue;
            State.LootedUnits.Add(target.Id);
            foreach (string item in items)
            {
                StoreReward(item);
                events.Add(new("pickup", actor.Id, item));
            }
        }
    }
}

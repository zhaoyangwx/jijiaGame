using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jijia.Core;

public sealed class WeaponState
{
    public string Definition { get; set; } = "";
    public int Ammo { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public bool UnlimitedMagazine { get; set; }
    [JsonIgnore] public int AvailableAmmo => UnlimitedMagazine ? -1 : Ammo;
    internal WeaponState Copy() => (WeaponState)MemberwiseClone();
    public int DamageUpgrade { get; set; }
    public int AccuracyUpgrade { get; set; }
    public bool Alternate { get; set; }
}
public sealed class TacticalUnit
{
    public string Id { get; set; } = "";
    public string Blueprint { get; set; } = "";
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? ScriptId { get; set; }
    public int Team { get; set; }
    public int OriginalTeam { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int Hp { get; set; }
    public int Ap { get; set; }
    public bool Moved { get; set; }
    public bool Acted { get; set; }
    public bool FacingLeft { get; set; }
    public bool FreeFireAfterMove { get; set; }
    public bool FreeWeapons { get; set; }
    public bool Dormant { get; set; }
    public bool Temporary { get; set; }
    public GridOffset? SlideFrom { get; set; }
    [JsonIgnore] public bool Alive => Hp > 0 && !Dormant;
    public int GuardSlot { get; set; } = -1;
    public List<WeaponState> Weapons { get; set; } = [];
    public List<ActiveEffect> ActiveEffects { get; set; } = [];
    public int RootTurns { get; set; }
    public CharacterProgress? Progress { get; set; }
    internal TacticalUnit PlanningCopy() => (TacticalUnit)MemberwiseClone();
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public long BattleExperience { get; set; }
}
public sealed record ActiveEffect(string Definition, int Turns, bool Item = false);
public sealed record SkillMoveOrigin(string Unit, int X, int Y, int ApSpent, bool FacingLeft);
public sealed class TacticalState
{
    public int Version { get; set; } = 1;
    public string Rules { get; set; } = "original-core-v1";
    public string ContentHash { get; set; } = "";
    public string Scenario { get; set; } = "";
    public MapDocument Map { get; set; } = MapDocument.Create(2, 2);
    public List<TacticalUnit> Units { get; set; } = [];
    public List<int> TurnOrder { get; set; } = [];
    public Dictionary<int, int> Alliances { get; set; } = [];
    public int TurnIndex { get; set; }
    public int Round { get; set; } = 1;
    public long Revision { get; set; }
    public ulong RandomState { get; set; }
    public uint InitialSeed { get; set; } = 1;
    public List<TacticalCommand> Journal { get; set; } = [];
    [JsonIgnore] public int Team => TurnOrder[TurnIndex];
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public FreeModeTransition? FreeTransition { get; set; }
    public BattleMode Mode { get; set; }
    public Dictionary<string, CharacterProgress>? StartingRoster { get; set; }
    public bool FixedCampaignRoster { get; set; }
    public Dictionary<string, CharacterProgress>? StartingTemporary { get; set; }
    public bool ScriptedVictory { get; set; }
    public List<DialogueLine> LegacyOpeningMessages { get; set; } = [];
    public List<string> FiredSceneEvents { get; set; } = [];
    public int? ObjectiveWinner { get; set; }
    public string? ActiveObjectiveId { get; set; }
    public Dictionary<string, int> SceneVariables { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<int, int> SourceFlags { get; set; } = [];
    public Dictionary<string, int> SceneRuns { get; set; } = new(StringComparer.Ordinal);
    public List<string> DeployedSceneUnits { get; set; } = [];
    public int SceneEventCount { get; set; }
    public bool SceneVictoryNotified { get; set; }
    public bool CollectingAfterVictory { get; set; }
    public bool VictoryConfirmed { get; set; }
    public List<string> CollectedPickups { get; set; } = [];
    public List<FieldPickup> FieldPickups { get; set; } = [];
    public List<string> LootedUnits { get; set; } = [];
    public int StartingWarehouseCount { get; set; }
    public List<StoredEquipment> FoundEquipment { get; set; } = [];
    public long FoundMoney { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public SkillMoveOrigin? ReversibleSkillMove { get; set; }
    [JsonIgnore] public int? Winner => CollectingAfterVictory ? null : VictoryAlliance;
    [JsonIgnore] public int? VictoryAlliance => ObjectiveWinner ?? ((!ScriptedVictory || FixedCampaignRoster && Revision > 0 && ActiveObjectiveId == null) && Units.Where(u => u.Alive).Select(u => Alliances[u.Team]).Distinct().ToArray() is { Length: 1 } groups ? groups[0] : null);
    public TacticalState Clone() => JsonSerializer.Deserialize<TacticalState>(JsonSerializer.Serialize(this))!;
    public string Digest() => ContentRegistry.Hash(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(this)));
}
public sealed record FreeModeTransition(BattleMode PreviousMode, bool Replay, long Revision);
public sealed record TacticalCommand(string Id, long Revision, int Team, string Kind, string Unit = "", int X = 0, int Y = 0, string Target = "", int Weapon = 0, bool IncludesMove = false, string Skill = "", int MoveX = -1, int MoveY = -1,
    int[]? Allocation = null, string[]? Learn = null, bool FreeGrowth = false, int?[]? StatOverrides = null, int? HpOverride = null, bool? AlternateMode = null,
    int? ReactionSlot = null, bool ReactionAlternate = false, string[]? SkillOverride = null);
public enum ImpactKind { None, Melee, Ranged, Blast, Splash, Ability, Recovery }
public sealed record BattleEvent(string Kind, string Unit, string Target = "", int Value = 0, bool Critical = false, int Weapon = -1, string Skill = "", ImpactKind Impact = ImpactKind.None, DialogueLine? Dialogue = null, GridOffset? Aim = null, int Previous = 0, IReadOnlyList<string>? AbilityTargets = null, bool? AlternateMode = null, StoryMotion? Story = null, bool NewSkillAvailable = false, bool Guarded = false, int[]? PreviousTiles = null, bool ShowMiss = false);
public sealed record CommandResult(bool Accepted, string Message, long Revision, List<BattleEvent> Events);
public sealed record MovementRoute(int Cost, int Steps, List<int> Cells);
public sealed record AttackPreview(int Accuracy, int Critical, int Damage, int Hits, int ApCost, bool CanCounter);
public sealed record CounterOption(int Slot, bool Alternate, WeaponDefinition Weapon);

public static class OriginalCombatMath
{
    // Main JAR c.a(c,ab,c,bool), c.a(c,ab), c.a(c,ab,c): preserve Java integer operation order.
    public static int Damage(int power, int proficiency, int armor, int terrainDefense, bool critical, int shieldBonus = 0) =>
        (int)Math.Clamp(((long)power * (400L + Math.Max(proficiency, 0)) / 400 - Math.Clamp(armor + (long)terrainDefense + shieldBonus, 0, 100)) * (critical ? 3 : 2) / 2, 1, int.MaxValue);
    public static int Accuracy(int weapon, int technique, int proficiency, int speed, int reaction, int terrainEvasion, bool kindFive = false, int buff = 0) =>
        (int)Math.Clamp(Math.Clamp((long)weapon + technique / 3 + proficiency / 4 + (kindFive ? 20 : 0) + buff, 0, 200) - Math.Clamp((long)speed + reaction / 3 + terrainEvasion, 0, 200), 0, 100);
    public static int Critical(int weapon, int proficiency, int buff = 0) => Math.Clamp(weapon + proficiency / 4 + buff, 0, 99);
}

public sealed partial class TacticalBattle
{
    public const string Compatibility = "original-core-v1/2026-11-28.47";
    public IReadOnlyList<BattleEvent> OpeningPresentation { get; private set; } = [];
    public TacticalState State { get; private set; }
    public ContentRegistry Content { get; }
    public bool CanAutoAdvance => State.Winner == null && State.Units.Any(u => u.Team == State.Team && u.Alive)
        && !State.Units.Any(u => u.Team == State.Team && u.Alive && !u.Acted);
    public TacticalBattle(ContentRegistry content, TacticalState state) { Content = content; State = state.Clone(); Validate(); }
    public static TacticalBattle Create(ContentRegistry content, string scenarioId, uint seed = 1, BattleMode mode = BattleMode.Free,
        IReadOnlyDictionary<string, CharacterProgress>? roster = null, int warehouseCount = 0, IReadOnlyDictionary<string, CharacterProgress>? temporary = null,
        bool fixedCampaignRoster = false)
    {
        var scenario = content.Scenarios[scenarioId];
        if (fixedCampaignRoster && (mode != BattleMode.Campaign || roster == null)) throw new InvalidDataException("重打关卡需要通关队伍。");
        bool available = mode switch
        {
            BattleMode.Practice => scenario.PracticeOrigin != null && roster != null,
            BattleMode.Campaign => scenario.Ready || scenario.CampaignSpawns != null,
            BattleMode.Free => content.SupportsFreePlay(scenario),
            _ => false
        };
        if (!available)
            throw new InvalidOperationException(scenario.Notes);
        var s = new TacticalState { ContentHash = content.Fingerprint, Scenario = scenarioId, Mode = mode, StartingRoster = roster?.ToDictionary(entry => entry.Key, entry => entry.Value.Copy(), StringComparer.Ordinal), Map = content.Maps[scenario.Map].Clone(), RandomState = JavaRandom48.Seed(seed), InitialSeed = seed, StartingWarehouseCount = warehouseCount };
        s.StartingTemporary = temporary?.ToDictionary(entry => entry.Key, entry => entry.Value.Copy(), StringComparer.Ordinal);
        s.FixedCampaignRoster = fixedCampaignRoster;
        s.ActiveObjectiveId = scenario.ObjectiveSets.FirstOrDefault(set => set.Initial && SceneRules.MatchesScope(set.Scope, mode, fixedCampaignRoster))?.Id;
        s.SceneVariables = new(scenario.Variables, StringComparer.Ordinal);
        s.ScriptedVictory = s.ActiveObjectiveId != null || scenario.Escort != null || scenario.Events.Any(rule => rule.ResultAlliance == 0 && SceneRules.MatchesScope(rule.Scope, mode, fixedCampaignRoster));
        InitializeFieldPickups(scenario, s);
        var spawns = mode switch
        {
            BattleMode.Practice => PracticeSpawns(content, scenario, s, s.StartingRoster!),
            BattleMode.Campaign when scenario.CampaignSpawns != null => ResolveCampaignDeployment(content, scenario, s.Map, roster, fixedCampaignRoster),
            BattleMode.Free when roster != null && scenario.PracticeOrigin != null => PracticeSpawns(content, scenario, s, s.StartingRoster!),
            BattleMode.Free when roster != null => ApplyFreeRoster(content, s, scenario.Ready ? scenario.Spawns : FreePlaySpawns(content, scenario, s), s.StartingRoster!),
            BattleMode.Free when !scenario.Ready => FreePlaySpawns(content, scenario, s),
            _ => scenario.Spawns
        };
        int i = 0;
        foreach (var spawn in spawns)
        {
            var b = content.Units[spawn.Blueprint];
            CharacterProgress? progress = null;
            if ((mode != BattleMode.Free || roster != null) && spawn.Team == 0 && (mode != BattleMode.Free || !spawn.Temporary))
            {
                string key = spawn.RosterKey ?? CampaignSave.CharacterKey(b);
                if (mode == BattleMode.Campaign && scenario.CampaignSpawns == null && roster != null && !spawn.Temporary && !roster.ContainsKey(key)) continue;
                progress = (spawn.Temporary ? temporary?.GetValueOrDefault(b.Id) : roster?.GetValueOrDefault(key))?.Copy() ?? CharacterProgress.From(b);
                progress.Validate(content);
            }
            var equipment = progress?.Equipment ?? b.Weapons;
            s.Units.Add(new TacticalUnit { Id = "u" + i++, Blueprint = b.Id, ScriptId = spawn.ScriptId, Team = spawn.Team, OriginalTeam = spawn.OriginalTeam, X = spawn.X, Y = spawn.Y, Hp = progress?.ValueHp(b) ?? b.Hp, Ap = 0, Progress = progress,
                Temporary = spawn.Temporary, Dormant = spawn.Dormant, SlideFrom = spawn.SlideFrom,
                Weapons = equipment.Select((id, index) => {
                    string primary = content.CanonicalWeapon(id);
                    return new WeaponState { Definition = primary, Alternate = primary != id,
                        DamageUpgrade = progress?.Upgrades?[index].Damage ?? (progress?.Equipment == null ? b.Upgrade : 0),
                        AccuracyUpgrade = progress?.Upgrades?[index].Accuracy ?? (progress?.Equipment == null ? b.Upgrade : 0),
                        Ammo = progress?.ConsumableCounts?[index] ?? content.Weapons[primary].Combat?[6] ?? content.Weapons[primary].Count };
                }).Where(slot => content.Weapons[slot.Definition].Rule is not { Consumable: true } || slot.Ammo != 0).ToList() });
        }
        s.TurnOrder = s.Units.Select(u => u.Team).Distinct().Order().ToList();
        if (mode != BattleMode.Free && !s.TurnOrder.Contains(0)) throw new InvalidDataException("存档中没有可出击的角色。");
        s.Alliances = s.TurnOrder.ToDictionary(t => t, t => scenario.Alliances.GetValueOrDefault(t, t));
        var battle = new TacticalBattle(content, s);
        foreach (var u in battle.State.Units) u.Ap = battle.MaxAp(u);
        var living = battle.LivingBeforeScene();
        var prelude = battle.AuthoredOpeningDialogue().Select(line => new BattleEvent("scene-message", "", line.Text, Dialogue: line)).ToList();
        battle.DispatchSceneEvents("start", null, prelude);
        var opening = new List<BattleEvent>();
        battle.DispatchSceneEvents("source-check", new("opening", 0, s.Team, "first-turn"), opening);
        battle.State.LegacyOpeningMessages = opening.Where(e => e.Dialogue != null).Select(e => e.Dialogue!).ToList();
        battle.SceneConsequences(living, null, opening);
        foreach (var unit in battle.State.Units.Where(u => u.Team == battle.State.Team && u.Alive)) battle.ApplyTurnMagazineRules(unit);
        battle.OpeningPresentation = [.. prelude, .. opening];
        return battle;
    }
    public TacticalUnit? At(int x, int y) => State.Units.FirstOrDefault(u => u.Alive && u.X == x && u.Y == y);
    private readonly Dictionary<string, UnitBlueprint> recruitedBlueprints = new(StringComparer.Ordinal);
    public UnitBlueprint Blueprint(TacticalUnit u)
    {
        var blueprint = Content.Units[u.Blueprint];
        if (u.Progress?.Recruit is not { } recruit) return blueprint;
        if (!recruitedBlueprints.TryGetValue(recruit.Id, out var recruited))
            recruitedBlueprints.Add(recruit.Id, recruited = blueprint.WithRecruit(recruit));
        return recruited;
    }
    public WeaponDefinition Weapon(TacticalUnit unit, int slot, bool? alternateMode = null)
    {
        var equipment = unit.Weapons[slot];
        return Content.Weapons[(alternateMode ?? equipment.Alternate) ? Content.AlternateWeapon(equipment.Definition) ?? equipment.Definition : equipment.Definition];
    }
    public bool EquipmentVisible(TacticalUnit unit, WeaponDefinition weapon) => unit.FreeWeapons ||
        (weapon.Type >= 10 || (Blueprint(unit).WeaponMask & (1 << weapon.Type)) != 0) && UnitLevel(unit) >= weapon.Level;
    public bool Hostile(TacticalUnit a, TacticalUnit b) => State.Alliances[a.Team] != State.Alliances[b.Team];
    public int TerrainCost(TacticalUnit u, int x, int y) => State.Map.Terrain.Cost(State.Map, x, y, Blueprint(u).MovementType);
    internal void ResetForNextTurn(TacticalUnit unit)
    {
        unit.RootTurns = Math.Max(0, unit.RootTurns - 1);
        unit.ActiveEffects = unit.ActiveEffects.Where(s => s.Turns > 1).Select(s => s with { Turns = s.Turns - 1 }).ToList();
        unit.Ap = (int)Math.Clamp(unit.Ap + (long)Stat(unit, 10) + Modifier(unit, "ap.regen"), 0, MaxAp(unit));
        unit.Moved = false; unit.Acted = false; unit.FreeFireAfterMove = false; unit.GuardSlot = -1;
        ApplyTurnMagazineRules(unit);
    }
    public Dictionary<int, MovementRoute> Reachable(TacticalUnit unit) => MovementRoutes(unit, includeAlliedStops: false);

    internal Dictionary<int, MovementRoute> MovementRoutes(TacticalUnit unit, bool includeAlliedStops)
    {
        var routes = new Dictionary<int, MovementRoute>();
        if (!unit.Alive || unit.Team != State.Team || unit.Moved || unit.Acted || State.Winner != null) return routes;
        int start = State.Map.Index(unit.X, unit.Y), budget = MovementAllowance(unit);
        if (budget == 0 || unit.Ap <= 0)
        {
            routes.Add(start, new(0, 0, []));
            return routes;
        }
        var q = new PriorityQueue<(int cell, int cost, int steps, List<int> path), int>();
        var seen = new Dictionary<(int, int), int>(); q.Enqueue((start, 0, 0, []), 0); seen[(start, 0)] = 0;
        while (q.Count > 0)
        {
            var node = q.Dequeue(); int x = node.cell % State.Map.Width, y = node.cell / State.Map.Width;
            if ((includeAlliedStops || node.cell == start || At(x, y) == null) && (!routes.TryGetValue(node.cell, out var old) || node.steps < old.Steps || (node.steps == old.Steps && node.cost < old.Cost))) routes[node.cell] = new(node.cost, node.steps, node.path);
            if (node.steps >= unit.Ap) continue;
            foreach (var p in new[] { (x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1) })
            {
                if (!State.Map.Contains(p.Item1, p.Item2) || At(p.Item1, p.Item2) is TacticalUnit occupant && Hostile(occupant, unit)) continue;
                int cell = State.Map.Index(p.Item1, p.Item2), cost = node.cost + TerrainCost(unit, p.Item1, p.Item2), steps = node.steps + 1;
                if (cost > budget || cost >= 99 || (seen.TryGetValue((cell, steps), out int previous) && previous <= cost)) continue;
                seen[(cell, steps)] = cost; q.Enqueue((cell, cost, steps, [.. node.path, cell]), cost);
            }
        }
        return routes;
    }
    public string? AttackFailure(TacticalUnit u, int slot, bool counter = false, bool? alternateMode = null) =>
        CheckWeapon(u, slot, counter, false, alternateMode);

    private string? CheckWeapon(TacticalUnit u, int slot, bool counter, bool allowApShortfall, bool? alternateMode = null)
    {
        if (!u.Alive) return "单位已失去战斗力";
        if (!counter && u.Acted) return "本轮已行动";
        if (Modifier(u, "disarm") > 0) return "攻击受到干扰";
        if (Modifier(u, "stationary") > 0 && u.Moved && !u.FreeFireAfterMove) return "狙杀状态不能移动后攻击";
        if (slot < 0 || slot >= u.Weapons.Count) return "未选择武器";
        var s = u.Weapons[slot];
        if (alternateMode == true && Content.AlternateWeapon(s.Definition) == null) return "此武器没有备用模式";
        var w = Weapon(u, slot, alternateMode);
        if (w.Combat == null || w.Type >= 9) return "不是攻击武器";
        if (w.Pattern is { CanFireAfterMove: false } && u.Moved && !u.FreeFireAfterMove && Modifier(u, "moveFire") <= 0) return "该武器不能移动后攻击";
        if (w.Pattern == null && w.Combat[9] == 1 && u.Moved && !u.FreeFireAfterMove && Modifier(u, "moveFire") <= 0) return "该武器不能移动后攻击";
        if (w.Combat[10] != 0 && w.Pattern == null) return "范围效果尚在迁移";
        if (!EquipmentVisible(u, w)) return "机体不适用或等级不足";
        if (!allowApShortfall && w.ApCost > u.Ap) return "AP不足";
        if (s.AvailableAmmo == 0) return "弹药用尽";
        return null;
    }
    public string? ActionFailure(TacticalUnit u, string kind, int slot = 0)
    {
        if (!State.Units.Contains(u) || !u.Alive || u.Team != State.Team || State.Winner != null) return "当前无法操作此单位";
        if (u.Acted) return "本轮已行动";
        if (kind == "wait") return null;
        if (kind == "move") return u.Moved || Reachable(u).Count <= 1 ? "没有可移动的位置" : null;
        if (kind == "attack") return AttackFailure(u, slot);
        if (slot < 0 || slot >= u.Weapons.Count) return "未选择装备";
        var s = u.Weapons[slot]; var w = Weapon(u, slot);
        if (!EquipmentVisible(u, w)) return "机体不适用或等级不足";
        if (kind == "reload")
            return s.UnlimitedMagazine || w.Type >= 9 || w.Combat == null || w.Combat[6] <= 0 ? "无需装填的装备" : s.Ammo >= w.Combat[6] ? "弹药已满" : u.Ap < 2 ? "AP不足" : null;
        if (kind == "guard") return w.Type != 9 ? "不是盾牌" : w.ApCost > u.Ap ? "AP不足" : null;
        if (kind == "item")
        {
            if (w.Rule == null) return "物品缺少效果规则";
            if (UnitLevel(u) < w.Level) return "等级不足";
            if (s.Ammo == 0) return "物品已用完";
            return AbilityFailure(u, w.Rule);
        }
        return "未知指令";
    }
    public HashSet<int> WeaponRange(TacticalUnit u, int slot, bool requireUsable = false, bool? alternateMode = null)
    {
        var result = new HashSet<int>();
        if (slot < 0 || slot >= u.Weapons.Count || requireUsable && AttackFailure(u, slot, alternateMode: alternateMode) != null) return result;
        var w = Weapon(u, slot, alternateMode);
        if (w.Combat == null || w.Type >= 9 || w.Combat[10] != 0 && w.Pattern == null) return result;
        int radius = w.Pattern is { Range.Count: > 0 } ? WeaponPattern.MaskRadius : w.Combat[5];
        for (int y = Math.Max(0, u.Y - radius); y <= Math.Min(State.Map.Height - 1, u.Y + radius); y++)
            for (int x = Math.Max(0, u.X - radius); x <= Math.Min(State.Map.Width - 1, u.X + radius); x++)
                if (CellInWeaponRange(u, x, y, w)) result.Add(State.Map.Index(x, y));
        return result;
    }
    private bool InRange(TacticalUnit a, TacticalUnit b, int slot, bool counter = false, bool? alternateMode = null)
    {
        if (AttackFailure(a, slot, counter, alternateMode) != null || !Hostile(a, b) || !b.Alive) return false;
        var w = Weapon(a, slot, alternateMode);
        if (counter && (w.Type is 6 or 8 || w.Pattern is { Area.Count: > 0 })) return false;
        return CellInWeaponRange(a, b.X, b.Y, w);
    }
    private bool CellInWeaponRange(TacticalUnit a, int targetX, int targetY, WeaponDefinition w)
    {
        if (w.Pattern is { UseOriginalRange: false } pattern)
        {
            int offsetX = targetX - a.X, offsetY = targetY - a.Y;
            bool inMask = pattern.Range.Count > 0
                ? pattern.Range.Contains(new(offsetX, offsetY))
                : Math.Abs(offsetX) + Math.Abs(offsetY) >= w.Combat![4] && Math.Abs(offsetX) + Math.Abs(offsetY) <= w.Combat[5];
            return inMask && PatternLineClear(a, targetX, targetY, pattern);
        }
        int distance = Math.Abs(a.X - targetX) + Math.Abs(a.Y - targetY);
        if (distance < w.Combat![4] || distance > w.Combat[5]) return false;
        if (!w.HasFlag(3)) return true;
        if (a.X != targetX && a.Y != targetY) return false;
        int dx = Math.Sign(targetX - a.X), dy = Math.Sign(targetY - a.Y);
        // Area weapons may detonate on the blocking cell. Only intervening cells must be clear.
        int lastChecked = w.Pattern is { Area.Count: > 0 } ? distance - 1 : distance;
        for (int d = Math.Max(1, w.Combat[4]); d <= lastChecked; d++)
        {
            int x = a.X + dx * d, y = a.Y + dy * d; var occupant = At(x, y);
            if (Modifier(a, "ignoreTerrain") <= 0 && w.HasFlag(0) && State.Map.Terrain.At(State.Map, x, y)?.Id == w.Combat[11]) return false;
            if (occupant != null && (!Hostile(occupant, a) ? Modifier(a, "ignoreFriends") <= 0 : d < distance && Modifier(a, "pierce") <= 0)) return false;
        }
        return true;
    }
    private int CounterSlot(TacticalUnit defender, TacticalUnit attacker) => defender.GuardSlot >= 0 ? -1 : Enumerable.Range(0, defender.Weapons.Count)
        .Where(i => InRange(defender, attacker, i, true)).OrderByDescending(i => { var w = Weapon(defender, i); return w.Damage * w.Combat![1] * w.Combat[2]; }).DefaultIfEmpty(-1).First();
    private CounterOption? AutomaticReaction(TacticalUnit defender, TacticalUnit attacker, int weapon, bool? alternateMode)
    {
        ulong random = State.RandomState;
        var choice = AutomaticReaction(defender, attacker, weapon, alternateMode, ref random);
        State.RandomState = random;
        return choice;
    }

    internal AttackPreview PreviewAutoDefense(TacticalUnit attacker, TacticalUnit defender, int slot, bool alternate, AttackPreview hit)
    {
        ulong random = State.RandomState;
        var reaction = AutomaticReaction(defender, attacker, slot, alternate, ref random);
        if (reaction?.Weapon.Type != 9) return hit;
        var guarded = defender.PlanningCopy();
        guarded.GuardSlot = reaction.Slot;
        return PreviewValues(attacker, guarded, slot, Weapon(attacker, slot, alternate), false);
    }

    private CounterOption? AutomaticReaction(TacticalUnit defender, TacticalUnit attacker, int weapon, bool? alternateMode, ref ulong random)
    {
        var attack = Values(attacker, defender, weapon, Weapon(attacker, weapon, alternateMode), false);
        CounterOption? best = null;
        long bestScore = 0;
        foreach (var choice in CounterOptions(defender, attacker))
        {
            var equipment = defender.Weapons[choice.Slot];
            long score;
            if (choice.Weapon.Type == 9)
            {
                score = 10;
                if (attack.Accuracy > 45 + defender.Hp / 30 &&
                    JavaRandom48.Bounded(ref random, 100) < ((long)attack.Damage * (choice.Weapon.Combat?[2] ?? 1) > defender.Hp ? 80 : 20))
                    return choice;
            }
            else
            {
                var combat = choice.Weapon.Combat!;
                long accuracy = combat[1] + 5L * equipment.AccuracyUpgrade;
                score = (WeaponPower(choice.Weapon, equipment) * accuracy / 100) * combat[2];
            }
            if (score <= bestScore) continue;
            best = choice;
            bestScore = score;
        }
        return best;
    }

    public IEnumerable<CounterOption> CounterOptions(TacticalUnit defender, TacticalUnit attacker)
    {
        if (!defender.Alive || !Hostile(defender, attacker)) yield break;
        for (int slot = 0; slot < defender.Weapons.Count; slot++)
        {
            var main = Weapon(defender, slot, false);
            if (main.Type == 9 ? EquipmentVisible(defender, main) && main.ApCost <= defender.Ap : InRange(defender, attacker, slot, true, false))
                yield return new(slot, false, main);
            if (Content.AlternateWeapon(defender.Weapons[slot].Definition) != null && InRange(defender, attacker, slot, true, true))
                yield return new(slot, true, Weapon(defender, slot, true));
        }
    }
    public AttackPreview? Preview(TacticalUnit a, TacticalUnit b, int slot, bool? alternateMode = null)
    {
        if (!InRange(a, b, slot, alternateMode: alternateMode)) return null;
        var weapon = Weapon(a, slot, alternateMode);
        if (weapon.Pattern is not { Area.Count: > 0 }) return PreviewValues(a, b, slot, weapon, CounterSlot(b, a) >= 0);
        return PreviewSplash(a, b, slot, weapon, new(b.X, b.Y));
    }

    internal AttackPreview PreviewSplash(TacticalUnit actor, TacticalUnit target, int slot, WeaponDefinition weapon, GridOffset aim)
    {
        var preview = PreviewValues(actor, target, slot, weapon, false);
        return preview with { Damage = SplashDamage(actor, target, weapon, preview.Damage, aim) };
    }

    public (AttackPreview? Counter, bool Guarding) PreviewReaction(TacticalUnit defender, TacticalUnit attacker)
    {
        int slot = CounterSlot(defender, attacker);
        return (slot < 0 ? null : PreviewValues(defender, attacker, slot, Weapon(defender, slot), false), Shield(defender) != null);
    }
    private AttackPreview Values(TacticalUnit a, TacticalUnit b, int slot, WeaponDefinition w, bool counter)
    {
        var ws = a.Weapons[slot]; var aa = Blueprint(a); int prof = Stat(a, w.Type == 0 ? 5 : 6);
        var terrain = State.Map.Terrain.At(State.Map, b.X, b.Y);
        var shield = Shield(b);
        int critical = OriginalCombatMath.Critical(w.Combat![7], prof, Modifier(a, "critical.add", w)); if (a.OriginalTeam == 2 && critical <= 10) critical = 0;
        return new(OriginalCombatMath.Accuracy((int)Math.Min(1_000_000, w.Combat[1] + 5L * ws.AccuracyUpgrade), Stat(a, 7), prof, Stat(b, 1), Stat(b, 8), terrain?.Evasion ?? 0, aa.MachineId == 5, Modifier(a, "accuracy.add", w)),
            critical, OriginalCombatMath.Damage(WeaponPower(w, ws), prof, Stat(b, 0), terrain?.Defense ?? 0, false, Modifier(a, "ignoreShield") > 0 ? 0 : shield?.Bonus ?? 0), Math.Clamp(w.Combat[2] + Modifier(a, "hits.add", w), 1, 99), w.ApCost, counter);
    }
    private AttackPreview PreviewValues(TacticalUnit actor, TacticalUnit target, int slot, WeaponDefinition weapon, bool counter)
    {
        var preview = Values(actor, target, slot, weapon, counter);
        return preview with { Damage = ApplyDamageModifier(actor, preview.Damage) };
    }
    private int ApplyDamageModifier(TacticalUnit a, int damage) =>
        (int)Math.Min(int.MaxValue, (long)damage * Math.Clamp(100 + Modifier(a, "counter.percent"), 0, 1000) / 100);
    private static int WeaponPower(WeaponDefinition w, WeaponState slot) => (int)Math.Clamp(w.Damage + (long)w.Combat![8] * slot.DamageUpgrade, -1_000_000, 1_000_000);
    public TacticalCommand Command(string kind, string unit = "", int x = 0, int y = 0, string target = "", int weapon = 0, string skill = "") => new(Guid.NewGuid().ToString("N"), State.Revision, State.Team, kind, unit, x, y, target, weapon, Skill: skill);
    public CommandResult Apply(TacticalCommand command) => Apply(command, true);

    public bool CanCancelSkillMove(TacticalUnit unit) => State.ReversibleSkillMove is { } origin && origin.Unit == unit.Id &&
        unit.Alive && unit.Team == State.Team && unit.Moved && !unit.Acted && State.Winner == null &&
        At(origin.X, origin.Y) == null && TerrainCost(unit, origin.X, origin.Y) < 99;

    internal CommandResult MoveFirst(TacticalCommand command) => Apply(command with
    {
        Id = Guid.NewGuid().ToString("N"), Kind = "move", IncludesMove = false,
        X = command.MoveX < 0 ? command.X : command.MoveX,
        Y = command.MoveY < 0 ? command.Y : command.MoveY
    }, false);

    private CommandResult Apply(TacticalCommand command, bool evaluateVictory)
    {
        CommandResult No(string message) => new(false, message, State.Revision, []);
        if (command.Revision != State.Revision || (command.Kind is not ("reorder-weapon" or "allocate" or "collect-victory" or "finish-victory") && command.Team != State.Team) || string.IsNullOrWhiteSpace(command.Id) || command.Id.Length > 64 || State.Journal.Any(c => c.Id == command.Id)) return No("指令过期、重复或非当前队伍。");
        bool victoryChoice = command.Kind is "collect-victory" or "finish-victory";
        bool growthAfterVictory = command.Kind == "allocate" && !State.VictoryConfirmed &&
            State.Alliances.TryGetValue(command.Team, out int growthAlliance) && State.Winner == growthAlliance;
        if ((!victoryChoice && !growthAfterVictory && State.Winner != null) || State.Journal.Count >= 10000) return No("对局已结束或达到指令上限。");
        if (victoryChoice && !(command.Kind == "collect-victory" ? CanChooseCollection(command.Team) : CanFinishVictory(command.Team)))
            return No("当前不能选择胜利后的行动。");
        var living = evaluateVictory ? LivingBeforeScene() : null;
        if (command.IncludesMove)
        {
            if (command.Kind is not ("attack" or "reload" or "item" or "guard" or "wait" or "skill")) return No("移动后必须选择有效的行动指令。");
            // Preview both operations on an isolated state. Commit one journal entry only if both succeed.
            var candidate = new TacticalBattle(Content, State);
            var beforeMove = State.Units.FirstOrDefault(unit => unit.Id == command.Unit && unit.Team == command.Team && unit.Alive);
            var path = beforeMove == null ? null : SceneMovePath(beforeMove,
                command.MoveX < 0 ? command.X : command.MoveX, command.MoveY < 0 ? command.Y : command.MoveY);
            var moved = candidate.MoveFirst(command);
            if (!moved.Accepted || beforeMove == null) return No(moved.Message);
            var sceneEvents = new List<BattleEvent>();
            candidate.DispatchSceneEvents("move", command, sceneEvents, previousCell: new(beforeMove.X, beforeMove.Y), movePath: path);
            var acted = candidate.Apply(command with { Revision = command.Revision + 1, IncludesMove = false }, false);
            if (!acted.Accepted) return No(acted.Message);
            candidate.AwardCarriedLoot(acted.Events);
            candidate.AwardExperience(acted.Events, command);
            candidate.DispatchSceneEvents("after-command", command, sceneEvents);
            candidate.DispatchSceneEvents("source-check", command, sceneEvents);
            candidate.SceneConsequences(living, command, sceneEvents);
            candidate.State.ReversibleSkillMove = command.Kind == "skill" && !Content.Skills[command.Skill].Rule!.EndsAction && candidate.State.Winner == null &&
                moved.Events is [{ Kind: "move" } movement] &&
                candidate.State.FiredSceneEvents.Count == State.FiredSceneEvents.Count && candidate.State.SceneEventCount == State.SceneEventCount
                ? new(beforeMove.Id, beforeMove.X, beforeMove.Y, movement.Value, beforeMove.FacingLeft) : null;
            candidate.State.Revision = State.Revision + 1;
            candidate.State.Journal = [.. State.Journal, command];
            State = candidate.State;
            return new(true, moved.Message + "；" + acted.Message + string.Concat(sceneEvents.Where(e => e.Kind == "scene-message").Select(e => "；" + e.Target)), State.Revision, [.. moved.Events, .. acted.Events, .. sceneEvents]);
        }
        var events = new List<BattleEvent>();
        var u = State.Units.FirstOrDefault(u => u.Id == command.Unit && u.Team == command.Team && u.Alive);
        GridOffset? previousCell = command.Kind == "move" && u != null ? new(u.X, u.Y) : null;
        IReadOnlyList<int>? movePath = null;
        if (victoryChoice)
        {
            if (command.IncludesMove || command.Kind == "collect-victory" && State.CollectingAfterVictory) return No("无效的胜利选项。");
            // Keep the earned result available if a later scene deploys enemy reinforcements.
            State.ObjectiveWinner ??= State.VictoryAlliance;
            State.CollectingAfterVictory = command.Kind == "collect-victory";
            State.VictoryConfirmed = !State.CollectingAfterVictory;
            if (State.CollectingAfterVictory && !State.Units.Any(unit => unit.Team == State.Team && unit.Alive))
                State.TurnIndex = State.TurnOrder.IndexOf(command.Team);
            events.Add(new(command.Kind, ""));
        }
        else if (command.Kind == "cheat")
        {
            string? failure = UseCheat(command, events);
            if (failure != null) return No(failure);
        }
        else if (command.Kind == "end-turn")
        {
            if (!State.Units.Any(u => u.Hp > 0)) return No("战场已无存活单位。");
            foreach (var outgoing in State.Units.Where(u => u.Team == State.Team)) outgoing.Acted = false;
            do { State.TurnIndex = (State.TurnIndex + 1) % State.TurnOrder.Count; if (State.TurnIndex == 0) State.Round++; }
            while (State.Units.Any(u => u.Alive) && !State.Units.Any(u => u.Team == State.Team && u.Alive));
            foreach (var next in State.Units.Where(u => u.Team == State.Team && u.Alive))
            {
                ResetForNextTurn(next);
                int maxHp = MaxHp(next);
                int heal = (int)Math.Min(maxHp - next.Hp, maxHp * (long)(State.Map.Terrain.At(State.Map, next.X, next.Y)?.HpPercent ?? 0) / 100);
                if (heal > 0) { next.Hp += heal; events.Add(new("heal", next.Id, Value: heal, Impact: ImpactKind.Recovery)); }
            }
            events.Add(new("turn", "", Value: State.Team));
        }
        else if (u == null) return No("单位不存在或不属于当前队伍。");
        else if (command.Kind == "cancel-skill-move")
        {
            if (!CanCancelSkillMove(u)) return No("这次移动无法撤回。");
            var origin = State.ReversibleSkillMove!;
            u.X = origin.X; u.Y = origin.Y; u.FacingLeft = origin.FacingLeft; u.Moved = false;
            u.Ap = (int)Math.Min(MaxAp(u), u.Ap + (long)origin.ApSpent);
            State.ReversibleSkillMove = null;
            State.Revision++;
            State.Journal.Add(command);
            return new(true, "已返回移动前的位置，技能仍然生效。", State.Revision, []);
        }
        else if (command.Kind == "allocate")
        {
            string? failure = ApplyGrowth(u, command);
            if (failure != null) return No(failure);
            events.Add(new("allocate", u.Id));
        }
        else if (command.Kind == "reorder-weapon")
        {
            int from = command.Weapon, to = command.X;
            if (from < 0 || from >= u.Weapons.Count || to < 0 || to >= u.Weapons.Count || from == to) return No("无效的装备顺序。");
            var guard = u.GuardSlot < 0 ? null : u.Weapons[u.GuardSlot];
            var weapon = u.Weapons[from];
            u.Weapons.RemoveAt(from);
            u.Weapons.Insert(to, weapon);
            u.GuardSlot = guard == null ? -1 : u.Weapons.IndexOf(guard);
            events.Add(new("reorder-weapon", u.Id));
        }
        else if (command.Kind == "skill")
        {
            string? failure = SkillFailure(u, command.Skill); if (failure != null) return No(failure);
            failure = UseAbility(u, command, Content.Skills[command.Skill].Rule!, command.Skill, events); if (failure != null) return No(failure);
        }
        else if (command.Kind == "move")
        {
            if (!State.Map.Contains(command.X, command.Y) || !Reachable(u).TryGetValue(State.Map.Index(command.X, command.Y), out var route) || route.Steps == 0) return No("地形、占位、AP 或移动力限制使目标不可达。");
            movePath = route.Cells;
            u.FacingLeft = command.X < u.X; u.X = command.X; u.Y = command.Y; u.Ap -= route.Steps; u.Moved = true; events.Add(new("move", u.Id, Value: route.Steps)); CollectAt(u, events);
        }
        else if (command.Kind == "attack")
        {
            bool? mode = command.AlternateMode;
            if (AttackFailure(u, command.Weapon, alternateMode: mode) is string failure) return No(failure);
            bool area = Weapon(u, command.Weapon, mode).Pattern is { Area.Count: > 0 };
            if (area || command.Target.Length == 0 && CanAttackObject(u, command.X, command.Y))
            {
                if (command.ReactionSlot.HasValue) return No("此攻击不能选择反击装备。");
                var aimUnit = State.Units.FirstOrDefault(t => t.Id == command.Target && t.Alive);
                if (command.Target.Length > 0 && aimUnit == null) return No("目标单位不存在。");
                int x = aimUnit?.X ?? command.X, y = aimUnit?.Y ?? command.Y;
                if (!CanAimAt(u, command.Weapon, x, y, mode)) return No("无法攻击该格子。");
                var aim = new GridOffset(x, y);
                u.FacingLeft = x < u.X;
                int count = Math.Clamp(Modifier(u, "volleys"), 1, 8);
                var alternates = AlternateSlots(u, command.Weapon);
                var impact = area ? MakeImpactCells(u, Weapon(u, command.Weapon, mode), x, y) : [];
                var splashTargets = impact.Select(cell => At(cell % State.Map.Width, cell / State.Map.Width))
                    .OfType<TacticalUnit>().Where(other => Hostile(u, other)).ToArray();
                var followup = aimUnit != null && Hostile(u, aimUnit) ? aimUnit : splashTargets.FirstOrDefault();
                for (int i = 0; i < count && (area || CanAttackObject(u, x, y)) && CheckWeapon(u, command.Weapon, false, i > 0, mode) == null; i++)
                {
                    FireAt(u, command.Weapon, aim, events, mode);
                    foreach (int alternate in alternates)
                    {
                        if (followup is not { Alive: true }) break;
                        FireAlternate(u, alternate, new(followup.X, followup.Y), events);
                    }
                    if (splashTargets.Length > 0 && splashTargets.All(other => !other.Alive) &&
                        !impact.Any(cell => CanAttackObject(u, cell % State.Map.Width, cell / State.Map.Width))) break;
                }
                u.Acted = true;
            }
            else
            {
                var target = State.Units.FirstOrDefault(t => t.Id == command.Target);
                if (target == null || Preview(u, target, command.Weapon, mode) == null) return No("武器、范围、AP、弹药或待迁移的范围效果使攻击不可用。");
                int guard = target.GuardSlot;
                var automatic = !command.ReactionSlot.HasValue && guard < 0 ? AutomaticReaction(target, u, command.Weapon, mode) : null;
                int counter = command.ReactionSlot ?? automatic?.Slot ?? -1;
                if (automatic?.Weapon.Type == 9) { target.GuardSlot = automatic.Slot; counter = -1; }
                bool? counterMode = command.ReactionSlot.HasValue ? command.ReactionAlternate : automatic?.Alternate;
                if (command.ReactionSlot.HasValue)
                {
                    if (counter < -1) return No("反击选项无效。");
                    if (counter >= 0)
                    {
                        var response = CounterOptions(target, u).FirstOrDefault(choice => choice.Slot == counter && choice.Alternate == command.ReactionAlternate);
                        if (response == null) return No("反击装备已不可用。");
                        if (response.Weapon.Type == 9) { target.GuardSlot = counter; counter = -1; }
                        else target.GuardSlot = -1;
                    }
                    else target.GuardSlot = -1;
                }
                try
                {
                    u.FacingLeft = target.X < u.X;
                    bool counterFirst = counter >= 0 && (Modifier(target, "firstStrike") > 0 && Modifier(u, "firstStrike") == 0 || Modifier(u, "preferCounter") > 0);
                    bool suppressed = counterFirst && AttackSequence(target, u, counter, events, countering: true, alternateMode: counterMode);
                    if (u.Hp > 0 && !suppressed) suppressed = AttackSequence(u, target, command.Weapon, events, alternateMode: mode);
                    u.Acted = true;
                    if (!counterFirst && !suppressed && target.Hp > 0 && counter >= 0 && InRange(target, u, counter, true, counterMode))
                        AttackSequence(target, u, counter, events, countering: true, alternateMode: counterMode);
                }
                finally { target.GuardSlot = guard; }
            }
        }
        else if (command.Kind == "reload")
        {
            if (u.Acted || command.Weapon < 0 || command.Weapon >= u.Weapons.Count || u.Ap < 2) return No("无法装填。");
            var s = u.Weapons[command.Weapon]; var w = Content.Weapons[s.Definition];
            if (s.UnlimitedMagazine || !EquipmentVisible(u, w) || w.Type >= 9 || w.Combat == null || w.Combat[6] <= 0 || s.Ammo >= w.Combat[6]) return No("无需装填。");
            s.Ammo = w.Combat[6]; u.Ap -= 2; u.Acted = true; events.Add(new("reload", u.Id));
        }
        else if (command.Kind == "guard")
        {
            if (u.Acted || command.Weapon < 0 || command.Weapon >= u.Weapons.Count) return No("无法防御。");
            var w = Weapon(u, command.Weapon);
            if (w.Type != 9 || !EquipmentVisible(u, w) || w.ApCost > u.Ap) return No("需要可用盾牌与 AP。");
            u.GuardSlot = command.Weapon; u.Acted = true; events.Add(new("guard", u.Id));
        }
        else if (command.Kind == "item")
        {
            string? failure = ActionFailure(u, "item", command.Weapon); if (failure != null) return No(failure);
            failure = UseAbility(u, command, Content.Weapons[u.Weapons[command.Weapon].Definition].Rule!, null, events); if (failure != null) return No(failure);
        }
        else if (command.Kind == "wait") { if (u.Acted) return No("单位已待机。"); u.Acted = true; events.Add(new("wait", u.Id)); }
        else return No("未知指令。");
        if (command.Kind != "allocate" &&
            (command.Kind != "skill" || State.ReversibleSkillMove?.Unit != command.Unit || u!.Acted))
            State.ReversibleSkillMove = null;
        if (evaluateVictory)
        {
            int firedEvents = State.FiredSceneEvents.Count, authoredEvents = State.SceneEventCount;
            AwardCarriedLoot(events);
            AwardExperience(events, command);
            if (command.Kind == "move") DispatchSceneEvents("move", command, events, previousCell: previousCell, movePath: movePath);
            if (command.Kind == "end-turn") DispatchSceneEvents("turn-start", command, events);
            if (!victoryChoice)
            {
                DispatchSceneEvents("after-command", command, events);
                DispatchSceneEvents("source-check", command, events);
                SceneConsequences(living, command, events);
            }
            if (State.FiredSceneEvents.Count != firedEvents || State.SceneEventCount != authoredEvents)
                State.ReversibleSkillMove = null;
        }
        State.Revision++; State.Journal.Add(command);
        string Name(string id) => State.Units.FirstOrDefault(u => u.Id == id) is TacticalUnit found ? Blueprint(found).Name : "";
        string Describe(BattleEvent e) => e.Kind switch {
            "hit" when e.ShowMiss => $"{Name(e.Unit)} 攻击未命中 {Name(e.Target)}",
            "hit" => $"{Name(e.Unit)} → {Name(e.Target)}：{e.Value} 伤害" + (e.Critical ? "（暴击）" : ""),
            "miss" => $"{Name(e.Unit)} 攻击未命中 {Name(e.Target)}",
            "move" => $"{Name(e.Unit)} 移动，消耗 {e.Value} AP",
            "heal" => $"{Name(e.Target.Length == 0 ? e.Unit : e.Target)} 回复 {e.Value} HP",
            "item-use" => $"{Name(e.Unit)} 使用 {Content.Weapons[e.Target].Name}",
            "reload" => $"{Name(e.Unit)} 装填完成",
            "guard" => $"{Name(e.Unit)} 进入防御",
            "wait" => $"{Name(e.Unit)} 待机",
            "skill" => $"{Name(e.Unit)} 使用 {Content.Skills[e.Skill].Name}，消耗 {e.Value} AP",
            "pickup" => $"{Name(e.Unit)} 拾取 {Content.Weapons[e.Target].Name}", "money" => $"获得 {e.Value} 金", "tile-break" => "地图物件已击毁", "allocate" => $"{Name(e.Unit)} 已分配成长点数", "collect-victory" => "继续行动并收集物品", "finish-victory" => "关卡结束", "experience" => $"{Name(e.Unit)} 经验 +{e.Value}", "level" => $"{Name(e.Unit)} 升到 {e.Value} 级，可在人物属性中分配点数", "scene-message" => e.Target, "turn" => $"轮到队伍 {e.Value}", "reorder-weapon" => $"{Name(e.Unit)} 已调整武器顺序",
            "weapon-cheat" => e.Value > 0 ? "已解除武器适性和等级限制" : "已恢复武器适性和等级限制",
            "volley" or "satellite-impact" or "survival" => "", _ when e.Kind.StartsWith("scene-", StringComparison.Ordinal) => "", _ => e.Kind
        };
        return new(true, string.Join("；", events.Select(Describe).Where(s => s.Length > 0)), State.Revision, events);
    }
    private int Random100() { ulong state = State.RandomState; int value = JavaRandom48.Bounded(ref state, 100); State.RandomState = state; return value; }
    private WeaponDefinition? Shield(TacticalUnit u)
    {
        if (u.GuardSlot < 0 || u.GuardSlot >= u.Weapons.Count) return null;
        var w = Content.Weapons[u.Weapons[u.GuardSlot].Definition]; return w.Type == 9 && w.Attribute == 0 && w.ApCost <= u.Ap ? w : null;
    }
    private bool AttackSequence(TacticalUnit actor, TacticalUnit target, int slot, List<BattleEvent> events, bool countering = false, bool? alternateMode = null)
    {
        int volleys = Math.Clamp(Modifier(actor, "volleys"), 1, 8);
        var alternates = AlternateSlots(actor, slot);
        int start = events.Count;
        for (int round = 0; round < volleys && actor.Hp > 0 && target.Hp > 0; round++)
        {
            if (CheckWeapon(actor, slot, countering, round > 0, alternateMode) != null || !CellInWeaponRange(actor, target.X, target.Y, Weapon(actor, slot, alternateMode))) break;
            Volley(actor, target, slot, events, alternateMode: alternateMode);
            foreach (int alternate in alternates)
            {
                if (!target.Alive) break;
                FireAlternate(actor, alternate, new(target.X, target.Y), events);
            }
        }
        return Modifier(actor, "onHit.suppressCounter") > 0 && events.Skip(start).Any(e => e.Kind == "hit");
    }
    private static void SpendShot(TacticalUnit actor, int slot, WeaponDefinition weapon)
    {
        var state = actor.Weapons[slot];
        actor.Ap = Math.Max(0, actor.Ap - weapon.ApCost);
        if (state.AvailableAmmo > 0) state.Ammo--;
    }
    private void Volley(TacticalUnit a, TacticalUnit b, int slot, List<BattleEvent> events, GridOffset? aim = null, bool? alternateMode = null)
    {
        var ws = a.Weapons[slot]; var w = Weapon(a, slot, alternateMode); var values = Values(a, b, slot, w, false);
        if (aim == null) { events.Add(new("volley", a.Id, b.Id, Weapon: slot, AlternateMode: alternateMode)); SpendShot(a, slot, w); }
        for (int i = 0; i < values.Hits && b.Hp > 0; i++)
        {
            bool hit = Random100() < values.Accuracy; bool critical = hit && Random100() < values.Critical;
            var terrain = State.Map.Terrain.At(State.Map, b.X, b.Y);
            var shield = Shield(b);
            bool guarding = b.GuardSlot >= 0 && Weapon(b, b.GuardSlot) is { Type: 9 } guardChoice && guardChoice.ApCost <= b.Ap;
            int damage = hit ? OriginalCombatMath.Damage(WeaponPower(w, ws), Stat(a, w.Type == 0 ? 5 : 6), Stat(b, 0), terrain?.Defense ?? 0, critical, Modifier(a, "ignoreShield") > 0 ? 0 : shield?.Bonus ?? 0) : 0;
            damage = ApplyDamageModifier(a, damage);
            if (hit && aim != null) damage = SplashDamage(a, b, w, damage, aim);
            if (hit && Modifier(a, "onHit.root") > 0 && Blueprint(b).MachineId != 5) b.RootTurns = Math.Max(2, b.RootTurns);
            bool survived = false;
            if (damage >= b.Hp && b.Ap > 0)
            {
                var context = Context(b);
                var survival = Rules(b).FirstOrDefault(r => r.Effects.Any(e => e.Hook == "survive" && RuleExpression.Evaluate(e.Condition, context) != 0 && RuleExpression.Evaluate(e.Value, context) > 0));
                if (survival != null) { b.Ap -= Math.Clamp(RuleExpression.Evaluate(survival.Cost, context), 1, b.Ap); damage = b.Hp - 1; survived = true; }
            }
            damage = Math.Min(b.Hp, damage);
            b.Hp -= damage;
            var impact = aim == null ? (w.Type == 0 ? ImpactKind.Melee : ImpactKind.Ranged)
                : aim.X == b.X && aim.Y == b.Y ? ImpactKind.Blast : ImpactKind.Splash;
            events.Add(new(hit ? "hit" : "miss", a.Id, b.Id, damage, critical, slot, Impact: impact, AlternateMode: alternateMode, Guarded: guarding,
                ShowMiss: survived && damage == 0));
            if (survived) events.Add(new("survival", b.Id));
        }
        if (Shield(b) is WeaponDefinition guard) b.Ap = Math.Max(0, b.Ap - guard.ApCost);
    }
    public void Validate()
    {
        var s = State;
        if (s.Version != 1 || s.Rules != "original-core-v1" || s.ContentHash != Content.Fingerprint || !Content.Scenarios.ContainsKey(s.Scenario) || s.TurnOrder == null || s.TurnOrder.Count is < 2 or > 4 ||
            s.TurnOrder.Distinct().Count() != s.TurnOrder.Count || s.TurnOrder.Any(t => t is < 0 or > 3) || s.TurnIndex < 0 || s.TurnIndex >= s.TurnOrder.Count || s.RandomState > JavaRandom48.Mask || s.Round < 1 || s.Revision < 0 || s.Units == null || s.Journal == null || s.Units.Count is < 2 or > 256 || s.Units.Any(u => u == null) || s.Journal.Count > 10000 || s.Revision != s.Journal.Count)
            throw new InvalidDataException("战斗版本、素材指纹或状态无效。");
        if (s.FreeTransition is { } transition && (s.Mode != BattleMode.Free ||
            transition.PreviousMode is not (BattleMode.Campaign or BattleMode.Practice) ||
            transition.Revision < 0 || transition.Revision > s.Revision || transition.Replay && transition.PreviousMode != BattleMode.Campaign))
            throw new InvalidDataException("跨模式战斗进度无效。");
        if (!Enum.IsDefined(s.Mode) || s.FiredSceneEvents == null || s.FiredSceneEvents.Distinct(StringComparer.Ordinal).Count() != s.FiredSceneEvents.Count ||
            s.FiredSceneEvents.Any(id => !Content.Scenarios[s.Scenario].Events.Any(rule => rule.Id == id) &&
                !Content.Scenarios[s.Scenario].StoryThreads.Any(rule => rule.Id == id))) throw new InvalidDataException("场景事件状态无效。");
        ValidateSceneState();
        if (s.Mode == BattleMode.Practice && (s.StartingRoster == null || Content.Scenarios[s.Scenario].PracticeOrigin == null)) throw new InvalidDataException("对局与战役队伍不匹配。");
        if (s.FixedCampaignRoster && (s.Mode != BattleMode.Campaign || s.StartingRoster == null)) throw new InvalidDataException("重打队伍无效。");
        if (s.StartingRoster is { Count: > 256 }) throw new InvalidDataException("战役队伍过大。");
        foreach (var progress in (s.StartingRoster?.Values.AsEnumerable() ?? []).Concat(s.StartingTemporary?.Values.AsEnumerable() ?? [])) progress.Validate(Content);
        if (s.StartingWarehouseCount < 0 || s.FoundMoney < 0 || s.FoundEquipment == null ||
            s.FoundEquipment.Any(item => item == null || !Content.Weapons.ContainsKey(item.Item)) || s.LootedUnits == null ||
            s.FieldPickups == null || s.FieldPickups.Count != Content.Scenarios[s.Scenario].Pickups.Count ||
            s.CollectedPickups == null || s.CollectedPickups.Distinct(StringComparer.Ordinal).Count() != s.CollectedPickups.Count ||
            s.CollectedPickups.Any(id => !Content.Scenarios[s.Scenario].Pickups.Any(item => item.Id == id)) || s.CollectingAfterVictory && s.VictoryConfirmed)
            throw new InvalidDataException("胜利或拾取状态无效。");
        s.Map.Validate();
        if (s.Alliances == null || s.TurnOrder.Any(t => !s.Alliances.ContainsKey(t)) || s.Alliances.Values.Any(a => a is < 0 or > 3)) throw new InvalidDataException("战斗阵营无效。");
        if (s.ObjectiveWinner is int winner && !s.Alliances.ContainsValue(winner)) throw new InvalidDataException("胜利阵营无效。");
        foreach (var u in s.Units)
        {
            if (u.BattleExperience < 0 || u.Progress != null && (s.Mode == BattleMode.Free && s.FreeTransition == null && s.StartingRoster == null || u.Team != 0 || u.BattleExperience != 0))
                throw new InvalidDataException("角色成长不适用于当前单位。");
            u.Progress?.Validate(Content);
            if (u.ActiveEffects == null || u.ActiveEffects.Count > 64 || u.ActiveEffects.Any(s => !(s.Item ? Content.Weapons.TryGetValue(s.Definition, out var item) && item.Rule != null : Content.Skills.ContainsKey(s.Definition)) || s.Turns is < 1 or > 99) || u.ActiveEffects.Select(s => (s.Item, s.Definition)).Distinct().Count() != u.ActiveEffects.Count)
                throw new InvalidDataException("技能状态无效。");
            if (!Content.Units.ContainsKey(u.Blueprint) || !s.TurnOrder.Contains(u.Team) || !s.Map.Contains(u.X, u.Y) || u.Hp < 0 || u.Hp > MaxHp(u) || u.Ap < 0 || u.Ap > MaxAp(u) ||
                u.RootTurns is < 0 or > 99 || u.Weapons == null || u.GuardSlot < -1 || u.GuardSlot >= u.Weapons.Count || u.Weapons.Any(w => !Content.Weapons.ContainsKey(w.Definition) || w.Ammo < -1 || w.Ammo > 99 || w.DamageUpgrade < 0 || w.AccuracyUpgrade < 0)) throw new InvalidDataException("战斗单位状态无效。");
            foreach (var slot in u.Weapons)
            {
                var weapon = Content.Weapons[slot.Definition]; int max = weapon.Combat?[6] ?? weapon.Count;
                if (max >= 0 && (slot.Ammo < 0 || slot.Ammo > max)) throw new InvalidDataException("弹药超过定义容量。");
            }
        }
        if (s.Units.Select(u => u.Id).Distinct().Count() != s.Units.Count || s.Units.Where(u => u.Alive).GroupBy(u => (u.X, u.Y)).Any(g => g.Count() > 1)) throw new InvalidDataException("单位 ID 或位置重复。");
        if (s.ReversibleSkillMove is { } origin && (!s.Map.Contains(origin.X, origin.Y) || origin.ApSpent is < 1 ||
            origin.ApSpent > s.Map.Width * s.Map.Height || !s.Units.Any(u => u.Id == origin.Unit && u.Team == s.Team && u.Moved && !u.Acted)))
            throw new InvalidDataException("技能移动撤回状态无效。");
        if ((s.CollectingAfterVictory || s.VictoryConfirmed) && s.VictoryAlliance == null) throw new InvalidDataException("胜利状态无效。");
    }
    public void Save(string path) { Validate(); AtomicFile.Write(path, JsonSerializer.Serialize(State, MapDocument.JsonOptions)); }
    public static TacticalBattle Load(ContentRegistry content, string path) => new(content, JsonSerializer.Deserialize<TacticalState>(File.ReadAllText(path)) ?? throw new InvalidDataException("空战斗存档。"));
    internal void ContinueAsFree()
    {
        var s = State;
        if (s.Mode == BattleMode.Free) return;
        s.FreeTransition = new(s.Mode, s.FixedCampaignRoster, s.Revision);
        s.Mode = BattleMode.Free;
        s.FixedCampaignRoster = false;
        var scene = Content.Scenarios[s.Scenario];
        bool Shared(string scope) => SceneRules.MatchesScope(scope, BattleMode.Free, false);
        foreach (var rule in scene.Events.Where(rule => !Shared(rule.Scope)))
        {
            s.SceneRuns.Remove(rule.Id);
            s.FiredSceneEvents.Remove(rule.Id);
        }
        s.SceneEventCount = s.SceneRuns.Values.Sum();
        if (!scene.ObjectiveSets.Any(set => set.Id == s.ActiveObjectiveId && Shared(set.Scope)))
            s.ActiveObjectiveId = scene.ObjectiveSets.FirstOrDefault(set => set.Initial && Shared(set.Scope))?.Id;
        s.ScriptedVictory = s.ActiveObjectiveId != null || scene.Escort != null ||
            scene.Events.Any(rule => rule.ResultAlliance == 0 && Shared(rule.Scope));
        Validate();
    }

    public static TacticalBattle Replay(ContentRegistry content, TacticalState snapshot)
    {
        var replay = Create(content, snapshot.Scenario, snapshot.InitialSeed, snapshot.FreeTransition?.PreviousMode ?? snapshot.Mode, snapshot.StartingRoster, snapshot.StartingWarehouseCount, snapshot.StartingTemporary, snapshot.FreeTransition?.Replay ?? snapshot.FixedCampaignRoster);
        foreach (var command in snapshot.Journal)
        {
            if (snapshot.FreeTransition?.Revision == replay.State.Revision) replay.ContinueAsFree();
            if (!replay.Apply(command).Accepted) throw new InvalidDataException("回放指令无效。");
        }
        if (snapshot.FreeTransition?.Revision == replay.State.Revision) replay.ContinueAsFree();
        if (replay.State.Digest() != snapshot.Digest()) throw new InvalidDataException("回放结果与保存快照不同。");
        return replay;
    }
}

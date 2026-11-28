namespace Jijia.Core;

public sealed record WeaponUpgrade(int Damage, int Accuracy);
public sealed record StoredEquipment(string Item, int? Count = null, WeaponUpgrade? Upgrade = null);
public sealed record MachineUpgrade(int Hp = 0, int Armor = 0, int Speed = 0, int Weight = 0)
{
    public int At(int index) => index switch { 0 => Hp, 1 => Armor, 2 => Speed, 3 => Weight, _ => -1 };
    public int Endurance(int hp)
    {
        for (int i = 0; i < Hp && hp is >= 20 and < int.MaxValue; i++)
            hp = (int)Math.Min(int.MaxValue, hp + hp / 20L);
        return hp;
    }
    public int Stat(int index, int baseline) => (int)Math.Min(int.MaxValue,
        baseline + 2L * (index switch { 0 => Armor, 1 => Speed, 3 => Weight, _ => 0 }));
}

public sealed partial class CampaignSave
{
    private static readonly int[] UpgradePrices = [2000, 4000, 8000, 16000, 30000];
    public List<StoredEquipment> Warehouse { get; set; } = [];
    internal CharacterProgress? ShopProfile(UnitBlueprint unit) => TemporaryProfiles.GetValueOrDefault(unit.Id) ?? Roster.GetValueOrDefault(CharacterKey(unit));

    public static IReadOnlyList<string> ShopStock(ContentRegistry content, bool all = false)
    {
        if (all) return content.Weapons.Keys.Where(id => content.CanonicalWeapon(id) == id).OrderBy(id => content.Weapons[id].Id).ToArray();
        var catalog = LegacyCatalog.Read(File.ReadAllBytes(content.ResolveAsset("primary", "fe")));
        return catalog.Stocks.GetValueOrDefault(0, []).Select(id => content.CanonicalWeapon("original:weapon:" + id)).Distinct()
            .Where(id => content.Weapons.TryGetValue(id, out var weapon) && weapon.Price > 0).ToArray();
    }

    public static bool EquipmentTypeMatches(UnitBlueprint unit, WeaponDefinition weapon) =>
        weapon.Combat == null || (unit.WeaponMask & (1 << weapon.Type)) != 0;

    public static bool CanEquip(ContentRegistry content, UnitBlueprint unit, CharacterProgress progress, string id) =>
        content.Weapons.TryGetValue(id, out var weapon) && EquipmentFailure(content, unit, progress, weapon) == null;

    private static string? EquipmentFailure(ContentRegistry content, UnitBlueprint unit, CharacterProgress progress, WeaponDefinition weapon)
    {
        var loadout = progress.Equipment ?? unit.Weapons;
        if (!EquipmentTypeMatches(unit, weapon)) return "此机体不能装备该类型。";
        if (weapon.Combat != null &&
            loadout.Sum(id => (long)(content.Weapons[id].Combat?[3] ?? 0)) + weapon.Combat[3] > progress.ValueStat(unit, 3))
            return "武器太重，不能装备！";
        if (weapon.Level > progress.Level) return "等级不够，不能装备！";
        return loadout.Count >= 64 ? "装备栏已满。" : null;
    }

    public string? BuyFailure(ContentRegistry content, UnitBlueprint unit, IReadOnlyList<string> stock, string id, bool free = false)
    {
        if (!stock.Contains(id) || !content.Weapons.TryGetValue(id, out var weapon) || !free && weapon.Price <= 0)
            return "该装备不在售。";
        if (ShopProfile(unit) is not CharacterProgress progress) return "没有可购买装备的角色。";
        if (free) return (progress.Equipment ?? unit.Weapons).Count >= 64 ? "装备栏已满。" : null;
        if (TemporaryProfiles.ContainsKey(unit.Id)) return "临时队员不能购买装备。";
        if (weapon.Price > Money) return "你的钱不够。";
        return EquipmentFailure(content, unit, progress, weapon);
    }

    public bool Buy(ContentRegistry content, UnitBlueprint unit, IReadOnlyList<string> stock, string id, bool free = false)
    {
        if (BuyFailure(content, unit, stock, id, free) != null) return false;
        var weapon = content.Weapons[id];
        AddEquipment(unit, ShopProfile(unit)!, new(id, weapon.Item != null ? weapon.Count : null));
        if (!free) Money -= weapon.Price;
        return true;
    }

    public bool Deposit(UnitBlueprint unit, int slot, bool unrestricted = false)
    {
        if (!unrestricted && TemporaryProfiles.ContainsKey(unit.Id) || !TakeEquipment(unit, slot, out var item)) return false;
        Warehouse.Add(item!);
        return true;
    }

    public bool CanWithdraw(ContentRegistry content, UnitBlueprint unit, int slot, bool unrestricted = false) =>
        slot >= 0 && slot < Warehouse.Count && ShopProfile(unit) is CharacterProgress profile &&
        (unrestricted ? (profile.Equipment ?? unit.Weapons).Count < 64 :
            !TemporaryProfiles.ContainsKey(unit.Id) && CanEquip(content, unit, profile, Warehouse[slot].Item));

    public bool Withdraw(ContentRegistry content, UnitBlueprint unit, int slot, bool unrestricted = false)
    {
        if (!CanWithdraw(content, unit, slot, unrestricted)) return false;
        AddEquipment(unit, ShopProfile(unit)!, Warehouse[slot]);
        Warehouse.RemoveAt(slot);
        return true;
    }

    public bool Sell(ContentRegistry content, UnitBlueprint unit, int slot, bool warehouse, bool unrestricted = false)
    {
        if (warehouse)
        {
            if (slot < 0 || slot >= Warehouse.Count) return false;
            Credit(content.Weapons[Warehouse[slot].Item].Price);
            Warehouse.RemoveAt(slot);
        }
        else
        {
            if (!unrestricted && TemporaryProfiles.ContainsKey(unit.Id) || !TakeEquipment(unit, slot, out var item)) return false;
            Credit(content.Weapons[item!.Item].Price);
        }
        return true;
    }

    public void Credit(long amount) => Money += Math.Min(Math.Max(0, amount), long.MaxValue - Money);

    private static void AddEquipment(UnitBlueprint unit, CharacterProgress profile, StoredEquipment item)
    {
        PrepareLoadout(unit, profile);
        profile.Equipment!.Add(item.Item);
        profile.Upgrades!.Add(item.Upgrade ?? new(0, 0));
        profile.ConsumableCounts!.Add(item.Count);
    }

    private bool TakeEquipment(UnitBlueprint unit, int slot, out StoredEquipment? item)
    {
        item = null;
        if (ShopProfile(unit) is not CharacterProgress profile || slot < 0 || slot >= (profile.Equipment ?? unit.Weapons).Count) return false;
        PrepareLoadout(unit, profile);
        item = new(profile.Equipment![slot], profile.ConsumableCounts![slot], profile.Upgrades![slot]);
        profile.Equipment.RemoveAt(slot); profile.ConsumableCounts.RemoveAt(slot); profile.Upgrades.RemoveAt(slot);
        return true;
    }

    private static int Price(int level) => level is < 0 or int.MaxValue ? -1 : UpgradePrices[Math.Min(level, UpgradePrices.Length - 1)];
    private static int UpgradeCost(int level, int steps) =>
        steps is not (1 or 5) || level < 0 || level > int.MaxValue - steps ? -1 : Enumerable.Range(level, steps).Sum(Price);

    public static int MachineUpgradePrice(CharacterProgress profile, int stat, int steps = 1) =>
        UpgradeCost(profile.Machine.At(stat), steps);

    public bool UpgradeMachine(UnitBlueprint unit, int stat, bool free = false, int steps = 1)
    {
        if (ShopProfile(unit) is not CharacterProgress profile) return false;
        var m = profile.Machine;
        int price = MachineUpgradePrice(profile, stat, steps);
        if (price < 0 || !free && (price > Money || TemporaryProfiles.ContainsKey(unit.Id))) return false;
        profile.Machine = stat switch { 0 => m with { Hp = m.Hp + steps }, 1 => m with { Armor = m.Armor + steps },
            2 => m with { Speed = m.Speed + steps }, _ => m with { Weight = m.Weight + steps } };
        if (stat == 0 && profile.HpOverride is int hp) profile.HpOverride = new MachineUpgrade(Hp: steps).Endurance(hp);
        int adjusted = stat switch { 1 => 0, 2 => 1, _ => 3 };
        if (stat != 0 && profile.StatOverrides?[adjusted] is int value)
            profile.StatOverrides[adjusted] = (int)Math.Min(int.MaxValue, value + 2L * steps);
        if (!free) Money -= price;
        return true;
    }

    public static int UpgradePrice(CharacterProgress progress, UnitBlueprint unit, int slot, bool accuracy, int steps = 1)
    {
        if (slot < 0 || slot >= (progress.Equipment ?? unit.Weapons).Count) return -1;
        var upgrades = progress.Upgrades?[slot] ?? (progress.Equipment == null ? new(unit.Upgrade, unit.Upgrade) : new WeaponUpgrade(0, 0));
        int level = accuracy ? upgrades.Accuracy : upgrades.Damage;
        return UpgradeCost(level, steps);
    }

    public bool Upgrade(ContentRegistry content, UnitBlueprint unit, int slot, bool accuracy, bool free = false, int steps = 1)
    {
        if (ShopProfile(unit) is not CharacterProgress progress) return false;
        int price = UpgradePrice(progress, unit, slot, accuracy, steps);
        if (price < 0 || !free && (price > Money || TemporaryProfiles.ContainsKey(unit.Id)) || content.Weapons[(progress.Equipment ?? unit.Weapons)[slot]] is not { Combat: not null, Type: < 9 }) return false;
        PrepareLoadout(unit, progress);
        var current = progress.Upgrades![slot];
        progress.Upgrades[slot] = accuracy ? current with { Accuracy = current.Accuracy + steps } : current with { Damage = current.Damage + steps };
        if (!free) Money -= price;
        return true;
    }

    private static void PrepareLoadout(UnitBlueprint unit, CharacterProgress progress)
    {
        int originalUpgrade = progress.Equipment == null ? unit.Upgrade : 0;
        progress.Equipment ??= [.. unit.Weapons];
        progress.Upgrades ??= progress.Equipment.Select(_ => new WeaponUpgrade(originalUpgrade, originalUpgrade)).ToList();
        progress.ConsumableCounts ??= progress.Equipment.Select(_ => (int?)null).ToList();
    }
}

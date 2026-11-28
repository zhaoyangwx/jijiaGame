namespace Jijia.Core;

public sealed partial class TacticalBattle
{
    private Dictionary<string, int> Context(TacticalUnit actor, TacticalUnit? target = null, int weaponType = -1, bool includeModifiers = true)
    {
        target ??= actor;
        var context = new Dictionary<string, int> { ["actor.hp"] = actor.Hp, ["actor.maxHp"] = MaxHp(actor), ["actor.ap"] = actor.Ap, ["actor.maxAp"] = Blueprint(actor).Stats[9], ["actor.level"] = UnitLevel(actor), ["actor.moved"] = actor.Moved ? 1 : 0,
            ["target.hp"] = target.Hp, ["target.maxHp"] = MaxHp(target), ["target.ap"] = target.Ap, ["target.maxAp"] = Blueprint(target).Stats[9], ["weapon.type"] = weaponType, ["distance"] = Math.Abs(actor.X - target.X) + Math.Abs(actor.Y - target.Y) };
        if (includeModifiers) { context["actor.maxAp"] = MaxAp(actor); context["target.maxAp"] = MaxAp(target); }
        return context;
    }
    private IEnumerable<AbilityRule> Rules(TacticalUnit u) => LearnedSkills(u).Select(id => Content.Skills[id].Rule!).Where(r => r.Passive)
        .Concat(u.ActiveEffects.Select(s => s.Item ? Content.Weapons[s.Definition].Rule! : Content.Skills[s.Definition].Rule!));
    public int Modifier(TacticalUnit u, string hook, WeaponDefinition? weapon = null)
    {
        var context = Context(u, weaponType: weapon?.Type ?? -1, includeModifiers: false);
        return (int)Math.Clamp(Rules(u).SelectMany(r => r.Effects).Where(e => e.Hook == hook && RuleExpression.Evaluate(e.Condition, context) != 0).Sum(e => (long)RuleExpression.Evaluate(e.Value, context)), -1000000, 1000000) ;
    }
    private void ApplyTurnMagazineRules(TacticalUnit unit)
    {
        var effects = Rules(unit).SelectMany(r => r.Effects).Where(e => e.Hook == "turn.magazineCapacity").ToArray();
        if (effects.Length == 0 && !unit.Weapons.Any(slot => slot.UnlimitedMagazine)) return;
        // Forecasts share weapon slots until a turn-start effect changes them.
        unit.Weapons = unit.Weapons.Select(slot =>
        {
            var weapon = Content.Weapons[slot.Definition];
            bool unlimited = false;
            if (effects.Length > 0 && weapon.Type < 9 && weapon.Combat != null)
            {
                var context = Context(unit, weaponType: weapon.Type);
                unlimited = effects.Any(e => RuleExpression.Evaluate(e.Condition, context) != 0 &&
                    RuleExpression.Evaluate(e.Value, context) == -1);
            }
            if (slot.UnlimitedMagazine == unlimited) return slot;
            var updated = slot.Copy();
            updated.UnlimitedMagazine = unlimited;
            return updated;
        }).ToList();
    }

    public int AbilityCost(TacticalUnit u, AbilityRule rule) => RuleExpression.Evaluate(rule.Cost, Context(u));
    internal int AbilityDuration(TacticalUnit actor, TacticalUnit target, AbilityRule rule) =>
        RuleExpression.Evaluate(rule.Duration, Context(actor, target));
    internal int ExpectedHealing(TacticalUnit actor, TacticalUnit target, AbilityRule rule)
    {
        var context = Context(actor, target);
        long hp = target.Hp;
        foreach (var effect in rule.Effects.Where(e => e.Hook is "hp.add" or "hp.damage"))
        {
            if (RuleExpression.Evaluate(effect.Condition, context) == 0) continue;
            int value = RuleExpression.Evaluate(effect.Value, context);
            hp = Math.Clamp(hp + (effect.Hook == "hp.damage" ? -Math.Max(0, value) : value), 0, MaxHp(target));
        }
        return (int)hp - target.Hp;
    }
    public int MaxAp(TacticalUnit u) => (int)Math.Clamp((long)Stat(u, 9) + Modifier(u, "ap.max"), 0, int.MaxValue);
    public int MovementAllowance(TacticalUnit u) => u.RootTurns > 0 || Modifier(u, "root") > 0 ? 0 :
        (int)Math.Clamp((long)Stat(u, 2) + Modifier(u, "movement.add"), 0, State.Map.Width + State.Map.Height);
    public string? SkillFailure(TacticalUnit u, string id)
    {
        if (!State.Units.Contains(u) || u.Team != State.Team || !u.Alive || u.Acted || State.Winner != null) return "当前无法使用技能";
        if (!LearnedSkills(u).Contains(id) || !Content.Skills.TryGetValue(id, out var s)) return "尚未掌握此技能";
        if (Modifier(u, "silence") > 0) return "技能受到干扰";
        return AbilityFailure(u, s.Rule!, id);
    }
    private string? AbilityFailure(TacticalUnit u, AbilityRule r, string? id = null)
    {
        if (r.Passive) return "被动技能自动生效";
        if (r.UnavailableReason.Length > 0) return r.UnavailableReason;
        int cost = RuleExpression.Evaluate(r.Cost, Context(u));
        if (cost < 0 || cost > u.Ap) return "AP不足";
        if (id != null && r.Target == "self" && u.ActiveEffects.Any(s => !s.Item && s.Definition == id)) return "技能已生效";
        if (r.Target == "self" && RuleExpression.Evaluate(r.Condition, Context(u)) == 0) return "当前不满足效果条件";
        return null;
    }
    public bool AbilityTarget(TacticalUnit actor, AbilityRule r, TacticalUnit target)
    {
        if (!target.Alive || r.Target == "self" && actor.Id != target.Id || (r.Target is "ally" or "all-allies") && Hostile(actor, target) || (r.Target is "enemy" or "all-enemies") && !Hostile(actor, target)) return false;
        var ctx = Context(actor, target);
        return AbilityCell(actor, r, target.X, target.Y) && RuleExpression.Evaluate(r.Condition, ctx) != 0;
    }
    public bool InAbilityArea(TacticalUnit actor, AbilityRule rule, TacticalUnit center, TacticalUnit recipient) =>
        recipient.Alive && Hostile(actor, recipient) == (rule.Target == "enemy") &&
        Math.Abs(center.X - recipient.X) + Math.Abs(center.Y - recipient.Y) <= rule.TargetRadius &&
        RuleExpression.Evaluate(rule.Condition, Context(actor, recipient)) != 0;

    private bool AbilityCell(TacticalUnit actor, AbilityRule rule, int x, int y)
    {
        int dx = x - actor.X, dy = y - actor.Y;
        if (rule.RangeCells.Count > 0) return rule.RangeCells.Contains(new(dx, dy));
        return rule.Target is "all-allies" or "all-enemies" || Math.Abs(dx) + Math.Abs(dy) <= Math.Clamp(RuleExpression.Evaluate(rule.Range, Context(actor)), 0, 999);
    }
    public HashSet<int> AbilityRange(TacticalUnit actor, AbilityRule r)
    {
        var map = State.Map;
        if (r.RangeCells.Count > 0)
            return r.RangeCells.Select(c => new GridOffset(actor.X + c.X, actor.Y + c.Y)).Where(c => map.Contains(c.X, c.Y)).Select(c => map.Index(c.X, c.Y)).ToHashSet();
        int radius = r.Target is "all-enemies" or "all-allies" ? map.Width + map.Height : Math.Clamp(RuleExpression.Evaluate(r.Range, Context(actor)), 0, 999);
        return Enumerable.Range(0, map.Width * map.Height).Where(i => Math.Abs(i % map.Width - actor.X) + Math.Abs(i / map.Width - actor.Y) <= radius).ToHashSet();
    }
    private string? UseAbility(TacticalUnit actor, TacticalCommand command, AbilityRule r, string? skillId, List<BattleEvent> events)
    {
        string? failure = AbilityFailure(actor, r, skillId); if (failure != null) return failure;
        List<TacticalUnit> targets;
        if (r.Target == "self") targets = [actor];
        else if (r.Target is "all-enemies" or "all-allies") targets = State.Units.Where(t => AbilityTarget(actor, r, t)).ToList();
        else if (r.Target == "cell")
        {
            if (!State.Map.Contains(command.X, command.Y) || !AbilityRange(actor, r).Contains(State.Map.Index(command.X, command.Y))) return "目标格子不在范围内";
            targets = State.Units.Where(t => t.Alive && t.X == command.X && t.Y == command.Y).ToList();
        }
        else
        {
            var target = State.Units.FirstOrDefault(t => t.Id == command.Target);
            if (target == null || !AbilityTarget(actor, r, target)) return "无效的技能或物品目标";
            targets = r.TargetRadius == 0 ? [target] : State.Units.Where(t => InAbilityArea(actor, r, target, t)).ToList();
        }
        if (r.Target == "cell" && targets.Any(t => !AbilityTarget(actor, r, t))) return "目标不满足效果条件";
        if (r.Target == "cell" && targets.Count == 0)
        {
            var cellContext = Context(actor); cellContext["target.hp"] = 0; cellContext["target.maxHp"] = 0; cellContext["target.ap"] = 0; cellContext["target.maxAp"] = 0; cellContext["distance"] = Math.Abs(actor.X - command.X) + Math.Abs(actor.Y - command.Y);
            if (RuleExpression.Evaluate(r.Condition, cellContext) == 0) return "目标格子不满足效果条件";
        }
        if (r.Target != "cell" && (targets.Count == 0 || r.Target == "self" && !AbilityTarget(actor, r, actor))) return "当前没有有效目标";
        // Evaluate every expression before mutating; expressions observe the same pre-cast state.
        int cost = RuleExpression.Evaluate(r.Cost, Context(actor));
        var changes = targets.Select(t => (target: t, duration: Math.Clamp(RuleExpression.Evaluate(r.Duration, Context(actor, t)), 0, 99), effects: r.Effects.Where(e => e.Hook is "hp.add" or "hp.damage" or "ap.add").Where(e => RuleExpression.Evaluate(e.Condition, Context(actor, t)) != 0).Select(e => (e.Hook, amount: RuleExpression.Evaluate(e.Value, Context(actor, t)))).ToArray())).ToArray();
        string activeDefinition = skillId ?? actor.Weapons[command.Weapon].Definition;
        if (changes.Any(c => c.duration > 0 && c.target.ActiveEffects.Count >= 64 && !c.target.ActiveEffects.Any(e => e.Definition == activeDefinition && e.Item == (skillId == null)))) return "持续效果数量已达到上限";
        actor.Ap -= cost;
        if (skillId != null)
            events.Add(new("skill", actor.Id, Value: cost, Skill: skillId, AbilityTargets: targets.Select(t => t.Id).ToArray()));
        if (r.Target == "cell" && r.Effects.Any(e => e.Hook == "hp.damage") && DestructibleKind(command.X, command.Y) is 1 or 2)
            BreakMapObject(actor, command.X, command.Y, events);
        foreach (var change in changes)
        {
            var t = change.target;
            if (change.duration > 0)
            {
                string definition = skillId ?? actor.Weapons[command.Weapon].Definition; bool item = skillId == null;
                t.ActiveEffects.RemoveAll(s => s.Definition == definition && s.Item == item); t.ActiveEffects.Add(new(definition, change.duration, item));
            }
            foreach (var e in change.effects)
            {
                if (e.Hook == "ap.add") t.Ap = (int)Math.Clamp(t.Ap + (long)e.amount, 0, MaxAp(t));
                else
                {
                    int previous = t.Hp; t.Hp = (int)Math.Clamp(t.Hp + (long)(e.Hook == "hp.damage" ? -Math.Max(0, e.amount) : e.amount), 0, MaxHp(t));
                    bool repair = skillId != null && e.Hook == "hp.add" && e.amount > 0;
                    if (previous != t.Hp || repair)
                    {
                        bool healed = t.Hp > previous || repair;
                        events.Add(new(healed ? "heal" : "hit", actor.Id, t.Id, Math.Abs(t.Hp - previous),
                            Weapon: -1, Skill: skillId ?? "", Impact: healed ? ImpactKind.Recovery : ImpactKind.Ability));
                    }
                }
            }
        }
        foreach (var target in targets) target.Ap = Math.Clamp(target.Ap, 0, MaxAp(target));
        if (skillId == null)
        {
            var slot = actor.Weapons[command.Weapon];
            events.Add(new("item-use", actor.Id, activeDefinition, cost));
            if (r.Consumable && slot.Ammo > 0 && --slot.Ammo == 0)
            {
                actor.Weapons.RemoveAt(command.Weapon);
                if (actor.GuardSlot == command.Weapon) actor.GuardSlot = -1;
                else if (actor.GuardSlot > command.Weapon) actor.GuardSlot--;
            }
        }
        if (r.EndsAction) actor.Acted = true;
        return null;
    }
}

namespace Jijia.Core;

public sealed partial class TacticalBattle
{
    public int UnitLevel(TacticalUnit unit) => unit.Progress?.Level ?? Blueprint(unit).Level;
    public IReadOnlyList<string> LearnedSkills(TacticalUnit unit) => unit.Progress?.Skills ?? Blueprint(unit).Skills;
    public int Stat(TacticalUnit unit, int index)
    {
        int baseline = Blueprint(unit).Stats[index];
        return unit.Progress?.ValueStat(Blueprint(unit), index) ?? baseline;
    }
    public int MaxHp(TacticalUnit unit) => unit.Progress?.ValueHp(Blueprint(unit)) ?? Blueprint(unit).Hp;

    private void AwardExperience(List<BattleEvent> events, TacticalCommand command)
    {
        bool originalSkill = State.Mode != BattleMode.Free && command.Kind == "skill" && command.Skill.StartsWith("original:skill:", StringComparison.Ordinal);
        if (command.Kind == "cheat" && command.Target != "hp") return;
        var healed = events.Where(e => e.Kind == "heal" && (e.Value > 0 || command.Kind == "skill"))
            .Select(e => e.Target.Length == 0 ? e.Unit : e.Target).ToHashSet(StringComparer.Ordinal);
        var damaged = events.Where(e => e.Kind == "hit" && e.Target.Length > 0 &&
                (e.Value > 0 || e.Impact is ImpactKind.Melee or ImpactKind.Ranged or ImpactKind.Blast or ImpactKind.Splash))
            .Select(e => e.Target).ToHashSet(StringComparer.Ordinal);
        var impacts = events.Where(e => e.Kind is "hit" or "miss" && e.Impact is not (ImpactKind.Ability or ImpactKind.None)).ToArray();
        if (!originalSkill && damaged.Count == 0 && impacts.Length == 0 && healed.Count == 0) return;
        var awards = new List<BattleEvent>();
        var promotions = new List<BattleEvent>();
        var units = State.Units.ToDictionary(unit => unit.Id, StringComparer.Ordinal);
        var opposing = impacts.Where(hit => Hostile(units[hit.Unit], units[hit.Target])).ToArray();
        var friendlyXp = events.Where(e => e.Kind == "hit" && e.Value > 0 && e.Unit != e.Target &&
                units.TryGetValue(e.Unit, out var source) && units.TryGetValue(e.Target, out var target) && !Hostile(source, target))
            .GroupBy(e => e.Unit).ToDictionary(g => g.Key, g => Math.Max(1L, g.Sum(e => (long)e.Value) / 10));
        var actors = opposing.Select(e => e.Unit).Distinct().ToList();
        if (originalSkill) actors.Add(command.Unit);
        // In an ordinary exchange the surviving friendly defender earns one XP even if unable to counter.
        if (command.Kind == "attack" && command.Target.Length > 0 && impacts.Any(hit => hit.Impact is ImpactKind.Melee or ImpactKind.Ranged))
            actors.Add(command.Target);
        foreach (string id in actors.Concat(damaged).Concat(healed).Concat(friendlyXp.Keys).Distinct(StringComparer.Ordinal))
        {
            var actor = units[id];
            if (actor.OriginalTeam == 2 || State.Alliances[actor.Team] != State.Alliances[State.TurnOrder[0]]) continue;
            bool receivedHit = damaged.Contains(id);
            long friendlyGrant = friendlyXp.GetValueOrDefault(id);
            if (actor.Progress == null)
            {
                int battleGrant = (int)Math.Min(int.MaxValue, friendlyGrant + (receivedHit || healed.Contains(id) ? 1 : 0));
                if (battleGrant == 0) continue;
                actor.BattleExperience += Math.Min(long.MaxValue - actor.BattleExperience, battleGrant);
                awards.Add(new("experience", id, Value: battleGrant));
                continue;
            }
            if (actor.Hp <= 0 && !receivedHit) continue;
            long total = 0;
            var shots = actor.Hp > 0 ? opposing.Where(e => e.Unit == id).ToArray() : [];
            if (shots.Any(e => e.Impact is ImpactKind.Blast or ImpactKind.Splash))
            {
                // Main r/c share one damage accumulator across the area and reset it at the first surviving target.
                var targets = shots.Select(e => e.Target).Distinct().Select(target => units[target]).ToArray();
                total = targets.Sum(target => target.Hp == 0 ? Math.Max(1L, MaxHp(target) / 8) : 1L);
                if (targets.Any(target => target.Hp > 0)) total += shots.Sum(shot => (long)shot.Value) / 10;
            }
            else foreach (var group in shots.GroupBy(e => e.Target, StringComparer.Ordinal))
            {
                var target = units[group.Key];
                long damage = group.Sum(e => (long)e.Value);
                total += Math.Max(1, damage == 0 ? 1 : target.Hp == 0 ? MaxHp(target) / 8 : damage / 10 + 1);
            }
            if (total == 0 && (actors.Contains(id) || receivedHit)) total = originalSkill ? 15 : 1;
            if (healed.Contains(id)) total++;
            total += friendlyGrant;
            int oldLevel = actor.Progress.Level;
            int grant = (int)Math.Min(int.MaxValue, total);
            actor.Progress.GainExperience(grant);
            awards.Add(new("experience", actor.Id, Value: grant));
            if (actor.Progress.Level > oldLevel)
                promotions.Add(new("level", actor.Id, Value: actor.Progress.Level, Previous: oldLevel,
                    NewSkillAvailable: actor.Progress.UnlockedSkillOnPromotion(Content, Blueprint(actor), oldLevel)));
        }
        events.AddRange(awards);
        events.AddRange(promotions);
    }
}

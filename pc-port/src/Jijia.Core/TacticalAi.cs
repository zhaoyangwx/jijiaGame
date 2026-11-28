namespace Jijia.Core;

public enum AiDifficulty { Easy, Normal, Hard }
public interface ITacticalAgent { TacticalCommand Plan(TacticalBattle battle); }
public sealed class TacticalAi(AiDifficulty difficulty, bool trainParty = false, AiDifficulty opposingDifficulty = AiDifficulty.Normal,
    CancellationToken cancellation = default) : ITacticalAgent
{
    public TacticalCommand Plan(TacticalBattle b)
    {
        var active = b.State.Units.Where(u => u.Alive && u.Team == b.State.Team && !u.Acted).OrderBy(u => u.Id, StringComparer.Ordinal).ToArray();
        var enemies = b.State.Units.Where(u => u.Alive && b.State.Alliances[u.Team] != b.State.Alliances[b.State.Team]).OrderBy(u => u.Id, StringComparer.Ordinal).ToArray();
        if (active.Length == 0) return b.Command("end-turn");
        var tactics = trainParty ? new AutopilotTactics(b, opposingDifficulty, cancellation) : null;
        bool cautious = tactics != null && !b.HasRoundPressure;
        string? focus = cautious ? b.State.Journal.AsEnumerable().Reverse().TakeWhile(c => c.Kind != "end-turn")
            .FirstOrDefault(c => c.Kind == "attack" && enemies.Any(e => e.Id == c.Target))?.Target : null;
        bool training = trainParty && b.Content.Scenarios[b.State.Scenario].PracticeOrigin != null;
        TacticalCommand? TrainingSkill(TacticalUnit actor, int reserve, bool allowFinisher)
        {
            if (tactics == null || b.State.Mode == BattleMode.Free) return null;
            var used = b.State.Journal.AsEnumerable().Reverse().TakeWhile(c => c.Kind != "end-turn")
                .Where(c => c.Kind == "skill" && c.Unit == actor.Id).Select(c => c.Skill).ToHashSet();
            var choices = b.LearnedSkills(actor).Where(id => id.StartsWith("original:skill:", StringComparison.Ordinal) && !used.Contains(id))
                .Select(id => (Id: id, Rule: b.Content.Skills[id].Rule!))
                .Where(s => !s.Rule.Passive && (allowFinisher || !s.Rule.EndsAction) &&
                    s.Rule.Target is ("self" or "ally" or "all-allies") && !s.Rule.Effects.Any(e => e.Hook == "hp.damage"))
                .OrderBy(s => s.Rule.EndsAction).ThenBy(s => b.AbilityCost(actor, s.Rule));
            foreach (var (id, rule) in choices)
            {
                int cost = b.AbilityCost(actor, rule);
                if (cost > actor.Ap - reserve || b.SkillFailure(actor, id) != null ||
                    enemies.Length > 0 && (tactics.ApPenalty(actor, reserve + cost) - tactics.ApPenalty(actor, reserve) > cost * .5 ||
                        training && rule.Effects.Any(e => e.Hook == "safeArea"))) continue;
                var ally = b.State.Units.Where(a => a.Alive && !b.Hostile(actor, a) && b.AbilityTarget(actor, rule, a))
                    .OrderBy(b.UnitLevel).FirstOrDefault();
                if (ally != null) return b.Command("skill", actor.Id, target: ally.Id, skill: id);
            }
            return null;
        }
        var allies = b.State.Units.Where(u => u.Alive && !b.Hostile(active[0], u)).ToArray();
        bool cleared = enemies.Length == 0;
        var patients = tactics == null ? [] : allies.Where(a => cleared ? a.Hp < b.MaxHp(a) :
            10L * (a.Hp - tactics.Incoming(a)) <= 7L * b.MaxHp(a)).ToArray();
        if (patients.Length > 0 && PlanHealing(b, active, enemies, tactics, patients) is { } priorityHeal) return priorityHeal;
        if (enemies.Length == 0 && tactics == null) return b.Command("end-turn");
        var originalMap = b.Content.Maps[b.Content.Scenarios[b.State.Scenario].Map];
        var pickups = tactics == null ? [] : b.State.FieldPickups.Where(p => !b.State.CollectedPickups.Contains(p.Id) &&
            (!p.Legacy || originalMap.Terrain.Tiles.Any(tile => tile.Id == originalMap.Layers[1][originalMap.Index(p.X, p.Y)] &&
                tile.Destroyed is [1, ..]))).ToArray();
        var medics = b.State.Units.Where(u => tactics != null && u.Alive && !b.Hostile(active[0], u) && CanRepair(b, u)).ToArray();
        var party = b.State.Units.Where(a => a.Team == b.State.Team && a.Alive).ToArray();
        bool NeedsRefit(TacticalUnit a) => a.Weapons.Any(w => b.Content.Weapons[w.Definition].Type < 9) &&
            a.Weapons.Select((w, i) => (w, weapon: b.Weapon(a, i))).Where(t => t.weapon.Type < 9)
                .All(t => t.w.AvailableAmmo == 0 || t.weapon.ApCost > a.Ap);
        bool regroup = cautious && enemies.Length > 0 && party.Count(NeedsRefit) * 2 >= party.Length &&
            party.Any(a => NeedsRefit(a) && (b.Stat(a, 10) > 0 || a.Weapons.Any(w => w.AvailableAmmo == 0)));
        // Move either end of the repair link. Compare healing range at both endpoints before committing the move.
        if (tactics != null && medics.Length > 0)
        {
            double bestRescue = 0;
            TacticalCommand? rendezvous = null;
            foreach (var ally in patients)
            foreach (var medic in medics.Where(m => m != ally))
            foreach (var mover in new[] { ally, medic }.Where(active.Contains))
            {
                if (mover.Moved) continue;
                var rules = b.LearnedSkills(medic).Select(id => b.Content.Skills[id].Rule!)
                    .Where(r => !r.Passive && r.UnavailableReason.Length == 0 && r.Target is ("ally" or "all-allies") &&
                        r.Effects.Any(e => e.Hook == "hp.add") && b.AbilityCost(medic, r) <= b.MaxAp(medic)).ToArray();
                if (rules.Length == 0 || rules.Any(r => b.AbilityTarget(medic, r, ally))) continue;
                var map = b.State.Map;
                var routes = b.Reachable(mover);
                if (routes.Count <= 1) continue;
                var probe = mover.PlanningCopy();
                var goals = new List<int>();
                for (int cell = 0; cell < map.Width * map.Height; cell++)
                {
                    probe.X = cell % map.Width; probe.Y = cell / map.Width;
                    if (b.At(probe.X, probe.Y) is { } occupant && occupant != mover || b.TerrainCost(mover, probe.X, probe.Y) >= 99) continue;
                    if (rules.Any(r => b.AbilityTarget(mover == medic ? probe : medic, r, mover == ally ? probe : ally)))
                        goals.Add(cell);
                }
                if (goals.Count == 0) continue;
                var distance = ApproachCosts(b, mover, [], [], null, goals);
                int current = distance[map.Index(mover.X, mover.Y)];
                if (current == int.MaxValue) continue;
                var candidates = routes.Where(r => distance[r.Key] < current)
                    .OrderBy(r => distance[r.Key]).ThenBy(r => r.Value.Steps).Take(3);
                foreach (var (cell, route) in candidates)
                {
                    var move = b.Command("move", mover.Id, cell % map.Width, cell / map.Width);
                    double priority = 65 * (1 - (double)ally.Hp / b.MaxHp(ally)) +
                        (b.Content.Scenarios[b.State.Scenario].Escort?.Blueprint == ally.Blueprint ? 60 : 0);
                    double score = priority + 8 * (current - distance[cell]) - .25 * route.Steps;
                    if (!cleared) score -= Math.Max(0, tactics.PositionRisk(mover, move, true) - tactics.PositionRisk(mover, null, true));
                    if (score > bestRescue) { bestRescue = score; rendezvous = move; }
                }
            }
            if (rendezvous != null) return rendezvous;
        }
        if (PlanHealing(b, active, enemies, tactics) is { } heal) return heal;
        // A full-health ally cannot benefit from healing yet. Keep one healer in range for the next turn.
        if (!cleared && patients.Length > 0 && medics.All(m => !m.Acted))
        {
            var standby = active.Where(medics.Contains).FirstOrDefault(m =>
                b.LearnedSkills(m).Select(id => b.Content.Skills[id].Rule!).Any(r =>
                    !r.Passive && r.Target is ("ally" or "all-allies") && r.Effects.Any(e => e.Hook == "hp.add") &&
                    patients.Any(a => a.Hp == b.MaxHp(a) && b.AbilityTarget(m, r, a))));
            if (standby != null) return b.Command("wait", standby.Id);
        }
        var anchor = party.MaxBy(a => a.Hp)!;
        var threats = enemies.ToDictionary(e => e.Id, e => tactics == null ? 0 :
            (CanRepair(b, e) ? 32 : 0) + (e.Weapons.Any(slot => b.Content.Weapons[slot.Definition].Pattern is { Area.Count: > 0 } ||
                b.Content.AlternateWeapon(slot.Definition) is string mode && b.Content.Weapons[mode].Pattern is { Area.Count: > 0 }) ? 24 : 0));
        // The primary roster uses character 116 for the scripted special equipment soldier.
        var carriers = enemies.Where(e => b.Blueprint(e) is { CharacterId: 116 } ||
            !e.Blueprint.StartsWith("original:", StringComparison.Ordinal) && b.Blueprint(e).CarriedReward != null).ToArray();
        if (training && carriers.Length == 0)
        {
            var trainees = active.Where(u => !u.Temporary).ToArray();
            if (trainees.Length > 0)
            {
                int lowest = trainees.Min(b.UnitLevel);
                active = trainees.Where(u => b.UnitLevel(u) == lowest).ToArray();
            }
        }
        IEnumerable<Shot> Options(IEnumerable<TacticalUnit> actors, int? onlySlot = null, bool directOnly = false, TacticalBattle? position = null)
        {
            var board = position ?? b;
            var targets = board == b ? enemies : board.State.Units.Where(u => u.Alive &&
                board.State.Alliances[u.Team] != board.State.Alliances[board.State.Team]).ToArray();
            foreach (var u in actors)
            for (int slot = onlySlot ?? 0; slot < (onlySlot + 1 ?? u.Weapons.Count); slot++)
            foreach (bool alternate in tactics != null && board.Content.AlternateWeapon(u.Weapons[slot].Definition) != null ? BothModes : PrimaryMode)
            {
                var weapon = board.Weapon(u, slot, alternate);
                if (targets.Length == 0 || board.AttackFailure(u, slot, alternateMode: alternate) != null) continue;
                double Priority(TacticalUnit e) => threats.GetValueOrDefault(e.Id) + (carriers.Any(c => c.Id == e.Id) ? 350 : 0) +
                    (cautious && e.Id == focus ? 35 : 0);
                if (tactics != null && weapon.Pattern is { Area.Count: > 0 } pattern)
                {
                    bool friendlyFire = pattern.FriendlyFire && board.Modifier(u, "safeArea") == 0;
                    string? protect = friendlyFire ? board.LearnedSkills(u).FirstOrDefault(id =>
                    {
                        var rule = board.Content.Skills[id].Rule!;
                        return rule.Target == "self" && !rule.EndsAction && rule.Effects.Any(e => e.Hook == "safeArea") &&
                            board.SkillFailure(u, id) == null && board.AbilityDuration(u, u, rule) > 0 &&
                            board.AbilityCost(u, rule) <= u.Ap - weapon.ApCost;
                    }) : null;
                    if (directOnly && !pattern.Area.Contains(new(0, 0))) continue;
                    var aims = directOnly ? targets.Select(e => board.State.Map.Index(e.X, e.Y)) :
                        board.WeaponRange(u, slot, alternateMode: alternate).Order();
                    foreach (int cell in aims)
                    {
                        var aim = new GridOffset(cell % board.State.Map.Width, cell / board.State.Map.Width);
                        double value = 0, priority = 0;
                        int hits = 0;
                        bool canFinish = false;
                        bool exposed = false;
                        foreach (int impact in board.ImpactCells(u, slot, aim.X, aim.Y, alternate))
                        {
                            var target = board.At(impact % board.State.Map.Width, impact / board.State.Map.Width);
                            if (target == null || target.Id == u.Id || target.X == u.X && target.Y == u.Y) continue;
                            var hit = board.PreviewSplash(u, target, slot, weapon, aim);
                            if (hit.Accuracy == 0 || hit.Damage == 0) continue;
                            double hitValue = AutopilotTactics.HitValue(target, hit);
                            if (board.Hostile(u, target))
                            {
                                hits++;
                                canFinish |= (long)hit.Damage * hit.Hits >= target.Hp;
                                priority = Math.Max(priority, Priority(target));
                                value += hitValue;
                            }
                            else if (friendlyFire)
                            {
                                exposed = true;
                                if (protect == null) value -= 2 * hitValue;
                            }
                        }
                        if (hits == 0) continue;
                        var protection = exposed ? protect : null;
                        int cost = weapon.ApCost + (protection == null ? 0 : board.AbilityCost(u, board.Content.Skills[protection].Rule!));
                        var center = board.At(aim.X, aim.Y);
                        var cmd = board.Command("attack", u.Id, aim.X, aim.Y, target: center != null && board.Hostile(u, center) ? center.Id : "", weapon: slot)
                            with { AlternateMode = alternate };
                        yield return new(u, slot, alternate, weapon.ApCost, cmd, value + priority + 4 * (hits - 1) - tactics.ApPenalty(u, cost) -
                            (onlySlot == null && regroup && !canFinish && tactics.Incoming(u) == 0 ? 45 : 0), protection);
                    }
                }
                else foreach (var target in targets)
                {
                    if (board.Preview(u, target, slot, alternate) is not { } hit) continue;
                    if (tactics != null && target.GuardSlot < 0 && target.Weapons.Any(w => board.Content.Weapons[w.Definition].Type == 9))
                        hit = board.PreviewAutoDefense(u, target, slot, alternate, hit);
                    var cmd = board.Command("attack", u.Id, target: target.Id, weapon: slot) with { AlternateMode = alternate };
                    double value = tactics == null ? Score(hit, target.Hp) : tactics.AttackValue(u, target, hit) + Priority(target) -
                        (onlySlot == null && regroup && (long)hit.Damage * hit.Hits < target.Hp && tactics.Incoming(u) == 0 ? 45 : 0);
                    if (tactics != null && hit.CanCounter && board.Modifier(u, "preferCounter") > 0 &&
                        board.PreviewReaction(target, u).Counter is { } retaliation)
                        value -= AutopilotTactics.HitValue(u, retaliation);
                    yield return new(u, slot, alternate, hit.ApCost, cmd, value, null);
                }
            }
        }
        var options = Options(active);
        if (tactics != null)
        {
            var setupShots = from actor in active
                from id in b.LearnedSkills(actor)
                let rule = b.Content.Skills[id].Rule!
                where rule.Target == "self" && !rule.EndsAction && rule.Effects.Any(e =>
                    e.Hook is "counter.percent" or "ignoreShield" or "pierce" or "ignoreFriends" or "ignoreTerrain" ||
                    e.Hook == "moveFire" && actor.Moved && b.Modifier(actor, "stationary") == 0 && b.Modifier(actor, "moveFire") == 0)
                where b.SkillFailure(actor, id) == null && b.AbilityDuration(actor, actor, rule) > 0
                from option in Options([WithSkill(b, actor, id)])
                select option with { Unit = actor, Setup = id, Score = option.Score - tactics.ApPenalty(actor, b.AbilityCost(actor, rule)) };
            options = options.Concat(setupShots);
        }
        if (tactics != null)
            options = options.OrderByDescending(o => o.Score).ThenByDescending(o => o.Command.Target.Length != 0).Take(12)
                .Select(o => o with { Score = o.Score + (o.Setup == null && o.Protection == null ? tactics.RescueValue(o.Command) : 0) }).Where(o => o.Score >= 0);
        var shot = (difficulty == AiDifficulty.Easy ? options : options.OrderByDescending(o => o.Score).ThenByDescending(o => o.Command.Target.Length != 0)).FirstOrDefault();
        if (tactics != null && enemies.Length > 0 &&
            PlanFiringPosition(b, active, tactics, shot?.Score ?? 0, cautious,
                (board, actor) => Options([actor], directOnly: true, position: board)
                    .Select(s => s.Score).DefaultIfEmpty(0).Max()) is { } positioning)
            return positioning;
        if (shot != null)
        {
            if (shot.Setup != null) return b.Command("skill", shot.Unit.Id, skill: shot.Setup);
            if (tactics != null && shot.Command.Target.Length == 0 && !shot.Unit.Moved)
            {
                var actor = shot.Unit;
                var movementSkills = b.LearnedSkills(actor).Where(id => b.Content.Skills[id].Rule is { Target: "self", EndsAction: false } rule &&
                    rule.Effects.Any(e => e.Hook == "moveFire") && b.SkillFailure(actor, id) == null &&
                    b.AbilityDuration(actor, actor, rule) > 0).ToArray();
                var better = new List<(TacticalCommand Move, double Score)>();
                foreach (var (cell, route) in b.Reachable(actor).Where(p => p.Value.Steps > 0))
                {
                    cancellation.ThrowIfCancellationRequested();
                    var moved = actor.PlanningCopy();
                    moved.X = cell % b.State.Map.Width;
                    moved.Y = cell / b.State.Map.Width;
                    moved.Moved = true;
                    moved.Ap -= route.Steps;
                    double value = Options([moved], directOnly: true).Select(o => o.Score).DefaultIfEmpty(double.NegativeInfinity).Max();
                    foreach (string id in movementSkills)
                    {
                        var mobile = WithSkill(b, moved, id);
                        if (mobile.Ap < 0) continue;
                        double setupCost = tactics.ApPenalty(moved, moved.Ap - mobile.Ap);
                        value = Math.Max(value, Options([mobile], directOnly: true).Select(o => o.Score - setupCost)
                            .DefaultIfEmpty(double.NegativeInfinity).Max());
                    }
                    value -= tactics.ApPenalty(actor, route.Steps);
                    if (value > shot.Score)
                        better.Add((b.Command("move", actor.Id, moved.X, moved.Y), value));
                }
                if (better.Count > 0)
                {
                    double holding = tactics.PositionRisk(actor, null, cautious);
                    var advance = better.OrderByDescending(p => p.Score).Take(5)
                        .Select(p => (p.Move, Value: p.Score - Math.Max(0, tactics.PositionRisk(actor, p.Move, cautious) - holding)))
                        .OrderByDescending(p => p.Value).First();
                    if (advance.Value > shot.Score) return advance.Move;
                }
            }
            if (shot.Protection != null) return b.Command("skill", shot.Unit.Id, skill: shot.Protection);
            if (tactics != null && !shot.Unit.Moved && b.Modifier(shot.Unit, "stationary") == 0)
            {
                foreach (var id in b.LearnedSkills(shot.Unit).Reverse())
                {
                    var r = b.Content.Skills[id].Rule!;
                    if (r.EndsAction || r.Target != "self" || !r.Effects.Any(e => e.Hook == "stationary") || b.SkillFailure(shot.Unit, id) != null ||
                        b.AbilityDuration(shot.Unit, shot.Unit, r) <= 0) continue;
                    var boosted = WithSkill(b, shot.Unit, id);
                    if (Options([boosted], shot.Slot).Any(o => o.Command.Target == shot.Command.Target &&
                        o.Command.X == shot.Command.X && o.Command.Y == shot.Command.Y &&
                        o.Score > shot.Score + tactics.ApPenalty(shot.Unit, b.AbilityCost(shot.Unit, r)))) return b.Command("skill", shot.Unit.Id, skill: id);
                }
            }
            if (difficulty == AiDifficulty.Hard)
            {
                var weapon = b.Weapon(shot.Unit, shot.Slot, shot.Alternate);
                foreach (string id in b.LearnedSkills(shot.Unit).Reverse())
                {
                    var skill = b.Content.Skills[id];
                    var rule = skill.Rule!;
                    if (rule.Target != "self" || rule.Passive || rule.EndsAction || !rule.Effects.Any(e =>
                        e.Hook is "volleys" or "hits.add" || e.Hook is "alternate" or "alternate.all" && shot.Unit.Weapons.Count(s => b.Content.Weapons[s.Definition].Type < 9) > 1))
                        continue;
                    if (skill.WeaponTypes.Length > 0 && !skill.WeaponTypes.Contains(weapon.Type)) continue;
                    int cost = b.AbilityCost(shot.Unit, rule);
                    if (b.SkillFailure(shot.Unit, id) == null && cost <= shot.Unit.Ap - shot.ApCost &&
                        (tactics == null || tactics.ApPenalty(shot.Unit, cost + shot.ApCost) - tactics.ApPenalty(shot.Unit, shot.ApCost) < Math.Max(8, shot.Score)) &&
                        b.AbilityDuration(shot.Unit, shot.Unit, rule) > 0)
                        return b.Command("skill", shot.Unit.Id, skill: id);
                }
            }
            return shot.Command;
        }
        if (tactics != null)
            active = active.OrderByDescending(u => b.Content.Scenarios[b.State.Scenario].Escort?.Blueprint == u.Blueprint)
                .ThenByDescending(u => u.Weapons.Any(w => b.Content.Weapons[w.Definition].Type < 9)).ToArray();
        foreach (var u in active)
        {
            if (cleared && patients.Length > 0 && (medics.Contains(u) || patients.Contains(u)) && medics.Length > 0)
                return b.Command("wait", u.Id);
            var boxes = pickups.Where(p => b.DestructibleKind(p.X, p.Y) == 1).ToArray();
            foreach (var box in boxes)
                for (int slot = 0; slot < u.Weapons.Count; slot++)
                    if (b.CanAimAt(u, slot, box.X, box.Y) && b.At(box.X, box.Y) == null &&
                        (b.Weapon(u, slot).Pattern is not { Area.Count: > 0 } || b.ImpactCells(u, slot, box.X, box.Y)
                            .All(cell => b.At(cell % b.State.Map.Width, cell / b.State.Map.Width) is not { } ally || b.Hostile(u, ally))) &&
                        (enemies.Length == 0 || tactics!.Incoming(u) == 0))
                        return b.Command("attack", u.Id, box.X, box.Y, weapon: slot);
            if (enemies.Length == 0 && (patients.Length == 0 || medics.Length == 0) && TrainingSkill(u, 0, pickups.Length == 0) is { } practice) return practice;
            TacticalCommand Idle()
            {
                if (tactics != null && !regroup && !b.HasRoundPressure && carriers.Length == 0 &&
                    enemies.Length > 0 && party.All(a => tactics.Incoming(a) == 0) &&
                    TrainingSkill(u, 0, true) is { } spare) return spare;
                return b.Command("wait", u.Id);
            }
            int reloadSlot = Enumerable.Range(0, u.Weapons.Count).FirstOrDefault(i => u.Weapons[i].AvailableAmmo == 0 &&
                b.ActionFailure(u, "reload", i) == null, -1);
            if (reloadSlot >= 0 && tactics != null && enemies.Length > 0)
            {
                double ReloadValue(int slot)
                {
                    var ready = u.PlanningCopy();
                    ready.Ap -= 2;
                    b.ResetForNextTurn(ready);
                    ready.Weapons = [.. u.Weapons];
                    var old = u.Weapons[slot];
                    ready.Weapons[slot] = new() { Definition = old.Definition, DamageUpgrade = old.DamageUpgrade, AccuracyUpgrade = old.AccuracyUpgrade,
                        Ammo = b.Weapon(u, slot).Combat![6], Alternate = old.Alternate };
                    return Options([ready], slot).Select(o => o.Score).DefaultIfEmpty(-1000 + b.Weapon(u, slot).Damage / 100.0).Max();
                }
                reloadSlot = Enumerable.Range(0, u.Weapons.Count).Where(i => u.Weapons[i].AvailableAmmo == 0 && b.ActionFailure(u, "reload", i) == null)
                    .OrderByDescending(ReloadValue).First();
            }
            var mobility = tactics == null || b.Modifier(u, "moveFire") > 0 || b.Modifier(u, "stationary") > 0 ? null :
                b.LearnedSkills(u).Reverse().FirstOrDefault(id => b.Content.Skills[id].Rule is { Target: "self", EndsAction: false } r &&
                    r.Effects.Any(e => e.Hook == "moveFire") && b.SkillFailure(u, id) == null);
            if (reloadSlot >= 0 && (!cautious || u.Moved || tactics!.Incoming(u) < u.Hp / 2.0))
                return b.Command("reload", u.Id, weapon: reloadSlot);
            if (difficulty == AiDifficulty.Hard)
                foreach (string id in b.LearnedSkills(u))
                {
                    var rule = b.Content.Skills[id].Rule!;
                    if (rule.Target != "enemy" || !rule.EndsAction || b.SkillFailure(u, id) != null) continue;
                    var target = enemies.FirstOrDefault(e => b.AbilityTarget(u, rule, e) &&
                        !e.ActiveEffects.Any(effect => effect.Definition == id) && rule.Effects.Any(effect =>
                            effect.Hook == "root" && b.MovementAllowance(e) > 0 ||
                            effect.Hook == "disarm" && e.Weapons.Any(w => b.Content.Weapons[w.Definition].Type < 9) ||
                            effect.Hook == "silence" && b.LearnedSkills(e).Any(s => !b.Content.Skills[s].Rule!.Passive)));
                    if (target != null) return b.Command("skill", u.Id, target: target.Id, skill: id);
                }
            var map = b.State.Map;
            var escortGoal = b.Content.Scenarios[b.State.Scenario].Escort;
            bool escorting = escortGoal?.Blueprint == u.Blueprint;
            bool advance = tactics != null && !regroup && (escorting || enemies.Length > 0 &&
                u.Weapons.Any(w => b.Content.Weapons[w.Definition].Type < 9) && 3L * u.Hp >= b.MaxHp(u));
            var allRoutes = b.MovementRoutes(u, includeAlliedStops: advance);
            var routes = allRoutes.Where(p => p.Value.Steps > 0 && b.At(p.Key % map.Width, p.Key / map.Width) == null).ToArray();
            var approach = advance && allRoutes.Count > 1 ? ApproachCosts(b, u, enemies, carriers, escorting ? escortGoal!.Destination : null) : null;
            if (approach != null)
            {
                int openCost = routes.Select(r => approach[r.Key]).Append(approach[map.Index(u.X, u.Y)]).Min();
                foreach (var step in allRoutes.Where(r => approach[r.Key] < openCost).OrderBy(r => approach[r.Key]))
                {
                    var blocker = b.At(step.Key % map.Width, step.Key / map.Width);
                    if (blocker == null || blocker.Team != u.Team || blocker.Acted || blocker.Moved) continue;
                    var sidesteps = b.Reachable(blocker).Where(r => r.Value.Steps > 0 && !step.Value.Cells.Contains(r.Key))
                        .OrderBy(r => r.Value.Steps).ThenByDescending(r => approach[r.Key]).Take(4);
                    double holding = tactics!.PositionRisk(blocker, null, true);
                    foreach (var side in sidesteps)
                    {
                        var yieldMove = b.Command("move", blocker.Id, side.Key % map.Width, side.Key / map.Width);
                        if (tactics.PositionRisk(blocker, yieldMove, true) <= holding + 5) return yieldMove;
                    }
                }
            }
            if (routes.Length > 0)
            {
                var escort = b.Content.Scenarios[b.State.Scenario].Escort;
                var destination = escort?.Blueprint == u.Blueprint ? escort.Destination : null;
                var front = cautious ? b.State.Units.Where(ally => ally.Alive && ally.Id != u.Id && !b.Hostile(u, ally) &&
                    HasCounterWeapon(b, ally)).ToArray() : [];
                double PositionScore(int cell, MovementRoute route)
                {
                    int x = cell % b.State.Map.Width, y = cell / b.State.Map.Width;
                    int distance = enemies.Select(e => Math.Abs(e.X - x) + Math.Abs(e.Y - y)).DefaultIfEmpty(0).Min();
                    double score = -distance - route.Steps * .15 - (tactics?.ApPenalty(u, route.Steps) ?? 0);
                    if (approach != null && approach[cell] < int.MaxValue)
                        score += 7.0 * (approach[map.Index(u.X, u.Y)] - approach[cell]) + distance;
                    if (approach == null && carriers.Length > 0 && tactics != null)
                        score -= 8 * carriers.Min(e => Math.Abs(x - e.X) + Math.Abs(y - e.Y));
                    if (regroup && destination == null)
                    {
                        int home = Math.Abs(x - anchor.X) + Math.Abs(y - anchor.Y);
                        score += 2 * Math.Min(8, distance) - 2 * home;
                    }
                    if (pickups.Length > 0)
                    {
                        int nearest = pickups.Min(p => Math.Abs(p.X - x) + Math.Abs(p.Y - y));
                        score += enemies.Length == 0 ? -10 * nearest : nearest == 0 ? 8 : 0;
                    }
                    if (destination != null)
                        score -= 12 * (Math.Abs(x - destination.X) + Math.Abs(y - destination.Y));
                    if (difficulty == AiDifficulty.Easy) return score;
                    var candidate = new TacticalUnit { Id = u.Id, Blueprint = u.Blueprint, Team = u.Team, OriginalTeam = u.OriginalTeam,
                        X = x, Y = y, Hp = u.Hp, Ap = u.Ap - route.Steps, Progress = u.Progress, Weapons = u.Weapons,
                        FreeWeapons = u.FreeWeapons, FreeFireAfterMove = u.FreeFireAfterMove, ActiveEffects = u.ActiveEffects,
                        RootTurns = u.RootTurns, Moved = u.Moved || route.Steps > 0 };
                    var mobile = mobility == null ? null : WithSkill(b, candidate, mobility);
                    double bestShot = 0;
                    foreach (var target in enemies)
                        for (int i = 0; i < u.Weapons.Count; i++)
                        foreach (bool alternate in tactics != null && b.Content.AlternateWeapon(u.Weapons[i].Definition) != null ? BothModes : PrimaryMode)
                            if ((b.Preview(candidate, target, i, alternate) ?? (mobile is { Ap: >= 0 } ? b.Preview(mobile, target, i, alternate) : null)) is AttackPreview p)
                            {
                                double value = Score(p, target.Hp) / 10;
                                if (tactics != null)
                                {
                                    var w = b.Weapon(candidate, i, alternate);
                                    if (w.Pattern is { Area.Count: > 0 } pattern)
                                    {
                                        foreach (int impact in b.ImpactCells(candidate, i, target.X, target.Y, alternate))
                                        {
                                            var other = b.At(impact % b.State.Map.Width, impact / b.State.Map.Width);
                                            if (other == null || other.Id == u.Id || other == target) continue;
                                            var splash = b.PreviewSplash(candidate, other, i, w, new(target.X, target.Y));
                                            double extra = AutopilotTactics.HitValue(other, splash) / 10;
                                            value += b.Hostile(candidate, other) ? extra : pattern.FriendlyFire ? -extra : 0;
                                        }
                                    }
                                    value += carriers.Contains(target) ? 45 : 0;
                                    bestShot = Math.Max(bestShot, value + (target.Id == focus ? 4 : 0));
                                }
                                else score += value;
                            }
                    score += bestShot;
                    if (tactics != null && enemies.Length > 0)
                    {
                        var wounded = b.State.Units.Where(a => a.Alive && a.Id != u.Id && !b.Hostile(u, a) && a.Hp < b.MaxHp(a));
                        double need = 1 - (double)u.Hp / b.MaxHp(u);
                        if (need > .3 && medics.Any(m => m.Id != u.Id))
                            score -= 10 * need * medics.Where(m => m.Id != u.Id).Min(m => Math.Abs(m.X - x) + Math.Abs(m.Y - y));
                        if (medics.Contains(u))
                            score += wounded.Select(a => (1 - (double)a.Hp / b.MaxHp(a)) *
                                (CanRepair(b, a) || b.Content.Scenarios[b.State.Scenario].Escort?.Blueprint == a.Blueprint ? 2 : 1) *
                                80 / (1 + Math.Abs(a.X - x) + Math.Abs(a.Y - y))).DefaultIfEmpty().Max();
                    }
                    if (cautious && enemies.Length > 0 && destination == null && front.Length > 0)
                    {
                        int frontDistance = front.Min(a => enemies.Min(e => Math.Abs(e.X - a.X) + Math.Abs(e.Y - a.Y)));
                        bool canCounter = HasCounterWeapon(b, candidate);
                        bool recovering = !canCounter || 3L * u.Hp < b.MaxHp(u) ||
                            u.Ap < b.MaxAp(u) / 3;
                        if (recovering)
                            score -= 5 * Math.Max(0, frontDistance + 2 - distance);
                        else if (enemies.Any(enemy => b.CounterOptions(candidate, enemy).Any(option => option.Weapon.Type < 9)))
                        {
                            int exits = new[] { (x-1,y), (x+1,y), (x,y-1), (x,y+1) }
                                .Count(c => b.State.Map.Contains(c.Item1,c.Item2) && b.TerrainCost(u,c.Item1,c.Item2) < 99);
                            score += (4 + (exits == 2 ? 6 : 0)) * u.Hp / (double)b.MaxHp(u);
                        }
                    }
                    if (difficulty == AiDifficulty.Hard)
                    {
                        var t = b.State.Map.Terrain.At(b.State.Map, x, y); score += (t?.Defense ?? 0) * 1.2 + (t?.Evasion ?? 0) * .12;
                        foreach (var e in enemies)
                        {
                            int d = Math.Abs(e.X - x) + Math.Abs(e.Y - y);
                            foreach (var slot in e.Weapons)
                            {
                                var w = b.Content.Weapons[slot.Definition];
                                if (w.Combat != null && w.Type < 9 && d >= w.Combat[4] && d <= w.Combat[5])
                                    score -= w.Damage * Math.Max(1, w.Combat[2]) * (u.Hp < b.MaxHp(u) / 3 ? .06 : .015);
                            }
                        }
                    }
                    return score;
                }
                var ranked = routes.Select(p => (Cell: p.Key, Value: PositionScore(p.Key, p.Value)))
                    .OrderByDescending(p => p.Value).ThenBy(p => p.Cell);
                int best;
                if (tactics != null)
                {
                    int current = b.State.Map.Index(u.X, u.Y);
                    // Compare the strongest candidate positions and staying put against projected enemy moves.
                    var candidates = ranked.Take(5).Append((Cell: current, Value: PositionScore(current, new(0, 0, []))));
                    double PositionRisk(int cell)
                    {
                        var move = cell == current ? null : b.Command("move", u.Id, cell % b.State.Map.Width, cell / b.State.Map.Width);
                        return tactics.PositionRisk(u, move, cautious);
                    }
                    best = candidates.OrderByDescending(p => p.Value - PositionRisk(p.Cell)).ThenBy(p => p.Cell).First().Cell;
                    if (best == current) return reloadSlot >= 0 ? b.Command("reload", u.Id, weapon: reloadSlot) : Idle();
                }
                else best = ranked.First().Cell;
                return b.Command("move", u.Id, best % b.State.Map.Width, best / b.State.Map.Width);
            }
            return reloadSlot >= 0 ? b.Command("reload", u.Id, weapon: reloadSlot) : Idle();
        }
        return b.Command("end-turn");
    }
    // Reverse terrain costs let an advance start with a step away from the target.
    private static int[] ApproachCosts(TacticalBattle b, TacticalUnit unit, TacticalUnit[] enemies, TacticalUnit[] carriers, GridOffset? escort, List<int>? healingGoals = null)
    {
        var map = b.State.Map;
        var costs = Enumerable.Repeat(int.MaxValue, map.Width * map.Height).ToArray();
        var queue = new PriorityQueue<int, int>();
        void Offer(int x, int y, int cost)
        {
            int cell = map.Index(x, y);
            if (cost >= costs[cell]) return;
            costs[cell] = cost;
            queue.Enqueue(cell, cost);
        }
        if (healingGoals != null)
            foreach (int cell in healingGoals) Offer(cell % map.Width, cell / map.Width, 0);
        else if (escort != null) Offer(escort.X, escort.Y, 0);
        else foreach (var e in carriers.Length == 0 ? enemies : carriers)
        {
            int support = enemies.Count(other => other != e && Math.Abs(e.X - other.X) + Math.Abs(e.Y - other.Y) <= 5 &&
                other.Weapons.Any(w => b.Content.Weapons[w.Definition].Type < 9));
            Offer(e.X, e.Y, 8 * support);
        }
        int budget = b.MovementAllowance(unit);
        while (queue.TryDequeue(out int cell, out int cost))
        {
            if (cost != costs[cell]) continue;
            int x = cell % map.Width, y = cell / map.Width;
            int enter = b.At(x, y) is { } occupant && b.Hostile(unit, occupant) ? 1 : b.TerrainCost(unit, x, y);
            if (enter >= 99 || enter > budget) continue;
            foreach (var (nx, ny) in new[] { (x-1,y), (x+1,y), (x,y-1), (x,y+1) })
                if (map.Contains(nx, ny) && !(b.At(nx, ny) is { } other && b.Hostile(unit, other)))
                    Offer(nx, ny, cost + Math.Max(1, enter));
        }
        return costs;
    }

    private static TacticalUnit WithSkill(TacticalBattle battle, TacticalUnit unit, string id)
    {
        var candidate = unit.PlanningCopy();
        var rule = battle.Content.Skills[id].Rule!;
        candidate.Ap -= battle.AbilityCost(unit, rule);
        candidate.ActiveEffects = [.. unit.ActiveEffects, new(id, battle.AbilityDuration(unit, unit, rule))];
        return candidate;
    }

    private static readonly bool[] PrimaryMode = [false], BothModes = [false, true];

    private static bool CanRepair(TacticalBattle b, TacticalUnit u) => b.LearnedSkills(u).Select(id => b.Content.Skills[id].Rule!)
        .Any(r => !r.Passive && r.Target is ("ally" or "all-allies") && r.Effects.Any(e => e.Hook == "hp.add"));

    private sealed record Shot(TacticalUnit Unit, int Slot, bool Alternate, int ApCost, TacticalCommand Command, double Score, string? Protection, string? Setup = null);

    private static bool HasCounterWeapon(TacticalBattle battle, TacticalUnit unit)
    {
        for (int slot = 0; slot < unit.Weapons.Count; slot++)
        {
            if (CanCounter(slot, false)) return true;
            if (battle.Content.AlternateWeapon(unit.Weapons[slot].Definition) != null && CanCounter(slot, true)) return true;
        }
        return false;

        bool CanCounter(int slot, bool alternate) =>
            battle.Weapon(unit, slot, alternate) is { Type: < 9 and not (6 or 8) } weapon &&
            weapon.Pattern is not { Area.Count: > 0 } && battle.AttackFailure(unit, slot, counter: true, alternateMode: alternate) == null;
    }

    private TacticalCommand? PlanHealing(TacticalBattle b, TacticalUnit[] active, TacticalUnit[] enemies, AutopilotTactics? tactics, TacticalUnit[]? priorityPatients = null)
    {
        var wounded = (priorityPatients ?? b.State.Units.ToArray()).Where(t => t.Alive && !b.Hostile(active[0], t) && t.Hp < b.MaxHp(t)).ToArray();
        if (wounded.Length == 0) return null;
        TacticalCommand? best = null;
        double bestScore = 0;
        bool bestIsSkill = false;
        bool multipleWounded = tactics != null && wounded.Count(t => 2L * t.Hp <= b.MaxHp(t)) >= 2;
        foreach (var actor in active)
        {
            List<(int Cost, double Value)>? attacks = null;
            var approaches = new Dictionary<int, double>();
            Dictionary<int, MovementRoute>? routes = null;
            void Consider(AbilityRule rule, string? skill, int slot)
            {
                if (rule.Target is not ("ally" or "self" or "all-allies") || !rule.Effects.Any(e => e.Hook == "hp.add")) return;
                if ((skill == null ? b.ActionFailure(actor, "item", slot) : b.SkillFailure(actor, skill)) != null) return;
                int cost = b.AbilityCost(actor, rule);
                bool groupRepair = rule.Target == "all-allies" || rule.TargetRadius > 0;
                bool avoidSelf = skill != null && difficulty != AiDifficulty.Hard;
                double Coverage(TacticalUnit caster, TacticalUnit? movedPatient = null, bool compareCasts = false)
                {
                    TacticalUnit AtPlan(TacticalUnit u) => u.Id == caster.Id ? caster : u.Id == movedPatient?.Id ? movedPatient : u;
                    var patients = wounded.Select(AtPlan).Where(p => !avoidSelf || p.Id != caster.Id)
                        .Select(p =>
                        {
                            int heal = b.ExpectedHealing(caster, p, rule);
                            double value = tactics != null ? tactics.RecoveryValue(p, heal, multipleWounded) + Math.Min(3, heal) * 2 :
                                heal * (2.0 - (double)p.Hp / b.MaxHp(p)) / (1 + cost);
                            return (Unit: p, Value: value);
                        }).ToArray();
                    if (rule.Target == "all-allies")
                        return patients.Where(p => b.AbilityTarget(caster, rule, p.Unit)).Sum(p => p.Value);
                    double bestCoverage = 0;
                    var centers = rule.TargetRadius > 0 ? b.State.Units.Select(AtPlan) : patients.Select(p => p.Unit);
                    foreach (var aim in centers)
                    {
                        if (avoidSelf && aim.Id == caster.Id || !b.AbilityTarget(caster, rule, aim)) continue;
                        double value = patients.Where(p => rule.TargetRadius > 0 ? b.InAbilityArea(caster, rule, aim, p.Unit) :
                            p.Unit.Id == aim.Id).Sum(p => p.Value);
                        if (compareCasts) Choose(value, aim.Id);
                        bestCoverage = Math.Max(value, bestCoverage);
                    }
                    return bestCoverage;
                }
                double currentCoverage = Coverage(actor, compareCasts: true);
                if (rule.Target == "all-allies") Choose(currentCoverage, "");
                if (groupRepair)
                {
                    if (tactics != null && currentCoverage > 0 && wounded.Length > 0 &&
                        !wounded.Any(p => tactics.Incoming(p) >= p.Hp))
                    {
                        // Compare casting now with one patient moving into the same cast.
                        foreach (var patient in active.Where(p => p != actor && !p.Moved &&
                            p.Hp < b.MaxHp(p)))
                        {
                            var moved = patient.PlanningCopy();
                            var choices = new List<(TacticalCommand Move, double Score)>();
                            double currentShot = BestDirectAttack(b, patient, enemies);
                            foreach (var (cell, path) in b.Reachable(patient))
                            {
                                cancellation.ThrowIfCancellationRequested();
                                if (path.Steps == 0) continue;
                                moved.X = cell % b.State.Map.Width; moved.Y = cell / b.State.Map.Width;
                                moved.Ap = patient.Ap - path.Steps; moved.Moved = true;
                                double coverage = Coverage(actor, moved);
                                if (coverage <= currentCoverage) continue;
                                double score = coverage -
                                    tactics.ApPenalty(patient, path.Steps) - path.Steps -
                                    Math.Max(0, currentShot - BestDirectAttack(b, moved, enemies));
                                choices.Add((b.Command("move", patient.Id, moved.X, moved.Y), score));
                            }
                            foreach (var choice in choices.OrderByDescending(p => p.Score).Take(3))
                            {
                                if (choice.Score <= bestScore) break;
                                double risk = tactics.PositionRisk(patient, choice.Move, true) - tactics.PositionRisk(patient, null, true);
                                double value = choice.Score - Math.Max(0, risk);
                                if (value > bestScore) { bestScore = value; best = choice.Move; }
                            }
                        }
                    }
                }
                if (priorityPatients != null && !actor.Moved && rule.Target is ("ally" or "all-allies"))
                {
                    routes ??= b.Reachable(actor);
                    foreach (var (cell, route) in routes.Where(p => p.Value.Steps > 0))
                    {
                        var moved = actor.PlanningCopy();
                        moved.X = cell % b.State.Map.Width; moved.Y = cell / b.State.Map.Width;
                        moved.Ap -= route.Steps; moved.Moved = true;
                        int castCost = b.AbilityCost(moved, rule);
                        if (moved.Ap < castCost) continue;
                        double coverage = Coverage(moved);
                        if (coverage <= currentCoverage) continue;
                        double valueAfterMove = coverage - tactics!.ApPenalty(actor, route.Steps + castCost) - route.Steps;
                        if (valueAfterMove > approaches.GetValueOrDefault(cell)) approaches[cell] = valueAfterMove;
                    }
                }
                void Choose(double score, string target)
                {
                    bool isSkill = skill != null;
                    if (score <= 0) return;
                    var command = b.Command(isSkill ? "skill" : "item", actor.Id, target: target, skill: skill ?? "", weapon: slot);
                    if (tactics != null)
                    {
                        if (priorityPatients != null)
                        {
                            // A castable urgent repair wins over XP, firing opportunities and saving AP.
                            score += Math.Min(1, score / 20) * 15 - Math.Min(5, cost * .25) - (isSkill ? 0 : 2);
                            if (score > bestScore) { bestScore = score; best = command; }
                            return;
                        }
                        if (attacks == null)
                        {
                            attacks = [];
                            foreach (var enemy in enemies)
                                for (int i = 0; i < actor.Weapons.Count; i++)
                                    if (b.Preview(actor, enemy, i) is { } shot)
                                        attacks.Add((shot.ApCost, tactics.AttackValue(actor, enemy, shot) +
                                            tactics.RescueValue(b.Command("attack", actor.Id, target: enemy.Id, weapon: i))));
                        }
                        double followup = 0;
                        if (!rule.EndsAction)
                            foreach (var attack in attacks.Where(a => a.Cost <= actor.Ap - cost))
                                followup = Math.Max(followup, attack.Value - tactics.ApPenalty(actor, cost + attack.Cost) +
                                    tactics.ApPenalty(actor, attack.Cost) + tactics.ApPenalty(actor, cost));
                        score += tactics.RescueValue(command) + (enemies.Length == 0 && isSkill && skill!.StartsWith("original:skill:", StringComparison.Ordinal) && b.State.Mode != BattleMode.Free ? 15 : 0) + followup -
                            Math.Max(0, attacks.Select(a => a.Value).DefaultIfEmpty().Max()) - tactics.ApPenalty(actor, cost) - (isSkill ? 0 : 2);
                        if (score <= bestScore) return;
                    }
                    else if (bestIsSkill && !isSkill || isSkill == bestIsSkill && score <= bestScore) return;
                    bestIsSkill = isSkill;
                    bestScore = score;
                    best = command;
                }
            }
            foreach (string id in b.LearnedSkills(actor)) Consider(b.Content.Skills[id].Rule!, id, 0);
            for (int i = 0; i < actor.Weapons.Count; i++)
                if (b.Content.Weapons[actor.Weapons[i].Definition].Rule is { } item) Consider(item, null, i);
            foreach (var (cell, value) in approaches.OrderByDescending(p => p.Value).Take(3))
            {
                if (value <= bestScore) continue;
                var move = b.Command("move", actor.Id, cell % b.State.Map.Width, cell / b.State.Map.Width);
                double risk = tactics!.PositionRisk(actor, move, true) - tactics.PositionRisk(actor, null, true);
                if (value - Math.Max(0, risk) <= bestScore) continue;
                bestScore = value - Math.Max(0, risk);
                best = move;
            }
        }
        return best;
    }
    private static double BestDirectAttack(TacticalBattle battle, TacticalUnit actor, TacticalUnit[] enemies)
    {
        double best = 0;
        foreach (var enemy in enemies)
            for (int slot = 0; slot < actor.Weapons.Count; slot++)
                if (battle.Preview(actor, enemy, slot) is { } hit)
                    best = Math.Max(best, AutopilotTactics.HitValue(enemy, hit));
        return best;
    }

    private TacticalCommand? PlanFiringPosition(TacticalBattle b, TacticalUnit[] actors, AutopilotTactics tactics,
        double immediate, bool cautious, Func<TacticalBattle, TacticalUnit, double> shotValue)
    {
        var map = b.State.Map;
        var candidates = new List<(TacticalUnit Shooter, TacticalUnit? Blocker, int Cell, int Steps, double Score)>();
        foreach (var shooter in actors.Where(u => !u.Moved && u.Weapons.Count > 0))
        {
            var routes = b.MovementRoutes(shooter, includeAlliedStops: true);
            bool movablePartner(TacticalUnit? u) => u != null && u != shooter && u.Team == shooter.Team && !u.Moved && !u.Acted;
            if (!routes.Keys.Any(cell => movablePartner(b.At(cell % map.Width, cell / map.Width))) &&
                b.State.Journal.LastOrDefault()?.Kind != "move") continue;
            foreach (var (cell, route) in routes)
            {
                cancellation.ThrowIfCancellationRequested();
                if (route.Steps == 0) continue;
                int x = cell % map.Width, y = cell / map.Width;
                var blocker = b.At(x, y);
                if (blocker != null && !movablePartner(blocker)) continue;
                var moved = shooter.PlanningCopy();
                moved.X = x; moved.Y = y; moved.Ap -= route.Steps; moved.Moved = true;
                double value = shotValue(b, moved) - tactics.ApPenalty(shooter, route.Steps) - route.Steps;
                if (value > immediate + 4) candidates.Add((shooter, blocker, cell, route.Steps, value));
            }
        }
        TacticalCommand? best = null;
        double bestScore = immediate + 4;
        foreach (var c in candidates.OrderByDescending(c => c.Score).ThenBy(c => c.Blocker != null).Take(8))
        {
            if (c.Score <= bestScore) break;
            int x = c.Cell % map.Width, y = c.Cell / map.Width;
            if (c.Blocker == null)
            {
                var move = b.Command("move", c.Shooter.Id, x, y);
                double score = c.Score - Math.Max(0, tactics.PositionRisk(c.Shooter, move, cautious) - tactics.PositionRisk(c.Shooter, null, cautious));
                if (score > bestScore) { bestScore = score; best = move; }
                continue;
            }
            // Verify both moves on a copy. A sidestep may block the shot or expose the team to splash.
            var blocker = c.Blocker;
            double blockerShot = shotValue(b, blocker);
            foreach (var (side, path) in b.Reachable(blocker).Where(p => p.Value.Steps > 0)
                .OrderBy(p => p.Value.Steps).ThenBy(p => p.Key).Take(4))
            {
                cancellation.ThrowIfCancellationRequested();
                var yieldMove = b.Command("move", blocker.Id, side % map.Width, side / map.Width);
                var probe = new TacticalBattle(b.Content, b.State);
                if (!probe.Apply(yieldMove).Accepted) continue;
                var next = probe.State.Units.Single(u => u.Id == c.Shooter.Id);
                var move = probe.Command("move", next.Id, x, y);
                if (!probe.Apply(move).Accepted) continue;
                var placed = probe.State.Units.Single(u => u.Id == next.Id);
                var partner = probe.State.Units.Single(u => u.Id == blocker.Id);
                double lostShot = Math.Max(0, blockerShot - shotValue(probe, partner));
                double score = shotValue(probe, placed) - lostShot - tactics.ApPenalty(c.Shooter, c.Steps) - c.Steps -
                    tactics.ApPenalty(blocker, path.Steps) - path.Steps - 2;
                if (score <= bestScore) continue;
                var afterMoves = new AutopilotTactics(probe, opposingDifficulty, cancellation);
                score -= Math.Max(0, afterMoves.PositionRisk(placed, null, cautious) - tactics.PositionRisk(c.Shooter, null, cautious));
                if (score > bestScore) { bestScore = score; best = yieldMove; }
            }
        }
        return best;
    }

    private static double Score(AttackPreview p, int hp) => Math.Min(hp, (long)p.Damage * p.Hits * (p.Accuracy / 100.0) * (1 + p.Critical / 200.0)) / Math.Max(1, p.ApCost) +
        ((long)p.Damage * p.Hits >= hp ? 15 * p.Accuracy / 100.0 : 0);
}

using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class TacticalForm
{
    private readonly Queue<BattleEvent> storyCues = new();
    private readonly Dictionary<string, StoryUnitPose> storyPoses = [];
    private string? storyCameraFollower;
    private bool playingStory, initialStory, storyBlackout;

    private void QueueStory(IEnumerable<BattleEvent> events)
    {
        foreach (var cue in events.Where(e => e.Kind.StartsWith("scene-", StringComparison.Ordinal)))
        {
            if (cue.Story is { } motion)
                storyPoses.TryAdd(cue.Kind == "scene-strike" ? cue.Target : cue.Unit, motion.Before);
            storyCues.Enqueue(cue);
            playingStory = true;
        }
    }

    private StoryUnitPose StoryPose(TacticalUnit unit) =>
        storyPoses.GetValueOrDefault(unit.Id) ?? new(unit.X, unit.Y, unit.Hp, unit.Dormant, unit.FacingLeft);

    private void AdvanceStory()
    {
        long now = watch.ElapsedMilliseconds;
        if (dialogue.Visible) return;
        UpdateStoryCamera(now);
        if (now < animationTail) return;
        while (storyCues.TryDequeue(out var cue))
        {
            if (cue.Kind == "scene-message")
            {
                var messages = new List<DialogueLine> { cue.Dialogue ?? new(cue.Target) };
                while (storyCues.TryPeek(out var next) && next.Kind == "scene-message")
                {
                    storyCues.Dequeue();
                    messages.Add(next.Dialogue ?? new(next.Target));
                }
                dialogue.ShowLines(messages);
                dialogue.BringToFront();
                commandMenu.Hide();
                return;
            }
            if (cue.Kind == "scene-parallel")
            {
                animationTail = PlayParallel(cue.Value, now);
            }
            else if (cue.Kind == "scene-effect")
            {
                animationTail = PlayStoryCue(cue, now);
                while (storyCues.TryPeek(out var next) && next.Kind == cue.Kind)
                    animationTail = Math.Max(animationTail, PlayStoryCue(storyCues.Dequeue(), now));
            }
            else animationTail = PlayStoryCue(cue, now);
            if (animationTail > now) return;
        }
        storyPoses.Clear();
        storyBlackout = false;
        storyCameraFollower = null;
        playingStory = false;
        if (initialStory && hoverCell is Point cursor) canvas.CenterOn(cursor.X, cursor.Y);
        initialStory = false;
    }

    private long PlayParallel(int count, long now)
    {
        long end = now;
        for (int i = 0; i < count && storyCues.TryDequeue(out var member); i++)
        {
            if (member.Kind == "scene-parallel")
            {
                end = Math.Max(end, PlayParallel(member.Value, now));
                i += member.Value;
            }
            else end = Math.Max(end, PlayStoryCue(member, now));
        }
        return end;
    }

    private void UpdateStoryCamera(long now)
    {
        if (storyCameraFollower == null) return;
        if (motions.TryGetValue(storyCameraFollower, out var motion))
        {
            var point = MotionPosition(motion.cells, (double)(now - motion.start) / motion.stepMs);
            canvas.CenterOn(point.X, point.Y);
            if (now < motion.end) return;
        }
        storyCameraFollower = null;
    }

    private long PlayStoryCue(BattleEvent cue, long now)
    {
        const int tick = LegacyFloatMotion.TickMilliseconds;
        if (cue.Kind == "scene-camera" && cue.Aim is { } aim) canvas.CenterOn(aim.X, aim.Y);
        if (cue.Kind == "scene-blackout") storyBlackout = cue.Value != 0;
        if (cue.Kind == "scene-wait") return now + cue.Value * tick;
        if (cue.Kind == "scene-effect" && cue.Aim is { } effect) return QueueImpact(effect.X, effect.Y, now, cue.Value);
        if (cue.Kind == "scene-pose" && battle.State.Units.FirstOrDefault(unit => unit.Id == cue.Unit) is { } posing)
            return StoryClip(posing, cue.Value, now).End;
        if (cue.Kind == "scene-strike") return PlayStoryStrike(cue, now);
        if (cue.Kind != "scene-motion" || cue.Story is not { } motion) return now;
        var unit = battle.State.Units.First(actor => actor.Id == cue.Unit);
        storyPoses[unit.Id] = motion.After;
        if (motion.After.Dormant) return cue.Value == 21 ? QueueImpact(motion.Before.X, motion.Before.Y, now, 17) : now;
        if (cue.Value != 52 && motion.FollowCamera == null) canvas.CenterOn(motion.After.X, motion.After.Y);
        long end = now;
        if (cue.Value == 19) end = QueueImpact(motion.Before.X, motion.Before.Y, now, 16);
        // Original x moves 12 / speed pixels per tick across a 24-pixel tile.
        int pixelsPerTick = Math.Max(1, 12 / Math.Max(1, motion.Ticks));
        int stepMs = (24 + pixelsPerTick - 1) / pixelsPerTick * tick;
        long movementEnd = QueueSlide(unit, new(motion.Before.X, motion.Before.Y), now,
            new(motion.After.X, motion.After.Y), stepMs);
        if (motion.FollowCamera == true && movementEnd > now)
        {
            storyCameraFollower = unit.Id;
            UpdateStoryCamera(now);
        }
        return Math.Max(end, movementEnd);
    }

    private (long End, long Hit) StoryClip(TacticalUnit unit, int code, long now, bool? facing = null)
    {
        var blueprint = battle.Blueprint(unit);
        var action = sprites.Sprite(blueprint.Sprite, blueprint.AssetVersion).Actions.FirstOrDefault(entry => entry.Code == code);
        if (action == null) return (now, now);
        int total = action.Keys.Sum(key => key.Ticks);
        long end = now + total * (long)LegacyFloatMotion.TickMilliseconds;
        long impact = action.Metadata >= 0 && action.Metadata < action.Keys.Count - 1
            ? now + action.Keys.Take(action.Metadata).Sum(key => key.Ticks) * (long)LegacyFloatMotion.TickMilliseconds : end;
        AddClip(unit.Id, new(code, now, end, Left: facing));
        return (end, impact);
    }

    private long PlayStoryStrike(BattleEvent cue, long now)
    {
        var actor = battle.State.Units.First(unit => unit.Id == cue.Unit);
        var target = battle.State.Units.First(unit => unit.Id == cue.Target);
        var motion = cue.Story!;
        var source = StoryPose(actor);
        var anchor = new GridOffset(motion.Before.X, motion.Before.Y);
        canvas.CenterOn(anchor.X, anchor.Y);
        var blueprint = battle.Blueprint(actor);
        int type = cue.Weapon < 0 ? -1 : battle.Weapon(actor, cue.Weapon).Type;
        int code = sprites.Sprite(blueprint.Sprite, blueprint.AssetVersion).AttackFor(type, blueprint.WeaponMask, false, false);
        bool? left = anchor.X == source.X ? null : anchor.X < source.X;
        var (end, hit) = StoryClip(actor, code, now, left);
        var hurt = StoryClip(target, 12, hit, left.HasValue ? !left.Value : null);
        end = Math.Max(end, hurt.End);
        int impactAction = type switch { 1 or 2 => 19, 5 => 22, 7 => 15, 8 => 21, _ => 20 };
        bool miss = cue.Impact == ImpactKind.None;
        if (!miss) end = Math.Max(end, QueueImpact(anchor.X, anchor.Y, hit, impactAction));
        for (int i = 0; i < motion.Hits; i++)
            end = Math.Max(end, QueueFeedback(cue with { Kind = miss ? "miss" : "hit" }, target,
                hit + i * 2L * LegacyFloatMotion.TickMilliseconds, i, type, anchor));
        storyPoses[target.Id] = motion.After;
        if (motion.After.Hp == 0)
        {
            AnimateHealth(target.Id, motion.Before.Hp, 0, hit);
            QueueExplosion(target, hurt.End, ExplosionAction, battle.Blueprint(target).MachineId == 5, anchor);
            end = Math.Max(end, explosions[target.Id].End);
        }
        return end;
    }

    private void StorySmoke(string output)
    {
        void Assert(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        var save = CampaignSave.Create(content, content.Campaigns["original:campaign"]);
        battle = TacticalBattle.Create(content, "original:m1", 1, BattleMode.Campaign, save.Roster, fixedCampaignRoster: true);
        foreach (var enemy in battle.State.Units.Where(unit => unit.Team != 0 && unit.Alive)) enemy.Hp = 0;
        selected = null; ResetInteraction(); UpdateState(); canvas.Fit();
        animationTail = 0; banners.Clear(); explosions.Clear(); actions.Clear(); motions.Clear(); feedback.Clear(); impactEffects.Clear();
        Assert(ApplyAnimated(battle, battle.Command("end-turn")).Accepted && battle.CanChooseCollection(0),
            "The replay did not reach victory after the initial wave was destroyed");
        Assert(ApplyAnimated(battle, battle.Command("collect-victory")).Accepted, "The replay could not continue after victory");
        while (battle.State.Round < 3)
        {
            Assert(ApplyAnimated(battle, battle.Command("end-turn")).Accepted, "Unable to reach the harbor cutscene");
            animationTail = 0; banners.Clear();
        }
        var opponent = battle.State.Units.Single(unit => battle.Blueprint(unit).CharacterId == 105);
        var gale = battle.State.Units.Single(unit => battle.Blueprint(unit).CharacterId == 3);
        AdvanceStory();
        Assert(dialogue.Visible && opponent.Hp == 0 && StoryPose(opponent).Hp == 250 && StoryPose(opponent).Dormant,
            "The cutscene showed its final state before the first line");
        dialogue.Next.PerformClick();
        var destroy = storyCues.Single(cue => cue.Kind == "scene-strike" && cue.Target == opponent.Id);
        while (!explosions.ContainsKey(opponent.Id) && storyCues.Count > 0)
        {
            animationTail = 0;
            AdvanceStory();
            Assert(!dialogue.Visible, "Dialogue interrupted the scripted exchange");
        }
        Assert(explosions.ContainsKey(opponent.Id) && actions.ContainsKey(gale.Id) && StoryPose(opponent).Hp == 0 &&
            feedback.Any(entry => entry.Text == "228" && entry.X == destroy.Story!.After.X), "Scripted destruction did not use the original attack and feedback");
        Assert(playingStory && animationTail > watch.ElapsedMilliseconds, "The scripted attack did not pause tactical input");
        long now = watch.ElapsedMilliseconds;
        var effect = explosions[opponent.Id];
        explosions[opponent.Id] = effect with { Start = now - 65, End = now + effect.End - effect.Start };
        var anchor = canvas.CellCenter(effect.X, effect.Y);
        using (var scene = new Bitmap(canvas.Width, canvas.Height))
        {
            canvas.DrawToBitmap(scene, canvas.ClientRectangle);
            var bounds = Rectangle.Intersect(canvas.ClientRectangle, new Rectangle(anchor.X - 220, anchor.Y - 185, 440, 340));
            using var image = scene.Clone(bounds, scene.PixelFormat);
            image.Save(Path.Combine(output, "story-destruction.png"));
        }
        animationTail = 0; AdvanceStory();
        Assert(dialogue.Visible && storyHistory[^1].Text.StartsWith("好厉害", StringComparison.Ordinal),
            "The original follow-up dialogue was skipped");
        dialogue.Reset(); storyCues.Clear(); storyPoses.Clear(); playingStory = false;
    }
}

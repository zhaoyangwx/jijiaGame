using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class TacticalForm
{
    private const int ExplosionAction = 18;
    private const int SkillEffectAction = 13;
    private const int RepairAction = 8;
    private const int TurnBannerLength = 30 * LegacyFloatMotion.TickMilliseconds;
    private sealed record Explosion(int X, int Y, long Start, long End, bool ExtendedFirstFrame, int Action);
    private sealed record TurnBanner(bool Friendly, int Round, long Start, long End);
    private readonly Dictionary<string, Explosion> explosions = [];
    private readonly List<Explosion> impactEffects = [];
    private sealed record BreakingTile(int[] Before, long End);
    private readonly Dictionary<(int X, int Y), BreakingTile> breakingTiles = [];

    private bool TileStillVisible(int x, int y, long now) =>
        breakingTiles.TryGetValue((x, y), out var tile) && tile.End > now;

    private int? DisplayMapTile(int x, int y, int layer) =>
        TileStillVisible(x, y, watch.ElapsedMilliseconds) ? breakingTiles[(x, y)].Before[layer] : null;
    private sealed record HealthChange(float Before, int After, long Start);
    private readonly Dictionary<string, List<HealthChange>> healthChanges = [];
    private const long HealthTransition = 6 * LegacyFloatMotion.TickMilliseconds;
    private readonly List<TurnBanner> banners = [];
    private sealed record LevelBanner(string Name, int X, int Y, int Before, int After, long Start, long End, bool NewSkill);
    private readonly List<LevelBanner> levelBanners = [];
    private readonly Queue<string> pendingAllocations = new();
    private sealed record PickupBanner(string Message, int ItemType, long Start, long End, string? ReloadWeapon = null);
    private readonly List<PickupBanner> pickupBanners = [];
    private readonly SolidBrush bannerBackdropBrush = new(Color.FromArgb(0x39, 0x59, 0x59));
    private readonly List<string> expiredExplosions = [];
    private Bitmap? cachedTurnBanner;
    private (bool Friendly, int Round, Size Viewport, float Scale) cachedTurnBannerKey;

    private void DrawLevelBanner(Graphics graphics, long now)
    {
        levelBanners.RemoveAll(entry => entry.End <= now);
        if (levelBanners.LastOrDefault(entry => entry.Start <= now) is not { } level) return;
        var font = CachedFont(13 * canvas.Zoom, FontStyle.Bold);
        string text = $"{battleArt.LevelTitle}  {level.Name}\n等级 {level.Before} → 等级 {level.After}" +
            (level.NewSkill ? "\n（获得新技能）" : "");
        var extent = TextRenderer.MeasureText(text, font, Size.Empty, TextFormatFlags.NoPadding);
        int margin = (int)Math.Round(8 * canvas.Zoom);
        var anchor = canvas.CellCenter(level.X, level.Y);
        int bottom = anchor.Y - (int)Math.Round(canvas.Map.TileSize * canvas.Zoom / 2) - (int)Math.Round(28 * canvas.Zoom);
        var bounds = new Rectangle(anchor.X - extent.Width / 2 - margin, bottom - extent.Height - margin * 2,
            extent.Width + margin * 2, extent.Height + margin * 2);
        graphics.FillRectangle(Brushes.Black, bounds);
        graphics.DrawRectangle(Pens.Goldenrod, bounds);
        TextRenderer.DrawText(graphics, text, font, bounds, Color.Yellow, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private long QueuePickup(BattleEvent reward, long start)
    {
        var item = reward.Kind == "pickup" ? content.Weapons[reward.Target] : null;
        long end = start + 1200;
        pickupBanners.Add(new(item?.Name ?? $"{reward.Value}{battleArt.MoneySuffix}", item?.Type ?? -1, start, end));
        return end;
    }

    private void DrawPickupBanner(Graphics graphics, long now)
    {
        pickupBanners.RemoveAll(entry => entry.End <= now);
        if (pickupBanners.FirstOrDefault(entry => entry.Start <= now) is not { } reward) return;
        float scale = canvas.Zoom;
        var font = CachedFont(13 * scale, FontStyle.Regular);
        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        string heading = reward.ReloadWeapon ?? battleArt.PickupTitle;
        var title = TextRenderer.MeasureText(graphics, heading, font, Size.Empty, flags);
        var message = TextRenderer.MeasureText(graphics, reward.Message, font, Size.Empty, flags);
        var icon = battleArt.ItemIcon(reward.ItemType);
        int Px(int pixels) => (int)Math.Round(pixels * scale);
        int iconWidth = icon == null ? 0 : Math.Max(1, Px(icon.Width));
        int iconHeight = icon == null ? 0 : Math.Max(1, Px(icon.Height));
        int space = icon == null ? 0 : iconWidth + Px(5);
        int rowHeight = Math.Max(message.Height, iconHeight);
        int width = Math.Max(title.Width, message.Width + space) + Px(16), height = title.Height + rowHeight + Px(12);
        var box = new Rectangle((canvas.Width - width) / 2, (canvas.Height - height) / 2, width, height);
        graphics.FillRectangle(bannerBackdropBrush, box);
        if (reward.ReloadWeapon != null) menuArt.DrawLabelFrame(graphics, box, scale, sides: false);
        else graphics.DrawRectangle(Pens.Black, box.X, box.Y, box.Width - 1, box.Height - 1);
        TextRenderer.DrawText(graphics, heading, font, new Point(box.X + (width - title.Width) / 2, box.Y + Px(4)), Color.Yellow, flags);
        int x = box.X + (width - message.Width - space) / 2, y = box.Y + title.Height + Px(7);
        if (icon != null) LegacyBattleArt.Draw(graphics, icon, new(x, y + (rowHeight - iconHeight) / 2, iconWidth, iconHeight));
        TextRenderer.DrawText(graphics, reward.Message, font, new Point(x + space, y + (rowHeight - message.Height) / 2), Color.Yellow, flags);
    }

    private void AnimateHealth(string unit, int before, int after, long start)
    {
        if (before == after) return;
        if (!healthChanges.TryGetValue(unit, out var changes)) healthChanges.Add(unit, changes = []);
        changes.RemoveAll(change => change.Start + HealthTransition <= watch.ElapsedMilliseconds);
        var previous = changes.LastOrDefault(change => change.Start <= start);
        changes.Add(new(previous == null ? before : HealthAt(previous, start), after, start));
    }

    private float DisplayHealth(TacticalUnit unit, long now)
    {
        if (!healthChanges.TryGetValue(unit.Id, out var changes) || changes.Count == 0) return StoryPose(unit).Hp;
        var active = changes.LastOrDefault(change => change.Start <= now);
        if (active == null) return changes[0].Before;
        return HealthAt(active, now);
    }

    private static float HealthAt(HealthChange change, long now)
    {
        float phase = Math.Clamp((float)(now - change.Start) / HealthTransition, 0, 1);
        return change.Before + (change.After - change.Before) * phase;
    }

    private long QueueImpact(int x, int y, long start, int action)
    {
        var sequence = sprites.Sprite("99").Actions.Single(sequence => sequence.Code == action);
        long end = start + sequence.Keys.Sum(frame => frame.Ticks) * (long)LegacyFloatMotion.TickMilliseconds;
        impactEffects.Add(new(x, y, start, end, false, action));
        return end;
    }

    private (long Impact, long End) QueueSkill(TacticalBattle simulation, BattleEvent cast, long start)
    {
        var caster = simulation.State.Units.First(unit => unit.Id == cast.Unit);
        var targets = cast.AbilityTargets is { Count: > 0 } ids
            ? ids.Select(id => simulation.State.Units.First(unit => unit.Id == id)).ToArray()
            : [caster];
        bool original = cast.Skill.StartsWith("original:skill:", StringComparison.Ordinal);
        bool repair = original && content.Skills[cast.Skill].Values[10] != 0;
        long impact = start, end = start;
        var blueprint = simulation.Blueprint(caster);
        // Main JAR x.a case 7 selects phase 4 (action 8) for repair on another unit.
        if (repair && targets.FirstOrDefault(unit => unit != caster) is { } targetUnit)
        {
            var target = targetUnit;
            int code = blueprint.Actions.GetValueOrDefault("repair", RepairAction);
            var action = sprites.Sprite(blueprint.Sprite, blueprint.AssetVersion).Actions.FirstOrDefault(a => a.Code == code);
            if (action != null)
            {
                int totalTicks = action.Keys.Sum(key => key.Ticks);
                int impactTicks = action.Metadata >= 0 && action.Metadata < action.Keys.Count - 1
                    ? action.Keys.Take(action.Metadata).Sum(key => key.Ticks) : totalTicks;
                impact = start + impactTicks * (long)LegacyFloatMotion.TickMilliseconds;
                end = start + totalTicks * (long)LegacyFloatMotion.TickMilliseconds;
                bool? left = target.X != caster.X ? target.X < caster.X : null;
                AddClip(caster.Id, new(code, start, end, Left: left));
                if (left.HasValue)
                    AddClip(target.Id, new(simulation.Blueprint(target).Actions.GetValueOrDefault("idle", 0), start, end, Loop: true, Left: !left.Value));
            }
        }
        foreach (var target in targets)
        {
            if (original) end = Math.Max(end, QueueImpact(target.X, target.Y, impact, SkillEffectAction));
            if (!repair) end = Math.Max(end, QueueFeedback(cast, target, impact, 0));
        }
        return (impact, end);
    }

    private void QueueDestruction(TacticalUnit unit, UnitBlueprint blueprint, long start) =>
        QueueExplosion(unit, start, ExplosionAction, blueprint.MachineId == 5);

    private void QueueExplosion(TacticalUnit unit, long start, int action, bool longFirstFrame = false, GridOffset? anchor = null)
    {
        var sequence = sprites.Sprite("99").Actions.Single(sequence => sequence.Code == action);
        // Original machine kind 5 overrides the first explosion frame's hold to three ticks.
        int ticks = sequence.Keys.Sum(frame => frame.Ticks) + (longFirstFrame ? 3 - sequence.Keys[0].Ticks : 0);
        long end = start + ticks * (long)LegacyFloatMotion.TickMilliseconds;
        explosions[unit.Id] = new(anchor?.X ?? unit.X, anchor?.Y ?? unit.Y, start, end, longFirstFrame, action);
    }

    private void DrawExplosions(Graphics graphics, long now)
    {
        float tile = canvas.Map.TileSize * canvas.Zoom;
        if (explosions.Count > 0)
        {
            expiredExplosions.Clear();
            foreach (var pair in explosions)
                if (pair.Value.End <= now) expiredExplosions.Add(pair.Key);
            foreach (var expired in expiredExplosions) explosions.Remove(expired);
        }
        impactEffects.RemoveAll(effect => effect.End <= now);
        foreach (var entry in impactEffects)
        {
            if (now < entry.Start || now >= entry.End) continue;
            long tick = (now - entry.Start) / LegacyFloatMotion.TickMilliseconds;
            if (entry.ExtendedFirstFrame) tick = Math.Max(0, tick - 2);
            sprites.Draw(graphics, "99", entry.Action, tick,
                canvas.Pan.X + (entry.X + .5f) * tile, canvas.Pan.Y + (entry.Y + 1) * tile,
                tile / 24, loop: false);
        }
        foreach (var entry in explosions.Values)
        {
            if (now < entry.Start || now >= entry.End) continue;
            long tick = (now - entry.Start) / LegacyFloatMotion.TickMilliseconds;
            if (entry.ExtendedFirstFrame) tick = Math.Max(0, tick - 2);
            sprites.Draw(graphics, "99", entry.Action, tick,
                canvas.Pan.X + (entry.X + .5f) * tile, canvas.Pan.Y + (entry.Y + 1) * tile,
                tile / 24, loop: false);
        }
    }

    private void DrawTurnBanner(Graphics graphics, long now)
    {
        banners.RemoveAll(banner => banner.End <= now);
        var banner = banners.LastOrDefault(entry => entry.Start <= now);
        if (banner != null) DrawTurnBanner(graphics, banner, canvas.ClientSize, canvas.Zoom);
    }

    private void DrawTurnBanner(Graphics graphics, TurnBanner banner, Size viewport, float scale)
    {
        if (viewport.Width <= 0 || viewport.Height <= 0) return;
        var key = (banner.Friendly, banner.Round, viewport, scale);
        if (cachedTurnBanner == null || cachedTurnBannerKey != key)
        {
            cachedTurnBanner?.Dispose();
            cachedTurnBanner = new Bitmap(viewport.Width, viewport.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            cachedTurnBannerKey = key;
            using var surface = Graphics.FromImage(cachedTurnBanner);
            RenderTurnBanner(surface, banner, viewport, scale);
        }
        graphics.DrawImageUnscaled(cachedTurnBanner, 0, 0);
    }

    private void RenderTurnBanner(Graphics graphics, TurnBanner banner, Size viewport, float scale)
    {
        int Px(int value) => Math.Max(1, (int)Math.Round(value * scale));
        string title = banner.Friendly ? battleArt.AllyTurn : battleArt.EnemyTurn;
        string subtitle = battleArt.RoundFormat.Replace("%U", banner.Round.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        var font = CachedFont(12 * scale, FontStyle.Regular);
        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
        int width = TextRenderer.MeasureText(graphics, title, font, Size.Empty, flags).Width + Px(30);
        if (banner.Friendly) width = Math.Max(width, TextRenderer.MeasureText(graphics, subtitle, font, Size.Empty, flags).Width + Px(12));
        int line = Px(15);
        int height = (banner.Friendly ? 2 * line : line) + Px(4);
        int left = (viewport.Width - width) / 2, top = (viewport.Height - height) / 2;
        Color fill = Color.FromArgb(unchecked((int)0xff000000) | (banner.Friendly ? 4875564 : 15433510));
        Color gloss = Color.FromArgb(unchecked((int)0xff000000) | (banner.Friendly ? 8233812 : 13520642));
        using var brush = new SolidBrush(fill);
        graphics.FillRectangle(brush, left, top, width, height);
        int lines = (int)(height / scale / 4), borderWidth = Px(1);
        for (int i = 0; i < lines; i++)
        {
            int Mix(int a, int b) => a + (b - a) * i / lines;
            using var stripe = new SolidBrush(Color.FromArgb(Mix(gloss.R, fill.R), Mix(gloss.G, fill.G), Mix(gloss.B, fill.B)));
            int start = (int)Math.Round(i * scale);
            graphics.FillRectangle(stripe, left, top + start, width, Px(i + 1) - start);
        }
        using var border = new Pen(Color.Black, borderWidth);
        graphics.DrawRectangle(border, left, top, width - borderWidth, height - borderWidth);
        var startCorner = battleArt.TurnCornerStart;
        var endCorner = battleArt.TurnCornerEnd;
        LegacyBattleArt.Draw(graphics, startCorner, new(left, top + borderWidth - Px(startCorner.Height), Px(startCorner.Width), Px(startCorner.Height)));
        LegacyBattleArt.Draw(graphics, endCorner, new(left + width - Px(endCorner.Width), top + height - borderWidth, Px(endCorner.Width), Px(endCorner.Height)));
        TextFormatFlags centered = flags | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
        TextRenderer.DrawText(graphics, title, font, new Rectangle(left, top + Px(2), width, line), Color.White, centered);
        if (banner.Friendly) TextRenderer.DrawText(graphics, subtitle, font, new Rectangle(left, top + Px(2) + line, width, line), Color.White, centered);
    }

    private async Task AdvanceCompletedTurn()
    {
        if (client != null || !battle.CanAutoAdvance || watch.ElapsedMilliseconds < animationTail) return;
        if (room != null)
        {
            var reply = room.AdvanceCompletedTurn(battle.State.Revision);
            if (reply != null) AcceptSnapshot(reply);
        }
        else await Send(battle.Command("end-turn"), fromAi: true);
    }

    private void EffectsSmoke(string output)
    {
        void Assert(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        void Capture(string name)
        {
            using var frame = new Bitmap(canvas.Width, canvas.Height);
            canvas.DrawToBitmap(frame, canvas.ClientRectangle);
            var mapCenter = canvas.CellCenter(canvas.Map.Width / 2, canvas.Map.Height / 2);
            // Include both the units and the centered phase banner in the screenshot.
            var bounds = Rectangle.Intersect(canvas.ClientRectangle, new Rectangle(mapCenter.X - 350, mapCenter.Y - 300, 680, 550));
            using var crop = frame.Clone(bounds, frame.PixelFormat);
            crop.Save(Path.Combine(output, name));
        }
        battle = TacticalBattle.Create(content, "terrainlab:bridge", 1);
        ResetInteraction(); selected = null; UpdateState(); canvas.Fit(); canvas.SetScale(2);
        var actor = battle.State.Units[0]; var target = battle.State.Units[2];
        var reloadBattle = new TacticalBattle(content, battle.State);
        var reloader = reloadBattle.State.Units[0];
        int reloadSlot = reloader.Weapons.FindIndex(w => content.Weapons[w.Definition].Combat is { } combat && combat[6] > 0);
        reloader.Weapons[reloadSlot].Ammo = 0;
        Assert(ApplyAnimated(reloadBattle, reloadBattle.Command("reload", reloader.Id, weapon: reloadSlot)).Accepted &&
            pickupBanners.LastOrDefault() is { ReloadWeapon: not null, Message: "装弹完毕" } notice &&
            notice.End - notice.Start == 1200, "缺少原版限时装弹提示");
        Size RenderReload(int scale)
        {
            canvas.SetScale(scale);
            using var frame = new Bitmap(canvas.Width, canvas.Height);
            using (var graphics = Graphics.FromImage(frame)) DrawPickupBanner(graphics, pickupBanners[^1].Start);
            int cx = frame.Width / 2, cy = frame.Height / 2;
            int left = cx, top = cy;
            while (left > 0 && frame.GetPixel(left - 1, cy).A > 0) left--;
            while (top > 0 && frame.GetPixel(cx, top - 1).A > 0) top--;
            if (scale == 2)
            {
                using var crop = frame.Clone(new Rectangle(cx - 170, cy - 70, 340, 140), frame.PixelFormat);
                crop.Save(Path.Combine(output, "reload-notice.png"));
            }
            return new(cx - left, cy - top);
        }
        var small = RenderReload(2);
        var large = RenderReload(4);
        Assert(small.Width > 0 && small.Height > 0 && Math.Abs(large.Width - 2 * small.Width) <= 5 &&
            Math.Abs(large.Height - 2 * small.Height) <= 5, "装弹提示没有随画面倍率从 2 倍放大至 4 倍");
        canvas.SetScale(2);
        pickupBanners.Clear();
        Assert(reloadBattle.Apply(reloadBattle.Command("end-turn")).Accepted, "无法切换至敌方检查装弹");
        var enemyLoader = reloadBattle.State.Units.First(u => u.Team == reloadBattle.State.Team);
        enemyLoader.Weapons[reloadSlot].Ammo = 0;
        Assert(ApplyAnimated(reloadBattle, reloadBattle.Command("reload", enemyLoader.Id, weapon: reloadSlot)).Accepted &&
            enemyLoader.Weapons[reloadSlot].Ammo > 0 && pickupBanners.Count == 0, "敌方装弹应正常补充弹药且不显示提示");
        animationTail = 0;
        var item = actor.Weapons.FindIndex(slot => slot.Definition == "original:weapon:60");
        Assert(ApplyAnimated(battle, battle.Command("item", actor.Id, target.X, target.Y, weapon: item)).Accepted, "Destruction smoke failed to use the item");
        Assert(target.Hp == 0 && explosions.Count == 1 && explosions.ContainsKey(target.Id), "The lethal effect did not enqueue one explosion");
        Assert(battle.CanAutoAdvance && battle.State.Team == 0, "The final actor did not complete its turn");
        long beforeRevision = battle.State.Revision;
        AdvanceCompletedTurn().GetAwaiter().GetResult();
        Assert(battle.State.Revision == beforeRevision, "Turn advanced during the explosion");
        var explosion = explosions[target.Id];
        long display = watch.ElapsedMilliseconds - 130;
        explosions[target.Id] = explosion with { Start = display, End = display + explosion.End - explosion.Start };
        Capture("destruction-explosion.png");
        animationTail = 0; explosions.Clear(); feedback.Clear(); actions.Clear();
        AdvanceCompletedTurn().GetAwaiter().GetResult();
        Assert(battle.State.Revision == beforeRevision + 1 && battle.State.Team == 1 && banners is [{ Friendly: false }], "Auto advance or enemy banner missing");
        Capture("enemy-turn-banner.png");
        animationTail = 0; banners.Clear();
        Assert(ApplyAnimated(battle, battle.Command("end-turn")).Accepted && banners is [{ Friendly: true, Round: 2 }], "Friendly banner or round number missing");
        Capture("ally-turn-banner.png");
        using (var preview = new Bitmap(650, 260))
        {
            using var graphics = Graphics.FromImage(preview);
            var banner = banners[0];
            foreach (bool friendly in new[] { true, false })
            {
                int y = friendly ? 0 : 130;
                int MeasureHeight(float scale, int x)
                {
                    graphics.TranslateTransform(x, y);
                    using (var frame = new Bitmap(320, 130))
                    {
                        using (var surface = Graphics.FromImage(frame)) DrawTurnBanner(surface, banner with { Friendly = friendly }, frame.Size, scale);
                        graphics.DrawImageUnscaled(frame, 0, 0);
                    }
                    graphics.ResetTransform();
                    return Enumerable.Range(y, 130).Count(row => preview.GetPixel(x + 160, row).A > 0);
                }
                int normal = MeasureHeight(1, 0);
                Assert(normal > 0 && MeasureHeight(2, 325) >= 2 * normal - 1, "Turn banner frame did not grow with DPI");
            }
            preview.Save(Path.Combine(output, "turn-banner-dpi.png"));
        }
        actions.Clear(); motions.Clear(); explosions.Clear(); banners.Clear(); feedback.Clear(); animationTail = 0;
        File.WriteAllText(Path.Combine(output, "effects-smoke.txt"), "PASS: one explosion on destruction, auto advance waits for animation, skips eliminated team, original friendly/enemy banners and round number.");
    }
}

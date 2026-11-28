using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class StartMenu
{
    // p.java stores the ten mission positions after the five facility buttons.
    private static readonly Point[] OriginalMissionPositions =
        [new(120, 65), new(80, 120), new(146, 42), new(111, 40), new(190, 70),
         new(43, 97), new(130, 90), new(43, 64), new(43, 39), new(37, 29)];

    private async Task<TacticalBattle?> LaunchSortie(ContentRegistry content, CampaignSave save, string id,
        bool practice = false, bool replay = false)
    {
        var scene = content.Scenarios[id];
        var mode = practice ? BattleMode.Practice : BattleMode.Campaign;
        var history = replay || save.Stage >= content.Campaigns[save.Campaign].Stages.Count ? new List<DialogueLine>() : storyHistory;
        if (!await ShowBeforeSortie(content, scene, mode, replay, history)) return null;
        var host = page;
        if (!host.Enabled) return null;
        using var loading = CreateSortieLoadingScreen(content, scene, practice);
        host.Enabled = false;
        host.Hide();
        Controls.Add(loading);
        loading.BringToFront();
        var elapsed = Stopwatch.StartNew();
        try
        {
            loading.Report(10);
            if (!practice && !loading.HasMap)
            {
                var preview = await Task.Run(() => DrawSortiePreview(content, scene));
                if (IsDisposed || Disposing) { preview.Map.Dispose(); return null; }
                loading.SetMap(preview.Map, preview.Position);
            }
            loading.Report(35);
            uint seed = BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4));
            var prepared = await Task.Run(() => TacticalBattle.Create(content, id, seed,
                mode, save.Roster, save.Warehouse.Count,
                practice || replay ? null : save.TemporaryProfiles, fixedCampaignRoster: replay));
            if (IsDisposed || Disposing) return null;

            loading.Report(92);
            await Task.Delay(Math.Max(120, 850 - (int)elapsed.ElapsedMilliseconds));
            if (IsDisposed || Disposing) return null;
            loading.Report(100);
            await Task.Delay(180);
            if (IsDisposed || Disposing) return null;
            using var game = new TacticalForm(project, scenarioId: id, aiDifficulty: preferences.Difficulty,
                initialZoom: preferences.Zoom, campaign: save, practice: practice, history: history, replay: replay, preparedBattle: prepared);
            game.ShowDialog(this);
            return game.CompletedBattle;
        }
        finally
        {
            if (!host.IsDisposed)
            {
                host.Enabled = true;
                host.Show();
            }
        }
    }

    private SortieLoadingScreen CreateSortieLoadingScreen(ContentRegistry content, ScenarioDefinition scene, bool practice)
    {
        var loading = new SortieLoadingScreen(menuArt, content, scene.CampaignName ?? scene.Name, practice);
        if (practice) return loading;
        int mission = content.Campaigns["original:campaign"].Stages.IndexOf(scene.Id);
        if (mission >= 0 && mission < OriginalMissionPositions.Length)
        {
            // world0 belongs to the base facilities. All ten mission coordinates are on world1.
            loading.SetMap(new Bitmap(content.ResolveAsset("primary", "world1.png")), OriginalMissionPositions[mission]);
        }
        return loading;
    }

    private static (Bitmap Map, Point Position) DrawSortiePreview(ContentRegistry content, ScenarioDefinition scene)
    {
        var map = content.Maps[scene.Map];
        int step = Math.Clamp(560 / Math.Max(map.Width, map.Height), 2, map.TileSize);
        var preview = new Bitmap(map.Width * step, map.Height * step);
        try
        {
            using var tiles = new TileLibrary(content.ContentDirectory, content);
            using var graphics = Graphics.FromImage(preview);
            graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                    for (int layer = 0; layer < 3; layer++)
                        tiles.Draw(graphics, map, map.Layers[layer][map.Index(x, y)], new(x * step, y * step, step, step), layer);
            var origin = scene.PracticeOrigin ?? scene.Spawns.Where(spawn => spawn.Team == 0)
                .Select(spawn => new GridOffset(spawn.X, spawn.Y)).FirstOrDefault() ?? new(map.Width / 2, map.Height / 2);
            return (preview, new(origin.X * step + step / 2, origin.Y * step + step / 2));
        }
        catch
        {
            preview.Dispose();
            throw;
        }
    }
}

internal sealed class SortieLoadingScreen : Control
{
    private readonly LegacyMenuArt art;
    private readonly string title;
    private readonly bool practice;
    private readonly Bitmap strip, indicator;
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 80 };
    private Bitmap? map;
    private Point position;
    private int target, progress, frame;

    public bool HasMap => map != null;

    public SortieLoadingScreen(LegacyMenuArt art, ContentRegistry content, string title, bool practice)
    {
        this.art = art;
        this.title = title;
        this.practice = practice;
        strip = new(content.ResolveAsset("primary", "loading0.png"));
        indicator = new(content.ResolveAsset("primary", "loading1.png"));
        Dock = DockStyle.Fill;
        DoubleBuffered = true;
        ResizeRedraw = true;
        timer.Tick += (_, _) =>
        {
            frame = (frame + 1) % 3;
            progress = Math.Min(target, progress + 10);
            Invalidate();
        };
        timer.Start();
    }

    public void SetMap(Bitmap preview, Point marker)
    {
        map?.Dispose();
        map = preview;
        position = marker;
        Invalidate();
    }

    public void Report(int value)
    {
        target = value;
        if (value == 100)
        {
            progress = 100;
            timer.Stop();
        }
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs e) =>
        art.DrawGround(e.Graphics, ClientRectangle, Math.Max(1, DeviceDpi / 96));

    protected override void OnPaint(PaintEventArgs e)
    {
        var graphics = e.Graphics;
        int scale = Math.Max(1, DeviceDpi / 96);
        if (practice)
        {
            if (progress >= 100)
            {
                var bandBounds = new Rectangle(0, (Height - Font.Height * 2) / 2, Width, Font.Height * 2);
                art.DrawMissionBanner(graphics, bandBounds, scale);
                TextRenderer.DrawText(graphics, title, Font, bandBounds, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
            else
            {
                int y = Height - 6 * scale, length = Width * progress / 100;
                using var shadow = new SolidBrush(Color.FromArgb(279556 | unchecked((int)0xff000000)));
                using var center = new SolidBrush(Color.FromArgb(1278995 | unchecked((int)0xff000000)));
                using var light = new SolidBrush(Color.FromArgb(14213848 | unchecked((int)0xff000000)));
                graphics.FillRectangle(shadow, 0, y, length, 5 * scale);
                graphics.FillRectangle(center, 0, y + scale, length, 3 * scale);
                graphics.FillRectangle(light, 0, y + 2 * scale, length, scale);
                TextRenderer.DrawText(graphics, $"{progress}.", Font, new Rectangle(0, y - Font.Height, Width, Font.Height),
                    Color.Black, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
            }
            return;
        }
        int gap = 8 * scale;
        int band = Font.Height + gap;
        int artHeight = Math.Max(1, ClientSize.Height - band * 2 - gap * 3 - (indicator.Height + strip.Height + 2) * scale);
        var area = new Rectangle(gap, band + gap, Math.Max(1, ClientSize.Width - 2 * gap), artHeight);
        var caption = new Rectangle(0, 0, ClientSize.Width, band);
        art.DrawMissionBanner(graphics, caption, scale);
        TextRenderer.DrawText(graphics, title, Font, caption, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        if (map != null)
        {
            float factor = Math.Min((float)area.Width / map.Width, (float)area.Height / map.Height);
            if (factor >= 1f) factor = MathF.Floor(factor);
            int w = Math.Max(1, (int)Math.Round(map.Width * factor)), h = Math.Max(1, (int)Math.Round(map.Height * factor));
            var bounds = new Rectangle(area.X + (area.Width - w) / 2, area.Y + (area.Height - h) / 2, w, h);
            LegacyBattleArt.Draw(graphics, map, bounds);
            int x = bounds.X + (int)Math.Round(position.X * factor);
            int y = bounds.Y + (int)Math.Round(position.Y * factor);
            graphics.DrawLine(Pens.Lime, bounds.Left, y, bounds.Right - 1, y);
            graphics.DrawLine(Pens.Lime, x, bounds.Top, x, bounds.Bottom - 1);
            int radius = Math.Max(3, (int)Math.Round(5 * factor));
            using var pulse = new SolidBrush(frame == 1 ? Color.FromArgb(255, 84, 0) : Color.FromArgb(179, 34, 34));
            graphics.FillEllipse(pulse, x - radius, y - radius, radius * 2, radius * 2);
        }
        int top = area.Bottom + gap;
        int side = indicator.Height;
        LegacyBattleArt.Draw(graphics, indicator, new((Width - side * scale) / 2, top, side * scale, side * scale),
            new(frame * side, 0, side, side));
        int barX = (Width - strip.Width * scale) / 2;
        int barY = top + side * scale + 2 * scale;
        LegacyBattleArt.Draw(graphics, strip, new(barX, barY, strip.Width * scale, strip.Height * scale));
        using var fill = new SolidBrush(Color.FromArgb(0xBD, 0xE5, 0x5E));
        graphics.FillRectangle(fill, barX + 2 * scale, barY + 14 * scale, (strip.Width - 4) * scale * progress / 100, 5 * scale);
        TextRenderer.DrawText(graphics, progress + "%", Font, new Rectangle(0, barY + strip.Height * scale, Width, band),
            Color.FromArgb(0xF7, 0x94, 0x1D), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            timer.Dispose();
            map?.Dispose();
            strip.Dispose();
            indicator.Dispose();
        }
        base.Dispose(disposing);
    }
}

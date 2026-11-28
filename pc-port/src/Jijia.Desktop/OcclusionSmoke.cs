using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class TacticalForm
{
    private void OcclusionSmoke(string output)
    {
        void Assert(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        var map = content.Maps[content.Scenarios["original:m0"].Map].Clone();
        const int canopyX = 6, canopyY = 3, decorationX = 4, decorationY = 0;
        int canopy = map.Layers[1][map.Index(canopyX, canopyY)];
        int decoration = map.Layers[1][map.Index(decorationX, decorationY)];
        Assert(map.Terrain.Tiles.Single(tile => tile.Id == canopy).Attribute != 0, "The building tile must be foreground");
        Assert(map.Terrain.Tiles.Single(tile => tile.Id == decoration).Attribute == 0, "The control tile must be ordinary decoration");

        using var source = new Bitmap(Path.Combine(project, "content", "tiles", canopy + ".png"));
        foreach (int scale in new[] { 2, 4 })
        {
            int side = map.Width * map.TileSize * scale + 48;
            using var probe = new MapCanvas(map, tiles) { Size = new Size(side, side), ShowBlocked = false, Grid = false };
            probe.Fit();
            probe.SetScale(scale);
            int tileSize = map.TileSize * scale;
            Point Origin(int x, int y) => new((int)Math.Round(probe.Pan.X + x * tileSize), (int)Math.Round(probe.Pan.Y + y * tileSize));
            var roofOrigin = Origin(canopyX, canopyY);
            var decorOrigin = Origin(decorationX, decorationY);
            var roofCenter = probe.CellCenter(canopyX, canopyY);
            probe.DrawWorldUnits += graphics =>
            {
                graphics.FillRectangle(Brushes.Magenta, roofOrigin.X, roofOrigin.Y, tileSize, tileSize);
                graphics.FillRectangle(Brushes.Magenta, decorOrigin.X, decorOrigin.Y, tileSize, tileSize);
            };
            probe.DrawAboveForeground += graphics => graphics.FillRectangle(Brushes.Cyan, roofCenter.X, roofCenter.Y, scale, scale);
            using var rendered = new Bitmap(probe.Width, probe.Height);
            probe.DrawToBitmap(rendered, probe.ClientRectangle);
            int transparent = 0, covered = 0;
            for (int y = 0; y < tileSize; y++) for (int x = 0; x < tileSize; x++)
            {
                if (x >= tileSize / 2 && x < tileSize / 2 + scale && y >= tileSize / 2 && y < tileSize / 2 + scale) continue;
                var pixel = source.GetPixel(x / scale, y / scale);
                if (pixel.A == 0) { pixel = Color.Magenta; transparent++; }
                else if (pixel.A == 255) covered++;
                else continue;
                Assert(rendered.GetPixel(roofOrigin.X + x, roofOrigin.Y + y).ToArgb() == pixel.ToArgb(), "Foreground pixel and unit alpha order differ");
            }
            Assert(transparent > 0 && covered > 0, "The fixture must exercise both transparent and opaque pixels");
            Assert(rendered.GetPixel(roofCenter.X, roofCenter.Y).ToArgb() == Color.Cyan.ToArgb(), "Above-foreground overlay was covered");
            Assert(rendered.GetPixel(decorOrigin.X + scale, decorOrigin.Y + scale).ToArgb() == Color.Magenta.ToArgb(), "Regular decoration covered the unit");
        }

        battle = TacticalBattle.Create(content, "original:m0");
        var unit = battle.State.Units[0];
        unit.X = canopyX - 1; unit.Y = canopyY;
        Assert(battle.Apply(battle.Command("move", unit.Id, canopyX, canopyY)).Accepted, "Original building tile should be walkable");
        selected = unit.Id;
        UpdateState(); canvas.Fit(); canvas.SetScale(2);
        using var frame = new Bitmap(canvas.Width, canvas.Height);
        canvas.DrawToBitmap(frame, canvas.ClientRectangle);
        var center = canvas.CellCenter(canopyX, canopyY);
        var bounds = Rectangle.Intersect(canvas.ClientRectangle, new Rectangle(center.X - 167, center.Y - 122, 334, 244));
        using var detail = frame.Clone(bounds, frame.PixelFormat);
        detail.Save(Path.Combine(output, "terrain-occlusion.png"));
        selected = null;
        File.WriteAllText(Path.Combine(output, "occlusion-smoke.txt"), "PASS: original m0 walkable canopy; opaque pixels hide units at 2x and 4x; transparent pixels expose units; ordinary decoration stays below units; cursor/feedback pass stays above.");
    }
}

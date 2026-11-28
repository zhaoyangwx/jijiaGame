using System.Drawing.Drawing2D;
using System.ComponentModel;
using Jijia.Core;

namespace Jijia.Desktop;

public sealed class MapCanvas : Control
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public MapDocument Map { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public Battle? Battle { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public Unit? Selected { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public bool Grid { get; set; }
    internal bool DisplaysGrid => Grid && Battle == null;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] internal bool InterpolateDragCells { get; init; }
    internal bool[] LayerVisibility { get; } = [true, true, true];
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public bool Information { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public bool ShowBlocked { get; set; } = true;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public int MovementTypeForPreview { get; set; } = 1;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public bool DragActions { get; set; } = true;
    public event Action<Graphics>? DrawWorldUnits;
    public event Action<Graphics>? DrawAboveForeground;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public float Zoom { get; private set; } = 1.5f;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public PointF Pan { get; private set; } = new(24, 24);
    public event Action<int, int, MouseButtons>? CellAction;
    public event Action? StrokeStart;
    public event Action? StrokeEnd;
    public event Action<int, int>? Hover;
    internal Func<bool>? InputPaused;
    internal Action? AdvanceMessage;
    internal Action<int>? ZoomInterface;
    internal event Action? ZoomChanged;
    internal Func<int, int, int, int?>? DisplayTile;
    private readonly TileLibrary tiles;
    private bool dragging, painting, advanceOnRelease;
    private Point last, lastCell = new(-1, -1);
    private Size previousViewport;
    public MapCanvas(MapDocument map, TileLibrary library)
    {
        Map = map; tiles = library; DoubleBuffered = true; BackColor = Color.FromArgb(20, 27, 34); Dock = DockStyle.Fill;
        SetStyle(ControlStyles.ResizeRedraw, true);
    }
    public void Fit()
    {
        float old = Zoom;
        Zoom = Math.Clamp(Math.Min((Width - 48f) / (Map.Width * Map.TileSize), (Height - 48f) / (Map.Height * Map.TileSize)), .25f, 3f);
        Pan = new((Width - Map.Width * Map.TileSize * Zoom) / 2, (Height - Map.Height * Map.TileSize * Zoom) / 2);
        if (Zoom != old) ZoomChanged?.Invoke();
        Invalidate();
    }
    protected override void OnSizeChanged(EventArgs e)
    {
        var next = ClientSize;
        if (next.Width > 0 && next.Height > 0)
        {
            if (previousViewport.Width > 0 && previousViewport.Height > 0)
                Pan = new(Pan.X + (next.Width - previousViewport.Width) / 2f,
                    Pan.Y + (next.Height - previousViewport.Height) / 2f);
            previousViewport = next;
        }
        base.OnSizeChanged(e);
    }
    public void SetScale(int scale)
    {
        if (scale is not (1 or 2 or 4)) throw new ArgumentOutOfRangeException(nameof(scale));
        SetZoom(scale, new Point(Width / 2, Height / 2));
    }
    private void SetZoom(float zoom, Point anchor)
    {
        float old = Zoom; Zoom = zoom;
        Pan = new(anchor.X - (anchor.X - Pan.X) * Zoom / old, anchor.Y - (anchor.Y - Pan.Y) * Zoom / old);
        // Integer zoom uses integer pixel origins as well as integer tile sizes.
        if (Zoom >= 1) Pan = new((float)Math.Round(Pan.X), (float)Math.Round(Pan.Y));
        if (Zoom != old) ZoomChanged?.Invoke();
        Invalidate();
    }
    public Point Cell(Point p) => new((int)Math.Floor((p.X - Pan.X) / (Map.TileSize * Zoom)), (int)Math.Floor((p.Y - Pan.Y) / (Map.TileSize * Zoom)));
    public Point CellCenter(int x, int y) => new((int)(Pan.X + (x + .5f) * Map.TileSize * Zoom), (int)(Pan.Y + (y + .5f) * Map.TileSize * Zoom));

    internal void CenterOn(float x, float y)
    {
        float size = Map.TileSize * Zoom;
        float Axis(float cell, int count, int viewport)
        {
            float limit = viewport - count * size;
            return limit >= 0 ? limit / 2 : Math.Clamp(viewport / 2f - (cell + .5f) * size, limit, 0);
        }
        Pan = new(Axis(x, Map.Width, Width), Axis(y, Map.Height, Height));
        Invalidate();
    }
    
    internal void EnsureCellVisible(Point cell)
    {
        float size = Map.TileSize * Zoom;
        float KeepVisible(float origin, int offset, int viewport)
        {
            float near = origin + offset * size;
            if (size > viewport) return origin + viewport / 2f - (near + size / 2f);
            if (near < 0) return origin - near;
            if (near + size > viewport) return origin + viewport - near - size;
            return origin;
        }
        var next = new PointF(KeepVisible(Pan.X, cell.X, ClientSize.Width), KeepVisible(Pan.Y, cell.Y, ClientSize.Height));
        if (next == Pan) return;
        Pan = next;
        Invalidate();
    }
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        if (ZoomInterface != null && (ModifierKeys & Keys.Control) != 0)
        {
            if (e is HandledMouseEventArgs handled) handled.Handled = true;
            ZoomInterface(e.Delta);
            return;
        }
        if (InputPaused?.Invoke() == true) return;
        base.OnMouseWheel(e);
        StepZoom(e.Delta > 0, e.Location);
        if (InterpolateDragCells && painting) last = e.Location;
    }
    internal void StepZoom(bool increase, Point anchor)
    {
        float[] steps = [.25f, .5f, 1, 2, 4];
        float next = increase ? steps.FirstOrDefault(v => v > Zoom + .001f, 4) : steps.LastOrDefault(v => v < Zoom - .001f, .25f);
        SetZoom(next, anchor);
    }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (InputPaused?.Invoke() == true)
        {
            advanceOnRelease = e.Button == MouseButtons.Left;
            if (advanceOnRelease) Capture = true;
            return;
        }
        base.OnMouseDown(e); Focus(); Capture = true; last = e.Location;
        if (e.Button == MouseButtons.Middle) { dragging = true; return; }
        painting = true; lastCell = new(-1, -1); StrokeStart?.Invoke(); Act(e);
    }
    private void Act(MouseEventArgs e) => ActCell(Cell(e.Location), e.Button);

    private void ActCell(Point cell, MouseButtons button)
    {
        if (cell == lastCell || !Map.Contains(cell.X, cell.Y)) return;
        lastCell = cell;
        CellAction?.Invoke(cell.X, cell.Y, button);
    }

    private void PaintSegment(MouseEventArgs e)
    {
        foreach (var cell in CellsCrossed(last, e.Location))
            ActCell(cell, e.Button);
        last = e.Location;
    }

    private IEnumerable<Point> CellsCrossed(Point start, Point end)
    {
        var cell = Cell(start);
        var destination = Cell(end);
        yield return cell;

        double size = Map.TileSize * Zoom;
        int dx = end.X - start.X, dy = end.Y - start.Y;
        int stepX = Math.Sign(dx), stepY = Math.Sign(dy);
        // Visit tile boundaries in the order the actual mouse segment crosses them.
        while (cell != destination)
        {
            double x = cell.X == destination.X ? double.PositiveInfinity
                : (Pan.X + (cell.X + (stepX > 0 ? 1 : 0)) * size - start.X) / dx;
            double y = cell.Y == destination.Y ? double.PositiveInfinity
                : (Pan.Y + (cell.Y + (stepY > 0 ? 1 : 0)) * size - start.Y) / dy;
            if (x <= y) cell.X += stepX;
            if (y <= x) cell.Y += stepY;
            yield return cell;
        }
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (InputPaused?.Invoke() == true) return;
        if (dragging) { Pan = new(Pan.X + e.X - last.X, Pan.Y + e.Y - last.Y); last = e.Location; Invalidate(); return; }
        var c = Cell(e.Location); Hover?.Invoke(c.X, c.Y);
        if (painting && Battle == null && DragActions)
        {
            if (InterpolateDragCells) PaintSegment(e);
            else Act(e);
        }
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (advanceOnRelease && e.Button == MouseButtons.Left)
        {
            advanceOnRelease = false;
            Capture = false;
            if (ClientRectangle.Contains(e.Location) && InputPaused?.Invoke() == true) AdvanceMessage?.Invoke();
            return;
        }
        if (InterpolateDragCells && painting && DragActions && Battle == null && InputPaused?.Invoke() != true)
            PaintSegment(e);
        base.OnMouseUp(e); dragging = false; if (painting) StrokeEnd?.Invoke(); painting = false; Capture = false;
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!InterpolateDragCells || Capture) return;
        dragging = false;
        if (painting) StrokeEnd?.Invoke();
        painting = false;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); var g = e.Graphics; g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
        float size = Map.TileSize * Zoom;
        int x0 = Math.Max(0, (int)Math.Floor(-Pan.X / size)), y0 = Math.Max(0, (int)Math.Floor(-Pan.Y / size));
        int x1 = Math.Min(Map.Width, (int)Math.Ceiling((Width - Pan.X) / size)), y1 = Math.Min(Map.Height, (int)Math.Ceiling((Height - Pan.Y) / size));
        Rectangle TileBounds(int x, int y)
        {
            int left = (int)Math.Round(Pan.X + x * size), top = (int)Math.Round(Pan.Y + y * size);
            return Rectangle.FromLTRB(left, top, (int)Math.Round(Pan.X + (x + 1) * size), (int)Math.Round(Pan.Y + (y + 1) * size));
        }
        var reachable = Battle != null && Selected != null ? Battle.Reachable(Selected) : new Dictionary<int, int>();
        using var line = new Pen(Color.FromArgb(55, 210, 225, 230));
        using var blocked = new SolidBrush(Color.FromArgb(110, 245, 72, 72));
        using var move = new SolidBrush(Color.FromArgb(85, 70, 200, 250));
        using var terrainFont = Information && Battle == null ? new Font(Font.FontFamily, Math.Clamp(size / 4, 8, 18), GraphicsUnit.Pixel) : null;
        using var terrainBacking = new SolidBrush(Color.FromArgb(184, 16, 26, 35));
        for (int y = y0; y < y1; y++) for (int x = x0; x < x1; x++)
        {
            int i = Map.Index(x, y);
            var r = TileBounds(x, y);
            for (int l = 0; l < 3; l++)
                if (Battle != null || LayerVisibility[l]) tiles.Draw(g, Map, DisplayTile?.Invoke(x, y, l) ?? Map.Layers[l][i], r, l);
            if (ShowBlocked && Map.Terrain.Cost(Map, x, y, Selected?.MovementType ?? MovementTypeForPreview) >= 99) { g.FillRectangle(blocked, r); g.DrawLine(Pens.IndianRed, r.Left, r.Top, r.Right, r.Bottom); }
            if (reachable.ContainsKey(i)) g.FillRectangle(move, r);
            if (DisplaysGrid) g.DrawRectangle(line, r);
            if (terrainFont != null && r.Width >= 12 && r.Height >= 12)
            {
                g.FillRectangle(terrainBacking, r);
                string text = Map.Blocked[i] ? "阻挡" : Map.Terrain.At(Map, x, y)?.Name ?? "未配置";
                TextRenderer.DrawText(g, text, terrainFont, r, Color.White, TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
        }
        DrawWorldUnits?.Invoke(g);
        if (Battle != null)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (var u in Battle.Units.Where(u => u.Hp > 0))
            {
                var r = new RectangleF(Pan.X + u.X * size + size * .12f, Pan.Y + u.Y * size + size * .12f, size * .76f, size * .76f);
                using var brush = new SolidBrush(u.Team == 0 ? Color.FromArgb(35, 153, 230) : Color.FromArgb(230, 85, 75));
                g.FillEllipse(brush, r); using var outline = new Pen(u == Selected ? Color.Gold : Color.White, u == Selected ? 3 : 1);
                g.DrawEllipse(outline, r); g.DrawLine(outline, r.X + r.Width / 2, r.Y + 4, r.X + r.Width / 2, r.Bottom - 4);
                g.FillRectangle(Brushes.Black, r.X, r.Bottom + 1, r.Width, 4); g.FillRectangle(Brushes.LimeGreen, r.X, r.Bottom + 1, r.Width * u.Hp / u.MaxHp, 4);
            }
        }
        // The original background pass includes layer 2. It then replays only the flagged
        // layer-2 pixels over units. The same tile alpha controls which parts remain visible.
        if (Map.Atlas == "original" && (DrawWorldUnits != null || Battle != null))
        {
            var foreground = Map.Terrain.Tiles.Where(tile => tile.Attribute != 0).Select(tile => tile.Id).ToHashSet();
            g.SmoothingMode = SmoothingMode.None;
            for (int y = y0; y < y1; y++) for (int x = x0; x < x1; x++)
            {
                int tile = DisplayTile?.Invoke(x, y, 1) ?? Map.Layers[1][Map.Index(x, y)];
                if (foreground.Contains(tile)) tiles.Draw(g, Map, tile, TileBounds(x, y), 1);
            }
        }
        DrawAboveForeground?.Invoke(g);
    }
}

public sealed class TilePalette : Control
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public MapDocument Map { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public int Layer { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public int Selected { get; set; } = 4;
    public event Action<int>? Chosen;
    private readonly TileLibrary tiles;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] internal bool ObjectsOnly { get; set; }
    private int[] entries = [];
    public TilePalette(MapDocument map, TileLibrary library)
    {
        Map = map; tiles = library; Width = 256; Height = 1024; DoubleBuffered = true;
    }
    public void RefreshSize()
    {
        entries = ObjectsOnly && Map.Atlas == "original"
            ? Map.Terrain.Tiles.Where(tile => tile.Destroyed is [1 or 2, ..] && tile.Surface == 1).Select(tile => tile.Id).ToArray()
            : Enumerable.Range(0, tiles.Count(Map.Atlas, Layer == 3)).ToArray();
        Height = ((entries.Length + 7) / 8) * 32;
        if (entries.Length > 0 && !entries.Contains(Selected)) SelectTile(entries[0]);
        Invalidate();
    }
    internal void SelectTile(int id)
    {
        Selected = id;
        Chosen?.Invoke(id);
        Invalidate();
    }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e); int i = e.Y / 32 * 8 + e.X / 32;
        if (i >= entries.Length) return;
        SelectTile(entries[i]);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); e.Graphics.Clear(Color.FromArgb(40, 49, 57)); e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        int count = entries.Length;
        for (int i = Math.Max(0, e.ClipRectangle.Top / 32 * 8); i < Math.Min(count, (e.ClipRectangle.Bottom / 32 + 1) * 8); i++)
        {
            var r = new Rectangle(i % 8 * 32, i / 8 * 32, 32, 32); tiles.Draw(e.Graphics, Map, entries[i], r, Layer);
            if (entries[i] == Selected) { using var p = new Pen(Color.Gold, 2); e.Graphics.DrawRectangle(p, r.X + 1, r.Y + 1, 30, 30); }
        }
    }
}

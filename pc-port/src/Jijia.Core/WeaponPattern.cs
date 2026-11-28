namespace Jijia.Core;

public sealed record GridOffset(int X, int Y);

// Offsets are authored facing north. The area is relative to the aimed cell.
public sealed class WeaponPattern
{
    public const int MaskRadius = 32;

    public List<GridOffset> Range { get; set; } = [];
    public List<GridOffset> Area { get; set; } = [];
    public bool RotateArea { get; set; }
    public bool HorizontalFirst { get; set; }
    public bool UseOriginalRange { get; set; }
    public bool BlockedByTerrain { get; set; }
    public bool BlockedByUnits { get; set; }
    public bool CanFireAfterMove { get; set; } = true;
    public bool FriendlyFire { get; set; }
    public string SplashDamage { get; set; } = "damage";

    public void Validate()
    {
        ValidateMask(Range);
        ValidateMask(Area);
        RuleExpression.Validate(SplashDamage);
    }

    public static void ValidateMask(List<GridOffset> mask)
    {
        if (mask == null || mask.Any(c => c == null || c.X is < -MaskRadius or > MaskRadius || c.Y is < -MaskRadius or > MaskRadius) || mask.Distinct().Count() != mask.Count)
            throw new InvalidDataException("格子模板无效或存在重复。");
    }

    public static GridOffset Rotate(GridOffset cell, int direction) => direction switch
    {
        1 => new(-cell.Y, cell.X), 2 => new(-cell.X, -cell.Y), 3 => new(cell.Y, -cell.X), _ => cell
    };

    public static int Direction(int dx, int dy) => Math.Abs(dx) > Math.Abs(dy) ? dx > 0 ? 1 : 3 : dy > 0 ? 2 : 0;
}

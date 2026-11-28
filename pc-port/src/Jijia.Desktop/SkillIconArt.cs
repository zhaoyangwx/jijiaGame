using System.Drawing.Drawing2D;
using Jijia.Core;

namespace Jijia.Desktop;

internal static class SkillIconArt
{
    internal static Bitmap? Load(ContentRegistry content, SkillDefinition skill)
    {
        int icon = skill.Icon;
        byte[] sp = File.ReadAllBytes(content.ResolveAsset(skill.IconAssetVersion, skill.IconSheet + ".sp"));
        if (icon < 0 || icon >= sp[0]) return null;
        using var sheet = new Bitmap(content.ResolveAsset(skill.IconAssetVersion, skill.IconSheet + ".png"));
        int width = sp[1], height = sp[2], index = sp[3 + icon * 2], columns = sheet.Width / width;
        var image = new Bitmap(width * 2, height * 2);
        using var graphics = Graphics.FromImage(image);
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        graphics.DrawImage(sheet, new Rectangle(0, 0, image.Width, image.Height),
            new Rectangle(index % columns * width, index / columns * height, width, height), GraphicsUnit.Pixel);
        return image;
    }
}

using Jijia.Core;

namespace Jijia.Desktop;

internal sealed record BattleForecastSide(string Name, int Hp, int MaxHp, AttackPreview? Shot);

internal sealed class BattleForecastCard(LegacyBattleArt art, BattleForecastSide attacker, BattleForecastSide defender,
    bool guarding, bool reactionPending) : Control
{
    // The 119-pixel panel in ad.java uses two name lines plus four rows of original icons and atlas glyphs.
    private const int PanelHeight = 76, CornerBleed = 6;
    internal const int LogicalWidth = 119, LogicalHeight = PanelHeight + 2 * CornerBleed;

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var graphics = e.Graphics;
        float scale = Math.Min(ClientSize.Width / (float)LogicalWidth, ClientSize.Height / (float)LogicalHeight);
        if (scale <= 0) return;
        int Px(int pixels) => (int)Math.Round(pixels * scale);
        int left = (ClientSize.Width - Px(LogicalWidth)) / 2;
        int top = (ClientSize.Height - Px(LogicalHeight)) / 2 + Px(CornerBleed);
        Rectangle Box(int x, int y, int w, int h) => Rectangle.FromLTRB(left + Px(x), top + Px(y), left + Px(x + w), top + Px(y + h));
        void Asset(Bitmap image, int x, int y) => LegacyBattleArt.Draw(graphics, image, Box(x, y, image.Width, image.Height));
        void Text(string value, Rectangle bounds, Color color, bool right = false, int size = 10)
        {
            using var font = new Font(Font.FontFamily, Math.Max(1, size * scale), FontStyle.Regular, GraphicsUnit.Pixel);
            TextRenderer.DrawText(graphics, value, font, bounds, color, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine |
                TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter |
                (right ? TextFormatFlags.Right : TextFormatFlags.Left));
        }
        void Value(string value, int y, bool right) => art.DrawForecastValue(graphics, value,
            Box(right ? 66 : 2, y, 51, 13), scale, !right);
        void Gauge(int hp, int max, int x)
        {
            using var outer = new SolidBrush(Color.FromArgb(0x37, 0x32, 0x1d));
            using var inner = new SolidBrush(Color.FromArgb(0x39, 0x59, 0x59));
            using var fill = new SolidBrush(Color.FromArgb(0xc2, 0xe8, 0x12));
            graphics.FillRectangle(outer, Box(x, 16, 24, 7));
            graphics.FillRectangle(inner, Box(x + 1, 17, 22, 5));
            if (max > 0 && hp > 0)
                graphics.FillRectangle(fill, Box(x + 1, 17, Math.Clamp((int)(hp * 22L / max), 1, 22), 5));
        }

        using var background = new SolidBrush(Color.FromArgb(0x6e, 0x6f, 0x58));
        var panel = Box(0, 0, LogicalWidth, PanelHeight);
        graphics.FillRectangle(background, panel);
        ControlPaint.DrawBorder(graphics, panel, Color.Black, ButtonBorderStyle.Solid);
        Asset(art.TurnCornerStart, 0, 1 - art.TurnCornerStart.Height);
        Asset(art.TurnCornerEnd, LogicalWidth - art.TurnCornerEnd.Width, PanelHeight - 1);
        Text(attacker.Name, Box(2, 2, 115, 11), Color.White);
        var enemyColor = Color.FromArgb(0xff, 0x33, 0);
        int nameLeft = reactionPending ? 48 : 2;
        if (reactionPending) Text("反击待选", Box(2, 63, 44, 11), Color.White, size: 9);
        Text(defender.Name, Box(nameLeft, 63, 117 - nameLeft, 11), enemyColor, true);

        Asset(art.Hp, 53 + (13 - art.Hp.Width) / 2, 19 - art.Hp.Height / 2);
        Gauge(attacker.Hp, attacker.MaxHp, 4);
        art.DrawForecastValue(graphics, attacker.Hp.ToString(), Box(29, 13, 24, 13), scale, true);
        // The defending side prints HP before its gauge in the original panel.
        art.DrawForecastValue(graphics, defender.Hp.ToString(), Box(66, 13, 26, 13), scale, false);
        Gauge(defender.Hp, defender.MaxHp, 93);
        static string[] Rows(AttackPreview? shot) => shot == null ? ["--", "--", "--"] :
            [$"{shot.Damage}*{shot.Hits}", $"{shot.Accuracy}.", $"{shot.Critical}."];
        string[] attackRows = Rows(attacker.Shot), counterRows = Rows(defender.Shot);
        int iconWidth = art.ForecastIcons.Width / 3;
        for (int i = 0; i < attackRows.Length; i++)
        {
            int y = 26 + i * 13;
            Value(attackRows[i], y, false);
            LegacyBattleArt.Draw(graphics, art.ForecastIcons,
                Box(53 + (13 - iconWidth) / 2, y + (13 - art.ForecastIcons.Height) / 2, iconWidth, art.ForecastIcons.Height),
                new Rectangle(i * iconWidth, 0, iconWidth, art.ForecastIcons.Height));
            if (!guarding || reactionPending) Value(counterRows[i], y, true);
        }
        if (guarding && !reactionPending)
            Text("防御", Box(66, 39, 51, 13), enemyColor);
    }
}

using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class StartMenu
{
    private const string OriginalIntroText = """
        随着不断的战争，人类开始开发更强的兵器…
        PN173年，普雷亚帝国向德赛纳联盟国宣战，普雷亚靠着新开发的机甲（全称为机动战斗装甲）掌握着战争的主动。
        然而，德赛纳也开发出了能与普雷亚抗衡的同类型兵器，在战争僵持不下的状况下，双方签定了和平协议。
        PN176年，普雷亚突然打破了和平协议，再次向德赛纳宣战，战争再度爆发。
        """;

    private void FitPageContent(Control content, int minimumHeight, Func<Size>? minimumContent = null)
    {
        var host = page;
        bool fitting = false;
        void Fit(object? _, LayoutEventArgs __)
        {
            if (fitting) return;
            int availableHeight = host.ClientSize.Height - host.Padding.Vertical - content.Margin.Vertical;
            foreach (Control sibling in host.Controls)
            {
                if (sibling == content) continue;
                availableHeight -= (sibling.AutoSize ? sibling.PreferredSize.Height : sibling.Height) + sibling.Margin.Vertical;
            }
            int availableWidth = host.ClientSize.Width - host.Padding.Horizontal - content.Margin.Horizontal;
            var minimum = minimumContent?.Invoke() ?? Size.Empty;
            var size = new Size(Math.Max(80, Math.Max(minimum.Width, availableWidth)),
                Math.Max(Math.Max(minimumHeight, minimum.Height), availableHeight));
            if (content.Size == size) return;
            fitting = true;
            try { content.Size = size; }
            finally { fitting = false; }
        }
        host.Layout += Fit;
        content.Disposed += (_, _) => host.Layout -= Fit;
    }

    private void CampaignArtwork(ContentRegistry content, string heading, string text, string button, Action next, bool ending = false)
    {
        using var update = Begin(heading);
        var image = new Panel { Height = ending ? 320 : 112, BackColor = Color.FromArgb(13, 20, 28) };
        image.SizeChanged += (_, _) => image.Invalidate();
        if (ending)
        {
            var splash = new Bitmap(content.ResolveAsset("primary", "splash.png"));
            image.Paint += (_, e) =>
            {
                float scale = Math.Min((float)image.Height / splash.Height, (float)image.Width / splash.Width);
                int width = (int)(splash.Width * scale), height = (int)(splash.Height * scale);
                LegacyBattleArt.Draw(e.Graphics, splash, new((image.Width - width) / 2, (image.Height - height) / 2, width, height));
            };
            image.Disposed += (_, _) => splash.Dispose();
        }
        else
        {
            var renderer = new SpriteRenderer(content);
            image.Disposed += (_, _) => renderer.Dispose();
            const string asset = "mov1";
            var sprite = renderer.Sprite(asset);
            var sequence = sprite.Actions[0];
            var table = LegacySprite.ReadRegions(File.ReadAllBytes(content.ResolveAsset("primary", "mov.fr")));
            int tick = 0;
            foreach (var key in sequence.Keys)
            {
                var parts = sprite.Frames[key.Frame].Parts;
                if (parts.Count == 0) { tick += key.Ticks; continue; }
                int minX = parts.Min(p => p.X), minY = parts.Min(p => p.Y);
                int width = parts.Max(p => p.X + table[p.Region].Width) - minX;
                int height = parts.Max(p => p.Y + table[p.Region].Height) - minY;
                image.Paint += (_, e) =>
                {
                    int scale = Math.Max(1, Math.Min(image.Width / width, image.Height / height));
                    renderer.Draw(e.Graphics, asset, sequence.Code, tick, (image.Width - width * scale) / 2f - minX * scale,
                        (image.Height - height * scale) / 2f - minY * scale, scale, loop: false);
                };
                break;
            }
        }
        var narrative = new LegacyDialogueText { BackColor = BackColor, Font = Font };
        narrative.BindZoom(dialogueZoom);
        narrative.Present(text);
        if (ending)
        {
            var body = new TableLayoutPanel { ColumnCount = 2, RowCount = 1 };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            image.Dock = narrative.Dock = DockStyle.Fill;
            body.Controls.Add(image, 0, 0); body.Controls.Add(narrative, 1, 0);
            page.Controls.Add(body);
            Add(button, next);
            Add("剧情回顾", () => ShowDialogueHistory(content));
            FitPageContent(body, 180);
        }
        else
        {
            var body = new TableLayoutPanel { ColumnCount = 1, RowCount = 3, Size = new(600, 450) };
            var proceed = CreateButton(button, next);
            body.ColumnStyles.Add(new(SizeType.Percent, 100));
            body.RowStyles.Add(new(SizeType.Absolute, image.Height));
            body.RowStyles.Add(new(SizeType.Percent, 100));
            body.RowStyles.Add(new(SizeType.AutoSize));
            image.Dock = narrative.Dock = DockStyle.Fill;
            image.Margin = Padding.Empty;
            narrative.Margin = new(0, 8, 0, 8);
            proceed.Anchor = AnchorStyles.Left;
            body.Controls.Add(image, 0, 0);
            body.Controls.Add(narrative, 0, 1);
            body.Controls.Add(proceed, 0, 2);
            page.Controls.Add(body);
            FitPageContent(body, 224, () => new(0, image.Height + proceed.Height + proceed.Margin.Vertical + 65));
        }
    }
}

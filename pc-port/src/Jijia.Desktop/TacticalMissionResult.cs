using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class TacticalForm
{
    private readonly Panel missionResult = new() { Visible = false, BackColor = Color.FromArgb(0x39, 0x59, 0x59),
        ForeColor = Color.Yellow, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(10) };
    private readonly Label missionResultTitle = new() { Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter };
    private readonly ListBox missionRewards = new() { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None,
        BackColor = Color.FromArgb(0x39, 0x59, 0x59), ForeColor = Color.Yellow, IntegralHeight = false };
    private long completionDeadline;
    private Font? resultFont;

    private sealed record MissionReward(string Text, int Type = -1)
    {
        public override string ToString() => Text;
    }

    private void ConfigureMissionResult()
    {
        var next = new LegacyMenuButton(menuArt) { Dock = DockStyle.Bottom, Text = "继续", Height = 40 };
        next.Click += (_, _) => AdvanceMissionResult();
        missionResult.Click += (_, _) => AdvanceMissionResult();
        missionResultTitle.Click += (_, _) => AdvanceMissionResult();
        missionRewards.DrawMode = DrawMode.OwnerDrawFixed;
        missionRewards.DrawItem += (_, e) =>
        {
            if (e.Index < 0 || missionRewards.Items[e.Index] is not MissionReward row) return;
            using var ground = new SolidBrush(missionRewards.BackColor);
            e.Graphics.FillRectangle(ground, e.Bounds);
            var bounds = e.Bounds;
            int Px(int size) => Math.Max(1, (int)Math.Round(size * canvas.Zoom));
            if (battleArt.ItemIcon(row.Type) is { } icon)
            {
                int width = Px(icon.Width), height = Px(icon.Height);
                LegacyBattleArt.Draw(e.Graphics, icon, new(bounds.Left + Px(3), bounds.Top + (bounds.Height - height) / 2, width, height));
                bounds.X += width + Px(8);
                bounds.Width -= width + Px(8);
            }
            TextRenderer.DrawText(e.Graphics, row.Text, missionRewards.Font, bounds, Color.Yellow,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        };
        missionResult.Controls.Add(missionRewards);
        missionResult.Controls.Add(next);
        missionResult.Controls.Add(missionResultTitle);
        canvas.Controls.Add(missionResult);
        canvas.ZoomChanged += LayoutMissionResult;
        canvas.ClientSizeChanged += (_, _) => LayoutMissionResult();
        Disposed += (_, _) => resultFont?.Dispose();
        canvas.DpiChangedAfterParent += (_, _) => LayoutMissionResult();
    }

    private void LayoutMissionResult()
    {
        int Px(int pixels) => Math.Max(1, (int)Math.Round(pixels * canvas.Zoom));
        float size = 13 * canvas.Zoom;
        if (resultFont?.Size != size)
        {
            var previous = resultFont;
            resultFont = new Font("Microsoft YaHei UI", size, FontStyle.Regular, GraphicsUnit.Pixel);
            missionResultTitle.Font = missionRewards.Font = resultFont;
            if (victoryPrompt.Controls.OfType<Label>().FirstOrDefault() is { } message) message.Font = resultFont;
            previous?.Dispose();
        }
        if (victoryPrompt.Controls.OfType<Label>().FirstOrDefault() is { } title)
        {
            title.Font = resultFont;
            title.MaximumSize = new Size(Math.Max(1, canvas.ClientSize.Width - victoryPrompt.Padding.Horizontal - title.Margin.Horizontal), 0);
        }
        missionResult.Padding = new Padding(Px(10));
        missionResultTitle.Height = Math.Max(Px(26), missionResultTitle.Font.Height + Px(4));
        var next = missionResult.Controls.OfType<Button>().Single();
        next.Height = Math.Max(32, next.Font.Height + 10);
        missionRewards.ItemHeight = Math.Max(Px(22), missionRewards.Font.Height + Px(4));
        int width = Math.Max(1, Math.Min(Px(400), canvas.ClientSize.Width - Px(20)));
        int height = Math.Max(1, Math.Min(canvas.ClientSize.Height - Px(20), missionResultTitle.Height + next.Height +
            missionRewards.Items.Count * missionRewards.ItemHeight + missionResult.Padding.Vertical + Px(6)));
        missionResult.SetBounds((canvas.ClientSize.Width - width) / 2, (canvas.ClientSize.Height - height) / 2, width, height);
    }

    private void ShowMissionResult()
    {
        UpdateBattleMusic(result: true);
        var scene = content.Scenarios[battle.State.Scenario];
        missionRewards.Items.Clear();
        var state = battle.State;
        if (state.Mode != BattleMode.Free)
        {
            long money = state.FoundMoney + Math.Min(scene.VictoryMoney, long.MaxValue - state.FoundMoney);
            if (money > 0) missionRewards.Items.Add(new MissionReward(money.ToString("N0") + battleArt.MoneySuffix));
            foreach (var group in state.FoundEquipment.Select(item => item.Item).Concat(scene.VictoryItems)
                         .GroupBy(id => id, StringComparer.Ordinal))
            {
                var item = content.Weapons[group.Key];
                string amount = group.Count() > 1 ? $" ×{group.Count()}" : "";
                missionRewards.Items.Add(new MissionReward(item.Name + amount, item.Type));
            }
        }
        completionDeadline = 0;
        missionRewards.Visible = missionRewards.Items.Count > 0;
        missionResultTitle.Text = battleArt.PickupTitle;
        missionResult.Show();
        missionResult.BringToFront();
        if (missionRewards.Items.Count == 0) AdvanceMissionResult();
        else LayoutMissionResult();
        missionResult.Controls.OfType<Button>().Single().Focus();
    }

    private void AdvanceMissionResult()
    {
        if (completionDeadline == 0)
        {
            completionDeadline = watch.ElapsedMilliseconds + 3700;
            missionRewards.Items.Clear();
            missionRewards.Hide();
            missionResultTitle.Text = battleArt.MissionComplete;
            LayoutMissionResult();
            return;
        }
        completionDeadline = 0;
        missionResult.Hide();
        if (battle.State.Mode != BattleMode.Free && !smoke) Close();
    }
}

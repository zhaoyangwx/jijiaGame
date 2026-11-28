using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class TacticalForm
{
    private readonly Panel counterPrompt = new()
    {
        Visible = false, BackColor = Color.FromArgb(29, 42, 54), BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(12)
    };
    private readonly Label counterTitle = new() { Dock = DockStyle.Top, AutoEllipsis = true, ForeColor = Color.Gold };
    private readonly ListBox counterOptions = new()
    {
        Dock = DockStyle.Fill, IntegralHeight = false, BackColor = Color.FromArgb(24, 34, 46), ForeColor = Color.White
    };
    private TaskCompletionSource<CounterOption?>? counterChoice;

    private sealed record CounterRow(CounterOption Option)
    {
        public override string ToString() =>
            $"{Option.Weapon.Name}  ·  {(Option.Weapon.Type == 9 ? "防御" : "反击")}  ·  AP {Option.Weapon.ApCost}";
    }

    private void ConfigureCounterPrompt()
    {
        var buttons = new TableLayoutPanel { Dock = DockStyle.Bottom, ColumnCount = 2, RowCount = 1 };
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var confirm = new LegacyMenuButton(menuArt) { Text = "确认", Dock = DockStyle.Fill };
        var decline = new LegacyMenuButton(menuArt) { Text = "不反击", Dock = DockStyle.Fill };
        confirm.Click += (_, _) => ConfirmCounterChoice();
        decline.Click += (_, _) => CompleteCounterChoice(null);
        counterOptions.DoubleClick += (_, _) => ConfirmCounterChoice();
        buttons.Controls.Add(confirm, 0, 0);
        buttons.Controls.Add(decline, 1, 0);
        counterPrompt.Controls.Add(counterOptions);
        counterPrompt.Controls.Add(buttons);
        counterPrompt.Controls.Add(counterTitle);
        canvas.Controls.Add(counterPrompt);
        canvas.ClientSizeChanged += (_, _) => LayoutCounterPrompt();
        canvas.DpiChangedAfterParent += (_, _) => LayoutCounterPrompt();
        counterOptions.FontChanged += (_, _) => LayoutCounterPrompt();

        void LayoutCounterPrompt()
        {
            if (counterChoice == null) return;
            int Scale(int pixels) => (int)Math.Round(pixels * canvas.DeviceDpi / 96f);
            int margin = Scale(12);
            counterPrompt.Padding = new Padding(margin);
            counterTitle.Height = Math.Max(Scale(24), counterTitle.Font.Height + 6);
            buttons.Height = Math.Max(Scale(30), confirm.Font.Height + 10);
            int width = Math.Max(1, Math.Min(StatusPixels(420), canvas.ClientSize.Width - 2 * margin));
            int chrome = counterPrompt.Height - counterPrompt.ClientSize.Height +
                counterOptions.Height - counterOptions.ClientSize.Height;
            int availableHeight = Math.Max(1, canvas.ClientSize.Height - 2 * margin);
            int fullHeight = counterTitle.Height + buttons.Height +
                counterOptions.Items.Count * counterOptions.ItemHeight + 2 * margin + chrome + Scale(4);
            int height = Math.Min(availableHeight, fullHeight);
            counterPrompt.SetBounds((canvas.ClientSize.Width - width) / 2, canvas.ClientSize.Height - height - margin, width, height);
        }
        counterPrompt.VisibleChanged += (_, _) => LayoutCounterPrompt();
    }

    private Task<CounterOption?> AskCounter(string defenderName, CounterOption[] options)
    {
        var choice = new TaskCompletionSource<CounterOption?>(TaskCreationOptions.RunContinuationsAsynchronously);
        counterChoice = choice;
        counterTitle.Text = "反击选择 · " + defenderName;
        counterOptions.Items.Clear();
        counterOptions.Items.AddRange(options.Select(option => new CounterRow(option)).ToArray());
        counterOptions.SelectedIndex = 0;
        commandMenu.Hide();
        UpdatePresentationPause();
        counterPrompt.Show();
        counterPrompt.BringToFront();
        counterOptions.Focus();
        return choice.Task;
    }

    private void ConfirmCounterChoice()
    {
        if (counterOptions.SelectedItem is CounterRow row) CompleteCounterChoice(row.Option);
    }

    private void CompleteCounterChoice(CounterOption? option, bool canceled = false)
    {
        if (counterChoice is not { } choice) return;
        counterChoice = null;
        counterPrompt.Hide();
        UpdatePresentationPause();
        if (canceled) choice.TrySetCanceled();
        else
        {
            canvas.Focus();
            choice.TrySetResult(option);
        }
    }

    private void CounterPromptSmoke(string output)
    {
        var choices = new[]
        {
            new CounterOption(0, false, content.Weapons["original:weapon:5"]),
            new CounterOption(1, false, content.Weapons["original:weapon:51"])
        };
        var result = AskCounter("纳里斯 / 突击者", choices);
        if (counterPrompt.Parent != canvas || !counterPrompt.Visible || canvas.InputPaused?.Invoke() != true || result.IsCompleted)
            throw new InvalidOperationException("反击面板应嵌入并暂停战场，等玩家确认。");
        var buttons = counterPrompt.Controls.OfType<TableLayoutPanel>().Single();
        counterOptions.SelectedIndex = 1;
        if (counterOptions.TopIndex != 0 || choices.Length * counterOptions.ItemHeight > counterOptions.ClientSize.Height)
            throw new InvalidOperationException("选择最后一项后，小列表仍应完整显示。");
        using (var image = new Bitmap(counterPrompt.Width, counterPrompt.Height))
        {
            counterPrompt.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
            image.Save(Path.Combine(output, "counter-prompt.png"));
        }
        buttons.Controls.OfType<Button>().Single(button => button.Text == "确认").PerformClick();
        if (result.GetAwaiter().GetResult() != choices[1] || counterPrompt.Visible || canvas.InputPaused?.Invoke() == true)
            throw new InvalidOperationException("反击面板未提交所选盾牌或恢复战场。");

        result = AskCounter("纳里斯 / 突击者", choices);
        buttons.Controls.OfType<Button>().Single(button => button.Text == "不反击").PerformClick();
        if (result.GetAwaiter().GetResult() != null) throw new InvalidOperationException("不反击未被提交。");

        var longerList = Enumerable.Repeat(choices[0], 9).ToArray();
        result = AskCounter("纳里斯 / 突击者", longerList);
        if (longerList.Length * counterOptions.ItemHeight > counterOptions.ClientSize.Height)
            throw new InvalidOperationException("画布空间足够时应显示全部反击选项。");
        CompleteCounterChoice(null, canceled: true);
        if (!result.IsCanceled || counterPrompt.Visible) throw new InvalidOperationException("关闭战场时应取消待选反击。");

        int overflowingCount = canvas.ClientSize.Height / counterOptions.ItemHeight + 1;
        _ = AskCounter("纳里斯 / 突击者", Enumerable.Repeat(choices[0], overflowingCount).ToArray());
        if (counterPrompt.Top < 0 || counterPrompt.Bottom > canvas.ClientSize.Height ||
            overflowingCount * counterOptions.ItemHeight <= counterOptions.ClientSize.Height)
            throw new InvalidOperationException("选项溢出时反击面板应限制在画布内。");
        counterOptions.TopIndex = overflowingCount - 1;
        var lastRow = counterOptions.GetItemRectangle(overflowingCount - 1);
        if (counterOptions.TopIndex == 0 || lastRow.IsEmpty || lastRow.Bottom > counterOptions.ClientSize.Height)
            throw new InvalidOperationException("反击列表应可滚动到最后一个选项。");
        CompleteCounterChoice(null);
    }

    private void ShieldGuardSmoke(string output)
    {
        battle = TacticalBattle.Create(content, "original:m0", 1);
        var defender = battle.State.Units.First(unit => unit.Team == 0 &&
            sprites.Sprite(battle.Blueprint(unit).Sprite).Actions.Any(action => action.Code == 11));
        var attacker = battle.State.Units.First(unit => unit.Team == 1);
        battle.State.TurnIndex = battle.State.TurnOrder.IndexOf(attacker.Team);
        defender.FreeWeapons = attacker.FreeWeapons = true;
        defender.Ap = battle.MaxAp(defender);
        int shield = defender.Weapons.Count;
        defender.Weapons.Add(new() { Definition = "original:weapon:51", Ammo = -1 });
        attacker.Weapons = [new() { Definition = "original:weapon:5", Ammo = 10 }];
        attacker.Ap = battle.MaxAp(attacker);
        var map = battle.State.Map;
        var cell = Enumerable.Range(0, map.Width * map.Height).First(index =>
        {
            int x = index % map.Width, y = index / map.Width;
            if (battle.At(x, y) != null) return false;
            attacker.X = x; attacker.Y = y;
            return battle.Preview(attacker, defender, 0) != null;
        });
        var result = ApplyAnimated(battle, battle.Command("attack", attacker.Id, target: defender.Id) with { ReactionSlot = shield });
        if (!map.Contains(cell % map.Width, cell / map.Width) || !result.Accepted || !result.Events.Any(entry => entry.Guarded) ||
            !actions.TryGetValue(defender.Id, out var clips) || clips.FirstOrDefault(clip => clip.Code == 11) is not { } guard)
            throw new InvalidOperationException("盾牌反击选择没有播放主版动作 11。");
        var blueprint = battle.Blueprint(defender);
        using var frame = new Bitmap(224, 224);
        using (var graphics = Graphics.FromImage(frame))
        {
            graphics.Clear(canvas.BackColor);
            sprites.Draw(graphics, blueprint.Sprite, guard.Code, 1, 112, 170, 4, left: guard.Left ?? false, loop: false);
        }
        frame.Save(Path.Combine(output, "shield-guard.png"));
        actions.Clear(); healthChanges.Clear(); feedback.Clear(); impactEffects.Clear(); explosions.Clear(); animationTail = 0;
    }
}

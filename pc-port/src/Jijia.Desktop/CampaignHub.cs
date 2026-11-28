using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class StartMenu
{
    private void CampaignHub(ContentRegistry content, CampaignSave save, string? savePath)
    {
        music?.Select("world");
        var definition = content.Campaigns[save.Campaign];
        bool complete = save.Stage >= definition.Stages.Count;
        using var update = Begin(complete ? "通关后整备" : "整备 · " + (content.Scenarios[definition.Stages[save.Stage]].CampaignName ?? $"第 {save.Stage + 1} 场"));
        var leftRows = new List<Control>();
        var rightActions = new List<LegacyMenuButton>();
        void AddLeft(string label, Action action) => leftRows.Add(CreateButton(label, action));
        void AddRight(string label, Func<Task> action) => rightActions.Add(CreateButton(label, action));
        var roster = save.Roster.Select(entry => TacticalBattle.RosterBlueprint(content, entry.Key, entry.Value)).OfType<UnitBlueprint>().ToArray();
        var deployed = complete ? [] : (content.Scenarios[definition.Stages[save.Stage]].CampaignSpawns ?? content.Scenarios[definition.Stages[save.Stage]].Spawns)
            .Where(spawn => spawn.Team == 0 && !spawn.RosterOnly).ToArray();
        bool IsTemporary(UnitBlueprint unit) => deployed.Any(spawn => spawn.Blueprint == unit.Id && spawn.Temporary);
        var blueprints = roster.Concat(deployed.Select(spawn => content.Units[spawn.Blueprint]))
            .DistinctBy(unit => IsTemporary(unit) ? unit.Id : CampaignSave.CharacterKey(unit)).ToArray();
        CharacterProgress? Profile(UnitBlueprint unit) => IsTemporary(unit) ? save.TemporaryProfiles.GetValueOrDefault(unit.Id) :
            save.Roster.GetValueOrDefault(CampaignSave.CharacterKey(unit));
        string UnitLabel(UnitBlueprint unit) => $"{unit.Name}　{Profile(unit)?.Level ?? unit.Level}级" + (IsTemporary(unit) ? " *" : "");
        var party = CharacterChoice(content, blueprints, UnitLabel);
        leftRows.Add(party);
        string WalletText() => $"{save.Money:N0} 金 · 仓库 {save.Warehouse.Count} 件";
        var wallet = new Label { Text = WalletText(), AutoSize = true, BackColor = Color.Transparent };
        leftRows.Add(wallet);
        AddLeft("人物属性／加点", () =>
        {
            if (party.SelectedIndex < 0) return;
            var unit = blueprints[party.SelectedIndex];
            string key = CampaignSave.CharacterKey(unit);
            var profile = IsTemporary(unit) ? save.TemporaryProfiles.GetValueOrDefault(unit.Id) : save.Roster.GetValueOrDefault(key);
            using var panel = new CharacterPanel(content, unit, profile ?? CharacterProgress.From(unit), editable: true, temporary: IsTemporary(unit));
            if (GameKeyboard.ShowDialog(panel, this, keyboard) != DialogResult.OK) return;
            if (IsTemporary(unit))
            {
                if (!panel.FreeGrowth) return;
                save.TemporaryProfiles[unit.Id] = panel.Draft;
            }
            else save.Roster[key] = panel.Draft;
            party.Items[party.SelectedIndex] = UnitLabel(unit);
        });
        AddLeft("机甲库", () =>
        {
            if (party.SelectedIndex < 0) return;
            var unit = blueprints[party.SelectedIndex];
            bool temporary = IsTemporary(unit);
            if (temporary) save.TemporaryProfiles.TryAdd(unit.Id, CharacterProgress.From(unit));
            else save.Roster.TryAdd(CampaignSave.CharacterKey(unit), CharacterProgress.From(unit));
            using var shop = new CampaignShopForm(content, save, unit, temporary);
            GameKeyboard.ShowDialog(shop, this, keyboard);
            if (shop.Changed) wallet.Text = WalletText();
        });
        AddLeft("保存进度", () =>
        {
            using var dialog = new SaveFileDialog
            {
                Title = "保存进度",
                Filter = "战役存档|*.campaign.json",
                DefaultExt = "campaign.json",
                OverwritePrompt = true,
                InitialDirectory = Path.GetDirectoryName(savePath) ?? Path.Combine(project, "user-data"),
                FileName = Path.GetFileName(savePath) ?? "slot1.campaign.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            save.Save(content, dialog.FileName);
            savePath = dialog.FileName;
        });
        if (!complete) AddRight("出击", async () =>
        {
            string scene = definition.Stages[save.Stage];
            var result = await LaunchSortie(content, save, scene);
            if (result == null) return;
            FinishSortie(content, save, savePath, result);
        });
        else AddRight("选关重打", () =>
        {
            using var stagePage = Begin("选关重打");
            var choice = new ListBox { IntegralHeight = false, BackColor = Color.FromArgb(33, 53, 49), ForeColor = ForeColor };
            choice.Items.AddRange(definition.Stages.Select((id, index) =>
                (object)(content.Scenarios[id].CampaignName ?? $"第 {index + 1} 关 · {content.Scenarios[id].Name}")).ToArray());
            choice.SelectedIndex = 0;
            page.Controls.Add(choice);
            AddAsync("出击", async () =>
            {
                if (choice.SelectedIndex < 0) return;
                var result = await LaunchSortie(content, save, definition.Stages[choice.SelectedIndex], replay: true);
                if (result == null) return;
                FinishSortie(content, save, savePath, result);
            });
            Add("返回整备", () => CampaignHub(content, save, savePath));
            FitPageContent(choice, Font.Height * 3);
            return Task.CompletedTask;
        });
        if (complete) AddLeft("免费购买新机体", () =>
        {
            using var recruit = new RecruitForm(content, save, menuArt);
            if (GameKeyboard.ShowDialog(recruit, this, keyboard) != DialogResult.OK) return;
            CampaignHub(content, save, savePath);
        });
        var availablePractices = content.Scenarios.Values.Where(scene => scene.PracticeOrigin != null).OrderBy(scene => scene.Id).ToArray();
        var originalPractices = availablePractices.Where(scene => scene.Id.StartsWith("original:", StringComparison.Ordinal))
            .Take(Math.Min(save.Stage, 6)).ToArray();
        var practice = originalPractices.Concat(complete
            ? availablePractices.Where(scene => !scene.Id.StartsWith("original:", StringComparison.Ordinal)) : []).ToArray();
        if (save.Stage > 0 && practice.Length > 0) AddRight("演习场", () =>
        {
            using var practicePage = Begin("演习场");
            page.Controls.Add(new Label { Text = $"每通关一章解锁一场演习 · 原版已解锁 {originalPractices.Length}/6", AutoSize = true });
            var choice = Choice(practice.Select((scene, index) => (object)$"{(index < originalPractices.Length ? $"演习场{index + 1}" : scene.Name)}　胜利奖金 {scene.VictoryMoney:N0} 金"));
            AddAsync("开始演习", async () =>
            {
                if (choice.SelectedIndex < 0) return;
                var result = await LaunchSortie(content, save, practice[choice.SelectedIndex].Id, practice: true);
                if (result == null) return;
                FinishSortie(content, save, savePath, result);
            });
            Add("返回整备", () => CampaignHub(content, save, savePath));
            return Task.CompletedTask;
        });
        AddLeft("剧情回顾", () => ShowDialogueHistory(content));
        AddLeft("返回剧情菜单", () => ConfirmLeaveHub(leftRows[^1]));
        ArrangeCampaignHub(party, leftRows, rightActions);
    }

    private void FinishSortie(ContentRegistry content, CampaignSave save, string? savePath, TacticalBattle result)
    {
        var definition = content.Campaigns[save.Campaign];
        string scene = result.State.Scenario;
        if (result.State.Mode == BattleMode.Practice)
        {
            bool won = save.FinishPractice(result);
            var after = won || result.State.Winner is int rival && rival != result.State.Alliances.GetValueOrDefault(0)
                ? SceneRules.Dialogue(content.Scenarios[result.State.Scenario], won ? "success" : "failure", BattleMode.Practice, replay: false) : [];
            ShowCampaignLines(content, "任务结束", after, () => CampaignHub(content, save, savePath), history: []);
            return;
        }
        if (result.State.FixedCampaignRoster)
        {
            var stage = content.Scenarios[result.State.Scenario];
            if (!save.FinishReplay(result))
            {
                if (result.State.Winner is int rival && rival != result.State.Alliances.GetValueOrDefault(0))
                    ShowCampaignLines(content, "任务失败", SceneRules.Dialogue(stage, "failure", BattleMode.Campaign, replay: true),
                        () => CampaignHub(content, save, savePath), history: []);
                else CampaignHub(content, save, savePath);
                return;
            }
            var lines = SceneRules.Dialogue(stage, "success", BattleMode.Campaign, replay: true);
            if (result.State.Scenario == definition.Stages[^1])
                lines = lines.Concat(SceneRules.Dialogue(stage, "ending", BattleMode.Campaign, replay: true));
            ShowCampaignLines(content, "任务结束", lines,
                () => CampaignHub(content, save, savePath), history: []);
            return;
        }
        int previousStage = save.Stage;
        save.FinishStage(result);
        void ReturnAfterMission()
        {
            if (previousStage != save.Stage && save.Stage >= definition.Stages.Count)
            {
                storyHistory.AddRange(definition.Ending);
                CampaignArtwork(content, "通关", string.Join("\r\n\r\n", definition.Ending.Select(line => line.Text)),
                    "返回整备", () => CampaignHub(content, save, savePath), ending: true);
            }
            else
            {
                CampaignHub(content, save, savePath);
            }
        }
        var configured = SceneRules.Dialogue(content.Scenarios[scene],
            previousStage != save.Stage ? "success" : "failure", BattleMode.Campaign, replay: false);
        if (previousStage != save.Stage)
            ShowCampaignLines(content, "任务结束", configured, ReturnAfterMission);
        else if (result.State.Winner is int rival && rival != result.State.Alliances.GetValueOrDefault(0))
            ShowCampaignLines(content, "任务失败", configured, ReturnAfterMission);
        else ReturnAfterMission();
    }

    private TableLayoutPanel? leavePrompt;
    private Button? stayButton;

    private void ConfirmLeaveHub(Control returnButton)
    {
        if (leavePrompt != null) return;
        var card = new TableLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, RowCount = 2,
            BackColor = Color.FromArgb(34, 52, 57), BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(12), Font = page.Font
        };
        var question = new Label { Text = "确定返回剧情菜单？", AutoSize = true, Anchor = AnchorStyles.None,
            Margin = new Padding(6, 8, 6, 16) };
        void ClosePrompt()
        {
            leavePrompt = null;
            stayButton = null;
            card.Dispose();
            page.Enabled = true;
            returnButton.Select();
        }
        var stay = CreateButton("留在整备", ClosePrompt);
        var leave = CreateButton("确认返回", () => { ClosePrompt(); Campaign(); });
        card.Controls.Add(question, 0, 0);
        card.SetColumnSpan(question, 2);
        foreach (var button in new[] { stay, leave })
        {
            button.AutoSize = true;
            button.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(button);
        }
        void Center(object? sender, EventArgs args) => card.Location =
            new((ClientSize.Width - card.Width) / 2, (ClientSize.Height - card.Height) / 2);
        leavePrompt = card;
        stayButton = stay;
        page.Enabled = false;
        Controls.Add(card);
        card.BringToFront();
        Center(null, EventArgs.Empty);
        ClientSizeChanged += Center;
        card.Disposed += (_, _) => ClientSizeChanged -= Center;
        stay.Select();
    }

    private void ArrangeCampaignHub(ListBox party, List<Control> leftRows, List<LegacyMenuButton> rightActions)
    {
        var body = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, BackColor = Color.Transparent };
        body.ColumnStyles.Add(new(SizeType.Percent, 50));
        body.ColumnStyles.Add(new(SizeType.Percent, 50));
        body.RowStyles.Add(new(SizeType.Percent, 100));
        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(0, 0, 8, 0) };
        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(8, 0, 0, 0) };
        left.ColumnStyles.Add(new(SizeType.Percent, 100));
        right.ColumnStyles.Add(new(SizeType.Percent, 100));

        body.SuspendLayout();
        left.SuspendLayout();
        right.SuspendLayout();
        foreach (Control item in leftRows)
        {
            int row = left.RowCount++;
            if (item == party) left.RowStyles.Add(new(SizeType.Percent, 100));
            else
                left.RowStyles.Add(new(SizeType.AutoSize));
            item.Dock = DockStyle.Fill;
            left.Controls.Add(item, 0, row);
        }

        var illustration = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        illustration.SizeChanged += (_, _) => illustration.Invalidate();
        illustration.Paint += (_, e) => menuArt.DrawCampaignArtwork(e.Graphics, illustration.ClientRectangle);
        right.RowStyles.Add(new(SizeType.Percent, 100));
        right.Controls.Add(illustration, 0, 0);
        for (int i = 0; i < rightActions.Count; i++)
        {
            var button = rightActions[i];
            right.RowStyles.Add(new(SizeType.AutoSize));
            button.Dock = DockStyle.Fill;
            button.TextAlign = ContentAlignment.MiddleCenter;
            right.Controls.Add(button, 0, i + 1);
        }
        body.Controls.Add(left, 0, 0);
        body.Controls.Add(right, 1, 0);
        page.Controls.Add(body);
        left.ResumeLayout(false);
        right.ResumeLayout(false);
        body.ResumeLayout(false);
        FitPageContent(body, 0, () =>
        {
            int HeightOf(Control row) => (row is Button ? row.MinimumSize.Height : row.PreferredSize.Height) + row.Margin.Vertical;
            int neededLeft = party.ItemHeight * 2 + 2 + left.Controls.Cast<Control>().Where(row => row != party).Sum(HeightOf);
            int neededRight = 120 + rightActions.Sum(HeightOf);
            int neededWidth = left.Controls.OfType<Button>().Concat(rightActions).Max(button =>
                TextRenderer.MeasureText(button.Text, button.Font).Width + button.Padding.Horizontal +
                button.Margin.Horizontal + 16 * Math.Max(1, button.DeviceDpi / 96));
            return new(2 * (neededWidth + 8), Math.Max(Math.Max(neededLeft, neededRight), party.ItemHeight * 7 + 180));
        });
    }

    private ListBox CharacterChoice(ContentRegistry content, UnitBlueprint[] units, Func<UnitBlueprint, string> label)
    {
        var choice = new ListBox { Width = LegacyMenuPage.ItemWidth, IntegralHeight = false, DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = Math.Max(Font.Height + 5, 36), BackColor = Color.FromArgb(33, 53, 49), ForeColor = ForeColor };
        choice.FontChanged += (_, _) => choice.ItemHeight = Math.Max(choice.Font.Height + 5, 36);
        choice.Items.AddRange(units.Select(unit => (object)label(unit)).ToArray());
        if (choice.Items.Count > 0) choice.SelectedIndex = 0;
        var portraits = units.Select(unit => unit.Portrait).Distinct().OfType<int>().Where(id => id is >= 1 and <= 15)
            .ToDictionary(id => id, id => new Bitmap(content.ResolveAsset("primary", $"portraits_{id:00}.png")));
        choice.DrawItem += (_, e) =>
        {
            if (e.Index < 0) return;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            using var brush = new SolidBrush(selected ? Color.FromArgb(60, 89, 56) : choice.BackColor);
            e.Graphics.FillRectangle(brush, e.Bounds);
            var textBounds = new Rectangle(e.Bounds.X + 46, e.Bounds.Y, e.Bounds.Width - 46, e.Bounds.Height);
            if (units[e.Index].Portrait is int id && portraits.TryGetValue(id, out var image))
            {
                int size = Math.Min(35, e.Bounds.Height);
                LegacyBattleArt.Draw(e.Graphics, image, new(e.Bounds.Left + 4, e.Bounds.Top + (e.Bounds.Height - size) / 2, size, size));
            }
            TextRenderer.DrawText(e.Graphics, choice.Items[e.Index]!.ToString(), choice.Font, textBounds, selected ? Color.FromArgb(255, 250, 171) : choice.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            e.DrawFocusRectangle();
        };
        choice.Disposed += (_, _) => { foreach (var image in portraits.Values) image.Dispose(); };
        return choice;
    }
}

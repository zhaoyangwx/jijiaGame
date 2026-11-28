using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class TacticalForm
{
    private readonly InlineDialogue dialogue = new() { Dock = DockStyle.Bottom };
    private readonly Dictionary<string, string[]> missionBriefings = [];
    private (string Scenario, string Text)? currentObjective;
    private bool objectiveOpen, reviewingObjective, freeResultDialogue;
    private readonly FlowLayoutPanel victoryPrompt = new()
    {
        Dock = DockStyle.Bottom, AutoSize = true, Visible = false, Padding = new Padding(12),
        BackColor = Color.FromArgb(29, 42, 54)
    };
    private readonly ContextMenuStrip cheatMenu = new();
    private readonly Button cheatButton, finishCollection, objectiveButton;
    private bool revealPickups;

    private Task ShowCheatMenu()
    {
        cheatMenu.Show(cheatButton, new Point(0, cheatButton.Height));
        return Task.CompletedTask;
    }

    private Task ShowDialogueHistory()
    {
        historyOpen = true;
        UpdatePresentationPause();
        try
        {
            using var history = new DialogueHistoryForm(content, storyHistory, dialogueZoom);
            history.ShowWithKeyboard(this, keyboard);
        }
        finally
        {
            historyOpen = false;
            UpdatePresentationPause();
        }
        return Task.CompletedTask;
    }

    private void ConfigureBattleMessages()
    {
        dialogue.Content = content;
        dialogue.BindZoom(dialogueZoom);
        dialogue.LineShown += line =>
        {
            if (!reviewingObjective) storyHistory.Add(line);
            objectiveOpen = reviewingObjective || line.Text == battle.SceneObjectiveText || MissionBriefings().Contains(line.Text);
            if (objectiveOpen && !reviewingObjective) currentObjective = (battle.State.Scenario, line.Text);
            dialogue.StyleForObjective(objectiveOpen);
            LayoutBattleDialogue();
        };
        dialogue.Finished += () =>
        {
            reviewingObjective = false;
            if (!freeResultDialogue) return;
            freeResultDialogue = false;
            ShowMissionResult();
        };
        dialogue.HistoryRequested += async () => await Run(ShowDialogueHistory);
        dialogue.VisibleChanged += (_, _) => UpdatePresentationPause();
        canvas.InputPaused = () => battlePaused || dialogue.Visible || playingStory || counterChoice != null || missionResult.Visible;
        canvas.AdvanceMessage = () => { if (battlePaused) return; if (dialogue.Visible) dialogue.Next.PerformClick(); else if (missionResult.Visible) AdvanceMissionResult(); };
        canvas.Resize += (_, _) => LayoutBattleDialogue();
        canvas.Controls.Add(dialogue);
        canvas.Controls.Add(victoryPrompt);
        ConfigureMissionResult();
        victoryPrompt.Controls.Add(new Label
        {
            Text = "敌方已全灭。可以继续行动收集战场物品。", AutoSize = true,
            ForeColor = Color.White, Padding = new Padding(0, 6, 12, 0)
        });
        foreach (var (label, command) in new[] { ("继续行动", "collect-victory"), ("结束关卡", "finish-victory") })
        {
            var button = new LegacyMenuButton(menuArt)
            {
                Text = label, AutoSize = true, Padding = new Padding(12, 2, 12, 2)
            };
            button.Click += async (_, _) => await Run(() => ChooseVictory(command));
            victoryPrompt.Controls.Add(button);
        }
        LayoutMissionResult();
    }

    private string[] MissionBriefings()
    {
        string scenario = battle.State.Scenario;
        if (!scenario.StartsWith("original:m", StringComparison.Ordinal) || !int.TryParse(scenario.AsSpan(10), out _))
            return [];
        if (!missionBriefings.TryGetValue(scenario, out var briefings))
        {
            missionBriefings[scenario] = briefings = battle.LegacyMissionBriefings().ToArray();
        }
        return briefings;
    }

    private string? MissionObjective()
    {
        if (battle.SceneObjectiveText is { } authored) return authored;
        var scene = content.Scenarios[battle.State.Scenario];
        if (scene.Escort is { } escort)
            return $"护送 {content.Units[escort.Blueprint].Name} 抵达 ({escort.Destination.X},{escort.Destination.Y})。补给车被摧毁即告失败。";
        if (battle.State.Mode != BattleMode.Campaign) return null;
        return currentObjective is { } current && current.Scenario == battle.State.Scenario ? current.Text : MissionBriefings().FirstOrDefault();
    }

    private Task ShowMissionObjective()
    {
        if (!playingStory && MissionObjective() is string text)
        {
            reviewingObjective = true;
            dialogue.ShowLines([new(text)]);
            dialogue.BringToFront();
        }
        return Task.CompletedTask;
    }

    private void LayoutBattleDialogue()
    {
        int Dpi(int pixels) => (int)Math.Round(pixels * DeviceDpi / 96f);
        if (!objectiveOpen)
        {
            dialogue.Dock = DockStyle.Bottom;
            dialogue.Height = Math.Clamp(canvas.Height / 4, 100, Math.Max(100, Dpi(260)));
            return;
        }
        dialogue.Dock = DockStyle.None;
        int width = Math.Max(1, Math.Min(Dpi(520), canvas.ClientSize.Width - Dpi(32)));
        int height = Math.Max(1, Math.Min(Dpi(260), canvas.ClientSize.Height - Dpi(32)));
        dialogue.SetBounds((canvas.ClientSize.Width - width) / 2, (canvas.ClientSize.Height - height) / 2, width, height);
    }

    private void QueueOpening()
    {
        long now = watch.ElapsedMilliseconds;
        foreach (var unit in battle.State.Units.Where(u => u.Alive && u.SlideFrom != null))
            animationTail = Math.Max(animationTail, QueueSlide(unit, unit.SlideFrom!, now));
        QueueStory(battle.OpeningPresentation);
        initialStory = playingStory;
        RefreshBattleMessages();
    }

    private int? VictoryTeam()
    {
        if (client != null) return battle.CanFinishVictory(client.Team) ? client.Team : null;
        if (room != null || controller.SelectedIndex == 1) return battle.CanFinishVictory(0) ? 0 : null;
        return battle.State.TurnOrder.Where(battle.CanFinishVictory).Select(team => (int?)team).FirstOrDefault();
    }

    private bool LocalDefeat() => room == null && client == null &&
        (battle.State.Mode != BattleMode.Free || controller.SelectedIndex == 1) &&
        battle.State.Winner is int rival && battle.State.Alliances.TryGetValue(0, out int friendly) && rival != friendly;

    private void RefreshBattleMessages()
    {
        var team = VictoryTeam();
        bool defeated = LocalDefeat();
        objectiveButton.Visible = MissionObjective() != null;
        cheatButton.Visible = room == null && client == null;
        cheatButton.Enabled = CanControl() && battle.State.Winner == null && !dialogue.Visible;
        finishCollection.Visible = battle.State.CollectingAfterVictory && team != null;
        AdvanceStory();
        victoryPrompt.Visible = !playingStory && !dialogue.Visible && watch.ElapsedMilliseconds >= animationTail &&
            (team != null || defeated) && !battle.State.CollectingAfterVictory;
        if (victoryPrompt.Visible)
        {
            UpdateBattleMusic(result: true);
            bool collect = !defeated && team is int winner && battle.CanChooseCollection(winner);
            victoryPrompt.Controls.OfType<Button>().First().Visible = collect;
            victoryPrompt.Controls.OfType<Label>().Single().Text = defeated ? "任务失败。" : "已达成任务目标。可以继续行动或结束关卡。";
            commandMenu.Hide(); victoryPrompt.BringToFront();
        }
    }

    private async Task ChooseVictory(string command)
    {
        int? winningTeam = VictoryTeam();
        if (LocalDefeat())
        {
            if (command != "finish-victory") return;
            if (battle.State.Mode != BattleMode.Free) { Close(); return; }
            winningTeam = battle.State.TurnOrder.Where(battle.CanFinishVictory).Select(team => (int?)team).FirstOrDefault();
        }
        if (winningTeam is not int team) return;
        ResetInteraction();
        if (await Send(battle.Command(command) with { Team = team }) && command == "finish-victory")
        {
            if (battle.State.Mode == BattleMode.Free)
            {
                string phase = battle.State.Winner == battle.State.Alliances.GetValueOrDefault(0) ? "success" : "failure";
                var lines = SceneRules.Dialogue(content.Scenarios[battle.State.Scenario], phase, BattleMode.Free, replay: false).ToArray();
                if (lines.Length > 0)
                {
                    freeResultDialogue = true;
                    dialogue.ShowLines(lines);
                    dialogue.BringToFront();
                    return;
                }
            }
            ShowMissionResult();
        }
    }

    private int ProfileTeam => client?.Team ?? (room == null && controller.SelectedIndex == 0 ? battle.State.Team : 0);

    private async Task EditBattleProfile()
    {
        if (dialogue.Visible || playingStory || victoryPrompt.Visible || watch.ElapsedMilliseconds < animationTail) return;
        var focused = Selected() ?? (hoverCell is Point cell ? View.At(cell.X, cell.Y) : null);
        if (focused != null && battle.State.Units.FirstOrDefault(u => u.Id == focused.Id) is { } unit)
            await EditBattleProfile(unit, automatic: false);
    }

    private async Task EditBattleProfile(TacticalUnit unit, bool automatic)
    {
        var blueprint = battle.Blueprint(unit);
        int controlledTeam = ProfileTeam;
        bool editable = unit is { Hp: > 0, Progress: not null } &&
            (unit.Team == controlledTeam || automatic && unit.Team == 0) &&
            (battle.State.Winner == null || automatic && battle.State.Winner == battle.State.Alliances[unit.Team]);
        var original = unit.Progress ?? CharacterProgress.From(blueprint);
        bool allowSorting = unit.Alive && unit.Team == controlledTeam && battle.State.Winner == null;
        using var panel = new CharacterPanel(content, blueprint, original, editable, unit, allowSorting: allowSorting, keepLearnedOnClose: automatic);
        if (GameKeyboard.ShowDialog(panel, this, keyboard) != DialogResult.OK) return;
        if (!editable && !allowSorting) return;
        var delta = panel.Draft.Allocated.Zip(original.Allocated, (after, before) => after - before).ToArray();
        bool changes = panel.FreeGrowth && (panel.Draft.HpOverride != original.HpOverride ||
            !(panel.Draft.StatOverrides ?? []).SequenceEqual(original.StatOverrides ?? []));
        if (editable && (delta.Any(n => n > 0) || panel.LearnedDuringEdit.Count != 0 || panel.SkillsDeleted || changes))
        {
            ResetInteraction();
            if (!automatic) selected = unit.Id;
            if (!await Send(battle.Command("allocate", unit.Id) with { Team = unit.Team, Allocation = delta, Learn = panel.FreeGrowth ? [] : [.. panel.LearnedDuringEdit], FreeGrowth = panel.FreeGrowth,
                SkillOverride = panel.FreeGrowth ? (panel.Draft.Skills ?? blueprint.Skills).ToArray() : null,
                StatOverrides = changes ? panel.Draft.StatOverrides : null, HpOverride = changes ? panel.Draft.HpOverride : null })) return;
        }
        var positions = Enumerable.Range(0, unit.Weapons.Count).ToList();
        for (int to = 0; allowSorting && to < panel.EquipmentOrder.Count; to++)
        {
            int from = positions.IndexOf(panel.EquipmentOrder[to]);
            if (from == to) continue;
            if (!await Send(battle.Command("reorder-weapon", unit.Id, x: to, weapon: from) with { Team = unit.Team })) return;
            positions.RemoveAt(from);
            positions.Insert(to, panel.EquipmentOrder[to]);
            ResetInteraction();
        }
    }

    private IEnumerable<FieldPickup> RemainingPickups() =>
        View.State.FieldPickups.Where(pickup => !View.State.CollectedPickups.Contains(pickup.Id) &&
            !TileStillVisible(pickup.X, pickup.Y, watch.ElapsedMilliseconds) &&
            (pickup.Item != null || pickup.MinimumMoney > 0) &&
            (!pickup.Legacy || revealPickups && room == null && client == null || OpenLegacyCrate(pickup)));

    private bool OpenLegacyCrate(FieldPickup pickup)
    {
        var original = content.Maps[content.Scenarios[View.State.Scenario].Map];
        int index = original.Index(pickup.X, pickup.Y);
        return View.DestructibleKind(pickup.X, pickup.Y) != 1 &&
            original.Terrain.Tiles.Any(tile => tile.Id == original.Layers[1][index] && tile.Destroyed is [1, ..]);
    }

    private void VerifyDialogueZoom(string output)
    {
        string path = Path.Combine(project, ".local", $"dialogue-zoom-smoke-{Guid.NewGuid():N}.txt");
        try
        {
            var zoom = new DialogueZoom(path);
            using var preview = new InlineDialogue { Content = content, Size = new(400, 260) };
            preview.BindZoom(zoom);
            preview.LineShown += line => preview.StyleForObjective(!line.Portrait.HasValue);
            Controls.Add(preview);
            preview.BringToFront();
            preview.ShowLines([new("第一条\n上", 1), new("第二条\n中", 2, true), new("第三条\n下"), new("第四条\n末", 1)]);
            var body = preview.Controls.OfType<LegacyDialogueText>().Single();
            var portrait = preview.Controls.OfType<DialoguePortrait>().Single();
            int LineHeight() => body.GetPositionFromCharIndex(body.TextLength - 1).Y - body.GetPositionFromCharIndex(0).Y;
            int initialHeight = LineHeight(), initialPortrait = portrait.Width;
            float initialButtonFont = preview.Next.Font.SizeInPoints;
            zoom.ApplyWheel(960);
            int zoomedHeight = LineHeight(), zoomedPortrait = portrait.Width;
            if (zoomedHeight <= initialHeight || zoomedPortrait <= initialPortrait ||
                preview.Next.Font.SizeInPoints <= initialButtonFont || preview.Next.Font.SizeInPoints != preview.History.Font.SizeInPoints ||
                new[] { preview.Next, preview.History }.Any(button =>
                    !new Rectangle(Point.Empty, button.ClientSize).Contains(new Rectangle(Point.Empty,
                        TextRenderer.MeasureText(button.Text, button.Font, Size.Empty, TextFormatFlags.SingleLine)))))
                throw new InvalidOperationException("剧情缩放没有同步更新文字、头像和按钮字号。");
            foreach (string message in new[] { "第二条", "第三条", "第四条" })
            {
                preview.Next.PerformClick();
                if (!body.Text.StartsWith(message, StringComparison.Ordinal) || LineHeight() != zoomedHeight ||
                    (portrait.HasPortrait && portrait.Width != zoomedPortrait))
                    throw new InvalidOperationException($"继续后没有保留剧情缩放：{message}。行高 {LineHeight()}，预期 {zoomedHeight}。");
            }
            using var image = new Bitmap(preview.Width, preview.Height);
            preview.DrawToBitmap(image, preview.ClientRectangle);
            image.Save(Path.Combine(output, "dialogue-zoom-continued.png"));
        }
        finally { File.Delete(path); }
    }

    private void BattleMessagesSmoke(string output)
    {
        VerifyDialogueZoom(output);
        void Assert(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        void Capture(string name)
        {
            using var frame = new Bitmap(Width, Height);
            DrawToBitmap(frame, new Rectangle(0, 0, Width, Height));
            frame.Save(Path.Combine(output, name));
        }
        void CaptureDialogue(string name)
        {
            using var frame = new Bitmap(dialogue.Width, dialogue.Height);
            dialogue.DrawToBitmap(frame, dialogue.ClientRectangle);
            frame.Save(Path.Combine(output, name));
        }

        battle = TacticalBattle.Create(content, "original:m0", mode: BattleMode.Campaign);
        selected = null; ResetInteraction(); UpdateState(); canvas.Fit(); QueueOpening();
        Assert(dialogue.Visible && dialogue.Parent == canvas, "战前对话未嵌入地图");
        var body = dialogue.Controls.OfType<LegacyDialogueText>().Single();
        long frozen = watch.ElapsedMilliseconds;
        System.Threading.Thread.Sleep(20);
        Assert(canvas.InputPaused?.Invoke() == true && watch.ElapsedMilliseconds == frozen, "对话期间战场未冻结");
        var opening = battle.OpeningDialogue().Where(line => !string.IsNullOrWhiteSpace(line.Text)).ToArray();
        bool checkedColors = false, checkedObjective = false;
        for (int i = 0; i < opening.Length; i++)
        {
            var line = opening[i];
            Assert(storyHistory.Count == i + 1 && storyHistory[^1] == line, "回顾漏记或提前收录了剧情");
            if (!checkedColors && line.Text.Contains("/c3381759/i", StringComparison.Ordinal))
            {
                Assert(body.Text.Contains("移动和攻击，", StringComparison.Ordinal) && !body.Text.Contains("/c", StringComparison.Ordinal),
                    "剧情正文直接显示了颜色控制符");
                void CheckColor(string token, Color expected)
                {
                    int start = body.Text.IndexOf(token, StringComparison.Ordinal);
                    Assert(start >= 0, "着色词未显示：" + token);
                    body.Select(start, token.Length);
                    Assert(body.SelectionColor.ToArgb() == expected.ToArgb(), "着色词的 RGB 不符合主版：" + token);
                }
                CheckColor("移动", Color.FromArgb(0x33, 0x99, 0xff));
                CheckColor("攻击", Color.FromArgb(0xff, 0x66, 0x66));
                CheckColor("和", Color.White);
                body.Select(0, 0);
                CaptureDialogue("battle-dialogue.png");
                string zoomPath = Path.Combine(project, ".local", $"dialogue-zoom-smoke-{Guid.NewGuid():N}.txt");
                var zoom = new DialogueZoom(zoomPath);
                try
                {
                    var lines = Enumerable.Range(1, 1500).Select(n => line with
                        { Text = $"{n}  {line.Text}", PortraitRight = n % 2 == 0 }).ToArray();
                    using var history = new DialogueHistoryForm(content, lines, zoom);
                    history.Show(this);
                    var view = history.Controls.OfType<DialogueHistoryView>().Single();
                    using var image = new Bitmap(history.Width, history.Height);
                    history.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                    var scroll = view.Controls.OfType<VScrollBar>().Single();
                    Assert(view.Controls.Count == 1 && view.FirstVisibleEntry > 1400 && scroll.Enabled,
                        "长篇剧情回顾没有直接打开到最新消息或为每条台词创建了单独的控件");
                    scroll.Value = scroll.Maximum / 2;
                    int anchor = view.FirstVisibleEntry, before = view.PortraitSize;
                    var elapsed = System.Diagnostics.Stopwatch.StartNew();
                    zoom.ApplyWheel(240);
                    history.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                    File.WriteAllText(Path.Combine(output, "dialogue-history-smoke.txt"),
                        $"{lines.Length} entries, zoom and repaint: {elapsed.ElapsedMilliseconds} ms");
                    Assert(view.FirstVisibleEntry == anchor && view.PortraitSize > before && new DialogueZoom(zoomPath).Percent == 120,
                        "长篇剧情回顾缩放没有保持阅读位置、同步放大头像或保存倍率");
                    image.Save(Path.Combine(output, "dialogue-history.png"));
                    history.Close();
                }
                finally { File.Delete(zoomPath); }
                checkedColors = true;
            }
            if (line.Text == MissionObjective())
            {
                Assert(objectiveOpen && dialogue.Dock == DockStyle.None &&
                    dialogue.Left == (canvas.ClientSize.Width - dialogue.Width) / 2, "任务目标未居中弹出");
                CaptureDialogue("mission-objective.png");
                checkedObjective = true;
            }
            canvas.AdvanceMessage?.Invoke();
            while (!dialogue.Visible && storyCues.Count > 0)
            {
                animationTail = 0;
                AdvanceStory();
            }
        }
        RefreshBattleMessages();
        Assert(!dialogue.Visible && checkedColors && checkedObjective, "实战未显示着色教学或原版任务目标");
        ShowMissionObjective().GetAwaiter().GetResult();
        Assert(dialogue.Visible && objectiveOpen && storyHistory.Count == opening.Length, "重看目标失败或重复写入剧情回顾");
        dialogue.Next.PerformClick();

        var missile = battle.State.Units.Single(u => u.Blueprint == "original:m0:unit:0");
        missile.Progress!.Experience = CharacterProgress.LevelThreshold(missile.Progress.Level) - 1;
        int missileSlot = missile.Weapons.FindIndex(slot => content.Weapons[slot.Definition].Type == 8);
        var missileTarget = battle.State.Units.First(u => u.Alive && battle.Hostile(missile, u));
        var cell = battle.WeaponRange(missile, missileSlot)
            .First(cell => battle.At(cell % battle.State.Map.Width, cell / battle.State.Map.Width) == null);
        missileTarget.X = cell % battle.State.Map.Width; missileTarget.Y = cell / battle.State.Map.Width;
        Assert(ApplyAnimated(battle, battle.Command("attack", missile.Id, target: missileTarget.Id, weapon: missileSlot)).Accepted
            && actions[missile.Id].Any(clip => clip.Code == 6), "主版导弹兵未播放 RK56 火箭动作");
        Assert(feedback.Any(entry => entry.Appearance == FloatAppearance.Experience && entry.X == missile.X && entry.Y == missile.Y) &&
            levelBanners.Any(entry => entry.X == missile.X && entry.Y == missile.Y) &&
            pendingAllocations.Contains(missile.Id), "经验、升级气泡或加点队列未绑定升级单位");
        actions.Clear(); motions.Clear(); feedback.Clear(); explosions.Clear(); impactEffects.Clear(); healthChanges.Clear(); levelBanners.Clear(); animationTail = 0;
        VerifyMapRefresh();

        battle = TacticalBattle.Create(content, "terrainlab:coop", 1);
        ResetInteraction(); UpdateState(); canvas.Fit(); canvas.SetScale(2);
        var shooter = battle.State.Units[0]; var ally = battle.State.Units[1]; var opponent = battle.State.Units[2];
        ally.X = opponent.X; ally.Y = opponent.Y + 1;
        int grenade = shooter.Weapons.FindIndex(slot => slot.Definition == "terrainlab:weapon:grenade");
        shooter.Weapons[grenade].AccuracyUpgrade = 100;
        var area = ApplyAnimated(battle, battle.Command("attack", shooter.Id, target: opponent.Id, weapon: grenade));
        var bubbles = feedback.Where(entry => entry.Appearance == FloatAppearance.Experience).ToArray();
        Assert(area.Accepted && bubbles.Select(entry => entry.Start).Distinct().Count() == 1 &&
            bubbles.Any(entry => entry.X == ally.X && entry.Y == ally.Y) &&
            !bubbles.Any(entry => entry.X == opponent.X && entry.Y == opponent.Y),
            "群攻友伤的经验应显示在友军头顶，敌军没有经验气泡。");
        long experienceStart = watch.ElapsedMilliseconds - LegacyFloatMotion.TickMilliseconds;
        for (int i = 0; i < feedback.Count; i++)
            if (feedback[i].Appearance == FloatAppearance.Experience) feedback[i] = feedback[i] with { Start = experienceStart };
        Capture("area-received-experience.png");
        actions.Clear(); feedback.Clear(); explosions.Clear(); impactEffects.Clear(); healthChanges.Clear(); animationTail = 0;

        battle = TacticalBattle.Create(content, "terrainlab:bridge"); ResetInteraction(); UpdateState(); canvas.Fit(); canvas.SetScale(2);
        var protectedUnit = battle.State.Units[1];
        QueueFeedback(new("hit", battle.State.Units[0].Id, protectedUnit.Id, Impact: ImpactKind.Ranged, ShowMiss: true),
            protectedUnit, watch.ElapsedMilliseconds, 0);
        Assert(feedback.Single().Appearance == FloatAppearance.Miss, "战意抵消伤害时没有显示原版 MISS。");
        feedback.Clear();
        var hits = ApplyAnimated(battle, battle.Command("cheat", target: "satellite"));
        var enemies = battle.State.Units.Where(u => u.Team != 0).ToArray();
        Assert(hits.Accepted && enemies.All(u => u.Hp == 1 && explosions[u.Id].Action == 15)
            && hits.Events.Where(e => e.Kind == "hit").All(e => feedback.Any(f => f.Text == e.Value.ToString())), "卫星作弊未同时显示伤害与爆炸");
        foreach (var enemy in enemies)
        {
            var health = healthChanges[enemy.Id].Single();
            Assert(feedback.Any(f => f.X == enemy.X && f.Y == enemy.Y && f.Start == health.Start)
                && DisplayHealth(enemy, health.Start - 1) == battle.MaxHp(enemy)
                && DisplayHealth(enemy, health.Start + HealthTransition / 2) is > 1
                && DisplayHealth(enemy, health.Start + HealthTransition) == 1, "浮字与血条下降不同步");
        }
        Capture("satellite-cheat.png");
        foreach (var enemy in enemies) enemy.Hp = 0;
        animationTail = 0; actions.Clear(); feedback.Clear(); explosions.Clear(); impactEffects.Clear(); healthChanges.Clear();
        RefreshBattleMessages();
        Assert(victoryPrompt.Visible, "敌方全灭后未显示战斗结束选项");
        Capture("victory-collection.png");
        ChooseVictory("collect-victory").GetAwaiter().GetResult();
        Assert(finishCollection.Visible && !victoryPrompt.Visible && battle.State.CollectingAfterVictory, "续战时未提供结束关卡入口");
        selected = battle.State.Units[0].Id;
        RootMenu().GetAwaiter().GetResult();
        Assert(commandMenu.Controls.OfType<Button>().Any(button => button.Text.StartsWith("攻击") && button.Enabled), "清场后范围武器应允许攻击空地");
        battle.State.Units[0].Ap = 0;
        RootMenu().GetAwaiter().GetResult();
        Assert(commandMenu.Controls.OfType<Button>().Any(button => button.Text.StartsWith("攻击") && !button.Enabled), "所有武器不可用时攻击入口仍可选");
        ChooseVictory("finish-victory").GetAwaiter().GetResult();
        Assert(!finishCollection.Visible && battle.State.VictoryConfirmed, "结束关卡未确认");
        if (missionResult.Visible) AdvanceMissionResult();

        battle = TacticalBattle.Create(content, "original:m0", mode: BattleMode.Campaign);
        battle.State.FoundMoney = 500;
        battle.State.FoundEquipment.Add(new("original:weapon:5", null));
        ShowMissionResult();
        Assert(missionResultTitle.Text == battleArt.PickupTitle && missionRewards.Items.Count > 1, "任务结算没有先展示奖励。");
        canvas.SetScale(2);
        float rewardFont = missionRewards.Font.Size;
        canvas.SetScale(4);
        Assert(missionRewards.Font.Size == 2 * rewardFont && missionResultTitle.Font.Size == missionRewards.Font.Size &&
            victoryPrompt.Controls.OfType<Label>().Single().Font.Size == missionRewards.Font.Size &&
            missionRewards.ItemHeight >= missionRewards.Font.Height, "战斗结束提示、奖励字号或行高未跟随画面倍率");
        canvas.SetScale(2);
        CaptureResult("mission-rewards.png");
        AdvanceMissionResult();
        Assert(missionResult.Visible && missionResultTitle.Text == "作战完成", "任务结算没有展示主版作战完成提示。");
        CaptureResult("mission-complete.png");
        AdvanceMissionResult();

        void CaptureResult(string name)
        {
            using var frame = new Bitmap(missionResult.Width, missionResult.Height);
            missionResult.DrawToBitmap(frame, new Rectangle(Point.Empty, frame.Size));
            frame.Save(Path.Combine(output, name));
        }

        void VerifyMapRefresh()
        {
            battle = TacticalBattle.Create(content, "original:m0");
            var supply = battle.State.FieldPickups.Single();
            Assert(!RemainingPickups().Any(), "原版供给箱打爆前不应显示拾取标记");
            revealPickups = true; Assert(RemainingPickups().Single().Id == supply.Id, "作弊未显示原版隐藏物品");
            revealPickups = false;
            var actor = battle.State.Units.Single(u => u.Blueprint == "original:m0:unit:1");
            var routes = new[] { (X: supply.X - 1, Y: supply.Y), (X: supply.X, Y: supply.Y - 1),
                (X: supply.X + 1, Y: supply.Y), (X: supply.X, Y: supply.Y + 1) };
            var approach = routes.First(p => battle.At(p.X, p.Y) == null && battle.TerrainCost(actor, p.X, p.Y) < 99);
            var origin = new[] { (X: approach.X - 1, Y: approach.Y), (X: approach.X, Y: approach.Y - 1),
                (X: approach.X + 1, Y: approach.Y), (X: approach.X, Y: approach.Y + 1) }
                .First(p => battle.At(p.X, p.Y) == null && p != (supply.X, supply.Y) && battle.TerrainCost(actor, p.X, p.Y) < 99);
            actor.X = origin.X; actor.Y = origin.Y;
            ResetInteraction(); selected = actor.Id; UpdateState();
            HandleCell(approach.X, approach.Y, MouseButtons.Left).GetAwaiter().GetResult();
            Assert(movePreview != null, "无法复现移动后攻击供给箱");
            animationTail = 0; actions.Clear(); motions.Clear();
            int slot = actor.Weapons.FindIndex(item => content.Weapons[item.Definition].Type == 0);
            Commit("attack", slot, x: supply.X, y: supply.Y).GetAwaiter().GetResult();
            Assert(ReferenceEquals(canvas.Map, battle.State.Map) && battle.DestructibleKind(supply.X, supply.Y) != 1 &&
                DisplayMapTile(supply.X, supply.Y, 1).HasValue && !RemainingPickups().Any(), "爆炸期间应保留原先图块及隐藏拾取标记");
            long effectEnd = breakingTiles[(supply.X, supply.Y)].End;
            Assert(TileStillVisible(supply.X, supply.Y, effectEnd - 1) && !TileStillVisible(supply.X, supply.Y, effectEnd),
                "旧图块应在原版爆炸帧播完时消失。");
            breakingTiles.Clear();
            Assert(RemainingPickups().Single().Id == supply.Id, "供给箱打爆后未显示原版拾取标记");
            selected = null; ResetInteraction(); animationTail = 0; actions.Clear(); impactEffects.Clear();
            var collector = battle.At(approach.X, approach.Y)!;
            collector.Acted = collector.Moved = false; collector.Ap = battle.MaxAp(collector);
            var pickup = ApplyAnimated(battle, battle.Command("move", collector.Id, supply.X, supply.Y));
            Assert(pickup.Accepted && pickup.Events.Any(e => e.Kind is "pickup" or "money") &&
                pickupBanners.Count > 0 && pickupBanners[0].End - pickupBanners[0].Start == 1200, "正式拾取后未播放原版奖励提示");
            var reward = pickupBanners[0];
            using var rewardImage = new Bitmap(canvas.Width, canvas.Height);
            using (var graphics = Graphics.FromImage(rewardImage))
                DrawPickupBanner(graphics, reward.Start);
            var popupBounds = new Rectangle(canvas.Width / 2 - 200, canvas.Height / 2 - 70, 400, 140);
            using var popup = rewardImage.Clone(popupBounds, rewardImage.PixelFormat);
            popup.Save(Path.Combine(output, "pickup-popup.png"));
            pickupBanners.Clear(); motions.Clear(); actions.Clear(); animationTail = 0;
        }
    }
}

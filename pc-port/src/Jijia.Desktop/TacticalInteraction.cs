using Jijia.Core;
using System.Drawing.Drawing2D;

namespace Jijia.Desktop;

public sealed partial class TacticalForm
{
    private readonly FlowLayoutPanel commandMenu = new() { Visible = false, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = false, Width = 326, AutoScroll = true, Padding = new Padding(6), BackColor = Color.FromArgb(30, 42, 54), BorderStyle = BorderStyle.FixedSingle };
    private readonly Dictionary<string, Bitmap> skillIcons = [];
    private readonly ToolTip menuTips = new() { AutoPopDelay = 20000 };
    private TacticalBattle? movePreview;
    private Point? moveDestination, hoverCell, confirmedAim;
    private string targetMode = "", targetSkill = "";
    private int targetSlot;
    private bool? targetAlternateMode;
    private long menuAfter;
    private long interactionRevision = -1;
    private TacticalBattle View => movePreview ?? battle;
    private enum FloatAppearance { Normal, Critical, Miss, Skill, Experience }
    private sealed record FloatingText(string Text, int X, int Y, FloatAppearance Appearance, int OffsetX, int OffsetY, long Start, IReadOnlyList<FloatFrame> Frames, string Skill);
    private readonly List<FloatingText> feedback = [];
    private (TacticalBattle? view, long revision, string unit, int slot, string mode, string skill, bool? alternateMode) rangeKey;
    private HashSet<int> rangeCells = [];
    private List<Point> rangeTargets = [];
    private readonly Dictionary<Control, (WeaponDefinition Weapon, WeaponState Slot, string? Reason)> attackRows = [];
    private Control? hoveredAttackRow;
    private bool ShowingForecast => commandMenu.Visible && commandMenu.Controls.Count > 0 && commandMenu.Controls[0] is BattleForecastCard;
    private void ResetInteraction()
    {
        movePreview = null; moveDestination = null; confirmedAim = null; targetMode = ""; targetAlternateMode = null; commandMenu.Visible = false; menuAfter = 0; interactionRevision = battle.State.Revision;
        canvas.Map = battle.State.Map;
        canvas.Invalidate();
    }
    private void PositionMenu()
    {
        if (!commandMenu.Visible || Selected() is not TacticalUnit u) return;
        if (ShowingForecast)
        {
            commandMenu.Location = new((canvas.Width - commandMenu.Width) / 2, (canvas.Height - commandMenu.Height) / 2);
            commandMenu.BringToFront();
            return;
        }
        var point = canvas.CellCenter(u.X + 1, u.Y);
        commandMenu.Location = new(Math.Clamp(point.X, 0, Math.Max(0, canvas.Width - commandMenu.Width)), Math.Clamp(point.Y - 20, 0, Math.Max(0, canvas.Height - commandMenu.Height)));
        commandMenu.BringToFront();
    }
    private void BeginMenu(string? title)
    {
        attackRows.Clear();
        SetAttackHover(null);
        targetMode = ""; commandMenu.SuspendLayout();
        foreach (Control c in commandMenu.Controls.Cast<Control>().ToArray()) c.Dispose();
        commandMenu.Controls.Clear();
        if (title != null)
        {
            var heading = new Label { Text = title, ForeColor = Color.Gold };
            heading.MouseDown += CancelMenuOnRightClick;
            commandMenu.Controls.Add(heading);
        }
        commandMenu.Visible = true;
    }
    private Button MenuButton(string title, Func<Task> click, string? reason = null, Bitmap? icon = null, string description = "")
    {
        var b = new LegacyMenuButton(menuArt) { Text = title + (reason == null ? "" : " · " + reason),
            Enabled = reason == null, TextAlign = ContentAlignment.MiddleLeft, MenuIcon = icon };
        menuTips.SetToolTip(b, description.Length == 0 ? b.Text : title + "\n" + description + (reason == null ? "" : "\n" + reason));
        b.Click += async (_, _) => await Run(click);
        b.MouseDown += CancelMenuOnRightClick;
        b.MouseMove += (_, _) => keyboardMenuActive = false;
        commandMenu.Controls.Add(b);
        return b;
    }
    private void LayoutCommandMenu()
    {
        commandMenu.SuspendLayout();
        if (ShowingForecast)
        {
            LayoutForecast((BattleForecastCard)commandMenu.Controls[0], (TableLayoutPanel)commandMenu.Controls[1]);
            commandMenu.ResumeLayout(true);
            PositionMenu();
            return;
        }
        commandMenu.Width = Math.Max(1, Math.Min(canvas.ClientSize.Width - 20, StatusPixels(410)));
        int rowWidth = Math.Max(1, commandMenu.ClientSize.Width - commandMenu.Padding.Horizontal -
            SystemInformation.VerticalScrollBarWidth - 6);
        foreach (Control row in commandMenu.Controls)
        {
            row.Width = rowWidth;
            row.Height = row is Label ? row.GetPreferredSize(new Size(rowWidth, 0)).Height + 12 :
                Math.Max(44, row.Font.Height + 20);
        }
        int height = commandMenu.Controls.Cast<Control>().Sum(row => row.Height + row.Margin.Vertical) + 20;
        commandMenu.Height = Math.Max(1, Math.Min(canvas.ClientSize.Height - 20, height));
        commandMenu.ResumeLayout(true);
        PositionMenu();
    }

    private void LayoutForecast(BattleForecastCard card, TableLayoutPanel buttons)
    {
        int chromeX = commandMenu.Padding.Horizontal + 2;
        int chromeY = commandMenu.Padding.Vertical + 2;
        int availableWidth = Math.Max(1, canvas.ClientSize.Width - 20 - chromeX);
        int availableHeight = Math.Max(1, canvas.ClientSize.Height - 20 - chromeY);
        var labels = buttons.Controls.Cast<Button>().Select(button => TextRenderer.MeasureText(button.Text, button.Font,
            Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix)).ToArray();
        int footerWidth = Math.Min(availableWidth, 2 * Math.Max(StatusPixels(56), labels.Max(size => size.Width) + 18));
        int footerHeight = Math.Max(StatusPixels(30), labels.Max(size => size.Height) + 12);
        int cardSpace = Math.Max(1, availableHeight - footerHeight - 6);
        // Map zoom is already expressed in screen pixels per source pixel, including when fitted to the viewport.
        float scale = Math.Min(canvas.Zoom, Math.Min(availableWidth / (float)BattleForecastCard.LogicalWidth,
            cardSpace / (float)BattleForecastCard.LogicalHeight));
        card.Size = new(Math.Max(1, (int)Math.Round(BattleForecastCard.LogicalWidth * scale)),
            Math.Max(1, (int)Math.Round(BattleForecastCard.LogicalHeight * scale)));
        buttons.Size = new(footerWidth, footerHeight);
        int width = Math.Max(card.Width, footerWidth);
        card.Margin = new Padding((width - card.Width) / 2, 0, 0, 6);
        buttons.Margin = new Padding((width - footerWidth) / 2, 0, 0, 0);
        commandMenu.Size = new(width + chromeX, Math.Min(availableHeight, card.Height + card.Margin.Vertical + buttons.Height) + chromeY);
    }

    private void MenuDone() { commandMenu.ResumeLayout(false); LayoutCommandMenu(); canvas.Invalidate(); }
    private Task RootMenu()
    {
        if (dialogue.Visible || playingStory || victoryPrompt.Visible || Selected() is not TacticalUnit u || !CanControl() || u.Acted)
        { commandMenu.Visible = false; return Task.CompletedTask; }
        BeginMenu($"{View.Blueprint(u).Name} · AP {u.Ap}");
        MenuButton("攻击", () => EquipmentMenu("attack"),
            AttackChoices(u).Any(choice => View.AttackMenuFailure(u, choice.Slot, choice.Alternate) == null) ? null : "没有可用武器");
        MenuButton("技能", SkillMenu, View.LearnedSkills(u).Count == 0 ? "尚未掌握技能" : null);
        MenuButton("物品", () => EquipmentMenu("item"));
        if (Enumerable.Range(0, u.Weapons.Count).Any(slot => View.ActionFailure(u, "reload", slot) == null))
            MenuButton("装填", () => EquipmentMenu("reload"));
        MenuButton("待机", () => Commit("wait"));
        MenuButton("状态", EditBattleProfile);
        MenuButton(movePreview != null || battle.CanCancelSkillMove(u) ? "取消 · 撤回移动" : "取消 · 返回移动选择", CancelMenu);
        MenuDone(); return Task.CompletedTask;
    }
    private IEnumerable<(int Slot, bool Alternate, WeaponDefinition Weapon)> AttackChoices(TacticalUnit unit)
    {
        for (int slot = 0; slot < unit.Weapons.Count; slot++)
        {
            string id = unit.Weapons[slot].Definition;
            var main = content.Weapons[id];
            if (main is { Combat: not null, Type: < 9 } && View.EquipmentVisible(unit, main)) yield return (slot, false, main);
            if (content.AlternateWeapon(id) is string alternate && content.Weapons[alternate] is { Combat: not null, Type: < 9 } mode &&
                View.EquipmentVisible(unit, mode)) yield return (slot, true, mode);
        }
    }
    private Task EquipmentMenu(string kind)
    {
        if (Selected() is not TacticalUnit u) return Task.CompletedTask;
        BeginMenu(kind == "attack" ? "选择武器" : kind == "item" ? "选择物品" : "选择装备");
        if (kind == "attack")
        {
            foreach (var (slot, alternate, mode) in AttackChoices(u))
            {
                string? reason = View.AttackMenuFailure(u, slot, alternate);
                var row = MenuButton(mode.Name, () =>
                {
                    targetSlot = slot;
                    targetAlternateMode = alternate;
                    BeginTarget(kind);
                    return Task.CompletedTask;
                }, reason, battleArt.ItemIcon(mode.Type),
                    description: $"AP {mode.ApCost} · 弹药 {CharacterPanel.BattleAmmoText(u.Weapons[slot].AvailableAmmo)}\n{mode.Description}");
                attackRows[row] = (mode, u.Weapons[slot], reason);
            }
            MenuButton("返回", RootMenu); MenuDone(); return Task.CompletedTask;
        }
        for (int i = 0; i < u.Weapons.Count; i++)
        {
            int slot = i; var w = content.Weapons[u.Weapons[i].Definition];
            if (!View.EquipmentVisible(u, w) || w.Item != null && u.Weapons[i].Ammo == 0) continue;
            if (kind == "item" ? w.Item == null : kind == "guard" ? w.Type != 9 : w.Combat == null || w.Type >= 9) continue;
            string title = $"{content.Weapons[u.Weapons[i].Definition].Name} · 数量 {CharacterPanel.BattleAmmoText(u.Weapons[i].AvailableAmmo)}";
            if (kind == "item") title += (w.Rule!.Target == "all-enemies" ? " · 敌方全体" : w.Rule.Target == "cell" ? " · 指定格子" : "") + (w.Rule.EndsAction ? " · 结束行动" : " · 继续行动");
            MenuButton(title, async () =>
            {
                targetSlot = slot;
                if (kind == "item" && w.Rule!.Target is not ("self" or "all-enemies" or "all-allies")) BeginTarget(kind);
                else await Commit(kind, slot);
            }, View.ActionFailure(u, kind, i), description: w.Description);
        }
        MenuButton("返回", RootMenu); MenuDone(); return Task.CompletedTask;
    }
    private Task ReorderEquipment()
    {
        int? controlled = room != null ? 0 : client != null ? client.Team : controller.SelectedIndex == 1 ? 0 : null;
        var units = battle.State.Units.Where(u => u.Hp > 0 && (controlled == null || controlled == u.Team)).ToArray();
        if (units.Length == 0) return Task.CompletedTask;
        using var dialog = new GameWindow { Text = "调整装备顺序", ClientSize = new(490, 340), StartPosition = FormStartPosition.CenterParent };
        var owners = Choice(360);
        owners.Dock = DockStyle.Top;
        owners.Items.AddRange(units.Select(u => (object)$"队伍 {u.Team} · {battle.Blueprint(u).Name}").ToArray());
        var list = new ListBox { Dock = DockStyle.Fill };
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42 };
        var up = new Button { Text = "上移", AutoSize = true };
        var down = new Button { Text = "下移", AutoSize = true };
        var close = new Button { Text = "关闭", AutoSize = true, DialogResult = DialogResult.OK };
        buttons.Controls.AddRange([up, down, close]);
        dialog.Controls.Add(list); dialog.Controls.Add(buttons); dialog.Controls.Add(owners);
        void RefreshList(int selection = 0)
        {
            list.Items.Clear();
            var unit = battle.State.Units.First(u => u.Id == units[owners.SelectedIndex].Id);
            list.Items.AddRange(unit.Weapons.Select(slot => (object)$"{content.Weapons[slot.Definition].Name} · 弹药／数量 {CharacterPanel.BattleAmmoText(slot.AvailableAmmo)}").ToArray());
            if (list.Items.Count > 0) list.SelectedIndex = Math.Clamp(selection, 0, list.Items.Count - 1);
        }
        async Task Move(int direction)
        {
            int from = list.SelectedIndex;
            int to = from + direction;
            if (from < 0 || to < 0 || to >= list.Items.Count) return;
            var unit = units[owners.SelectedIndex];
            buttons.Enabled = owners.Enabled = false;
            try
            {
                bool accepted = await Send(battle.Command("reorder-weapon", unit.Id, x: to, weapon: from) with { Team = unit.Team });
                if (accepted) { ResetInteraction(); UpdateState(); }
                RefreshList(accepted ? to : from);
            }
            catch (Exception error) { MessageBox.Show(dialog, error.Message, "排序失败"); }
            finally { buttons.Enabled = owners.Enabled = true; }
        }
        owners.SelectedIndexChanged += (_, _) => RefreshList();
        owners.SelectedIndex = Math.Max(0, Array.FindIndex(units, u => u.Id == selected));
        up.Click += async (_, _) => await Move(-1);
        down.Click += async (_, _) => await Move(1);
        dialog.ShowDialog(this);
        return Task.CompletedTask;
    }

    private async Task<TacticalCommand> SelectCounter(TacticalCommand command)
    {
        if (command.Kind != "attack" || command.Target.Length == 0 || client != null || room != null || smoke) return command;
        var actor = View.State.Units.FirstOrDefault(unit => unit.Id == command.Unit);
        var defender = View.State.Units.FirstOrDefault(unit => unit.Id == command.Target);
        if (actor == null || defender == null || defender.Team == 0 && autopilot.Checked || controller.SelectedIndex != 0 && defender.Team != 0 ||
            command.Weapon < 0 || command.Weapon >= actor.Weapons.Count ||
            View.Weapon(actor, command.Weapon, command.AlternateMode).Pattern is { Area.Count: > 0 }) return command;
        if (View.Preview(actor, defender, command.Weapon, command.AlternateMode) == null)
            return command with { ReactionSlot = -1 };
        var options = View.CounterOptions(defender, actor).ToArray();
        var option = options.Length > 0 ? await AskCounter(View.Blueprint(defender).Name, options) : null;
        return command with { ReactionSlot = option?.Slot ?? -1, ReactionAlternate = option?.Alternate ?? false };
    }

    private Task SkillMenu()
    {
        if (Selected() is not TacticalUnit u) return Task.CompletedTask;
        BeginMenu("选择技能");
        foreach (string id in View.LearnedSkills(u).OrderBy(id => content.Skills[id].Id).ThenBy(id => id, StringComparer.Ordinal))
        {
            var s = content.Skills[id]; var r = s.Rule!;
            MenuButton($"{s.Name} · AP {View.AbilityCost(u, r)}" + (r.Passive ? " · 被动" : r.EndsAction ? " · 结束行动" : " · 继续行动"), async () =>
            {
                targetSkill = id;
                if (r.Target is "self" or "all-enemies" or "all-allies") await Commit("skill", skill: id);
                else BeginTarget("skill");
            }, View.SkillFailure(u, id), SkillIcon(s), s.Description);
        }
        MenuButton("返回", RootMenu); MenuDone(); return Task.CompletedTask;
    }
    private Bitmap? SkillIcon(SkillDefinition skill)
    {
        int icon = skill.Icon; string key = skill.IconAssetVersion + ":" + skill.IconSheet + ":" + icon;
        if (skillIcons.TryGetValue(key, out var cached)) return cached;
        var image = SkillIconArt.Load(content, skill);
        if (image != null) skillIcons[key] = image;
        return image;
    }
    private void BeginTarget(string mode)
    {
        confirmedAim = null; targetMode = mode; commandMenu.Visible = false;
        info.Text = mode == "skill" && (movePreview != null || Selected() is { } unit && battle.CanCancelSkillMove(unit))
            ? "选择高亮范围内的目标；右键或 Esc 撤回移动。" : "选择高亮范围内的目标；右键或 Esc 返回指令菜单。";
        canvas.Invalidate();
    }
    private async void CancelMenuOnRightClick(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right) await Run(() => HandleCell(0, 0, MouseButtons.Right));
    }
    private async Task CancelMenu()
    {
        if (ShowingForecast) { BeginTarget("attack"); return; }
        var unit = Selected();
        bool canRestoreSkillMove = movePreview == null && unit != null && battle.CanCancelSkillMove(unit);
        bool cancelSkillTarget = targetMode == "skill" && (movePreview != null || canRestoreSkillMove);
        if (targetMode.Length > 0 && !cancelSkillTarget) { await RootMenu(); return; }
        if (canRestoreSkillMove)
        {
            if (await Send(battle.Command("cancel-skill-move", unit!.Id))) { ResetInteraction(); UpdateState(); }
            return;
        }
        bool deselect = movePreview == null && !commandMenu.Visible && menuAfter == 0;
        if (movePreview != null && selected != null)
        {
            motions.Remove(selected); actions.Remove(selected); animationTail = 0;
        }
        if (deselect) selected = null;
        ResetInteraction(); UpdateState();
    }
    private async Task Commit(string kind, int slot = 0, string target = "", string skill = "", int x = 0, int y = 0)
    {
        if (Selected() is not TacticalUnit unit) return;
        var command = battle.Command(kind, unit.Id, x, y, target, slot, skill);
        if (kind == "attack") command = command with { AlternateMode = targetAlternateMode };
        if (moveDestination is Point destination) command = command with { IncludesMove = true, MoveX = destination.X, MoveY = destination.Y };
        commandMenu.Visible = false;
        bool accepted = await Send(command);
        if (accepted) { ResetInteraction(); menuAfter = Math.Max(watch.ElapsedMilliseconds + 1, animationTail); }
        else await RootMenu();
    }
    private async Task HandleCell(int x, int y, MouseButtons button)
    {
        if (battlePaused || dialogue.Visible || playingStory || victoryPrompt.Visible) return;
        if (button == MouseButtons.Right) { await CancelMenu(); return; }
        if (ShowingForecast) return;
        if (button != MouseButtons.Left || watch.ElapsedMilliseconds < animationTail) return;
        if (!commandMenu.Visible && View.State.Map.Contains(x, y)) hoverCell = new Point(x, y);
        var at = View.At(x, y); var actor = Selected();
        if (targetMode.Length == 0 && pendingDefense == null && at != null && at.Team != ProfileTeam)
        {
            if (battle.State.Units.FirstOrDefault(unit => unit.Id == at.Id && unit.Alive) is { } opponent)
                await EditBattleProfile(opponent, automatic: false);
            return;
        }
        if (!CanControl()) return;
        if (targetMode.Length > 0 && actor != null)
        {
            string mode = targetMode; bool valid;
            if (mode == "attack") valid = View.CanAimAt(actor, targetSlot, x, y, targetAlternateMode);
            else
            {
                var r = mode == "skill" ? content.Skills[targetSkill].Rule! : content.Weapons[actor.Weapons[targetSlot].Definition].Rule!;
                valid = r.Target == "cell" ? View.State.Map.Contains(x, y) && View.AbilityRange(actor, r).Contains(View.State.Map.Index(x, y)) : at != null && View.AbilityTarget(actor, r, at);
            }
            if (!valid) { Write("目标不满足范围、阵营或效果条件。"); return; }
            if (mode == "attack" && at != null && View.Weapon(actor, targetSlot, targetAlternateMode).Pattern is not { Area.Count: > 0 } &&
                View.Preview(actor, at, targetSlot, targetAlternateMode) is { } shot)
            {
                ShowBattleForecast(actor, at, shot);
                return;
            }
            BeginMenu("确认目标"); targetMode = mode; confirmedAim = new Point(x, y);
            if (mode == "attack")
            {
                var preview = at == null ? null : View.Preview(actor, at, targetSlot, targetAlternateMode);
                string text = preview == null ? $"格子 ({x}, {y}) · 波及 {View.ImpactCells(actor, targetSlot, x, y, targetAlternateMode).Count} 格" : $"命中 {preview.Accuracy}% / 暴击 {preview.Critical}%\n伤害 {preview.Damage} × {preview.Hits} / AP {preview.ApCost}";
                commandMenu.Controls.Add(new Label { Text = text, ForeColor = Color.White });
            }
            MenuButton("确定", () => Commit(mode, targetSlot, at?.Id ?? "", mode == "skill" ? targetSkill : "", x, y));
            MenuButton("返回选择目标", () => { BeginTarget(mode); return Task.CompletedTask; }); MenuDone(); return;
        }
        if (at != null && at.Team == battle.State.Team)
        {
            if (at.Id != selected) { ResetInteraction(); selected = at.Id; UpdateState(); }
            else await RootMenu();
            return;
        }
        if (actor == null || at != null || !View.State.Map.Contains(x, y)) return;
        if (!battle.Reachable(battle.State.Units.First(u => u.Id == actor.Id)).TryGetValue(View.State.Map.Index(x, y), out var route) || route.Steps == 0) { Write("此位置受地形、占位、移动力或 AP 限制。"); return; }
        ResetInteraction(); movePreview = new TacticalBattle(content, battle.State); moveDestination = new(x, y);
        ApplyAnimated(movePreview, movePreview.Command("move", actor.Id, x, y));
        menuAfter = animationTail; UpdateState();
    }

    private void ShowBattleForecast(TacticalUnit actor, TacticalUnit target, AttackPreview shot)
    {
        var (counter, guarding) = View.PreviewReaction(target, actor);
        bool pending = (room != null || client != null || controller.SelectedIndex == 0 || target.Team == 0) && View.CounterOptions(target, actor).Any();
        BattleForecastSide Side(TacticalUnit unit, AttackPreview? preview) => new(View.Blueprint(unit).Name, unit.Hp, View.MaxHp(unit), preview);
        BeginMenu(null);
        targetMode = "attack";
        confirmedAim = new Point(target.X, target.Y);
        var card = new BattleForecastCard(battleArt, Side(actor, shot), Side(target, counter), guarding, pending)
            { AccessibleName = "战斗预览" };
        commandMenu.Controls.Add(card);
        var confirm = MenuButton("确定", () => Commit("attack", targetSlot, target.Id, x: target.X, y: target.Y));
        var cancel = MenuButton("取消", () => { BeginTarget("attack"); return Task.CompletedTask; });
        var buttons = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Margin = new Padding(3, 0, 3, 3) };
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        foreach (var (button, column) in new[] { (confirm, 0), (cancel, 1) })
        {
            button.Dock = DockStyle.Fill;
            button.TextAlign = ContentAlignment.MiddleCenter;
            buttons.Controls.Add(button, column, 0);
        }
        commandMenu.Controls.Add(buttons);
        card.MouseDown += CancelMenuOnRightClick;
        buttons.MouseDown += CancelMenuOnRightClick;
        MenuDone();
        confirm.Select();
    }
    private void InteractionTick()
    {
        if (counterChoice != null) return;
        if (interactionRevision != battle.State.Revision) ResetInteraction();
        if (menuAfter > 0 && watch.ElapsedMilliseconds >= menuAfter) { menuAfter = 0; _ = RootMenu(); }
        PositionMenu();
        var location = commandMenu.PointToClient(Cursor.Position);
        SetAttackHover(!commandMenu.Visible || attackRows.Count == 0 ? null :
            keyboardMenuActive ? GameKeyboard.SelectedControl(commandMenu, attackRows.Keys) :
            commandMenu.ClientRectangle.Contains(location) ? commandMenu.GetChildAtPoint(location, GetChildAtPointSkip.Invisible) : null);
    }

    private void SetAttackHover(Control? row)
    {
        if (row != null && !attackRows.ContainsKey(row)) row = null;
        if (row == hoveredAttackRow) return;
        hoveredAttackRow = row;
        if (row == null) { UpdateInfo(); info.Invalidate(); return; }
        var (weapon, slot, reason) = attackRows[row];
        int[] combat = weapon.Combat!;
        long power = weapon.Damage + (long)combat[8] * slot.DamageUpgrade;
        long accuracy = combat[1] + 5L * slot.AccuracyUpgrade;
        string range = weapon.Pattern is { UseOriginalRange: false, Range.Count: > 0 } pattern
            ? $"自定义 {pattern.Range.Count} 格" : $"{combat[4]}–{combat[5]}";
        string ammo = CharacterPanel.BattleAmmoText(slot.AvailableAmmo);
        info.Text = $"{weapon.Name} · 攻 {power}×{combat[2]} · 命中 {accuracy}% · 射程 {range} · AP {weapon.ApCost} · 重量 {combat[3]} · 弹药 {ammo}" +
            (reason == null ? "" : $" · {reason}") + (string.IsNullOrWhiteSpace(weapon.Description) ? "" : "\n" + weapon.Description);
        info.Invalidate();
    }
    private void DrawRange(Graphics g, TacticalUnit unit, float size)
    {
        var key = (View, View.State.Revision, unit.Id, targetSlot, targetMode, targetSkill, targetAlternateMode);
        if (rangeKey != key)
        {
            rangeKey = key; AbilityRule? rule = null;
            if (targetMode == "skill") rule = content.Skills[targetSkill].Rule;
            if (targetMode == "item") rule = content.Weapons[unit.Weapons[targetSlot].Definition].Rule;
            rangeCells = rule == null ? View.WeaponRange(unit, targetSlot, alternateMode: targetAlternateMode) : View.AbilityRange(unit, rule);
            rangeTargets = rule == null ? [] : View.State.Units.Where(t => View.AbilityTarget(unit, rule, t)).Select(t => new Point(t.X, t.Y)).ToList();
        }
        foreach (int cell in rangeCells) DrawRangeTile(g, cell % canvas.Map.Width, cell / canvas.Map.Width, size, false);
        if (targetMode == "attack" && (confirmedAim ?? hoverCell) is Point aim)
        {
            foreach (int cell in View.ImpactCells(unit, targetSlot, aim.X, aim.Y, targetAlternateMode))
                DrawRangeTile(g, cell % canvas.Map.Width, cell / canvas.Map.Width, size, true);
        }
        else if (targetMode is "item" or "skill")
        {
            var rule = targetMode == "skill" ? content.Skills[targetSkill].Rule! : content.Weapons[unit.Weapons[targetSlot].Definition].Rule!;
            if (rule.TargetRadius > 0 && (confirmedAim ?? hoverCell) is Point point && View.At(point.X, point.Y) is { } center && View.AbilityTarget(unit, rule, center))
            {
                foreach (var recipient in View.State.Units.Where(t => View.InAbilityArea(unit, rule, center, t)))
                    DrawRangeTile(g, recipient.X, recipient.Y, size, true);
            }
            else foreach (var target in rangeTargets) DrawRangeTile(g, target.X, target.Y, size, true);
        }
    }
    private void DrawRangeTile(Graphics g, int x, int y, float size, bool impact)
    {
        int left = (int)Math.Round(canvas.Pan.X + x * size), top = (int)Math.Round(canvas.Pan.Y + y * size);
        int right = (int)Math.Round(canvas.Pan.X + (x + 1) * size), bottom = (int)Math.Round(canvas.Pan.Y + (y + 1) * size);
        LegacyBattleArt.Draw(g, impact ? battleArt.RangeRed : battleArt.RangeBlue, Rectangle.FromLTRB(left, top, right, bottom));
    }
    private static readonly Point[] GunOffsets = [new(0, 0), new(12, 4), new(-12, 4), new(7, 8), new(-7, 8), new(15, 11), new(-15, 11), new(0, 13)];
    private static readonly Point[] FlameOffsets = [new(0, 0), new(13, 3), new(-13, 3), new(9, 10), new(-9, 10), new(16, 17), new(-16, 17), new(0, 25)];
    private static readonly int[] ImpactVelocities = [-3, -4, -4, -5, -5, -6, -6, -5];
    private static readonly int[] ImpactDrift = [0, 1, -1, 1, -1, 1, -1, 0];

    private long QueueFeedback(BattleEvent e, TacticalUnit unit, long start, int index, int weaponType = -1, GridOffset? anchor = null)
    {
        int x = 0, y = -6, velocity = -4, drift = 0;
        bool area = e.Impact is ImpactKind.Blast or ImpactKind.Splash;
        bool weapon = e.Impact is ImpactKind.Melee or ImpactKind.Ranged;
        if (!area && weapon)
        {
            int slot = index % GunOffsets.Length;
            switch (weaponType)
            {
                case 1 or 2:
                    x = GunOffsets[slot].X; y += GunOffsets[slot].Y - 6; velocity = -3;
                    break;
                case 0 or 3 or 6:
                    drift = ImpactDrift[slot]; velocity = ImpactVelocities[slot];
                    break;
                case 5:
                    x = FlameOffsets[slot].X; y += FlameOffsets[slot].Y - 4;
                    break;
            }
        }
        var appearance = e.ShowMiss ? FloatAppearance.Miss : e.Kind switch { "miss" => FloatAppearance.Miss, "skill" => FloatAppearance.Skill, "experience" => FloatAppearance.Experience, _ => e.Critical ? FloatAppearance.Critical : FloatAppearance.Normal };
        string text = appearance switch { FloatAppearance.Skill => content.Skills[e.Skill].Name, FloatAppearance.Experience => $"经验+{e.Value}",
            _ => Math.Abs((long)e.Value).ToString(System.Globalization.CultureInfo.InvariantCulture) };
        if (appearance == FloatAppearance.Skill)
        {
            velocity = -2;
            if (content.Skills[e.Skill].Icon >= 0) x = -7;
        }
        if (appearance == FloatAppearance.Experience) velocity = 0;
        var frames = LegacyFloatMotion.Build(velocity, drift);
        feedback.Add(new(text, anchor?.X ?? unit.X, anchor?.Y ?? unit.Y, appearance, x, y, start, frames, e.Skill));
        return start + (long)frames.Count * LegacyFloatMotion.TickMilliseconds;
    }

    private void DrawFeedback(Graphics g, long now)
    {
        int tick = LegacyFloatMotion.TickMilliseconds;
        feedback.RemoveAll(f => now - f.Start >= (long)f.Frames.Count * tick);
        float tile = canvas.Map.TileSize * canvas.Zoom;
        float logicalScale = tile / 24;
        int spriteScale = Math.Max(1, (int)Math.Round(logicalScale));
        var experienceBoxes = new List<Rectangle>();
        foreach (var f in feedback.Where(f => now >= f.Start))
        {
            var frame = f.Frames[(int)((now - f.Start) / tick)];
            float x = canvas.Pan.X + (f.X + .5f) * tile + (f.OffsetX + frame.X) * logicalScale;
            float bottom = canvas.Pan.Y + f.Y * tile + (f.OffsetY + frame.Y) * logicalScale;
            switch (f.Appearance)
            {
                case FloatAppearance.Miss:
                    var miss = battleArt.Miss;
                    LegacyBattleArt.Draw(g, miss, new((int)Math.Round(x) - miss.Width * spriteScale / 2,
                        (int)Math.Round(bottom) - miss.Height * spriteScale, miss.Width * spriteScale, miss.Height * spriteScale));
                    break;
                case FloatAppearance.Skill:
                    DrawSkillFeedback(g, f, x, bottom, logicalScale);
                    break;
                case FloatAppearance.Experience:
                    using (var font = FeedbackFont(logicalScale))
                    {
                        Size experienceSize = TextRenderer.MeasureText(f.Text, font);
                        int horizontal = (int)Math.Round(logicalScale * 4), vertical = (int)Math.Round(logicalScale * 2);
                        var box = new Rectangle((int)x - experienceSize.Width / 2 - horizontal, (int)bottom - experienceSize.Height - vertical,
                            experienceSize.Width + horizontal * 2, experienceSize.Height + vertical * 2);
                        while (experienceBoxes.Any(previous => previous.IntersectsWith(box))) box.Offset(0, -(box.Height + 2));
                        experienceBoxes.Add(box);
                        using var backdrop = new SolidBrush(Color.FromArgb(0x39, 0x59, 0x59));
                        g.FillRectangle(backdrop, box);
                        g.DrawRectangle(Pens.Black, box);
                        TextRenderer.DrawText(g, f.Text, font, box, Color.Yellow, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                    break;
                default:
                    battleArt.DrawNumber(g, f.Text, f.Appearance == FloatAppearance.Critical, x, bottom, spriteScale);
                    break;
            }
        }
    }

    private static Font FeedbackFont(float scale) => new("Microsoft YaHei UI", Math.Max(12, 11 * scale), FontStyle.Bold, GraphicsUnit.Pixel);

    private void DrawSkillFeedback(Graphics graphics, FloatingText feedback, float x, float bottom, float scale)
    {
        using var font = FeedbackFont(scale);
        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
        var extent = TextRenderer.MeasureText(graphics, feedback.Text, font, Size.Empty, flags);
        var icon = SkillIcon(content.Skills[feedback.Skill]);
        int Px(float value) => (int)Math.Round(value * scale);
        int iconWidth = icon == null ? 0 : Math.Max(1, Px(icon.Width / 2f));
        int iconHeight = icon == null ? 0 : Math.Max(1, Px(icon.Height / 2f));
        int iconSpace = icon == null ? 0 : iconWidth + Px(2);
        int height = Math.Max(extent.Height, iconHeight);
        int left = (int)Math.Round(x) - (extent.Width + iconSpace) / 2;
        int top = (int)Math.Round(bottom) - height;
        using var background = new SolidBrush(Color.FromArgb(0x39, 0x59, 0x59));
        var box = new Rectangle(left - Px(4), top - Px(2), extent.Width + iconSpace + Px(8), height + Px(4));
        graphics.FillRectangle(background, box);
        menuArt.DrawLabelFrame(graphics, box, scale, sides: true);
        if (icon != null) LegacyBattleArt.Draw(graphics, icon, new(left, top + (height - iconHeight) / 2, iconWidth, iconHeight));
        TextRenderer.DrawText(graphics, feedback.Text, font, new Point(left + iconSpace, top + (height - extent.Height) / 2), Color.Yellow, flags);
    }

    private void DrawExhaustedBadge(Graphics g, float x, float y, float tile)
    {
        var marker = battleArt.Spent;
        float scale = tile / 24;
        int width = Math.Max(1, (int)Math.Round(marker.Width * scale));
        int height = Math.Max(1, (int)Math.Round(marker.Height * scale));
        LegacyBattleArt.Draw(g, marker, new((int)Math.Round(x), (int)Math.Round(y + 22 * scale) - height, width, height));
    }
    private void InteractionSmoke(string output)
    {
        void Assert(bool valid, string message) { if (!valid) throw new InvalidOperationException(message); }
        void Capture(string name) { using var bitmap = new Bitmap(Width, Height); DrawToBitmap(bitmap, new Rectangle(0, 0, Width, Height)); bitmap.Save(Path.Combine(output, name)); }
        foreach (bool critical in new[] { false, true })
        {
            using var source = new Bitmap(content.ResolveAsset("primary", critical ? "chars.png" : "lchars.png"));
            foreach (int scale in new[] { 1, 2, 4 })
            {
                using var rendered = new Bitmap(70 * scale, 7 * scale);
                using (var graphics = Graphics.FromImage(rendered)) battleArt.DrawNumber(graphics, "0123456789", critical, 35 * scale, 7 * scale, scale);
                for (int i = 0; i < 10; i++)
                for (int y = 0; y < 7 * scale; y++)
                for (int x = 0; x < 7 * scale; x++)
                {
                    var expected = source.GetPixel(((i + 9) % 10) * 7 + x / scale, y / scale);
                    var actual = rendered.GetPixel(i * 7 * scale + x, y);
                    Assert(expected.A == 0 ? actual.A == 0 : expected.ToArgb() == actual.ToArgb(), "Digit atlas pixel mismatch");
                }
            }
        }
        battle = TacticalBattle.Create(content, "terrainlab:bridge", 1); ResetInteraction(); selected = battle.State.Units[0].Id;
        UpdateState(); canvas.Fit(); canvas.SetScale(2);
        using (var probe = new MapCanvas(battle.State.Map, tiles) { Size = new(621, 473) })
        {
            probe.Fit(); probe.SetScale(4);
            PointF oldPan = probe.Pan;
            probe.Size = new(874, 608);
            Assert(probe.Zoom == 4 && probe.Pan.X - oldPan.X == 126.5f && probe.Pan.Y - oldPan.Y == 67.5f, "Resize lost center anchor");
            probe.Size = Size.Empty;
            probe.Size = new(621, 473);
            Assert(probe.Pan == oldPan, "Restore moved the camera");
            float tile = probe.Map.TileSize * probe.Zoom;
            probe.Size = new Size((int)(3 * tile), (int)(3 * tile));
            probe.CenterOn(2, 2);
            var edge = probe.Cell(new Point(probe.Width - 1, probe.Height / 2));
            var next = new Point(edge.X + 1, edge.Y);
            Assert(probe.Map.Contains(next.X, next.Y), "The camera fixture needs a cell to the right of the viewport");
            var beforeScroll = probe.Pan;
            probe.EnsureCellVisible(next);
            Assert(probe.Pan.Y == beforeScroll.Y && probe.Pan.X < beforeScroll.X &&
                Math.Abs(probe.Pan.X + (next.X + 1) * tile - probe.Width) < .01f,
                "Keyboard camera must scroll just enough to show the target cell at the right edge");
            var visible = probe.Pan;
            probe.EnsureCellVisible(next);
            Assert(probe.Pan == visible, "A visible cursor should not scroll again");
        }
        HandleCell(1, 2, MouseButtons.Right).GetAwaiter().GetResult();
        Assert(selected == null && !commandMenu.Visible && movePreview == null, "Right-click did not clear the selected unit and movement range");
        HandleCell(1, 2, MouseButtons.Left).GetAwaiter().GetResult();
        Assert(Selected() == battle.State.Units[0], "Left-click did not select the unit after clearing selection");
        var inspected = battle.State.Units.First(unit => battle.Hostile(battle.State.Units[0], unit));
        string inspectionDigest = battle.State.Digest();
        bool readOnly = false;
        BeginInvoke(() =>
        {
            if (Application.OpenForms.OfType<CharacterPanel>().SingleOrDefault() is not { } profile) return;
            try
            {
                var tabs = profile.Controls.OfType<TabControl>().Single();
                var attributes = tabs.TabPages[0].Controls.OfType<DataGridView>().Single();
                var equipment = tabs.TabPages[2];
                tabs.SelectedTab = equipment;
                readOnly = profile.Draft.HomeBlueprint == inspected.Blueprint && attributes.Columns.Count == 2 &&
                    equipment.Controls.OfType<ListBox>().Single().Items.Count == inspected.Weapons.Count &&
                    !equipment.Controls.OfType<FlowLayoutPanel>().Any() &&
                    equipment.Controls.OfType<LegacyDialogueText>().Single().TextLength > 0;
                using var frame = new Bitmap(profile.Width, profile.Height);
                profile.DrawToBitmap(frame, new Rectangle(Point.Empty, frame.Size));
                frame.Save(Path.Combine(output, "opponent-profile.png"));
            }
            finally { profile.Close(); }
        });
        MoveBattleCursor(new(inspected.X, inspected.Y));
        HandleBattleKey(Keys.Divide, false);
        Assert(readOnly && battle.State.Digest() == inspectionDigest && Selected() == battle.State.Units[0],
            "敌方属性应以只读方式打开并保留我方选中状态。");
        var loader = Selected()!;
        var reloadable = loader.Weapons.First(w => content.Weapons[w.Definition].Combat is { } stats && stats[6] > 0);
        _ = RootMenu();
        bool OffersReload() => commandMenu.Controls.OfType<Button>().Any(button => button.Text == "装填");
        Assert(!OffersReload(), "弹药全满时不应显示装填");
        reloadable.Ammo--;
        _ = RootMenu();
        Assert(OffersReload(), "弹药未满且 AP 足够时应显示装填");
        int storedAp = loader.Ap; loader.Ap = 1;
        _ = RootMenu();
        Assert(!OffersReload(), "AP 不足时不应显示装填");
        loader.Ap = storedAp; reloadable.Ammo++;
        _ = RootMenu(); Capture("command-menu.png");
        _ = EquipmentMenu("attack");
        Assert(commandMenu.Controls.OfType<Button>().Any(button => !button.Enabled && button.Text.Contains("没有可攻击目标")), "Attack menu did not disable an out-of-range weapon");
        _ = SkillMenu(); Capture("skill-menu.png");
        foreach (var skill in content.Skills.Values) Assert(SkillIcon(skill) != null, "Missing original skill icon: " + skill.Name);
        int ap = Selected()!.Ap;
        Commit("skill", skill: "original:skill:39").GetAwaiter().GetResult();
        Assert(impactEffects is [{ Action: SkillEffectAction } activation] && activation.X == Selected()!.X &&
            feedback is [{ Skill: "original:skill:39", Appearance: FloatAppearance.Skill }] && feedback[0].Start == activation.Start,
            "Self skill did not queue its original sprite and icon bubble together");
        var cell = canvas.CellCenter(Selected()!.X, Selected()!.Y);
        using (var bitmap = new Bitmap(canvas.Width, canvas.Height))
        {
            canvas.DrawToBitmap(bitmap, canvas.ClientRectangle);
            var bounds = Rectangle.Intersect(canvas.ClientRectangle, new Rectangle(cell.X - 125, cell.Y - 110, 250, 165));
            using var crop = bitmap.Clone(bounds, bitmap.PixelFormat);
            crop.Save(Path.Combine(output, "skill-animation.png"));
        }
        animationTail = 0;
        impactEffects.Clear(); feedback.Clear();
        CancelMenu().GetAwaiter().GetResult(); Assert(Selected()!.Ap == ap - 2 && !Selected()!.Moved && !Selected()!.Acted, "Skill cancellation changed AP or activation");
        HandleCell(2, 2, MouseButtons.Left).GetAwaiter().GetResult();
        Assert(movePreview != null && Selected()!.X == 2 && battle.State.Units[0].X == 1, "Move preview mutated authority");
        motions.Clear(); actions.Clear(); animationTail = 0; _ = RootMenu(); Capture("moved-command-menu.png");
        Assert(!commandMenu.Controls.OfType<Button>().Any(button => button.Text == "移动"), "Movement menu stayed visible after moving");
        _ = SkillMenu();
        string interference = content.Skills["original:skill:42"].Name;
        commandMenu.Controls.OfType<Button>().Single(button => button.Text.StartsWith(interference + " · ", StringComparison.Ordinal)).PerformClick();
        Assert(targetMode == "skill", "技能列表未进入目标选择。");
        HandleCell(2, 2, MouseButtons.Right).GetAwaiter().GetResult();
        Assert(Selected() is { X: 1, Moved: false } restored && restored.Ap == ap - 2 && !commandMenu.Visible && targetMode == "" &&
            View.Reachable(restored).Count > 1, "右键取消技能选择应回到移动前并保留之前的技能。");
        Assert(info.Text.Split('\n') is [var context, var unitInfo] && context.Contains("第 1 轮") && unitInfo.Contains("HP") &&
            info.Height - info.Padding.Vertical >= 2 * info.LineHeight, "底部状态栏应为回合和单位信息各保留一行。");
        Capture("skill-move-cancel.png");
        HandleCell(2, 2, MouseButtons.Left).GetAwaiter().GetResult(); motions.Clear(); actions.Clear(); animationTail = 0;
        Commit("wait").GetAwaiter().GetResult(); Assert(battle.State.Units[0].X == 2 && battle.State.Units[0].Acted, "Atomic movement confirmation failed");
        HandleCell(2, 2, MouseButtons.Left).GetAwaiter().GetResult();
        Assert(!commandMenu.Visible && View.Reachable(Selected()!).Count == 0, "Spent unit drew an actionable range");
        Capture("spent-unit.png");
        battle = TacticalBattle.Create(content, "terrainlab:bridge", 1); ResetInteraction(); selected = battle.State.Units[0].Id;
        HandleCell(2, 2, MouseButtons.Left).GetAwaiter().GetResult();
        motions.Clear(); actions.Clear(); animationTail = 0;
        _ = SkillMenu();
        string boost = content.Skills["original:skill:39"].Name;
        commandMenu.Controls.OfType<Button>().Single(button => button.Text.StartsWith(boost + " · ", StringComparison.Ordinal)).PerformClick();
        Assert(Selected() is { X: 2, Moved: true } applied && battle.CanCancelSkillMove(applied), "使用加速后应保留撤回移动的入口。");
        HandleCell(2, 2, MouseButtons.Right).GetAwaiter().GetResult();
        Assert(Selected() is { X: 1, Moved: false } afterSkill && afterSkill.Ap == ap - 2 &&
            afterSkill.ActiveEffects.Any(effect => effect.Definition == "original:skill:39"), "撤回移动应退还移动 AP 并保留加速效果。");
        battle = TacticalBattle.Create(content, "terrainlab:bridge", 1); ResetInteraction(); feedback.Clear(); actions.Clear(); motions.Clear(); animationTail = 0;
        selected = battle.State.Units[0].Id; UpdateState(); targetSlot = 1; BeginTarget("attack");
        Capture("weapon-range.png");
        var actor = Selected()!; var target = battle.State.Units[2]; Assert(battle.Preview(actor, target, 1) != null, "Smoke attack has no legal target");
        int areaSlot = actor.Weapons.FindIndex(w => w.Definition == "terrainlab:weapon:grenade");
        if (areaSlot >= 0)
        {
            targetSlot = areaSlot;
            hoverCell = new Point(target.X - 1, target.Y);
            Assert(View.ImpactCells(actor, areaSlot, hoverCell.Value.X, hoverCell.Value.Y).Count == 5, "Area hover footprint did not resolve");
            Capture("area-hover.png");
            targetSlot = 1;
            hoverCell = null;
        }
        var before = battle.State.Revision;
        hoverCell = null;
        HandleBattleKey(Keys.Tab, false);
        Assert(hoverCell == new Point(target.X, target.Y), "Tab 应切换到武器射程内的目标。");
        HandleBattleKey(Keys.Space, false);
        Assert(ShowingForecast && battle.State.Revision == before &&
            commandMenu.Left == (canvas.Width - commandMenu.Width) / 2 && commandMenu.Top == (canvas.Height - commandMenu.Height) / 2,
            "战斗预览应居中显示，且确认前不提交攻击。");
        var forecast = commandMenu.Controls.OfType<BattleForecastCard>().Single();
        var forecastButtons = commandMenu.Controls.OfType<TableLayoutPanel>().Single();
        canvas.SetScale(1);
        Size originalCard = forecast.Size, originalButtons = forecastButtons.Size;
        Assert(originalCard == new Size(BattleForecastCard.LogicalWidth, BattleForecastCard.LogicalHeight),
            "画面 1× 时预览应按原版像素尺寸显示。");
        canvas.ZoomInterface!(480);
        Assert(forecast.Size == originalCard && forecastButtons.Height > originalButtons.Height,
            $"文字缩放应只放大预览按钮。卡片 {originalCard} → {forecast.Size}，按钮 {originalButtons} → {forecastButtons.Size}。");
        Size zoomedButtons = forecastButtons.Size;
        canvas.SetScale(2);
        Assert(forecast.Size == new Size(originalCard.Width * 2, originalCard.Height * 2) &&
            forecastButtons.Size == zoomedButtons && canvas.ClientRectangle.Contains(commandMenu.Bounds),
            "预览应随画面倍率放大，按钮尺寸应保留文字倍率。");
        using (var image = new Bitmap(commandMenu.Width, commandMenu.Height))
        {
            commandMenu.DrawToBitmap(image, commandMenu.ClientRectangle);
            image.Save(Path.Combine(output, "battle-forecast.png"));
        }
        canvas.ZoomInterface(-480);
        CancelMenu().GetAwaiter().GetResult();
        Assert(!commandMenu.Visible && targetMode == "attack" && battle.State.Revision == before, "取消预览应返回目标选择。");
        HandleCell(target.X, target.Y, MouseButtons.Left).GetAwaiter().GetResult();
        commandMenu.Controls.OfType<TableLayoutPanel>().Single().Controls.OfType<Button>().Single(button => button.Text == "确定").PerformClick();
        Assert(!commandMenu.Visible && feedback.Count > 0, "确认预览应执行攻击并产生战斗反馈。");
        for (int i = 0; i < feedback.Count; i++) feedback[i] = feedback[i] with { Start = watch.ElapsedMilliseconds - 600 + i * 260 };
        Capture("damage-numbers.png");
        var recipient = battle.State.Units[0];
        var hitCell = battle.State.Units[2];
        feedback.Clear();
        QueueFeedback(new("heal", recipient.Id, Value: 48, Impact: ImpactKind.Recovery), recipient, watch.ElapsedMilliseconds - 260, 0);
        QueueFeedback(new("hit", recipient.Id, hitCell.Id, 64, Critical: true, Impact: ImpactKind.Blast), hitCell, watch.ElapsedMilliseconds - 450, 0);
        QueueFeedback(new("miss", recipient.Id, battle.State.Units[1].Id, Impact: ImpactKind.Splash), battle.State.Units[1], watch.ElapsedMilliseconds - 260, 0);
        hoverCell = new Point(hitCell.X, hitCell.Y);
        Capture("impact-feedback.png");
        hoverCell = null;
        battle = TacticalBattle.Create(content, "original:m0", 1);
        ResetInteraction(); feedback.Clear(); actions.Clear(); impactEffects.Clear(); healthChanges.Clear(); animationTail = 0;
        var repairer = battle.State.Units.Single(unit => battle.Blueprint(unit).Sprite == "101");
        var ally = battle.State.Units.First(unit => unit.Team == repairer.Team && unit != repairer);
        ally.X = repairer.X + 1; ally.Y = repairer.Y; ally.Hp -= 300;
        Assert(ApplyAnimated(battle, battle.Command("skill", repairer.Id, target: ally.Id, skill: "original:skill:36")).Accepted,
            "Original repair cast failed");
        var clip = actions[repairer.Id].Single();
        Assert(clip is { Code: RepairAction, Left: false } && feedback is [{ Appearance: FloatAppearance.Normal, Text: "250" },
                { Appearance: FloatAppearance.Experience } xp] && xp.X == ally.X && xp.Y == ally.Y &&
            feedback[0].Start == clip.Start + 16 * LegacyFloatMotion.TickMilliseconds &&
            impactEffects is [{ Action: SkillEffectAction } repair] && repair.X == ally.X && repair.Y == ally.Y &&
            repair.Start == feedback[0].Start && healthChanges[ally.Id][0].Start == repair.Start,
            "Repair choreography did not follow the original machine's impact frame");

        battle = TacticalBattle.Create(content, "terrainlab:bridge", 1);
        ResetInteraction(); feedback.Clear(); actions.Clear(); impactEffects.Clear(); healthChanges.Clear(); animationTail = 0;
        actor = battle.State.Units[0]; target = battle.State.Units[2]; target.X = 3;
        actor.Weapons.Add(new() { Definition = "original:weapon:15", Ammo = 3 });
        actor.Weapons.Add(new() { Definition = "original:weapon:63", Ammo = 6 });
        selected = actor.Id; UpdateState();
        _ = RootMenu();
        Assert(!commandMenu.Controls.OfType<Button>().Any(button => button.Text.Contains("切换武器模式")), "Obsolete mode toggle still shown");
        _ = EquipmentMenu("attack");
        foreach (string name in new[] { "SW769霰弹枪", "SW769散射模式", "Z83狙击模式-黑", "Z83榴弹模式-白" })
            Assert(commandMenu.Controls.OfType<Button>().Any(button => button.Text == name || button.Text.StartsWith(name + " · ", StringComparison.Ordinal)), "Weapon mode name missing: " + name);
        SetAttackHover(commandMenu.Controls.OfType<Button>().First(button => button.Text.StartsWith("SW769散射模式", StringComparison.Ordinal)));
        Assert(info.Text.StartsWith("SW769散射模式") && info.Text.Contains("重量") && info.Text.Contains("弹药"), "武器选择没有更新底部详情。");
        using (var statusFrame = new Bitmap(info.Width, info.Height))
        {
            info.DrawToBitmap(statusFrame, new Rectangle(Point.Empty, statusFrame.Size));
            statusFrame.Save(Path.Combine(output, "weapon-status.png"));
        }
        float fontSize = info.Font.SizeInPoints, mapZoom = canvas.Zoom;
        int statusHeight = info.Height, iconSize = StatusPixels(32);
        canvas.ZoomInterface!(960);
        Assert(info.Font.SizeInPoints > fontSize && scenario.Font.SizeInPoints == info.Font.SizeInPoints &&
            info.Height > statusHeight && StatusPixels(32) > iconSize && mapZoom == canvas.Zoom &&
            commandMenu.Controls.OfType<Button>().All(row => row.Font.SizeInPoints == info.Font.SizeInPoints && row.Height > row.Font.Height) &&
            canvas.ClientRectangle.Contains(commandMenu.Bounds), "战斗界面缩放没有同步调整状态栏、顶部控件和攻击列表。");
        using (var frame = new Bitmap(Width, Height))
        {
            DrawToBitmap(frame, new Rectangle(Point.Empty, frame.Size));
            frame.Save(Path.Combine(output, "battle-interface-zoom.png"));
        }
        canvas.ZoomInterface(-960);
        SetAttackHover(null);
        HandleCell(2, 2, MouseButtons.Left).GetAwaiter().GetResult();
        Assert(movePreview != null, "Unable to preview the move before mode selection");
        animationTail = 0; _ = EquipmentMenu("attack");
        int shotgun = actor.Weapons.FindIndex(weapon => weapon.Definition == "original:weapon:15");
        var spread = commandMenu.Controls.OfType<Button>().Single(button => button.Text == "SW769散射模式");
        spread.PerformClick();
        Assert(targetSlot == shotgun && targetAlternateMode == true && targetMode == "attack" && !actor.Weapons[shotgun].Alternate,
            "Selecting the alternative mode did not enter targeting from the movement preview");
        HandleCell(target.X, target.Y, MouseButtons.Left).GetAwaiter().GetResult();
        commandMenu.Controls.OfType<Button>().Single(button => button.Text == "确定").PerformClick();
        Assert(battle.State.Journal is [{ Kind: "attack", IncludesMove: true, AlternateMode: true }] &&
            battle.State.Units[0].Weapons[shotgun] is { Ammo: 2, Alternate: false }, "Selected mode did not survive move and attack confirmation");
        File.WriteAllText(Path.Combine(output, "interaction-smoke.txt"), "PASS: original skill sprite and icon, repair pose and heal frame, FE weapon mode names, selecting a mode after previewing movement, original feedback, menus and atomic authority.");
        ResetInteraction(); feedback.Clear(); actions.Clear(); motions.Clear(); animationTail = 0;
        EffectsSmoke(output);
    }
}

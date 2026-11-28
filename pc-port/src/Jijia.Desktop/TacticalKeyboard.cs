using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class TacticalForm
{
    private readonly FlowLayoutPanel toolbar;
    private readonly Button resumeBattle;
    private bool battlePaused, historyOpen, keyboardMenuActive;
    private long pausedSync;

    private void UpdatePresentationPause()
    {
        if (battlePaused || historyOpen || dialogue.Visible || counterChoice != null) watch.Pause();
        else watch.Resume();
    }

    private void SetBattlePause(bool paused)
    {
        battlePaused = paused;
        resumeBattle.Visible = paused;
        commandMenu.Enabled = dialogue.Enabled = counterPrompt.Enabled = victoryPrompt.Enabled = missionResult.Enabled = !paused;
        UpdatePresentationPause();
        if (paused)
            resumeBattle.Select();
        else
            canvas.Focus();
        UpdateInfo();
        canvas.Invalidate();
    }

    private bool HandleBattleKey(Keys key, bool repeated)
    {
        if (closing || GameKeyboard.Find(keyboard, key) is not { } action) return false;
        if (repeated && !GameKeyboard.Repeats(action)) return true;
        var direction = GameKeyboard.Direction(action);
        if (action == GameKeyAction.Pause) { SetBattlePause(!battlePaused); return true; }
        if (action is GameKeyAction.TextSmaller or GameKeyAction.TextLarger)
        { dialogueZoom.ApplyWheel(action == GameKeyAction.TextLarger ? 120 : -120); return true; }
        if (GameKeyboard.EditingText(this)) return false;
        if (action is GameKeyAction.MapSmaller or GameKeyAction.MapLarger)
        {
            canvas.StepZoom(action == GameKeyAction.MapLarger, new(canvas.Width / 2, canvas.Height / 2));
            return true;
        }

        if (cheatMenu.Visible)
        {
            var items = cheatMenu.Items.OfType<ToolStripMenuItem>().Where(item => item.Available && item.Enabled).ToArray();
            var current = items.FirstOrDefault(item => item.Selected);
            if (action == GameKeyAction.Cancel) cheatMenu.Close();
            else if (action == GameKeyAction.Confirm) (current ?? items.FirstOrDefault())?.PerformClick();
            else if (direction.Y != 0 && items.Length > 0)
            {
                int index = current == null ? 0 : (Array.IndexOf(items, current) + direction.Y + items.Length) % items.Length;
                items[index].Select();
            }
            return true;
        }
        if (battlePaused)
        {
            var buttons = toolbar.Controls.Cast<Control>().Where(control => (control is Button || control == autopilot) && control.Visible && control.Enabled).ToArray();
            if (action == GameKeyAction.Cancel) SetBattlePause(false);
            else if (action == GameKeyAction.Confirm) GameKeyboard.Activate(GameKeyboard.SelectedControl(toolbar, buttons) ?? resumeBattle);
            else if (direction != Point.Empty) GameKeyboard.MoveFocus(toolbar, buttons, direction);
            return true;
        }
        if (counterChoice != null)
        {
            if (action == GameKeyAction.Cancel) CompleteCounterChoice(null);
            else if (action == GameKeyAction.Confirm)
            {
                if (GameKeyboard.SelectedControl(counterPrompt, GameKeyboard.MenuControls(counterPrompt).OfType<Button>()) is Button button)
                    button.PerformClick();
                else ConfirmCounterChoice();
            }
            else GameKeyboard.NavigateMenu(counterPrompt, action, repeated);
            return true;
        }
        if (dialogue.Visible)
        {
            if (action == GameKeyAction.Cancel && reviewingObjective) dialogue.Reset();
            else GameKeyboard.NavigateMenu(dialogue, action, repeated, dialogue.Next);
            return true;
        }
        if (missionResult.Visible)
        {
            if (action == GameKeyAction.Confirm) AdvanceMissionResult();
            return true;
        }
        if (victoryPrompt.Visible)
        {
            GameKeyboard.NavigateMenu(victoryPrompt, action, repeated, victoryPrompt.Controls.OfType<Button>().First());
            return true;
        }
        if (busy || playingStory || pendingDefense != null || watch.ElapsedMilliseconds < animationTail) return true;
        if (action == GameKeyAction.Cancel) { _ = Run(CancelMenu); return true; }
        if (action == GameKeyAction.Status)
        {
            var unit = hoverCell is Point at ? View.At(at.X, at.Y) : Selected();
            if (unit is { Alive: true })
                _ = Run(() => EditBattleProfile(battle.State.Units.First(candidate => candidate.Id == unit.Id), automatic: false));
            return true;
        }
        if (commandMenu.Visible)
        {
            if (action == GameKeyAction.Next)
            {
                if (targetMode.Length > 0) BeginTarget(targetMode);
                CycleBattleSelection();
            }
            else
            {
                keyboardMenuActive = true;
                GameKeyboard.NavigateMenu(commandMenu, action, repeated);
                SetAttackHover(GameKeyboard.SelectedControl(commandMenu, GameKeyboard.MenuControls(commandMenu)));
            }
            return true;
        }
        if (action == GameKeyAction.Next) { CycleBattleSelection(); return true; }
        if (direction != Point.Empty)
        {
            var cell = hoverCell ?? Point.Empty;
            var next = new Point(Math.Clamp(cell.X + direction.X, 0, View.State.Map.Width - 1),
                Math.Clamp(cell.Y + direction.Y, 0, View.State.Map.Height - 1));
            if (next != hoverCell) MoveBattleCursor(next);
            return true;
        }
        if (action == GameKeyAction.Confirm && hoverCell is Point target)
            _ = Run(() => HandleCell(target.X, target.Y, MouseButtons.Left));
        return true;
    }

    private void MoveBattleCursor(Point cell)
    {
        canvas.EnsureCellVisible(cell);
        PointAtCell(cell.X, cell.Y);
    }

    private void CycleBattleSelection()
    {
        if (!CanControl()) return;
        if (targetMode.Length > 0 && Selected() is { } actor)
        {
            var targets = KeyboardTargets(actor);
            if (targets.Count > 0)
                MoveBattleCursor(targets[(targets.IndexOf(hoverCell ?? new(-1, -1)) + 1) % targets.Count]);
            return;
        }
        var available = battle.State.Units.Where(unit => unit.Alive && !unit.Acted && unit.Team == battle.State.Team).ToArray();
        if (available.Length == 0) return;
        int current = Array.FindIndex(available, unit => hoverCell == new Point(unit.X, unit.Y));
        var next = available[(current + 1) % available.Length];
        selected = null;
        UpdateState();
        MoveBattleCursor(new(next.X, next.Y));
    }

    private List<Point> KeyboardTargets(TacticalUnit actor)
    {
        int width = View.State.Map.Width;
        Point PointOf(int index) => new(index % width, index / width);
        if (targetMode != "attack")
        {
            var rule = targetMode == "skill" ? content.Skills[targetSkill].Rule! : content.Weapons[actor.Weapons[targetSlot].Definition].Rule!;
            return rule.Target == "cell" ? View.AbilityRange(actor, rule).Order().Select(PointOf).ToList() :
                View.State.Units.Where(unit => View.AbilityTarget(actor, rule, unit)).Select(unit => new Point(unit.X, unit.Y)).ToList();
        }
        var range = View.WeaponRange(actor, targetSlot, requireUsable: true, alternateMode: targetAlternateMode)
            .Order().Select(PointOf).Where(cell => View.CanAimAt(actor, targetSlot, cell.X, cell.Y, targetAlternateMode)).ToArray();
        var direct = range.ToHashSet();
        var impactByCell = new Dictionary<Point, (Point Aim, int Distance)>();
        if (View.Weapon(actor, targetSlot, targetAlternateMode).Pattern is { Area.Count: > 0 })
        {
            foreach (var aim in range)
                foreach (int index in View.ImpactCells(actor, targetSlot, aim.X, aim.Y, targetAlternateMode))
                {
                    var cell = PointOf(index);
                    int distance = Math.Abs(cell.X - aim.X) + Math.Abs(cell.Y - aim.Y);
                    if (!impactByCell.TryGetValue(cell, out var best) || distance < best.Distance)
                        impactByCell[cell] = (aim, distance);
                }
        }
        var targets = View.State.Units.Where(unit => unit.Alive && View.Hostile(actor, unit)).Select(unit => new Point(unit.X, unit.Y))
            .Concat(actor.OriginalTeam != 2 ? direct.Concat(impactByCell.Keys).Distinct().Where(cell =>
                View.At(cell.X, cell.Y) == null && View.DestructibleKind(cell.X, cell.Y) is 1 or 2) : []);
        return targets.Select(cell => direct.Contains(cell) ? (Point?)cell : impactByCell.TryGetValue(cell, out var best) ? best.Aim : null)
            .OfType<Point>().Distinct().OrderBy(cell => cell.Y).ThenBy(cell => cell.X).ToList();
    }

    private void PointAtCell(int x, int y)
    {
        var map = View.State.Map;
        if (pendingDefense != null || commandMenu.Visible || !map.Contains(x, y)) return;
        hoverCell = new Point(x, y);
        var terrain = map.Terrain.At(map, x, y);
        var actor = Selected();
        var target = View.At(x, y);
        string details = $"格子 ({x},{y}) · 地形 {terrain?.Id.ToString() ?? "未知"} · 防御 {terrain?.Defense ?? 0} · 回避 {terrain?.Evasion ?? 0} · 地形回复 {terrain?.HpPercent ?? 0}%";
        if (actor != null) details += $" · 通行代价 {View.TerrainCost(actor, x, y)}";
        var contents = new List<string>();
        if (target != null)
        {
            contents.Add($"{View.Blueprint(target).Name} · 队伍 {target.Team} · HP {target.Hp}/{View.MaxHp(target)} · AP {target.Ap}/{View.MaxAp(target)}");
            if (target.Team != ProfileTeam && targetMode.Length == 0) contents.Add("可查看属性");
        }
        if (View.DestructibleKind(x, y) is 1 or 2) contents.Add("可攻击地图物件");
        foreach (var pickup in RemainingPickups().Where(p => p.X == x && p.Y == y))
            contents.Add(pickup.Item is string id ? $"可拾取 {content.Weapons[id].Name}" : $"可拾取 {pickup.MinimumMoney} 金");
        if (actor != null && targetMode == "attack" && View.CanAimAt(actor, targetSlot, x, y, targetAlternateMode))
            contents.Add($"波及 {View.ImpactCells(actor, targetSlot, x, y, targetAlternateMode).Count} 格");
        info.Text = contents.Count == 0 ? details : details + "\n" + string.Join(" · ", contents);
        info.Invalidate();
        canvas.Invalidate();
    }

    private void BattleKeyboardSmoke(string output)
    {
        void Check(bool passed, string message) { if (!passed) throw new InvalidOperationException(message); }
        selected = null;
        ResetInteraction();
        hoverCell = new(1, 1);
        HandleBattleKey(Keys.D, false);
        Check(hoverCell == new Point(2, 1) && info.Text.Contains("(2,1)"), "方向键没有更新战场光标和状态栏。");
        HandleBattleKey(Keys.Tab, false);
        var firstCursor = hoverCell;
        Check(selected == null && !commandMenu.Visible && hoverCell is Point firstCell &&
            battle.At(firstCell.X, firstCell.Y) is { Alive: true, Acted: false } first && first.Team == battle.State.Team,
            "Tab 应将光标移到可行动人员，并保持未选中状态。");
        HandleBattleKey(Keys.Tab, false);
        Check(selected == null && hoverCell is Point nextCell && battle.At(nextCell.X, nextCell.Y) is { Alive: true, Acted: false } next &&
            next.Team == battle.State.Team && (hoverCell != firstCursor ||
                battle.State.Units.Count(unit => unit.Alive && !unit.Acted && unit.Team == battle.State.Team) == 1),
            "再次按 Tab 应继续循环可行动人员。");
        HandleBattleKey(Keys.NumPad5, false);
        var actor = Selected();
        Check(actor != null && hoverCell == new Point(actor.X, actor.Y) && !commandMenu.Visible, "小键盘 5 应在确认后才选中单位。");
        HandleBattleKey(Keys.F1, false);
        Check(commandMenu.Visible, "第二次确认应打开指令菜单。");
        HandleBattleKey(Keys.F2, false);
        Check(!commandMenu.Visible && Selected() == actor, "取消键未从指令菜单退回地图。");
        canvas.SetScale(2);
        HandleBattleKey(Keys.Add, false);
        Check(canvas.Zoom == 4, "小键盘 + 未放大画面。");
        HandleBattleKey(Keys.Subtract, false);
        int previous = dialogueZoom.Percent;
        HandleBattleKey(Keys.Control | Keys.Oemplus, false);
        Check(canvas.Zoom == 2 && dialogueZoom.Percent == previous + 10, "Ctrl++ 应单独放大文字。");
        HandleBattleKey(Keys.Control | Keys.OemMinus, false);
        var cell = hoverCell;
        HandleBattleKey(Keys.Multiply, false);
        long frozen = watch.ElapsedMilliseconds;
        HandleBattleKey(Keys.Multiply, true);
        HandleBattleKey(Keys.Right, false);
        Check(battlePaused && watch.ElapsedMilliseconds == frozen && hoverCell == cell, "暂停后应冻结演出和战场光标。");
        Check(GameKeyboard.SelectedControl(toolbar, toolbar.Controls.OfType<Button>()) is Button focused && focused != resumeBattle,
            "暂停后的方向键应导航顶部按钮。");
        using (var image = new Bitmap(Width, Height))
        {
            DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
            image.Save(Path.Combine(output, "battle-keyboard-paused.png"));
        }
        HandleBattleKey(Keys.Multiply, false);
        Check(!battlePaused && canvas.InputPaused?.Invoke() != true, "再次按暂停键未恢复战场。");
        selected = null;
        ResetInteraction();
    }
}

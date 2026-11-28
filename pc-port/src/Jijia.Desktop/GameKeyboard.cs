using System.Globalization;

namespace Jijia.Desktop;

internal enum GameKeyAction
{
    Confirm, Cancel, Up, Left, Down, Right, Next, Status, Pause, MapSmaller, MapLarger, TextSmaller, TextLarger
}

internal sealed class GameKeyboard : IMessageFilter
{
    private readonly Form form;
    private readonly Func<Keys, bool, bool> route;

    private GameKeyboard(Form form, Func<Keys, bool, bool> route)
    {
        this.form = form;
        this.route = route;
    }

    internal static void Attach(Form form, Func<Keys, bool, bool> route)
    {
        var filter = new GameKeyboard(form, route);
        Application.AddMessageFilter(filter);
        form.Disposed += (_, _) => Application.RemoveMessageFilter(filter);
    }

    public bool PreFilterMessage(ref Message message) =>
        message.Msg is 0x100 or 0x104 && Form.ActiveForm == form &&
        route((Keys)(int)message.WParam | Control.ModifierKeys, (message.LParam.ToInt64() & (1L << 30)) != 0);

    internal static bool IsCaptureKey(Keys key) => (key & Keys.KeyCode) is not
        (Keys.None or Keys.ControlKey or Keys.ShiftKey or Keys.Menu or Keys.LWin or Keys.RWin);

    internal static (GameKeyAction Action, string Name, Keys[] Keys)[] Defaults =>
    [
        (GameKeyAction.Confirm, "确认", [Keys.Enter, Keys.F1, Keys.Space, Keys.NumPad5]),
        (GameKeyAction.Cancel, "取消", [Keys.F2, Keys.Escape, Keys.Back]),
        (GameKeyAction.Up, "向上", [Keys.Up, Keys.W, Keys.NumPad8]),
        (GameKeyAction.Left, "向左", [Keys.Left, Keys.A, Keys.NumPad4]),
        (GameKeyAction.Down, "向下", [Keys.Down, Keys.S, Keys.NumPad2]),
        (GameKeyAction.Right, "向右", [Keys.Right, Keys.D, Keys.NumPad6]),
        (GameKeyAction.Next, "下一单位／目标", [Keys.Tab]),
        (GameKeyAction.Status, "单位状态", [Keys.Divide]),
        (GameKeyAction.Pause, "暂停／恢复", [Keys.Multiply, Keys.Shift | Keys.D8]),
        (GameKeyAction.MapSmaller, "缩小画面", [Keys.OemMinus, Keys.Subtract]),
        (GameKeyAction.MapLarger, "放大画面", [Keys.Oemplus, Keys.Shift | Keys.Oemplus, Keys.Add]),
        (GameKeyAction.TextSmaller, "缩小文字", [Keys.Control | Keys.OemMinus, Keys.Control | Keys.Subtract]),
        (GameKeyAction.TextLarger, "放大文字", [Keys.Control | Keys.Oemplus, Keys.Control | Keys.Shift | Keys.Oemplus, Keys.Control | Keys.Add])
    ];

    internal static Dictionary<GameKeyAction, Keys[]> Bindings(Dictionary<GameKeyAction, Keys[]>? saved)
    {
        var result = Defaults.ToDictionary(row => row.Action, row => saved?.GetValueOrDefault(row.Action) ?? row.Keys);
        var used = new HashSet<Keys>();
        foreach (var (action, keys) in result)
            if (keys.Any(key => !IsCaptureKey(key) || !Enum.IsDefined(key & Keys.KeyCode) ||
                (key & ~(Keys.KeyCode | Keys.Shift | Keys.Control | Keys.Alt)) != 0 || !used.Add(key)))
                throw new InvalidDataException($"键位设置中「{Defaults.First(row => row.Action == action).Name}」含无效或重复按键。");
        return result;
    }

    internal static GameKeyAction? Find(Dictionary<GameKeyAction, Keys[]> bindings, Keys key)
    {
        foreach (var (action, keys) in bindings)
            if (keys.Contains(key)) return action;
        return null;
    }

    internal static string KeyName(Keys key)
    {
        var code = key & Keys.KeyCode;
        string label = code switch
        {
            Keys.Divide => "小键盘 /", Keys.Multiply => "小键盘 *", Keys.Add => "小键盘 +",
            Keys.Subtract => "小键盘 -", Keys.Oemplus => "+/=", Keys.OemMinus => "-",
            Keys.Space => "空格", Keys.Back => "退格", Keys.Escape => "Esc",
            >= Keys.NumPad0 and <= Keys.NumPad9 => "小键盘 " + (code - Keys.NumPad0).ToString(CultureInfo.InvariantCulture),
            >= Keys.D0 and <= Keys.D9 => (code - Keys.D0).ToString(CultureInfo.InvariantCulture),
            _ => code.ToString()
        };
        return ((key & Keys.Control) != 0 ? "Ctrl+" : "") + ((key & Keys.Alt) != 0 ? "Alt+" : "") +
            ((key & Keys.Shift) != 0 ? "Shift+" : "") + label;
    }

    internal static Point Direction(GameKeyAction action) => action switch
    {
        GameKeyAction.Up => new(0, -1), GameKeyAction.Down => new(0, 1),
        GameKeyAction.Left => new(-1, 0), GameKeyAction.Right => new(1, 0), _ => Point.Empty
    };

    internal static bool Repeats(GameKeyAction action) => Direction(action) != Point.Empty ||
        action is GameKeyAction.MapSmaller or GameKeyAction.MapLarger or GameKeyAction.TextSmaller or GameKeyAction.TextLarger;

    internal static IEnumerable<Control> MenuControls(Control root)
    {
        foreach (Control child in root.Controls.Cast<Control>().OrderBy(control => control.TabIndex))
        {
            if (!child.Visible || !child.Enabled) continue;
            if (child is ButtonBase or ComboBox or ListBox or NumericUpDown or ListView or TabControl) yield return child;
            if (child is not (ComboBox or ListBox or NumericUpDown or ListView))
                foreach (var descendant in MenuControls(child)) yield return descendant;
        }
    }

    internal static Control? SelectedControl(Control root, IEnumerable<Control> controls)
    {
        var focused = controls.FirstOrDefault(control => control.Focused);
        if (focused != null) return focused;
        var active = root.FindForm()?.ActiveControl;
        while (active is ContainerControl { ActiveControl: { } child }) active = child;
        return controls.FirstOrDefault(control => control == active || control is not TabControl &&
            (control.ContainsFocus || active != null && control.Contains(active)));
    }

    internal static void MoveFocus(Control root, IReadOnlyList<Control> controls, Point direction)
    {
        if (controls.Count == 0) return;
        var current = SelectedControl(root, controls);
        if (current == null) { controls[0].Select(); return; }
        Point Center(Control c) => root.PointToClient(c.PointToScreen(new(c.Width / 2, c.Height / 2)));
        var origin = Center(current);
        var next = controls.Where(control => control != current).Select(control =>
        {
            var center = Center(control);
            int dx = center.X - origin.X, dy = center.Y - origin.Y;
            return (Control: control, Forward: dx * direction.X + dy * direction.Y,
                Across: Math.Abs(dx * direction.Y - dy * direction.X));
        }).Where(candidate => candidate.Forward > 0).OrderBy(candidate => candidate.Across * 3L + candidate.Forward)
            .Select(candidate => candidate.Control).FirstOrDefault();
        next?.Select();
    }

    internal static void Activate(Control? control)
    {
        switch (control)
        {
            case Button button: button.PerformClick(); break;
            case CheckBox check: check.Checked = !check.Checked; break;
            case RadioButton radio: radio.Checked = true; break;
            case ComboBox combo: combo.DroppedDown = !combo.DroppedDown; break;
        }
    }

    internal static bool MoveSelection(Control? control, Point direction)
    {
        if (direction.Y != 0 && control is ListBox list)
        {
            int next = list.SelectedIndex < 0 ? 0 : list.SelectedIndex + direction.Y;
            if (next >= 0 && next < list.Items.Count) { list.SelectedIndex = next; return true; }
        }
        if (control is ComboBox { DroppedDown: true } combo)
        {
            if (direction.Y != 0 && combo.Items.Count > 0)
                combo.SelectedIndex = Math.Clamp(combo.SelectedIndex + direction.Y, 0, combo.Items.Count - 1);
            return true;
        }
        if (direction.X != 0 && control is TabControl { TabCount: > 0 } tabs)
        {
            tabs.SelectedIndex = Math.Clamp(tabs.SelectedIndex + direction.X, 0, tabs.TabCount - 1);
            return true;
        }
        return false;
    }

    internal static bool EditingText(ContainerControl root)
    {
        Control? active = root.ActiveControl;
        while (active != null)
        {
            if (active is TextBoxBase { ReadOnly: false } or NumericUpDown ||
                active is ComboBox { DropDownStyle: not ComboBoxStyle.DropDownList }) return true;
            active = active.Controls.Cast<Control>().FirstOrDefault(child => child.ContainsFocus);
        }
        return false;
    }

    internal static bool NavigateMenu(Control root, GameKeyAction action, bool repeated, Button? defaultButton = null)
    {
        var controls = MenuControls(root).Where(control => control.CanSelect).ToArray();
        var current = SelectedControl(root, controls);
        var direction = Direction(action);
        if (direction != Point.Empty)
        {
            if (!MoveSelection(current, direction)) MoveFocus(root, controls, direction);
            return true;
        }
        if (action == GameKeyAction.Next)
        {
            if (!repeated && controls.Length > 0) controls[(Array.IndexOf(controls, current) + 1) % controls.Length].Select();
            return true;
        }
        if (action != GameKeyAction.Confirm) return false;
        if (!repeated)
        {
            if (current is ListBox or ListView or TabControl)
                (defaultButton ?? controls.OfType<Button>().FirstOrDefault())?.Select();
            else Activate(current ?? defaultButton ?? controls.FirstOrDefault());
        }
        return true;
    }

    internal static DialogResult ShowDialog(Form dialog, Form owner, Dictionary<GameKeyAction, Keys[]> bindings)
    {
        Attach(dialog, (key, repeated) =>
        {
            if (EditingText(dialog) || Find(bindings, key) is not { } action) return false;
            if (action == GameKeyAction.Cancel)
            {
                if (!repeated)
                {
                    if (MenuControls(dialog).OfType<ComboBox>().FirstOrDefault(combo => combo.DroppedDown) is { } combo)
                        combo.DroppedDown = false;
                    else if (dialog.CancelButton is { } cancel) cancel.PerformClick();
                    else dialog.Close();
                }
                return true;
            }
            return NavigateMenu(dialog, action, repeated, dialog.AcceptButton as Button);
        });
        return dialog.ShowDialog(owner);
    }
}

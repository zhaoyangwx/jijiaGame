namespace Jijia.Desktop;

internal sealed class KeyBindingsForm : GameWindow
{
    internal Dictionary<GameKeyAction, Keys[]> Bindings { get; private set; }

    internal KeyBindingsForm(Dictionary<GameKeyAction, Keys[]>? saved)
    {
        Bindings = GameKeyboard.Bindings(saved);
        Text = "键位设置";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new(680, 450);
        MinimumSize = new(595, 390);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new(12) };
        layout.ColumnStyles.Add(new(SizeType.Percent, 40));
        layout.ColumnStyles.Add(new(SizeType.Percent, 60));
        layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.RowStyles.Add(new(SizeType.Percent, 100));
        layout.RowStyles.Add(new(SizeType.AutoSize));
        var actions = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false };
        var keys = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false };
        var options = GameKeyboard.Defaults;
        actions.Items.AddRange(options.Select(row => (object)row.Name).ToArray());
        layout.Controls.Add(new Label { Text = "功能", AutoSize = true }, 0, 0);
        layout.Controls.Add(new Label { Text = "已绑定按键", AutoSize = true }, 1, 0);
        layout.Controls.Add(actions, 0, 1);
        layout.Controls.Add(keys, 1, 1);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        layout.Controls.Add(buttons, 0, 2);
        layout.SetColumnSpan(buttons, 2);
        Controls.Add(layout);

        GameKeyAction Current() => options[actions.SelectedIndex].Action;
        void Refresh(int selected = -1)
        {
            keys.BeginUpdate();
            keys.Items.Clear();
            keys.Items.AddRange(Bindings[Current()].Select(key => (object)GameKeyboard.KeyName(key)).ToArray());
            keys.SelectedIndex = Math.Min(selected, keys.Items.Count - 1);
            keys.EndUpdate();
        }
        Button Add(string title, Action? click = null, DialogResult result = DialogResult.None)
        {
            var button = new Button { Text = title, AutoSize = true, DialogResult = result };
            if (click != null) button.Click += (_, _) => click();
            buttons.Controls.Add(button);
            return button;
        }
        var add = Add("添加按键", () =>
        {
            using var capture = new GameWindow { Text = "录入按键", ClientSize = new(430, 105), StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            var hint = new Label { Text = "按一个键，或同时按住 Ctrl、Shift、Alt 组合录入。", Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter };
            capture.Controls.Add(hint);
            var action = Current();
            GameKeyboard.Attach(capture, (key, repeated) =>
            {
                if (repeated || !GameKeyboard.IsCaptureKey(key)) return true;
                if (GameKeyboard.Find(Bindings, key) is { } assigned)
                {
                    hint.Text = GameKeyboard.KeyName(key) + " 已用于「" + options.First(row => row.Action == assigned).Name + "」。";
                    return true;
                }
                if (!Enum.IsDefined(key & Keys.KeyCode)) return true;
                Bindings[action] = [.. Bindings[action], key];
                capture.DialogResult = DialogResult.OK;
                return true;
            });
            if (capture.ShowDialog(this) == DialogResult.OK) Refresh(Bindings[action].Length - 1);
        });
        var remove = Add("删除所选", () =>
        {
            int index = keys.SelectedIndex;
            if (index < 0) return;
            Bindings[Current()] = Bindings[Current()].Where((_, i) => i != index).ToArray();
            Refresh(index);
        });
        Add("恢复默认键位", () => { Bindings = GameKeyboard.Bindings(null); Refresh(); });
        AcceptButton = Add("保存键位", result: DialogResult.OK);
        CancelButton = Add("取消", result: DialogResult.Cancel);
        actions.SelectedIndexChanged += (_, _) => Refresh();
        keys.SelectedIndexChanged += (_, _) => remove.Enabled = keys.SelectedIndex >= 0;
        add.TabIndex = 2;
        actions.SelectedIndex = 0;
        remove.Enabled = false;
    }
}

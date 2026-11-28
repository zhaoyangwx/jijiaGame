namespace Jijia.Desktop;

internal sealed record SceneChoice(string Id, string Name)
{
    public override string ToString() => Name;
}

internal sealed class SceneFields : GameWindow
{
    private readonly TableLayoutPanel fields = new() { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(10) };

    public SceneFields(string title, Font font)
    {
        Text = title;
        Font = font;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new(770, 720);
        MinimumSize = new(550, 410);
        fields.ColumnStyles.Add(new(SizeType.AutoSize));
        fields.ColumnStyles.Add(new(SizeType.Percent, 100));
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        scroll.Controls.Add(fields);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 43, FlowDirection = FlowDirection.RightToLeft };
        AcceptButton = new Button { Text = "确定", AutoSize = true, DialogResult = DialogResult.OK };
        CancelButton = new Button { Text = "取消", AutoSize = true, DialogResult = DialogResult.Cancel };
        actions.Controls.Add((Control)CancelButton);
        actions.Controls.Add((Control)AcceptButton);
        Controls.Add(scroll);
        Controls.Add(actions);
    }

    public void Row(string label, Control control)
    {
        int i = fields.RowCount++;
        fields.RowStyles.Add(new(SizeType.AutoSize));
        fields.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 9, 8, 4) }, 0, i);
        control.Dock = DockStyle.Top;
        fields.Controls.Add(control, 1, i);
    }

    public Button Button(string label, Action action)
    {
        var button = new Button { Text = label, AutoSize = true };
        button.Click += (_, _) => action();
        return button;
    }

    public TextBox TextBox(string label, string? initial, bool multiline = false)
    {
        var text = new TextBox { Text = initial ?? "", Multiline = multiline, Height = multiline ? 110 : 26,
            ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None };
        Row(label, text);
        return text;
    }

    public NumericUpDown Number(string label, int initial, int minimum, int maximum)
    {
        var number = new NumericUpDown { Minimum = minimum, Maximum = maximum, Value = Math.Clamp(initial, minimum, maximum) };
        Row(label, number);
        return number;
    }

    public CheckBox Toggle(string label, bool value)
    {
        var check = new CheckBox { Checked = value, AutoSize = true };
        Row(label, check);
        return check;
    }

    public Func<string> Choice(string label, (string Id, string Name)[] choices, string initial)
    {
        var combo = MakeChoice(choices, initial);
        Row(label, combo);
        return () => ReadChoice(combo);
    }

    public static string ReadChoice(ComboBox combo) => (combo.SelectedItem as SceneChoice)?.Id ?? "";

    public static ComboBox MakeChoice((string Id, string Name)[] choices, string initial)
    {
        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DropDownWidth = 430 };
        combo.Items.AddRange(choices.Select(item => new SceneChoice(item.Id, item.Name)).ToArray());
        var current = combo.Items.Cast<SceneChoice>().FirstOrDefault(item => item.Id == initial);
        if (current == null && initial.Length > 0) { current = new(initial, initial); combo.Items.Add(current); }
        if (current != null) combo.SelectedItem = current;
        else if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        return combo;
    }
}

internal sealed class SceneListControl<T> : UserControl
{
    private readonly ListBox list = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly List<T> records;
    private readonly Func<T, string> describe;
    private readonly Action? updated;

    public SceneListControl(List<T> records, Func<T, string> describe, Func<T, T?> edit, Func<T>? create, Action? updated, bool reorder, Func<T, string>? details = null)
    {
        Height = 245;
        this.records = records;
        this.describe = describe;
        this.updated = updated;
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        void Button(string name, Action action)
        {
            var button = new Button { Text = name, AutoSize = true };
            button.Click += (_, _) =>
            {
                try { action(); }
                catch (Exception error) { MessageBox.Show(this, error.Message, "场景编辑", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            };
            buttons.Controls.Add(button);
        }

        if (create != null) Button("新增", () => { if (edit(create()) is { } entry) { records.Add(entry); Modified(records.Count - 1); } });
        void Edit()
        {
            int index = list.SelectedIndex;
            if (index >= 0 && edit(records[index]) is { } changed) { records[index] = changed; Modified(index); }
        }
        Button("编辑／查看", Edit);
        if (reorder)
        {
            Button("删除", () => { int index = list.SelectedIndex; if (index >= 0) { records.RemoveAt(index); Modified(index); } });
            Button("上移", () => MoveRow(-1));
            Button("下移", () => MoveRow(1));
            EnableReordering();
        }
        list.DoubleClick += (_, _) =>
        {
            try { Edit(); }
            catch (Exception error) { MessageBox.Show(this, error.Message, "场景编辑", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        };
        Controls.Add(list);
        if (details != null)
        {
            var summary = new TextBox { ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Bottom, Height = 128, TabStop = false };
            list.SelectedIndexChanged += (_, _) => summary.Text = list.SelectedIndex < 0 ? "" : details(records[list.SelectedIndex]);
            Controls.Add(summary);
        }
        Controls.Add(buttons);
        RefreshRows();
    }

    public bool SelectRow(Func<T, bool> predicate)
    {
        int index = records.FindIndex(entry => predicate(entry));
        if (index < 0) return false;
        list.SelectedIndex = index;
        return true;
    }

    private void EnableReordering()
    {
        string format = "scene-list-" + Guid.NewGuid().ToString("N");
        Point start = Point.Empty;
        int dragIndex = -1;
        list.AllowDrop = true;
        list.MouseDown += (_, e) =>
        {
            start = e.Location;
            dragIndex = e.Button == MouseButtons.Left ? list.IndexFromPoint(e.Location) : -1;
        };
        list.MouseMove += (_, e) =>
        {
            if (dragIndex < 0 || e.Button != MouseButtons.Left) return;
            var size = SystemInformation.DragSize;
            if (Math.Abs(e.X - start.X) < size.Width / 2 && Math.Abs(e.Y - start.Y) < size.Height / 2) return;
            list.DoDragDrop(new DataObject(format, dragIndex.ToString(System.Globalization.CultureInfo.InvariantCulture)), DragDropEffects.Move);
            dragIndex = -1;
        };
        void CanDrop(object? _, DragEventArgs e) =>
            e.Effect = e.Data?.GetDataPresent(format) == true ? DragDropEffects.Move : DragDropEffects.None;
        list.DragEnter += CanDrop;
        list.DragOver += CanDrop;
        list.DragDrop += (_, e) =>
        {
            if (e.Data?.GetData(format) is not string data || !int.TryParse(data, out int from) || from < 0 || from >= records.Count) return;
            int to = list.IndexFromPoint(list.PointToClient(new(e.X, e.Y)));
            if (to < 0) to = records.Count - 1;
            if (from == to) return;
            T item = records[from];
            records.RemoveAt(from);
            records.Insert(to, item);
            Modified(to);
        };
    }

    private void MoveRow(int offset)
    {
        int from = list.SelectedIndex, to = from + offset;
        if (from < 0 || to < 0 || to >= records.Count) return;
        (records[to], records[from]) = (records[from], records[to]);
        Modified(to);
    }

    private void Modified(int index)
    {
        RefreshRows(index);
        updated?.Invoke();
    }

    public void RefreshRows(int index = 0)
    {
        list.BeginUpdate();
        list.Items.Clear();
        foreach (var entry in records) list.Items.Add(describe(entry));
        if (records.Count > 0) list.SelectedIndex = Math.Min(index, records.Count - 1);
        list.EndUpdate();
    }
}

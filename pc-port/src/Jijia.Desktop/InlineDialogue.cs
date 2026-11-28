using Jijia.Core;

namespace Jijia.Desktop;

internal sealed class InlineDialogue : Panel
{
    private readonly Queue<DialogueLine> pending = new();
    internal ContentRegistry? Content;
    private readonly DialoguePortrait portrait = new();
    private readonly LegacyDialogueText text = new() { Dock = DockStyle.Fill };
    private readonly TableLayoutPanel footer = new() { Dock = DockStyle.Bottom, Height = 42, ColumnCount = 2, RowCount = 1 };
    private DialogueZoom? zoom;
    private Font? buttonFont;
    internal readonly Button Next = new()
    {
        Text = "继续", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, Margin = Padding.Empty,
        BackColor = Color.FromArgb(44, 64, 82), ForeColor = Color.White
    };
    internal event Action? Finished;
    internal event Action<DialogueLine>? LineShown;
    internal event Action? HistoryRequested;
    internal readonly Button History = new()
    {
        Text = "剧情回顾", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, Margin = new Padding(6, 0, 0, 0),
        BackColor = Color.FromArgb(44, 64, 82), ForeColor = Color.White
    };

    public InlineDialogue()
    {
        Height = 150; Padding = new Padding(14); Visible = false;
        BackColor = text.BackColor;
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        footer.Controls.Add(Next, 0, 0);
        footer.Controls.Add(History, 1, 0);
        Controls.Add(text); Controls.Add(portrait); Controls.Add(footer);
        History.Click += (_, _) => HistoryRequested?.Invoke();
        Next.Click += (_, _) =>
        {
            if (pending.Count > 0) Present(pending.Dequeue());
            else { Reset(); Finished?.Invoke(); }
        };
        text.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) Next.PerformClick(); };
        portrait.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) Next.PerformClick(); };
        MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) Next.PerformClick(); };
    }

    public void ShowLines(IEnumerable<DialogueLine> lines)
    {
        foreach (var line in lines)
            if (!string.IsNullOrWhiteSpace(line.Text)) pending.Enqueue(line);
        if (Visible || pending.Count == 0) return;
        Present(pending.Dequeue());
        Visible = true;
        if (Dock != DockStyle.None) BringToFront();
    }

    public void Reset()
    {
        pending.Clear();
        portrait.Reset();
        Visible = false;
    }

    internal void BindZoom(DialogueZoom zoom)
    {
        this.zoom = zoom;
        text.BindZoom(zoom);
        portrait.BindZoom(zoom);
        zoom.Changed += ApplyButtonZoom;
        FontChanged += (_, _) => ApplyButtonZoom();
        ApplyButtonZoom();
    }

    private void ApplyButtonZoom()
    {
        var oldFont = buttonFont;
        buttonFont = new Font(Font.FontFamily, Font.SizeInPoints * zoom!.Factor, Font.Style);
        footer.SuspendLayout();
        footer.Font = buttonFont;
        var label = TextRenderer.MeasureText(History.Text, buttonFont, Size.Empty, TextFormatFlags.SingleLine);
        int padding = (int)Math.Round(8 * DeviceDpi / 96f);
        footer.Height = Math.Max(42, label.Height + padding);
        footer.ColumnStyles[1].Width = Math.Max(140, label.Width + History.Margin.Horizontal + padding);
        footer.ResumeLayout(true);
        oldFont?.Dispose();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        if (zoom != null) ApplyButtonZoom();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && zoom != null) zoom.Changed -= ApplyButtonZoom;
        base.Dispose(disposing);
        if (disposing) buttonFont?.Dispose();
    }

    internal void StyleForObjective(bool objective)
    {
        BorderStyle = objective ? BorderStyle.FixedSingle : BorderStyle.None;
        BackColor = text.BackColor = objective ? Color.FromArgb(0x39, 0x59, 0x59) : Color.FromArgb(29, 42, 54);
    }

    private void Present(DialogueLine line)
    {
        portrait.Present(Content, line);
        string message = line.Speaker is { Length: > 0 } name && !portrait.HasPortrait ? name + "：\r\n" + line.Text : line.Text;
        text.Present(message);
        LineShown?.Invoke(line);
    }

}

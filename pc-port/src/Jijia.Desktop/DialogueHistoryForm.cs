using System.Drawing.Drawing2D;
using System.Text;
using Jijia.Core;

namespace Jijia.Desktop;

internal sealed class DialogueHistoryForm : GameWindow
{
    private readonly DialogueHistoryView history;
    private readonly DialogueZoom zoom;

    public DialogueHistoryForm(ContentRegistry content, IReadOnlyList<DialogueLine> lines, DialogueZoom zoom)
    {
        this.zoom = zoom;
        Text = "剧情回顾";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new(780, 580);
        MinimumSize = new(420, 330);
        BackColor = Color.FromArgb(24, 34, 46);
        ForeColor = Color.White;
        Font = new Font("Microsoft YaHei UI", 11);
        var close = new Button
        {
            Text = "返回", Dock = DockStyle.Bottom, Height = 42, DialogResult = DialogResult.Cancel,
            BackColor = Color.FromArgb(44, 64, 82), FlatStyle = FlatStyle.Flat
        };
        CancelButton = close;
        history = new DialogueHistoryView(content, lines, zoom) { Dock = DockStyle.Fill };
        Controls.Add(history);
        Controls.Add(close);
        Shown += (_, _) => history.Focus();
    }

    internal void ShowWithKeyboard(Form owner, Dictionary<GameKeyAction, Keys[]> bindings)
    {
        GameKeyboard.Attach(this, (key, repeated) =>
        {
            switch (GameKeyboard.Find(bindings, key))
            {
                case GameKeyAction.Confirm or GameKeyAction.Cancel:
                    if (!repeated) Close();
                    return true;
                case GameKeyAction.Up: history.ScrollBy(-1); return true;
                case GameKeyAction.Down: history.ScrollBy(1); return true;
                case GameKeyAction.TextSmaller: zoom.ApplyWheel(-120); return true;
                case GameKeyAction.TextLarger: zoom.ApplyWheel(120); return true;
                default: return false;
            }
        });
        ShowDialog(owner);
    }
}

internal sealed class DialogueHistoryView : Control
{
    private sealed record Entry(string Text, (CharacterRange Range, Color Color)[] Highlights, int? Portrait, bool PortraitRight);
    private readonly Entry[] entries;
    private readonly int[] offsets;
    private readonly Dictionary<int, Bitmap> portraits = new();
    private readonly ContentRegistry content;
    private readonly DialogueZoom zoom;
    private readonly VScrollBar scroll = new() { Dock = DockStyle.Right, TabStop = false };
    private readonly ContextMenuStrip copyMenu = new();
    private readonly StringFormat format = new() { FormatFlags = StringFormatFlags.LineLimit };
    private Font? messageFont;
    private int measuredWidth;
    private bool layoutDirty = true;

    private int Px(int size) => (int)Math.Round(size * DeviceDpi / 96f);
    internal void ScrollBy(int direction) => SetOffset(scroll.Value + direction * scroll.SmallChange);
    private int CardWidth => Math.Max(1, ClientSize.Width - scroll.Width - Px(24));
    internal int PortraitSize => (int)Math.Round(36 * DeviceDpi / 96f * zoom.Factor);
    private int PortraitSpace => PortraitSize + Px(9);
    private int MaxOffset => Math.Max(0, offsets[^1] + Px(12) - ClientSize.Height);
    internal int FirstVisibleEntry => EntryAt(scroll.Value);

    internal DialogueHistoryView(ContentRegistry content, IReadOnlyList<DialogueLine> lines, DialogueZoom zoom)
    {
        this.content = content;
        this.zoom = zoom;
        entries = lines.Select(FormatEntry).ToArray();
        offsets = new int[entries.Length + 1];
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        TabStop = true;
        Controls.Add(scroll);
        scroll.ValueChanged += (_, _) => Invalidate();
        var copy = copyMenu.Items.Add("复制本条");
        copyMenu.Opening += (_, e) =>
        {
            int position = scroll.Value + PointToClient(Cursor.Position).Y;
            e.Cancel = position < offsets[0] || position >= offsets[^1];
            copy.Tag = e.Cancel ? null : entries[EntryAt(position)].Text;
        };
        copy.Click += (_, _) => { if (copy.Tag is string { Length: > 0 } text) Clipboard.SetText(text); };
        ContextMenuStrip = copyMenu;
        zoom.Changed += InvalidateLayout;
    }

    private static Entry FormatEntry(DialogueLine line)
    {
        var text = new StringBuilder();
        var highlights = new List<(CharacterRange, Color)>();
        if (!string.IsNullOrEmpty(line.Speaker)) text.Append(line.Speaker).Append('\n');
        foreach (var (segment, rgb) in LegacyDialogueText.Runs(line.Text))
        {
            if (rgb is int color && segment.Length > 0)
                highlights.Add((new CharacterRange(text.Length, segment.Length), Color.FromArgb(unchecked((int)0xff000000) | color)));
            text.Append(segment);
        }
        return new(text.ToString(), highlights.ToArray(), line.Portrait is >= 1 and <= 15 ? line.Portrait : null, line.PortraitRight);
    }

    private void InvalidateLayout()
    {
        layoutDirty = true;
        Invalidate();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        InvalidateLayout();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        InvalidateLayout();
    }

    private int EntryAt(int position)
    {
        if (entries.Length == 0) return 0;
        int index = Array.BinarySearch(offsets, position);
        return Math.Clamp(index >= 0 ? index : ~index - 1, 0, entries.Length - 1);
    }

    private int TextWidth(Entry entry) => Math.Max(1, CardWidth - Px(20) - (entry.Portrait.HasValue ? PortraitSpace : 0));

    private void LayoutEntries(Graphics graphics)
    {
        // Keep the reader at the same entry, or pinned to the latest message.
        bool atEnd = measuredWidth == 0 || scroll.Value >= scroll.Maximum - scroll.LargeChange + 1;
        int index = FirstVisibleEntry;
        int offset = scroll.Value - offsets[index];
        if (layoutDirty || measuredWidth != CardWidth)
        {
            messageFont?.Dispose();
            messageFont = new Font(Font.FontFamily, Font.SizeInPoints * zoom.Factor, Font.Style);
            offsets[0] = Px(12);
            for (int i = 0; i < entries.Length; i++)
            {
                var entry = entries[i];
                int textHeight = (int)Math.Ceiling(graphics.MeasureString(entry.Text, messageFont,
                    new SizeF(TextWidth(entry), int.MaxValue), format).Height) + Px(2);
                int height = Math.Max(textHeight, entry.Portrait.HasValue ? PortraitSize : 0);
                offsets[i + 1] = offsets[i] + height + Px(20) + Px(8);
            }
            measuredWidth = CardWidth;
            layoutDirty = false;
        }
        int viewportHeight = Math.Max(1, ClientSize.Height);
        int maximum = MaxOffset + viewportHeight - 1;
        if (scroll.Maximum != maximum || scroll.LargeChange != viewportHeight)
        {
            scroll.Maximum = maximum;
            scroll.LargeChange = viewportHeight;
        }
        scroll.Enabled = MaxOffset > 0;
        scroll.SmallChange = Math.Max(1, messageFont!.Height);
        int next = atEnd ? MaxOffset : offsets[index] + (index < entries.Length
            ? Math.Min(offset, offsets[index + 1] - offsets[index] - 1) : 0);
        SetOffset(next);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var graphics = e.Graphics;
        LayoutEntries(graphics);
        using var textBrush = new SolidBrush(ForeColor);
        if (entries.Length == 0)
        {
            graphics.DrawString("还没有已读剧情。", messageFont!, textBrush, Px(12), Px(12));
            return;
        }

        using var cardBrush = new SolidBrush(Color.FromArgb(29, 42, 54));
        int left = Px(12);
        int inset = Px(10);
        int top = scroll.Value;
        for (int i = EntryAt(top); i < entries.Length && offsets[i] - top < ClientSize.Height; i++)
        {
            var entry = entries[i];
            int y = offsets[i] - top;
            int height = offsets[i + 1] - offsets[i] - Px(8);
            graphics.FillRectangle(cardBrush, left, y, CardWidth, height);
            int textX = left + inset;
            if (entry.Portrait is int portrait)
            {
                if (!portraits.TryGetValue(portrait, out var image))
                    portraits.Add(portrait, image = DialoguePortrait.Load(content, portrait)!);
                int x = entry.PortraitRight ? left + CardWidth - inset - PortraitSize : textX;
                DialoguePortrait.Draw(graphics, image, new Rectangle(x, y + inset, PortraitSize, PortraitSize));
                if (!entry.PortraitRight) textX += PortraitSpace;
            }
            var bounds = new RectangleF(textX, y + inset, TextWidth(entry), height - 2 * inset);
            DrawText(graphics, entry, bounds, textBrush);
        }
    }

    private void DrawText(Graphics graphics, Entry entry, RectangleF bounds, Brush textBrush)
    {
        graphics.DrawString(entry.Text, messageFont!, textBrush, bounds, format);
        // GDI+ accepts up to 32 measurable ranges per call.
        foreach (var batch in entry.Highlights.Chunk(32))
        {
            format.SetMeasurableCharacterRanges(batch.Select(highlight => highlight.Range).ToArray());
            var regions = graphics.MeasureCharacterRanges(entry.Text, messageFont!, bounds, format);
            for (int i = 0; i < regions.Length; i++)
            {
                using var region = regions[i];
                using var brush = new SolidBrush(batch[i].Color);
                var state = graphics.Save();
                graphics.SetClip(region, CombineMode.Intersect);
                graphics.DrawString(entry.Text, messageFont!, brush, bounds, format);
                graphics.Restore(state);
            }
        }
    }

    private void SetOffset(int offset) => scroll.Value = Math.Clamp(offset, 0, MaxOffset);

    protected override void WndProc(ref Message message)
    {
        const int mouseWheel = 0x020a, controlKey = 0x0008;
        if (message.Msg == mouseWheel && (message.WParam.ToInt64() & controlKey) != 0)
        {
            zoom.ApplyWheel(unchecked((short)(message.WParam.ToInt64() >> 16)));
            message.Result = IntPtr.Zero;
            return;
        }
        base.WndProc(ref message);
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        int lines = SystemInformation.MouseWheelScrollLines;
        int distance = lines < 0 ? ClientSize.Height : lines * scroll.SmallChange;
        SetOffset(scroll.Value - e.Delta * distance / 120);
        if (e is HandledMouseEventArgs handled) handled.Handled = true;
    }

    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Up or Keys.Down or Keys.PageUp or Keys.PageDown or Keys.Home or Keys.End ||
        base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Up: SetOffset(scroll.Value - scroll.SmallChange); break;
            case Keys.Down: SetOffset(scroll.Value + scroll.SmallChange); break;
            case Keys.PageUp: SetOffset(scroll.Value - scroll.LargeChange); break;
            case Keys.PageDown: SetOffset(scroll.Value + scroll.LargeChange); break;
            case Keys.Home: SetOffset(0); break;
            case Keys.End: SetOffset(MaxOffset); break;
            default: base.OnKeyDown(e); return;
        }
        e.Handled = true;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            zoom.Changed -= InvalidateLayout;
            messageFont?.Dispose();
            format.Dispose();
            copyMenu.Dispose();
            foreach (var image in portraits.Values) image.Dispose();
        }
        base.Dispose(disposing);
    }
}

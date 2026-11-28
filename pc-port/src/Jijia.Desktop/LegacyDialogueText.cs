using System.Globalization;
using System.Text.RegularExpressions;

namespace Jijia.Desktop;

internal sealed partial class LegacyDialogueText : RichTextBox
{
    private DialogueZoom? zoom;
    [GeneratedRegex(@"/c([0-9]{1,8})/i(.*?)/c", RegexOptions.Singleline | RegexOptions.CultureInvariant)]
    private static partial Regex ColorTag();

    public LegacyDialogueText()
    {
        ReadOnly = true;
        DetectUrls = false;
        ScrollBars = RichTextBoxScrollBars.Vertical;
        BackColor = Color.FromArgb(29, 42, 54);
        ForeColor = Color.White;
        BorderStyle = BorderStyle.None;
    }

    public void Present(string value)
    {
        Clear();
        foreach (var (segment, rgb) in Runs(value))
        {
            Select(TextLength, 0);
            SelectionColor = rgb is int color ? Color.FromArgb(unchecked((int)0xff000000) | color) : ForeColor;
            SelectedText = segment;
        }
        if (zoom != null)
        {
            // WM_SETTEXT resets the native zoom but WinForms still caches the old multiplier.
            ZoomFactor = 1f;
            ApplyZoom();
        }
        Select(0, 0);
        ScrollToCaret();
    }

    internal void BindZoom(DialogueZoom settings)
    {
        zoom = settings;
        zoom.Changed += ApplyZoom;
        ApplyZoom();
    }

    private void ApplyZoom() => ZoomFactor = zoom!.Factor;

    protected override void WndProc(ref Message message)
    {
        const int mouseWheel = 0x020a, controlKey = 0x0008;
        long parameters = message.WParam.ToInt64();
        if (zoom != null && message.Msg == mouseWheel && (parameters & controlKey) != 0)
        {
            zoom.ApplyWheel(unchecked((short)(parameters >> 16)));
            message.Result = IntPtr.Zero;
            return;
        }
        base.WndProc(ref message);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && zoom != null) zoom.Changed -= ApplyZoom;
        base.Dispose(disposing);
    }

    public static string Plain(string value) => ColorTag().IsMatch(value) ? string.Concat(Runs(value).Select(run => run.Text)) : value;

    internal static IEnumerable<(string Text, int? Rgb)> Runs(string value)
    {
        int start = 0;
        foreach (Match match in ColorTag().Matches(value))
        {
            int color = int.Parse(match.Groups[1].ValueSpan, CultureInfo.InvariantCulture);
            if (color > 0xffffff) continue;
            if (match.Index > start) yield return (value[start..match.Index], null);
            yield return (match.Groups[2].Value, color);
            start = match.Index + match.Length;
        }
        if (start < value.Length) yield return (value[start..], null);
    }
}

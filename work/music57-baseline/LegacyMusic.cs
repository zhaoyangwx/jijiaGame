using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Jijia.Desktop;

// The topmost game screen owns the MIDI mapper. A modal battle temporarily replaces the menu.
internal sealed class LegacyMusic(string project) : NativeWindow, IDisposable
{
    private const string Alias = "jijiaMusic";
    private static readonly List<LegacyMusic> screens = [];
    internal static bool Enabled { get; private set; } = true;
    internal static event Action<bool>? EnabledChanged;
    private string track = "title";
    private uint device;

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern uint mciSendStringW(string command, IntPtr output, uint size, IntPtr callback);
    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern uint mciGetDeviceIDW(string name);

    public void Show()
    {
        screens.LastOrDefault()?.Stop();
        screens.Add(this);
        Start();
    }

    internal static void SetEnabled(bool value)
    {
        if (Enabled == value) return;
        Enabled = value;
        if (screens.LastOrDefault() is { } screen)
        {
            if (value) screen.Start(); else screen.Stop();
        }
        EnabledChanged?.Invoke(value);
    }

    public void Select(string name)
    {
        if (name == track) return;
        track = name;
        if (screens.LastOrDefault() != this) return;
        Stop();
        Start();
    }

    private void Start()
    {
        if (!Enabled) return;
        if (Handle == IntPtr.Zero) CreateHandle(new CreateParams { Parent = new IntPtr(-3) });
        string path = Path.Combine(project, "content", "legacy", track + ".mid");
        uint error = mciSendStringW($"open \"{path}\" type sequencer alias {Alias}", IntPtr.Zero, 0, IntPtr.Zero);
        if (error == 0)
        {
            device = mciGetDeviceIDW(Alias);
            error = Play();
            if (error != 0) Stop();
        }
        if (error != 0) Trace.WriteLine($"MIDI {track}: MCI {error}");
    }

    private uint Play() => mciSendStringW($"play {Alias} from 0 notify", IntPtr.Zero, 0, Handle);

    protected override void WndProc(ref Message message)
    {
        const int MciNotify = 0x3B9;
        if (message.Msg == MciNotify && message.WParam == 1 && device != 0 &&
            message.LParam.ToInt64() == device && track is not ("win" or "over"))
            Play();
        base.WndProc(ref message);
    }

    private void Stop()
    {
        if (device == 0) return;
        device = 0;
        mciSendStringW($"close {Alias}", IntPtr.Zero, 0, IntPtr.Zero);
    }

    public void Dispose()
    {
        bool current = screens.LastOrDefault() == this;
        Stop();
        screens.Remove(this);
        if (Handle != IntPtr.Zero) DestroyHandle();
        if (current) screens.LastOrDefault()?.Start();
    }
}

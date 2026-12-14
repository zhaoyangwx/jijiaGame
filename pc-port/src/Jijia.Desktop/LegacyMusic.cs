using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Jijia.Desktop;

internal sealed class LegacyMusic(string project) : IDisposable
{
    // Only the visible game screen chooses music. All screen and preference changes run on the UI thread.
    private static readonly List<LegacyMusic> screens = [];
    internal static bool Enabled { get; private set; } = true;
    internal static event Action<bool>? EnabledChanged;
    private static bool useTimGm;
    internal static void SetSoundFont(bool timGm)
    {
        if (useTimGm == timGm) return;
        useTimGm = timGm;
        UpdatePlayback();
    }

    private static SynthMusic? synth;
    internal static void Initialize(string project)
    {
        try { synth = new SynthMusic(project, Path.Combine(AppContext.BaseDirectory, "audio", "WindowsGM.sf2")); }
        catch (Exception error) when (error is IOException or InvalidDataException or ArgumentException or COMException or InvalidOperationException or NotSupportedException)
        {
            Trace.WriteLine($"WASAPI audio unavailable, using MIDI mapper: {error.Message}");
        }
    }

    internal static void Shutdown() => synth?.Dispose();

    private string track = "title";

    public void Show()
    {
        screens.Add(this);
        UpdatePlayback();
    }

    internal static void SetEnabled(bool value)
    {
        if (Enabled == value) return;
        Enabled = value;
        UpdatePlayback();
        EnabledChanged?.Invoke(value);
    }

    public void Select(string name)
    {
        if (name == track) return;
        track = name;
        if (screens.LastOrDefault() == this) UpdatePlayback();
    }

    public void Dispose()
    {
        bool current = screens.LastOrDefault() == this;
        screens.Remove(this);
        if (current) UpdatePlayback();
    }

    private string TrackPath => Path.Combine(project, "content", "legacy", track + ".mid");

    private static void UpdatePlayback()
    {
        string? path = Enabled ? screens.LastOrDefault()?.TrackPath : null;
        if (synth != null) synth.Select(path, useTimGm);
        else MidiWorker.Request(path);
    }

    private static class MidiWorker
    {
        private static readonly object gate = new();
        private static Thread? thread;
        private static Control? dispatcher;
        private static bool queued;
        private static string? requested;
        private static Song? playing;

        internal static void Request(string? path)
        {
            lock (gate)
            {
                if (requested == path) return;
                requested = path;
                if (thread == null)
                {
                    thread = new Thread(Run) { Name = "Game MIDI", IsBackground = true };
                    thread.SetApartmentState(ApartmentState.STA);
                    thread.Start();
                }
                else if (dispatcher != null && !queued)
                {
                    queued = true;
                    dispatcher.BeginInvoke((Action)SwitchSong);
                }
            }
        }

        private static void Run()
        {
            using var control = new Control();
            control.CreateControl();
            lock (gate) dispatcher = control;
            try
            {
                SwitchSong();
                Application.Run();
            }
            finally
            {
                lock (gate) dispatcher = null;
                playing?.Dispose();
            }
        }

        private static void SwitchSong()
        {
            string? path;
            lock (gate) { path = requested; queued = false; }
            if (path == playing?.Path) return;
            playing?.Dispose();
            playing = null;
            // Closing or opening the mapper can block. Use the newest request before starting audio.
            lock (gate) path = requested;
            if (path == null) return;
            var next = new Song(path);
            if (next.Open() && IsRequested(path) && next.Play()) playing = next;
            else next.Dispose();
        }

        internal static bool IsRequested(string path)
        {
            lock (gate) return path == requested;
        }
    }

    // Each track has its own callback window on the audio thread. A late completion from the
    // previous device cannot restart a new track, even if the mapper reuses its device ID.
    private sealed class Song(string path) : NativeWindow, IDisposable
    {
        private const string Alias = "jijiaMusic";
        public string Path => path;
        private bool open;
        private readonly bool loop = System.IO.Path.GetFileNameWithoutExtension(path) is not ("win" or "over");

        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern uint mciSendStringW(string command, IntPtr output, uint size, IntPtr callback);

        public bool Open()
        {
            CreateHandle(new CreateParams { Parent = new IntPtr(-3) });
            return open = Send($"open \"{path}\" type sequencer alias {Alias}");
        }

        public bool Play() => Send($"play {Alias} from 0 notify", Handle);

        private bool Send(string command, IntPtr callback = default)
        {
            uint error = mciSendStringW(command, IntPtr.Zero, 0, callback);
            if (error != 0) Trace.WriteLine($"MIDI {path}: MCI {error}");
            return error == 0;
        }

        protected override void WndProc(ref Message message)
        {
            const int MciNotify = 0x3B9;
            if (message.Msg == MciNotify && message.WParam == 1 && open && loop && MidiWorker.IsRequested(path))
                Play();
            base.WndProc(ref message);
        }

        public void Dispose()
        {
            if (open) { open = false; Send($"close {Alias}"); }
            if (Handle != IntPtr.Zero) DestroyHandle();
        }
    }
}

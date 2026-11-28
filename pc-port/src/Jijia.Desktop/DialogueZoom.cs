using Jijia.Core;
using System.Globalization;

namespace Jijia.Desktop;

internal sealed class DialogueZoom
{
    private static readonly Dictionary<string, DialogueZoom> projects = new(StringComparer.OrdinalIgnoreCase);
    private readonly string path;
    private int wheelRemainder;
    internal int Percent { get; private set; } = 100;
    internal float Factor => Percent / 100f;
    internal event Action? Changed;

    internal DialogueZoom(string path)
    {
        this.path = path;
        if (File.Exists(path) && int.TryParse(File.ReadAllText(path), out int saved) && saved is >= 75 and <= 250)
            Percent = saved;
    }

    internal static DialogueZoom ForProject(string project)
    {
        string path = Path.GetFullPath(Path.Combine(project, "user-data", "dialogue-zoom.txt"));
        if (!projects.TryGetValue(path, out var settings))
            projects[path] = settings = new(path);
        return settings;
    }

    internal void ApplyWheel(int delta)
    {
        int movement = wheelRemainder + delta;
        wheelRemainder = movement % 120;
        int next = Math.Clamp(Percent + movement / 120 * 10, 75, 250);
        if (next == Percent) return;
        AtomicFile.Write(path, next.ToString(CultureInfo.InvariantCulture));
        Percent = next;
        Changed?.Invoke();
    }
}

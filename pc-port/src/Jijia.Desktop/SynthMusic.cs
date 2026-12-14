using MeltySynth;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Jijia.Desktop;

// One output stream for the application's lifetime. Only the render thread touches the synth.
internal sealed class SynthMusic : ISampleProvider, IDisposable
{
    private readonly Dictionary<string, MidiFile> tracks;
    private readonly Synthesizer[] synths;
    private readonly MidiFileSequencer[] sequencers;
    private readonly WasapiOut output;
    private sealed record Track(MidiFile File, bool Loop, int SoundFont);
    private Track? requested;
    private Track? playing;

    public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(44100, 2);

    public SynthMusic(string project, string soundFont)
    {
        string legacy = Path.Combine(project, "content", "legacy");
        string[] names = ["title", "world", "p", "e", "win", "over"];
        tracks = names.Select(name => Path.Combine(legacy, name + ".mid"))
            .ToDictionary(path => path, path => new MidiFile(path), StringComparer.OrdinalIgnoreCase);
        synths = new[] { soundFont, Path.Combine(Path.GetDirectoryName(soundFont)!, "TimGM6mb.sf2") }
            .Select(path => new Synthesizer(path, WaveFormat.SampleRate) { MasterVolume = .3f }).ToArray();
        sequencers = synths.Select(synth => new MidiFileSequencer(synth)).ToArray();
        var warmup = new float[512];
        for (int i = 0; i < synths.Length; i++)
        {
            synths[i].NoteOn(0, 60, 1);
            sequencers[i].RenderInterleaved(warmup);
            synths[i].Reset();
        }

        output = new WasapiOut(AudioClientShareMode.Shared, true, 40);
        try
        {
            output.Init(new SampleToWaveProvider(this));
            output.Play();
        }
        catch
        {
            output.Dispose();
            throw;
        }
    }

    public void Select(string? path, bool useTimGm)
    {
        Track? next = path != null && tracks.TryGetValue(path, out var file)
            ? new(file, Path.GetFileNameWithoutExtension(path) is not ("win" or "over"), useTimGm ? 1 : 0)
            : null;
        Volatile.Write(ref requested, next);
    }

    public int Read(float[] buffer, int offset, int count)
    {
        var next = Volatile.Read(ref requested);
        if (next != playing)
        {
            if (playing != null)
            {
                sequencers[playing.SoundFont].Stop();
                synths[playing.SoundFont].Reset();
            }
            if (next != null) sequencers[next.SoundFont].Play(next.File, next.Loop);
            playing = next;
        }
        var samples = buffer.AsSpan(offset, count);
        if (playing == null) samples.Clear();
        else sequencers[playing.SoundFont].RenderInterleaved(samples);
        return count;
    }

    public void Dispose()
    {
        output.Stop();
        output.Dispose();
    }
}

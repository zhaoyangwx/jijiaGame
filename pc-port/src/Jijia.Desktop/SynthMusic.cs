using MeltySynth;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Jijia.Desktop;

// One output stream for the application's lifetime. Only the render thread touches the synth.
internal sealed class SynthMusic : ISampleProvider, IDisposable
{
    private readonly Dictionary<string, MidiFile> tracks;
    private readonly Synthesizer synth;
    private readonly MidiFileSequencer sequencer;
    private readonly WasapiOut output;
    private sealed record Track(MidiFile File, bool Loop);
    private Track? requested;
    private Track? playing;

    public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(44100, 2);

    public SynthMusic(string project, string soundFont)
    {
        string legacy = Path.Combine(project, "content", "legacy");
        string[] names = ["title", "world", "p", "e", "win", "over"];
        tracks = names.Select(name => Path.Combine(legacy, name + ".mid"))
            .ToDictionary(path => path, path => new MidiFile(path), StringComparer.OrdinalIgnoreCase);
        synth = new Synthesizer(soundFont, WaveFormat.SampleRate) { MasterVolume = .3f };
        sequencer = new MidiFileSequencer(synth);
        synth.NoteOn(0, 60, 1);
        sequencer.RenderInterleaved(new float[512]);
        synth.Reset();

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

    public void Select(string? path)
    {
        Track? next = path != null && tracks.TryGetValue(path, out var file)
            ? new(file, Path.GetFileNameWithoutExtension(path) is not ("win" or "over"))
            : null;
        Volatile.Write(ref requested, next);
    }

    public int Read(float[] buffer, int offset, int count)
    {
        var next = Volatile.Read(ref requested);
        if (next != playing)
        {
            sequencer.Stop();
            synth.Reset();
            if (next != null) sequencer.Play(next.File, next.Loop);
            playing = next;
        }
        var samples = buffer.AsSpan(offset, count);
        if (playing == null) samples.Clear();
        else sequencer.RenderInterleaved(samples);
        return count;
    }

    public void Dispose()
    {
        output.Stop();
        output.Dispose();
    }
}

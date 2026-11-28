namespace Jijia.Core;

public readonly record struct FloatFrame(int X, int Y);

public static class LegacyFloatMotion
{
    public const int TickMilliseconds = 65;

    public static IReadOnlyList<FloatFrame> Build(int velocity, int drift)
    {
        if (velocity is < -32 or > 0) throw new ArgumentOutOfRangeException(nameof(velocity));
        if (drift is < -8 or > 8) throw new ArgumentOutOfRangeException(nameof(drift));
        var frames = new List<FloatFrame> { new(0, 0) };
        int x = 0, y = 0;
        // The game loop advances every 65 ms, while o.c counts 50 internal ms per update.
        // Once the animation settles, it retains the last frame for eight such updates.
        while (true)
        {
            x += drift;
            y += velocity;
            if (y >= 0) { y = 0; velocity = -velocity / 2; }
            else velocity++;
            var frame = new FloatFrame(x, y);
            frames.Add(frame);
            if (velocity == 4 && y < 0 || velocity == 0 && y == 0)
            {
                for (int i = 0; i < 7; i++) frames.Add(frame);
                return frames;
            }
        }
    }
}

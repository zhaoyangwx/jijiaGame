namespace Jijia.Core;

public static class JavaRandom48
{
    public const ulong Mask = (1UL << 48) - 1;
    public static ulong Seed(long seed) => ((ulong)seed ^ 0x5DEECE66DUL) & Mask;
    public static int Next(ref ulong state)
    {
        state = unchecked(state * 0x5DEECE66DUL + 11) & Mask;
        return unchecked((int)(state >> 16));
    }
    // Mirrors the main game's l.a(min,max), including Java's int-min negation behavior.
    public static int Bounded(ref ulong state, int bound)
    {
        if (bound < 1) throw new ArgumentOutOfRangeException(nameof(bound));
        int value = Next(ref state); if (value < 0) value = unchecked(-value); return value % bound;
    }
}

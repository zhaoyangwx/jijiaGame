/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;

public final class af {
    public static r a;
    public byte[] b;
    private byte f;
    private byte g;
    public byte c;
    private byte h;
    public static int d;
    private static af[] i;
    private static byte[][] j;
    public static byte e;

    public static af a(byte by) {
        if (by == -1) {
            return null;
        }
        by = (byte)(by & 0xFF);
        af af2 = i[by];
        return af2;
    }

    public static byte a(int n2, int n3, byte by) {
        try {
            af af2 = af.a(af.a.ad[af.e(n2, n3)][n3][n2]);
            return af2.b[by];
        }
        catch (Exception exception) {
            return 0;
        }
    }

    private static byte e(int n2, int n3) {
        af af2 = null;
        if (af.a.ae > 1) {
            af2 = af.a(af.a.ad[1][n3][n2]);
        }
        if (af2 != null && af2.h == 1) {
            return 1;
        }
        return 0;
    }

    public static af a(DataInputStream dataInputStream) {
        try {
            af af2 = new af();
            new af().f = dataInputStream.readByte();
            af2.g = dataInputStream.readByte();
            af2.h = dataInputStream.readByte();
            af2.c = dataInputStream.readByte();
            if (dataInputStream.readByte() != 0) {
                af2.b = new byte[2];
                dataInputStream.read(af2.b);
            }
            af.i[af2.f & 0xFF] = af2;
            return af2;
        }
        catch (Exception exception) {
            return null;
        }
    }

    public static void b(DataInputStream dataInputStream) {
        try {
            byte by = dataInputStream.readByte();
            af.j[by] = new byte[dataInputStream.readByte()];
            dataInputStream.read(j[by]);
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static int a(byte by, int n2, int n3) {
        byte by2 = af.a(n2, n3);
        n2 = by2;
        if (by2 < 0) {
            return 1;
        }
        by = (byte)(by + 3);
        return j[n2][by];
    }

    public static byte b(byte by) {
        try {
            return j[e - 1][by + 3];
        }
        catch (Exception exception) {
            return 1;
        }
    }

    public static byte a(int n2, int n3) {
        try {
            af af2 = af.a(af.a.ad[af.e(n2, n3)][n3][n2]);
            return af2.g;
        }
        catch (Exception exception) {
            return -1;
        }
    }

    public static int b(int n2, int n3) {
        byte by = af.a(n2, n3);
        n2 = by;
        if (by < 0) {
            return 0;
        }
        return j[n2][1];
    }

    public static int c(int n2, int n3) {
        byte by = af.a(n2, n3);
        n2 = by;
        if (by < 0) {
            return 0;
        }
        return j[n2][0];
    }

    public static int d(int n2, int n3) {
        byte by = af.a(n2, n3);
        n2 = by;
        if (by < 0) {
            return 0;
        }
        return j[n2][2];
    }

    static {
        i = new af[255];
        j = new byte[40][];
    }
}


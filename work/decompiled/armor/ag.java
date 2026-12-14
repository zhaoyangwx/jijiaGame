/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;

public final class ag {
    public static s a;
    public byte[] b;
    private byte f;
    private byte g;
    public byte c;
    private byte h;
    public static int d;
    private static ag[] i;
    private static byte[][] j;
    public static byte e;

    public static ag a(byte by) {
        if (by == -1) {
            return null;
        }
        by = (byte)(by & 0xFF);
        ag ag2 = i[by];
        return ag2;
    }

    public static byte a(int n2, int n3, byte by) {
        try {
            ag ag2 = ag.a(ag.a.af[ag.e(n2, n3)][n3][n2]);
            return ag2.b[by];
        }
        catch (Exception exception) {
            return 0;
        }
    }

    private static byte e(int n2, int n3) {
        ag ag2 = null;
        if (ag.a.ag > 1) {
            ag2 = ag.a(ag.a.af[1][n3][n2]);
        }
        if (ag2 != null && ag2.h == 1) {
            return 1;
        }
        return 0;
    }

    public static ag a(DataInputStream dataInputStream) {
        try {
            ag ag2 = new ag();
            new ag().f = dataInputStream.readByte();
            ag2.g = dataInputStream.readByte();
            ag2.h = dataInputStream.readByte();
            ag2.c = dataInputStream.readByte();
            if (dataInputStream.readByte() != 0) {
                ag2.b = new byte[2];
                dataInputStream.read(ag2.b);
            }
            ag.i[ag2.f & 0xFF] = ag2;
            return ag2;
        }
        catch (Exception exception) {
            return null;
        }
    }

    public static void b(DataInputStream dataInputStream) {
        try {
            byte by = dataInputStream.readByte();
            ag.j[by] = new byte[dataInputStream.readByte()];
            dataInputStream.read(j[by]);
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static int a(byte by, int n2, int n3) {
        byte by2 = ag.a(n2, n3);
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
            ag ag2 = ag.a(ag.a.af[ag.e(n2, n3)][n3][n2]);
            return ag2.g;
        }
        catch (Exception exception) {
            return -1;
        }
    }

    public static int b(int n2, int n3) {
        byte by = ag.a(n2, n3);
        n2 = by;
        if (by < 0) {
            return 0;
        }
        return j[n2][1];
    }

    public static int c(int n2, int n3) {
        byte by = ag.a(n2, n3);
        n2 = by;
        if (by < 0) {
            return 0;
        }
        return j[n2][0];
    }

    public static int d(int n2, int n3) {
        byte by = ag.a(n2, n3);
        n2 = by;
        if (by < 0) {
            return 0;
        }
        return j[n2][2];
    }

    static {
        i = new ag[255];
        j = new byte[40][];
    }
}


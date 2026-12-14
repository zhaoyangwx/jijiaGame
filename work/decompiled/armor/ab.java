/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;

public final class ab {
    private i[] f;
    public boolean a = true;
    public static boolean b = false;
    static byte[] c;
    public static ab[] d;
    public static byte e;
    private static byte g;

    public static void a() {
        b = false;
        if (e >= 0 && e < d.length && d[e] != null) {
            ab ab2 = d[e];
            for (int i2 = 0; i2 < ab2.f.length; ++i2) {
                if (ab2.f[i2] == null || !ab2.f[i2].f) continue;
                b = true;
                return;
            }
        }
    }

    private static final ab a(DataInputStream dataInputStream) {
        try {
            ab ab2 = new ab();
            new ab().f = new i[dataInputStream.readByte()];
            for (int i2 = 0; i2 < ab2.f.length; ++i2) {
                ab2.f[i2] = i.a(dataInputStream, ab2);
            }
            return ab2;
        }
        catch (Exception exception) {
            return null;
        }
    }

    public static void a(int n2, byte by) {
        if (c == null) {
            return;
        }
        if (n2 < 0 || n2 >= c.length) {
            return;
        }
        ab.c[n2] = by;
    }

    public static void b() {
        ab.a((byte)-1);
    }

    public static void a(byte by) {
        if (d == null) {
            return;
        }
        if (e >= 0 && e < d.length) {
            if (d[e] != null) {
                byte by2 = by;
                ab ab2 = d[e];
                for (int i2 = 0; i2 < ab2.f.length; ++i2) {
                    if (ab2.f[i2] == null) continue;
                    ab2.f[i2].a(by2);
                    if (ab2.f[i2].c) continue;
                    ab2.f[i2] = null;
                }
                if (!ab.d[ab.e].a) {
                    ab.d[ab.e] = null;
                    e = (byte)(e + 1);
                    return;
                }
            } else {
                ab.a(g, e, false);
            }
        }
    }

    private static final void a(DataInputStream dataInputStream, int n2) {
        int n3 = dataInputStream.readByte();
        d = new ab[n3];
        e = 0;
        for (n3 = 0; n3 < d.length; ++n3) {
            short s2 = dataInputStream.readShort();
            if (n2 != -1 && n3 != n2) {
                dataInputStream.skip(s2);
                continue;
            }
            ab.d[n3] = ab.a(dataInputStream);
        }
        if (n2 != -1) {
            e = (byte)n2;
        }
    }

    public static void a(int n2, int n3, boolean bl) {
        g = (byte)n2;
        try {
            DataInputStream dataInputStream = null;
            dataInputStream = n2 == -1 ? new DataInputStream(m.c("world.e")) : new DataInputStream(m.c("ev" + n2));
            n2 = dataInputStream.readByte();
            if (bl) {
                c = new byte[n2];
            }
            ab.a(dataInputStream, n3);
            dataInputStream.close();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static void a(int n2) {
        ab.a(n2, -1, true);
    }

    public static void c() {
        b = false;
        d = null;
        e = 0;
        r.e.removeAllElements();
        System.gc();
    }
}


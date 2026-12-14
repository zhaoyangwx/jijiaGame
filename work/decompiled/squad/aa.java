/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;

public final class aa {
    private h[] f;
    public boolean a = true;
    public static boolean b = false;
    static byte[] c;
    public static aa[] d;
    public static byte e;
    private static byte g;

    public static void a() {
        b = false;
        if (e >= 0 && e < d.length && d[e] != null) {
            aa aa2 = d[e];
            for (int i2 = 0; i2 < aa2.f.length; ++i2) {
                if (aa2.f[i2] == null || !aa2.f[i2].f) continue;
                b = true;
                return;
            }
        }
    }

    private static final aa a(DataInputStream dataInputStream) {
        try {
            aa aa2 = new aa();
            new aa().f = new h[dataInputStream.readByte()];
            for (int i2 = 0; i2 < aa2.f.length; ++i2) {
                aa2.f[i2] = h.a(dataInputStream, aa2);
            }
            return aa2;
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
        aa.c[n2] = by;
    }

    public static void b() {
        aa.a((byte)-1);
    }

    public static void a(byte by) {
        if (d == null) {
            return;
        }
        if (e >= 0 && e < d.length) {
            if (d[e] != null) {
                byte by2 = by;
                aa aa2 = d[e];
                for (int i2 = 0; i2 < aa2.f.length; ++i2) {
                    if (aa2.f[i2] == null) continue;
                    aa2.f[i2].a(by2);
                    if (aa2.f[i2].c) continue;
                    aa2.f[i2] = null;
                }
                if (!aa.d[aa.e].a) {
                    aa.d[aa.e] = null;
                    e = (byte)(e + 1);
                    return;
                }
            } else {
                aa.a(g, e, false);
            }
        }
    }

    private static final void a(DataInputStream dataInputStream, int n2) {
        int n3 = dataInputStream.readByte();
        d = new aa[n3];
        e = 0;
        for (n3 = 0; n3 < d.length; ++n3) {
            short s2 = dataInputStream.readShort();
            if (n2 != -1 && n3 != n2) {
                dataInputStream.skip(s2);
                continue;
            }
            aa.d[n3] = aa.a(dataInputStream);
        }
        if (n2 != -1) {
            e = (byte)n2;
        }
    }

    public static void a(int n2, int n3, boolean bl) {
        g = (byte)n2;
        try {
            DataInputStream dataInputStream = null;
            dataInputStream = n2 == -1 ? new DataInputStream(l.c("world.e")) : new DataInputStream(l.c("ev" + n2));
            n2 = dataInputStream.readByte();
            if (bl) {
                c = new byte[n2];
            }
            aa.a(dataInputStream, n3);
            dataInputStream.close();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static void a(int n2) {
        aa.a(n2, -1, true);
    }

    public static void c() {
        b = false;
        d = null;
        e = 0;
        q.e.removeAllElements();
        System.gc();
    }
}


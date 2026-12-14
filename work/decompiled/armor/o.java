/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Image
 */
import java.io.DataInputStream;
import javax.microedition.lcdui.Image;

public final class o {
    public static s a;
    public static Image[] b;
    public static byte[] c;
    private static byte[] d;
    private static int e;
    private static byte[] f;

    public static void a() {
        if (b == null) {
            return;
        }
        for (int i2 = 0; i2 < b.length; ++i2) {
            o.b[i2] = null;
        }
        System.gc();
    }

    private static final void b(int n2) {
        if (b[n2] == null) {
            o.b[n2] = o.a(n2, 0, 0);
        }
    }

    public static void a(int n2) {
        int n3;
        b = new Image[800];
        n2 = 0;
        boolean bl = false;
        boolean bl2 = false;
        boolean bl3 = false;
        boolean bl4 = false;
        boolean bl5 = false;
        boolean bl6 = false;
        for (n3 = 0; n3 < o.a.m.size(); ++n3) {
            c c2 = (c)o.a.m.elementAt(n3);
            if (c2 == null) continue;
            if (c2.q.d == 12) {
                bl3 = true;
                continue;
            }
            if (c2.q.d == 13) {
                bl4 = true;
                continue;
            }
            if (c2.q.d == 14) {
                bl5 = true;
                continue;
            }
            if (c2.q.d == 15) {
                bl6 = true;
                continue;
            }
            if (c2.A == 2) {
                if (c2.z.a >= 8 && c2.z.a <= 19) {
                    bl = true;
                    continue;
                }
                n2 = 1;
                continue;
            }
            if (c2.q.b == 0) continue;
            bl2 = true;
        }
        for (n3 = 0; n3 < 2; ++n3) {
            if (n3 == 0) {
                o.b[0] = o.a(0, o.a.W, 0);
                o.b[1] = o.a(1, 0, 0);
                if (n2 != 0) {
                    o.b[13] = o.a(13, 0, 0);
                }
                if (bl) {
                    o.b[14] = o.a(14, 0, 0);
                }
                o.b[12] = o.a(12, 0, 0);
                o.b[2] = o.a(2, 0, 0);
                o.b[11] = o.a(11, 0, 0);
                continue;
            }
            o.b[401] = b[1];
            if (!bl2) continue;
            o.b[414] = o.a(414, 0, 0);
        }
        if (bl3) {
            o.b(15);
        }
        if (bl4) {
            o.b(17);
        }
        if (bl5) {
            o.b(16);
        }
        if (bl6) {
            o.b(18);
        }
    }

    private static final void a(DataInputStream dataInputStream) {
        int n2 = e + 8;
        int n3 = m.a(d, e);
        for (int i2 = 0; i2 < n3; ++i2) {
            o.d[n2 + i2] = dataInputStream.readByte();
        }
        dataInputStream.close();
    }

    private static Image a(int n2, int n3, int n4) {
        return o.a(n2 + ".png", n3);
    }

    private static Image a(String string, int n2) {
        try {
            System.gc();
            d = m.e(string);
            e = -1;
            int n3 = 0;
            byte[] byArray = f;
            int n4 = 8;
            while (true) {
                n3 = m.a(d, n4);
                System.arraycopy(d, n4 + 4, byArray, 0, 4);
                n4 += 8;
                if (byArray[0] == 80 && byArray[1] == 76 && byArray[2] == 84 && byArray[3] == 69 && e == -1) break;
                n4 += n3;
                n4 += 4;
            }
            e = n4 - 8;
            if (n2 != 0) {
                o.a(m.d(n2 + ".pl"));
                w.a(d);
            }
            Image image = Image.createImage((byte[])d, (int)0, (int)d.length);
            d = null;
            System.gc();
            return image;
        }
        catch (Exception exception) {
            return null;
        }
    }

    static {
        d = null;
        e = -1;
        f = new byte[4];
    }
}


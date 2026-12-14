/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Image
 */
import java.io.DataInputStream;
import javax.microedition.lcdui.Image;

public final class n {
    public static r a;
    public static Image[] b;
    public static byte[] c;
    private static byte[] d;
    private static int e;
    private static byte[] f;

    public static void a(int n2) {
        if (n2 == 40) {
            c = l.e("mov.fr");
        }
        b = null;
        b = new Image[600];
        System.gc();
        try {
            n.b[n2] = Image.createImage((String)("/" + n2 + ".png"));
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static void a() {
        c = null;
        b = null;
        System.gc();
    }

    public static boolean b(int n2) {
        return n2 != 2 && n2 != 18 && n2 != 12 && n2 != 11;
    }

    public static void b() {
        if (b == null) {
            return;
        }
        for (int i2 = 0; i2 < b.length; ++i2) {
            n.b[i2] = null;
        }
        System.gc();
    }

    private static final void d(int n2) {
        if (b[n2] == null) {
            n.b[n2] = n.a(n2, 0, 0);
            if (n.b(n2)) {
                n.b[n2 + 200] = n.a(n2 + 200, 0, 0);
            }
        }
    }

    public static void c(int n2) {
        int n3;
        b = new Image[800];
        n2 = 0;
        boolean bl = false;
        boolean bl2 = false;
        boolean bl3 = false;
        boolean bl4 = false;
        boolean bl5 = false;
        boolean bl6 = false;
        for (n3 = 0; n3 < n.a.m.size(); ++n3) {
            c c2 = (c)n.a.m.elementAt(n3);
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
                n.b[0] = n.a(0, n.a.U, 0);
                n.b[1] = n.a(1, 0, 0);
                if (n2 != 0) {
                    n.b[13] = n.a(13, 0, 0);
                }
                if (bl) {
                    n.b[14] = n.a(14, 0, 0);
                }
                n.b[12] = n.a(12, 0, 0);
                n.b[2] = n.a(2, 0, 0);
                n.b[11] = n.a(11, 0, 0);
                n.b[200] = n.a(200, n.a.U, 0);
                n.b[201] = n.a(201, 0, 0);
                if (n2 != 0) {
                    n.b[213] = n.a(213, 0, 0);
                }
                if (!bl) continue;
                n.b[214] = n.a(214, 0, 0);
                continue;
            }
            n.b[401] = b[1];
            if (bl2) {
                n.b[414] = n.a(414, 0, 0);
            }
            n.b[601] = b[201];
            if (!bl2) continue;
            n.b[614] = n.a(614, 0, 0);
        }
        if (bl3) {
            n.d(15);
        }
        if (bl4) {
            n.d(17);
        }
        if (bl5) {
            n.d(16);
        }
        if (bl6) {
            n.d(18);
        }
    }

    private static final void a(DataInputStream dataInputStream) {
        int n2 = e + 8;
        int n3 = l.a(d, e);
        for (int i2 = 0; i2 < n3; ++i2) {
            n.d[n2 + i2] = dataInputStream.readByte();
        }
        dataInputStream.close();
    }

    private static Image a(int n2, int n3, int n4) {
        return n.a(n2 + ".png", n3);
    }

    private static Image a(String string, int n2) {
        try {
            System.gc();
            d = l.e(string);
            e = -1;
            int n3 = 0;
            byte[] byArray = f;
            int n4 = 8;
            while (true) {
                n3 = l.a(d, n4);
                System.arraycopy(d, n4 + 4, byArray, 0, 4);
                n4 += 8;
                if (byArray[0] == 80 && byArray[1] == 76 && byArray[2] == 84 && byArray[3] == 69 && e == -1) break;
                n4 += n3;
                n4 += 4;
            }
            e = n4 - 8;
            if (n2 != 0) {
                n.a(l.d(n2 + ".pl"));
                v.a(d);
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


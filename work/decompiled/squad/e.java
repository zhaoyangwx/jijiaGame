/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class e {
    public static byte a = 0;
    public static long b;
    private static v[] c;
    private static v[] d;
    private static int e;
    private static v f;

    public static void a() {
        int n2;
        for (n2 = 0; n2 < 5; ++n2) {
            e.c[n2] = v.a("logo" + n2);
            if (n2 == 0) {
                b = System.currentTimeMillis();
                l.k = false;
            }
            GameMIDlet.a.h();
        }
        for (n2 = 0; n2 < 4; ++n2) {
            e.d[n2] = v.a("gilbu_" + n2);
        }
        f = v.a("gil");
    }

    public static void b() {
        switch (a) {
            case 0: {
                if (System.currentTimeMillis() - b < 10000L) break;
                c = null;
                System.gc();
                if (f != null) {
                    a = 1;
                    return;
                }
                a = (byte)2;
                return;
            }
            case 1: {
                if (++e <= 43) break;
                e = 0;
                d = null;
                f = null;
                System.gc();
                a = (byte)2;
            }
        }
    }

    public static void a(Graphics graphics) {
        switch (a) {
            case 0: {
                long l2 = System.currentTimeMillis() - b;
                int n2 = (int)(l2 / 2000L);
                if (n2 >= 5) break;
                if (c[n2] != null) {
                    e.a(graphics, 0);
                    e.a(graphics, 0xFFFFFF);
                    c[n2].a(graphics, l.b >> 1, l.c >> 1, 3);
                    return;
                }
                b -= (long)((n2 + 1) * 2000) - l2;
                return;
            }
            case 1: {
                e.a(graphics, 6467659);
                graphics.setClip(0, 0, l.b, l.c);
                int n3 = l.b >> 1;
                if (l.b <= 128) {
                    n3 += 8;
                }
                if (e < 6) break;
                if (e < 8) {
                    graphics.setColor(7584341);
                    graphics.fillRect(0, 0, l.b >> 1, l.c >> -14);
                    graphics.setColor(8963946);
                    graphics.fillRect(l.b >> 1, l.c >> 1, l.b >> 1, l.c >> -14);
                    return;
                }
                if (e < 10) {
                    graphics.setColor(9817705);
                    graphics.fillRect(80, 15, 80, 80);
                    graphics.setColor(6665805);
                    graphics.fillRect(0, 96, 80, 80);
                    graphics.setColor(7584341);
                    graphics.fillRect(81, 16, 80, 80);
                    return;
                }
                if (e < 12) {
                    graphics.setColor(7584341);
                    graphics.fillRect(0, 0, 70, 70);
                    graphics.setColor(7584341);
                    graphics.fillRect(71, 71, 70, 70);
                    graphics.setColor(7584341);
                    graphics.fillRect(0, 142, 70, 70);
                    return;
                }
                if (e < 14) {
                    if (d[0] == null) break;
                    e.a(graphics, 0xFFFFFF);
                    d[0].a(graphics, n3, l.c >> 1, 3);
                    return;
                }
                if (e < 15) {
                    if (d[1] == null) break;
                    e.a(graphics, 0xFFFFFF);
                    d[1].a(graphics, n3, l.c >> 1, 3);
                    return;
                }
                e.a(graphics, 0xFFFFFF);
                if (f != null) {
                    f.a(graphics, n3, l.c >> 1, 3);
                }
                if (e < 19) break;
                if (e < 21) {
                    if (d[2] == null) break;
                    d[2].a(graphics, n3, l.c >> 1, 3);
                    return;
                }
                if (e >= 23 || d[3] == null) break;
                d[3].a(graphics, n3, l.c >> 1, 3);
            }
        }
    }

    private static void a(Graphics graphics, int n2) {
        graphics.setColor(n2);
        graphics.fillRect(0, 0, l.b, l.c);
    }

    static {
        c = new v[5];
        d = new v[4];
    }
}


/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import java.util.Vector;
import javax.microedition.lcdui.Graphics;

public final class c {
    public static s a;
    public static int b;
    public byte c;
    public byte[] d = new byte[11];
    public byte e;
    public byte f;
    public byte g;
    public byte h;
    public short i;
    public short j;
    public byte k;
    public byte l;
    public byte m;
    public byte n;
    public byte o;
    public byte p;
    public y q;
    public ad r;
    public ad s;
    public Vector t = new Vector();
    public Vector u = new Vector();
    public Vector v = new Vector();
    public Vector w = new Vector();
    public short x;
    public short y;
    public u z;
    public byte A;
    public byte B;
    public byte C;
    public aa D;
    public aa E;
    public aa F;
    public static boolean G;
    public short H;
    public boolean I = true;
    public int J;
    public boolean K = false;

    public static byte a() {
        byte by = 20;
        if (s.e(11)) {
            by = 30;
        }
        return by;
    }

    public static void a(int n2) {
        if ((b += n2) < 0) {
            b = 0;
        }
        if (b >= 9999999) {
            b = 9999999;
        }
    }

    public static String a(byte by) {
        if (by < 0 || by >= 11) {
            return "";
        }
        return j.b(by + 102);
    }

    public final byte b() {
        return this.q.c;
    }

    public static void a(c c2, byte by) {
        if (c2 != null) {
            for (int i2 = 0; i2 < c2.w.size(); ++i2) {
                t t2 = (t)c2.w.elementAt(i2);
                if (t2.a.b != by) continue;
                return;
            }
            byte by2 = by;
            c2.w.addElement(t.a(by2, (byte)-1));
        }
    }

    public static int a(ad ad2, int n2) {
        if (ad2 == null) {
            return 0;
        }
        if (ad2.a == null) {
            return 0;
        }
        if (ad2.a.a == null) {
            return 0;
        }
        if (n2 == 0) {
            return ad2.c();
        }
        if (n2 == 1) {
            return ad2.d();
        }
        return ad2.a.a[n2];
    }

    public static byte b(ad ad2, int n2) {
        if (ad2 == null) {
            return 0;
        }
        if (ad2.a == null) {
            return 0;
        }
        if (ad2.a.b == null) {
            return 0;
        }
        return ad2.a.b[n2];
    }

    public static void a(c c2) {
        c2.i = c2.j;
        c2.k = c2.d[9];
        c2.y = (short)s.a(c2, c2.p - 1);
        c2.c();
    }

    /*
     * WARNING - void declaration
     */
    public final boolean a(boolean bl) {
        byte[] byArray = this.z.d;
        if (this.z.d == null || byArray.length == 0) {
            return false;
        }
        for (int i2 = 0; i2 < byArray.length; ++i2) {
            void var1_6;
            g g2 = g.b(byArray[i2]);
            if (g2 == null) continue;
            if (!bl && g2.g <= this.p + 1) {
                this.a(g2);
            }
            if (!bl || g2.g != this.p + 1) continue;
            boolean g4 = true;
            if (g2.a(22)) {
                boolean bl2;
                int n2;
                for (n2 = 0; n2 < this.v.size(); ++n2) {
                    g g3 = (g)this.v.elementAt(n2);
                    if (g3.b != g2.b - 1) continue;
                    bl2 = false;
                    break;
                }
                if (bl2) {
                    n2 = 0;
                    for (i2 = 0; i2 < this.u.size(); ++i2) {
                        g g5 = (g)this.u.elementAt(i2);
                        if (g5.b != g2.b - 1) continue;
                        n2 = 1;
                        break;
                    }
                    int n3 = n2;
                }
            }
            if (var1_6 != false) {
                this.v.addElement(g2);
            }
            return true;
        }
        return false;
    }

    public final void a(g g2) {
        g g3;
        int n2;
        if (g2 == null) {
            return;
        }
        for (n2 = 0; n2 < this.u.size(); ++n2) {
            g3 = (g)this.u.elementAt(n2);
            if (g3.b != g2.b) continue;
            return;
        }
        this.u.addElement(g2);
        if (g2.h == 9) {
            this.d[9] = (byte)(this.d[9] + g2.i);
        } else if (g2.h == 10) {
            this.d[10] = (byte)(this.d[10] + g2.i);
        }
        if (g2.a(22)) {
            for (n2 = 0; n2 < this.u.size(); ++n2) {
                g3 = (g)this.u.elementAt(n2);
                if (g3.b != g2.b - 1) continue;
                this.u.removeElement(g3);
                break;
            }
        }
        this.v.removeElement(g2);
        byte[] byArray = this.z.d;
        if (this.z.d == null || byArray.length == 0) {
            return;
        }
        for (int i2 = 0; i2 < byArray.length; ++i2) {
            g g4 = g.b(byArray[i2]);
            if (g4 == null || g4.b != g2.b + 1 || !g4.a(22) || g4.g > this.p + 1) continue;
            this.v.addElement(g4);
            return;
        }
    }

    public static void b(c c2) {
        c2.i = c2.j;
        c2.k = c2.d[9];
        c2.B = 0;
        c2.w = new Vector();
        for (int i2 = c2.t.size() - 1; i2 >= 0; --i2) {
            ad ad2 = (ad)c2.t.elementAt(i2);
            if (ad2.a()) {
                ad2.a(0, true);
            }
            if (c2.s == null || ad2.a.c != c2.s.a.c) continue;
            c2.t.removeElement(ad2);
        }
        c2.C = 0;
    }

    public final boolean c() {
        this.r = null;
        if (this.t.size() <= 0) {
            return false;
        }
        for (int i2 = 0; i2 < this.t.size(); ++i2) {
            ad ad2 = (ad)this.t.elementAt(i2);
            if (!c.a(this, ad2, (byte)2)) continue;
            this.r = ad2;
            return true;
        }
        return false;
    }

    public final boolean a(ad ad2) {
        if (ad2 == null) {
            return false;
        }
        this.t.removeElement(ad2);
        this.t.insertElementAt(ad2, 0);
        return this.c();
    }

    /*
     * Enabled force condition propagation
     * Lifted jumps to return sites
     */
    public static boolean a(c c2, ad ad2, boolean bl) {
        if (c2 == null) {
            return false;
        }
        if (ad2 == null) {
            return false;
        }
        if (ad2.b <= 0) {
            return false;
        }
        int n2 = c.b(ad2, 3) * 100;
        int n3 = c.b(ad2, 4) * 100;
        if (n2 != 0 || n3 != 0) {
            int n4 = m.a(n2, n3);
            c.a(n4);
            a.a(j.b(32), n4 + j.b(33), c2, null, 0xFFFF00, -1);
        } else {
            int n5 = c.b(ad2, 2) * 10;
            n3 = c.b(ad2, 5);
            if (n5 != 0) {
                n3 = n5;
                c c3 = c2;
                if (c3.i == c3.j) {
                    a.a(null, j.b(63), c3, null, -1, -1);
                    return false;
                }
                short s2 = c3.i;
                c.a(c3, c3.i + n3);
                n3 = c3.i;
                c.a.r = null;
                int n6 = c3.D.h + 12;
                int n7 = c3.D.i - 6;
                z.a(false, c3, n3 - s2, n3, null, true, n6, n7, 0, -4);
                boolean bl2 = true;
                if (!bl2) {
                    return false;
                }
            } else if (n3 != 0) {
                byte by = c2.k;
                c.b(c2, c2.k + n3);
                byte by2 = c2.k;
                n3 = by2;
                if (by2 - by == 0) return false;
                p p2 = p.a(c.a((byte)10) + (n3 - by), 0, -2, (byte)-1);
                p2.a(c2.D.h + 12, c2.D.i - 6);
                s.at.addElement(p2);
            } else {
                byte by = c.b(ad2, 0);
                byte by3 = c.b(ad2, 1);
                n3 = by3;
                if (by3 != 0) {
                    c.a(c2, by, c2.d[by] + n3);
                    a.a(null, ad2.a.e + j.b(27), c2, c.c(ad2), 0xFFFF00, -1);
                }
            }
        }
        ad2.b = (byte)(ad2.b - 1);
        c.b(c2, c2.k - ad2.a.h);
        if (ad2.b > 0) return true;
        c2.a(ad2, false, false);
        return true;
    }

    public final void a(int n2, int n3) {
        this.l = (byte)n2;
        this.m = (byte)n3;
        if (this.D != null) {
            this.D.h = (short)(this.l * 24);
            this.D.i = (short)(this.m * 24);
        }
    }

    private c(byte by, byte by2, byte by3, int n2, int n3, boolean bl) {
        this.q = y.a(by);
        this.z = u.a(by2);
        this.A = by3;
        this.l = (byte)n2;
        this.m = (byte)n3;
        c c2 = this;
        by2 = 0;
        by2 = c2.A == 2 ? (c2.q.d >= 12 && c2.q.d <= 15 ? (byte)(c2.q.d + 300) : (byte)(c2.z.a + 200)) : (c2.q.b == 0 ? (byte)(c2.z.a + 100) : (byte)(c2.z.a + 200));
        c2 = this;
        this.D = new aa(String.valueOf(by2), c2.A != 2 && c2.q.b == 1 ? (byte)1 : 0);
        this.D.a(this.l * 24, this.m * 24);
        this.D.a(this, this.r, (byte)0, true);
        this.D.z = this;
        if (bl) {
            c.a.m.addElement(this);
        }
    }

    private c(int n2, int n3) {
        this.l = (byte)n2;
        this.m = (byte)n3;
    }

    public static c a(byte by, byte by2, byte by3, int n2, int n3) {
        try {
            return c.a(by, by2, by3, n2, n3, true);
        }
        catch (Exception exception) {
            m.h("createPlayer() error: " + exception);
            return null;
        }
    }

    private static c a(byte by, byte by2, byte by3, int n2, int n3, boolean bl) {
        c c2 = new c(by, by2, by3, n2, n3, true);
        return c2;
    }

    public final void d() {
        if (this.E != null) {
            this.E.c();
            if (!this.E.r) {
                this.E = null;
            }
        }
        if (this.F != null && !ab.b) {
            boolean bl = false;
            for (int i2 = 0; i2 < this.u.size(); ++i2) {
                g g2 = (g)this.u.elementAt(i2);
                if (!g2.a(12) || this.i <= 1 || this.k < g2.e) continue;
                bl = true;
                this.k = (byte)(this.k - g2.e);
            }
            if (bl) {
                this.i = 1;
            } else {
                this.e((byte)1);
            }
            this.F = null;
        }
        if (this.d((byte)1)) {
            return;
        }
        if (this.C == 0 || this.C == 1) {
            this.D.c();
        }
    }

    public final void e() {
        c.a.m.removeElement(this);
        if (c.a.n != null) {
            for (int i2 = 0; i2 < c.a.n.length; ++i2) {
                for (int i3 = 0; i3 < c.a.n[0].length; ++i3) {
                    if (c.a.n[i2][i3] != this) continue;
                    c.a.n[i2][i3] = null;
                }
            }
        }
    }

    public final boolean a(byte by, byte by2) {
        ad ad2 = ad.a(by, (byte)-1);
        return this.b(ad2);
    }

    public final boolean b(ad ad2) {
        if (ad2 == null) {
            return false;
        }
        this.t.addElement(ad2);
        return true;
    }

    public final void a(ad ad2, boolean bl, boolean bl2) {
        if (ad2 == null) {
            return;
        }
        this.t.removeElement(ad2);
        if (this.r == ad2) {
            this.r = null;
        }
        if (this.s == ad2) {
            this.s = null;
        }
    }

    public static boolean a(c c2, ad ad2, byte by) {
        if (c2 == null || ad2 == null) {
            return false;
        }
        if (c2.p + 1 < ad2.a.l) {
            return false;
        }
        switch (by) {
            case 4: {
                break;
            }
            case 0: {
                if (ad2.b() != 10) {
                    return false;
                }
                if (c2.k >= ad2.a.h) break;
                return false;
            }
            case 1: {
                byte by2 = ad2.b();
                if (c2.b(by2)) break;
                return false;
            }
            case 2: {
                if (c2.b(ad2.b())) break;
                return false;
            }
            case 3: {
                if (!c2.b(ad2.b())) {
                    return false;
                }
                if (ad2.b() == 9) {
                    return false;
                }
                if (c2.k < ad2.a.h) {
                    return false;
                }
                if (!ad2.a() || ad2.e > 0) break;
                return false;
            }
        }
        return true;
    }

    public final boolean b(byte by) {
        return this.z.a(by);
    }

    public static int c(byte by) {
        if (by == 11) {
            return 9999;
        }
        if (by == 2) {
            return 10;
        }
        return 99;
    }

    public static int b(c c2, byte by) {
        int n2;
        if (c2 == null) {
            return 0;
        }
        if (by < 0) {
            return 0;
        }
        if (by == 11) {
            return c2.j;
        }
        if (by >= c2.d.length) {
            return 0;
        }
        int n3 = c2.d[by];
        if (by == 2) {
            if (t.a(c2, 13)) {
                return 0;
            }
            n3 += t.a(c2, null, (byte)2);
        }
        if (n3 > (n2 = c.c(by))) {
            n3 = n2;
        }
        if (n3 < 0) {
            n3 = 0;
        }
        return n3;
    }

    public static void a(c c2, byte by, int n2) {
        if (c2 == null) {
            return;
        }
        if (by < 0) {
            return;
        }
        if (by == 11) {
            c2.j = (short)n2;
            n2 = c.c(by);
            if (c2.j > n2) {
                c2.j = (short)n2;
            }
            if (c2.j < 0) {
                c2.j = 0;
            }
            return;
        }
        if (by >= c2.d.length) {
            return;
        }
        c2.d[by] = (byte)n2;
        n2 = c.c(by);
        if (c2.d[by] > n2) {
            c2.d[by] = (byte)n2;
        }
        if (c2.d[by] < 0) {
            c2.d[by] = 0;
        }
    }

    public static void a(c c2, int n2) {
        if (c2 == null) {
            return;
        }
        c2.i = (short)n2;
        if (c2.i >= c2.j) {
            c2.i = c2.j;
        }
        if (c2.i < 0) {
            c2.i = 0;
        }
    }

    public static void b(c c2, int n2) {
        if (c2 == null) {
            return;
        }
        c2.k = (byte)n2;
        if (c2.k >= c2.d[9]) {
            c2.k = c2.d[9];
        }
        if (c2.k < 0) {
            c2.k = 0;
        }
    }

    public static int a(c c2, ad object, c c3, boolean bl) {
        if (object == null) {
            return 0;
        }
        int n2 = 0;
        n2 = c.a((ad)object, 0);
        n2 = ((ad)object).b() == 0 ? n2 * (400 + c.b(c2, (byte)5)) / 400 : n2 * (400 + c.b(c2, (byte)6)) / 400;
        if (c3 != null) {
            object = c2;
            c2 = c3;
            int n3 = 0;
            n3 = c.b(c2, (byte)0);
            if (c2.r != null && c2.r.a.j == 0 && !t.a((c)object, 7)) {
                n3 += c2.r.a.k;
            }
            if ((n3 += ag.c(c2.l, c2.m)) < 0) {
                n3 = 0;
            }
            if (n3 > 100) {
                n3 = 100;
            }
            n2 -= n3;
            if (bl) {
                n2 = n2 * 3 / 2;
            }
        }
        if (n2 <= 0) {
            n2 = 1;
        }
        if (n2 >= 700) {
            n2 = 700;
        }
        return n2;
    }

    public static int a(c c2, ad ad2) {
        int n2 = 0;
        n2 = c.a(ad2, 7);
        if (ad2 != null) {
            n2 = ad2.b() == 0 ? (n2 += c.b(c2, (byte)5) / 4) : (n2 += c.b(c2, (byte)6) / 4);
        }
        if ((n2 += t.a(c2, ad2, (byte)32)) > 99) {
            n2 = 99;
        }
        if (n2 < 0) {
            n2 = 0;
        }
        return n2;
    }

    public static int a(c c2, ad ad2, c c3) {
        int n2 = 0;
        n2 = c.a(ad2, 1);
        n2 += c.b(c2, (byte)7) / 3;
        if (ad2 != null) {
            n2 = ad2.b() == 0 ? (n2 += c.b(c2, (byte)5) / 4) : (n2 += c.b(c2, (byte)6) / 4);
        }
        if (c2.q.b == 5) {
            n2 += 20;
        }
        if ((n2 += t.a(c2, ad2, (byte)31)) < 0) {
            n2 = 0;
        }
        if (n2 > 200) {
            n2 = 200;
        }
        if (c3 != null) {
            c2 = c3;
            int n3 = 0;
            n3 = c.b(c2, (byte)1);
            n3 += c.b(c2, (byte)8) / 3;
            if ((n3 += ag.b(c2.l, c2.m)) > 200) {
                n3 = 200;
            }
            if (n3 <= 0) {
                n3 = 0;
            }
            if ((n2 -= n3) < 0) {
                n2 = 0;
            }
            if (n2 > 100) {
                n2 = 100;
            }
        }
        return n2;
    }

    public final int a(c c2, boolean bl, boolean n2, boolean bl2) {
        if (n2 == 0) {
            return 1;
        }
        n2 = 0;
        if (bl2) {
            n2 = 15;
        } else if (!bl || c2 == null) {
            n2 = this.H / 10;
            ++n2;
            this.H = 0;
        } else {
            n2 = (c2.j + c2.i) / 8;
            if (bl2) {
                n2 /= 2;
            }
        }
        if (s.e(13)) {
            n2 <<= 1;
        }
        if (n2 <= 0) {
            n2 = 1;
        }
        return n2;
    }

    public final boolean a(ad ad2, c c2, int n2, int n3) {
        block13: {
            if (!this.I) {
                return false;
            }
            if (c.a.F[c2.A] == c.a.F[this.A]) {
                return false;
            }
            if (ad2 != null) break block13;
            return false;
        }
        try {
            if (ad2.a.a[10] != 0) {
                return false;
            }
            if (c2.r != null && c2.r.a.a[10] != 0) {
                return false;
            }
            if (ad2.a.d == 8 || ad2.a.d == 6) {
                return false;
            }
            if (c2.r != null && (c2.r.a.d == 8 || c2.r.a.d == 6)) {
                return false;
            }
            int n4 = c.a(ad2, 4);
            int n5 = c.a(ad2, 5);
            if ((n2 = Math.abs(this.l - n2) + Math.abs(this.m - n3)) >= n4 && n2 <= n5) {
                if (ad2.a.a(3)) {
                    if ((this = this.a(ad2, (int)this.l, (int)this.m, n4, n5, (byte)0)).length > 0) {
                        for (int i2 = 0; i2 < this.length; ++i2) {
                            if (this[i2] != c2) continue;
                            return true;
                        }
                    }
                    return false;
                }
                return true;
            }
        }
        catch (Exception exception) {}
        return false;
    }

    public static w c(ad ad2) {
        if (ad2 == null) {
            return null;
        }
        if (ad2.a == null) {
            return null;
        }
        if (c.a.e == null) {
            return null;
        }
        if (c.a.e.b == null) {
            return null;
        }
        if (ad2.a.d < 0 || ad2.a.d >= c.a.e.b.length) {
            return null;
        }
        return c.a.e.b[ad2.a.d];
    }

    public final boolean d(byte by) {
        return (this.B & 1) != 0;
    }

    public final void e(byte by) {
        this.B = (byte)(this.B | 1);
    }

    public final void f(byte by) {
        if (by == 1 && c.a.n != null && this.l >= 0 && this.l < c.a.n.length && this.m >= 0 && this.m < c.a.n[0].length) {
            c.a.n[this.l][this.m] = this;
        }
        this.B = (byte)(this.B & ~(1 << by - 1));
    }

    public final void f() {
        this.C = (byte)2;
        c.a.q = this;
    }

    /*
     * WARNING - void declaration
     */
    public final int a(Graphics graphics, int n2, int n3, int n4, int n5, boolean bl, boolean bl2, boolean bl3, boolean bl4) {
        void var9_12;
        n4 = n2;
        int n6 = n3;
        int n7 = 7;
        if (bl && c.a.c != null) {
            n7 = c.a.c.b;
            c.a.c.a(graphics, n2, n3, 0);
            n4 += c.a.c.a;
        }
        if (bl2) {
            c.a(graphics, n5, this.j, n4, n6 + (n7 - 7 >> 1), 0);
            n4 += 24;
        }
        String string = String.valueOf(n5);
        if (var9_12 != false) {
            string = string + "/" + this.j;
        }
        int n72 = m.a((byte)0, string);
        m.a(graphics, string, n4, n6 + (n7 >> 1), 0, 6);
        return (n4 += n72) - n2;
    }

    /*
     * WARNING - void declaration
     */
    public final int b(Graphics graphics, int n2, int n3, int n4, int n5, boolean bl, boolean bl2, boolean bl3, boolean bl4) {
        void var9_14;
        int n6;
        n4 = n2;
        int n7 = n3;
        int n8 = 7;
        if (c.a.d != null) {
            n6 = c.a.d.b;
            c.a.d.a(graphics, n2, n3, 0);
            n4 += c.a.d.a;
        }
        c.a(graphics, n5, (int)this.d[9], n4, n7 + (n6 - 7 >> 1), 1);
        n4 += 24;
        String string = String.valueOf(n5);
        if (var9_14 != false) {
            string = string + "/" + this.d[9];
        }
        int n62 = m.a((byte)0, string);
        m.a(graphics, string, n4, n7 + (n6 >> 1), 0, 6);
        return (n4 += n62) - n2;
    }

    public static final void a(Graphics graphics, int n2, int n3, int n4, int n5, int n6) {
        graphics.setColor(3617309);
        graphics.fillRect(n4, n5, 24, 7);
        graphics.setColor(0x395959);
        graphics.fillRect(n4 + 1, n5 + 1, 22, 5);
        graphics.setColor(12773394);
        if (n6 == 1) {
            graphics.setColor(16754688);
        }
        if (n3 == 0) {
            return;
        }
        n3 = n2 * 22 / n3;
        if (n2 > 0 && n3 == 0) {
            n3 = 1;
        }
        graphics.fillRect(n4 + 1, n5 + 1, n3, 5);
    }

    public final void a(Graphics graphics, int n2, int n3) {
        if (!a.a(this.D, n2, n3)) {
            return;
        }
        boolean bl = false;
        int n4 = n3;
        int n5 = n2;
        Graphics graphics2 = graphics;
        c c2 = this;
        if (c2.C != 4 && !c2.d((byte)1)) {
            c2.D.a(graphics2, n5 + 12, n4 + 24);
            if (c2.C == 2) {
                graphics2.setClip(0, 0, c.a.A, c.a.B);
                c.a.a.a(graphics2, n5 + c2.D.h, n4 + c2.D.i + 24 - 2, 36);
            }
        }
        if (this.E != null) {
            this.E.a(graphics, n2, n3);
        }
    }

    public final void a(byte[][] byArray) {
        c.a(byArray, this.l, this.m, c.b(this, (byte)2) + 1, -1, this.z.b, this.A, false, this.k);
    }

    public static boolean a(byte[][] byArray, int n2, int n3, int n4, int n5, byte by, byte by2, boolean bl, int n6) {
        int n7;
        int n8;
        if (n4 > byArray[n3][n2]) {
            byArray[n3][n2] = (byte)n4;
            if (bl && a.d(n2, n3) == null) {
                return true;
            }
        } else {
            return false;
        }
        if (n5 != 1 && (n8 = n4 - c.a(n2, n3 - 1, by, by2)) >= 0 && (n7 = n6 - 1) >= 0 && c.a(byArray, n2, n3 - 1, n8, 2, by, by2, bl, n7) && bl) {
            return true;
        }
        if (n5 != 2 && (n8 = n4 - c.a(n2, n3 + 1, by, by2)) >= 0 && (n7 = n6 - 1) >= 0 && c.a(byArray, n2, n3 + 1, n8, 1, by, by2, bl, n7) && bl) {
            return true;
        }
        if (n5 != 4 && (n8 = n4 - c.a(n2 - 1, n3, by, by2)) >= 0 && (n7 = n6 - 1) >= 0 && c.a(byArray, n2 - 1, n3, n8, 8, by, by2, bl, n7) && bl) {
            return true;
        }
        return n5 != 8 && (n8 = n4 - c.a(n2 + 1, n3, by, by2)) >= 0 && (n7 = n6 - 1) >= 0 && c.a(byArray, n2 + 1, n3, n8, 4, by, by2, bl, n7) && bl;
    }

    private static int a(int n2, int n3, byte by, byte by2) {
        if (n2 >= 0 && n3 >= 0 && n2 < c.a.ai && n3 < c.a.ah) {
            c c2 = a.d(n2, n3);
            if (c2 != null && c.a.F[c2.A] != c.a.F[by2]) {
                return 1000;
            }
            return ag.a(by, n2, n3);
        }
        return 10000;
    }

    private static Vector a(int n2, int n3, int n4, int n5, byte by) {
        int n6;
        Vector vector = null;
        byte[] byArray = new byte[]{by};
        if (n2 == n4 && n3 == n5) {
            vector = new Vector();
            if (by != 0) {
                vector.addElement(byArray);
            }
            return vector;
        }
        byte by2 = 0;
        byte by3 = 0;
        byte by4 = 0;
        int n7 = 0;
        if (n5 > 0) {
            by2 = c.a.al[n5 - 1][n4];
        }
        if (n5 < c.a.ah - 1) {
            by3 = c.a.al[n5 + 1][n4];
        }
        if (n4 > 0) {
            by4 = c.a.al[n5][n4 - 1];
        }
        if (n4 < c.a.ai - 1) {
            n7 = c.a.al[n5][n4 + 1];
        }
        if ((n6 = Math.max(Math.max(by2, by3), Math.max(by4, n7))) == by2) {
            vector = c.a(n2, n3, n4, n5 - 1, (byte)2);
        } else if (n6 == by3) {
            vector = c.a(n2, n3, n4, n5 + 1, (byte)4);
        } else if (n6 == by4) {
            vector = c.a(n2, n3, n4 - 1, n5, (byte)1);
        } else if (n6 == n7) {
            vector = c.a(n2, n3, n4 + 1, n5, (byte)3);
        }
        if (by != 0) {
            vector.addElement(byArray);
        }
        return vector;
    }

    public final Vector a(int n2, int n3, boolean bl) {
        return this.a(n2, n3, true, false);
    }

    public final Vector a(int n2, int n3, boolean bl, boolean by) {
        Vector vector;
        if (bl) {
            vector = c.a((int)this.l, (int)this.m, n2, n3, (byte)0);
        } else {
            byte by2;
            byte by3;
            if (by != 0 && a.d(n2, n3) != null) {
                by = 0;
                for (by3 = n2 - 1; by3 <= n2 + 1; ++by3) {
                    for (by2 = n3 - 1; by2 <= n3 + 1; ++by2) {
                        if ((by3 == n2 && by2 == n3 || by3 != n2) && by2 != n3 || a.d(by3, by2) != null || by3 < 0 || by3 >= c.a.ai || by2 < 0 || by2 >= c.a.ah) continue;
                        n2 = by3;
                        n3 = by2;
                        by = 1;
                        break;
                    }
                    if (by != 0) break;
                }
            }
            vector = new Vector();
            by = Math.abs(n2 - this.l);
            if (by > 0) {
                by3 = 3;
                if (n2 > this.l) {
                    by3 = 1;
                }
                for (by2 = 0; by2 < by; ++by2) {
                    byte[] byArray = new byte[]{by3};
                    vector.addElement(byArray);
                }
            }
            if ((by3 = Math.abs(n3 - this.m)) > 0) {
                by2 = 4;
                if (n3 > this.m) {
                    by2 = 2;
                }
                for (byte by4 = 0; by4 < by3; ++by4) {
                    byte[] byArray = new byte[]{by2};
                    vector.addElement(byArray);
                }
            }
        }
        this.n = (byte)n2;
        this.o = (byte)n3;
        this.C = 1;
        return vector;
    }

    public final c[] a(int n2, int n3, byte by) {
        return this.a(this.r, n2, n3, c.a(this.r, 4), c.a(this.r, 5), by);
    }

    public final c[] a(ad ad2, int n2, int n3, int n4, int n5, byte by) {
        int n6;
        int n7;
        int n8;
        int n9;
        Vector vector = new Vector();
        int n10 = n2 - n5;
        if (n10 < 0) {
            n10 = 0;
        }
        if ((n9 = n3 - n5) < 0) {
            n9 = 0;
        }
        if ((n8 = n2 + n5) >= c.a.ai) {
            n8 = c.a.ai - 1;
        }
        if ((n7 = n3 + n5) >= c.a.ah) {
            n7 = c.a.ah - 1;
        }
        if (ad2 != null && ad2.a.a(3) && by == 0) {
            int n11;
            for (n6 = n2; n6 >= n10 && ((n11 = Math.abs(n6 - n2)) < n4 || n11 > n5 || this.a(ad2, n6, n3, by, vector, true)); --n6) {
            }
            for (n6 = n2; n6 <= n8 && ((n11 = Math.abs(n6 - n2)) < n4 || n11 > n5 || this.a(ad2, n6, n3, by, vector, true)); ++n6) {
            }
            for (n6 = n3; n6 >= n9 && ((n11 = Math.abs(n6 - n3)) < n4 || n11 > n5 || this.a(ad2, n2, n6, by, vector, true)); --n6) {
            }
            for (n6 = n3; n6 <= n7 && ((n11 = Math.abs(n6 - n3)) < n4 || n11 > n5 || this.a(ad2, n2, n6, by, vector, true)); ++n6) {
            }
        } else {
            for (n6 = n10; n6 <= n8; ++n6) {
                for (int i2 = n9; i2 <= n7; ++i2) {
                    n10 = Math.abs(n6 - n2) + Math.abs(i2 - n3);
                    if (n10 < n4 || n10 > n5) continue;
                    this.a(ad2, n6, i2, by, vector, false);
                }
            }
        }
        Object[] objectArray = new c[vector.size()];
        vector.copyInto(objectArray);
        return objectArray;
    }

    private final boolean a(ad object, int n2, int n3, byte by, Vector vector, boolean bl) {
        c c2 = a.d(n2, n3);
        if (c3.q.b == 5) {
            bl = false;
        }
        if (bl) {
            if (!t.a(c3, 18) && c2 != null && c.a.F[c2.A] == c.a.F[c3.A]) {
                return false;
            }
            if (!t.a(c3, 19) && ((ad)object).a.a(0) && ag.a(n2, n3) == c.a((ad)object, 11)) {
                return false;
            }
        }
        if (by == 0) {
            byte by2;
            if (c2 != null) {
                if (c.a.F[c2.A] != c.a.F[c3.A]) {
                    vector.addElement(c2);
                    if (bl && !t.a(c3, 20)) {
                        return false;
                    }
                }
                return true;
            }
            if (c3.A != 2 && ((by2 = ag.a(n2, n3, (byte)0)) == 2 || by2 == 1)) {
                c c3 = new c(n2, n3);
                new c(n2, n3).C = (byte)4;
                vector.addElement(c3);
            }
            return true;
        }
        if (by == 2 && (object = a.d(n2, n3)) != null && c.a.F[((c)object).A] == c.a.F[c3.A]) {
            vector.addElement(object);
        }
        return true;
    }

    /*
     * Unable to fully structure code
     */
    public final void a(byte[][] var1_1, int var2_2, int var3_3, int var4_4, int var5_5, ad var6_6) {
        var7_7 = c.a(this.r, 4);
        var8_8 = c.a(this.r, 5);
        if (var4_4 != -1) {
            var7_7 = var4_4;
        }
        if (var5_5 != -1) {
            var8_8 = var5_5;
        }
        var4_4 = c.a(var6_6, 10);
        if (var6_6 != null) {
            if (var4_4 == 3 || var4_4 == 4) {
                var7_7 = 0;
                var8_8 = 1;
            }
            if (var4_4 == 5 || var4_4 == 6 || var4_4 == 2 || var4_4 == 1) {
                var7_7 = 0;
                var8_8 = 2;
            }
        }
        if ((var5_5 = var2_2 - var8_8) < 0) {
            var5_5 = 0;
        }
        if ((var9_9 = var3_3 - var8_8) < 0) {
            var9_9 = 0;
        }
        if ((var10_10 = var2_2 + var8_8) >= c.a.ai) {
            var10_10 = c.a.ai - 1;
        }
        if ((var11_11 = var3_3 + var8_8) >= c.a.ah) {
            var11_11 = c.a.ah - 1;
        }
        var12_12 = null;
        while (var5_5 <= var10_10) {
            for (var13_13 = var9_9; var13_13 <= var11_11; ++var13_13) {
                block17: {
                    block18: {
                        block16: {
                            if (var6_6 == null) ** GOTO lbl-1000
                            if (var4_4 != 4 && var4_4 != 6) break block16;
                            if (var1_1[var13_13][var5_5] > 0) continue;
                            break block17;
                        }
                        if (var4_4 != 2) break block18;
                        if (var12_12 == null) {
                            var12_12 = c.a.d(var2_2, var3_3);
                        }
                        if (var12_12 == null) ** GOTO lbl-1000
                        if (!s.b(var5_5, var13_13, var12_12, this)) continue;
                        break block17;
                    }
                    if (var4_4 == 1) {
                        if (var12_12 == null) {
                            var12_12 = c.a.d(var2_2, var3_3);
                        }
                        ** if (var12_12 == null) goto lbl-1000
lbl-1000:
                        // 1 sources

                        {
                            if (!s.a((int)var5_5, (int)var13_13, (c)var12_12, (c)this)) continue;
                        }
                    }
                    ** GOTO lbl-1000
                    ** GOTO lbl46
lbl-1000:
                    // 4 sources

                    {
                        if ((var14_14 = Math.abs(var5_5 - var2_2) + Math.abs(var13_13 - var3_3)) < var7_7 || var14_14 > var8_8 || var1_1[var13_13][var5_5] > 0 || this.r != null && this.r.a.a(3) && var5_5 != var2_2 && var13_13 != var3_3) continue;
                    }
                }
                var1_1[var13_13][var5_5] = 127;
            }
            ++var5_5;
        }
    }

    public static int a(c c2, int n2, int n3, c c3) {
        if (c2 == null) {
            return 0;
        }
        int n4 = 0;
        if (c2 != null) {
            n4 = 0 + (c2.j + (c2.d[9] + c2.d[10] << 1) + (c2.d[0] + c2.d[1]) * 10 + (c2.d[5] + c2.d[6] + c2.d[8] + c2.d[7] << 3));
        }
        if (n4 > 9999) {
            n4 = 9999;
        }
        int n5 = n4;
        return n5 += ag.d(n2, n3) >> 1;
    }

    public static c a(c c2, byte by, byte n2) {
        int n3;
        block7: {
            if (c2 == null) {
                return null;
            }
            by = (byte)6;
            n2 = y.a.length;
            for (int i2 = 0; i2 < n2; ++i2) {
                if (y.a[i2] == null || y.a[i2].b != by) continue;
                c c3 = a.d(y.a[i2].c);
                if (c3 == null) {
                    n3 = y.a[i2].c;
                } else {
                    if (!c3.d((byte)1) || c3.i > 0) continue;
                    c3.e();
                    n3 = i2;
                }
                break block7;
            }
            n3 = -1;
        }
        by = (byte)n3;
        if (n3 == -1) {
            return null;
        }
        c c4 = c.a(by, c2.z.a, (byte)2, (int)c2.l, (int)c2.m, true);
        c4.e((byte)1);
        c4.p = c2.p;
        c4.d = c2.d;
        c4.i = c2.i;
        c4.j = c2.j;
        c4.k = c2.k;
        for (n2 = 0; n2 < c2.t.size(); ++n2) {
            ad ad2 = (ad)c2.t.elementAt(n2);
            if (ad2 == null) continue;
            c4.a(ad2.a.c, (byte)-1);
        }
        for (n2 = 0; n2 < c2.u.size(); ++n2) {
            g g2 = (g)c2.u.elementAt(n2);
            if (g2 == null) continue;
            c4.u.addElement(g2);
        }
        c.a(c4);
        return c4;
    }

    static {
        b = 5000;
    }
}


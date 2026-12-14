/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class x
extends j {
    public static s a;
    private j f;
    private String[] g = new String[]{j.b(24), j.b(31), j.b(77)};
    private String[] h = new String[]{j.b(28), j.b(29), j.b(30), j.b(76)};
    public static a b;
    private byte i;
    private String j;
    private int k;
    private int l;
    private int m;
    private int n;
    private int o;
    private int p;
    private int q;
    public int c;
    private boolean r;
    private int s = 1;
    private int t = 4;
    private w u;
    private w v;
    public w d;
    private c[] w;
    w[] e;

    public final void b() {
        j.L.a(j.b(3), j.b(4));
    }

    public x(byte by, String string, j j2) {
        this.i = by;
        this.j = string;
        this.r = false;
        this.f = j2;
        this.w = a.a(-1, -1, (byte)0);
        if (this.w == null || this.w.length == 0) {
            return;
        }
        this.p = this.w.length;
        this.k = 0;
        this.n = x.a.N;
        if (string != null) {
            by = (byte)(m.j + 10);
            this.n -= by;
            this.k += by;
        }
        if (this.i == 1) {
            this.u = w.a("macbar0");
            this.v = w.a("macbar1");
            this.d = w.a("mac");
            this.s = 1;
            this.t = 0;
            this.l = this.u.b + this.t;
        } else {
            this.s = 0;
            this.t = 4;
            this.l = m.j << 1;
            this.e = new w[this.w.length];
            for (by = 0; by < this.e.length; by = (byte)(by + 1)) {
                this.e[by] = s.d(-1);
            }
            if (this.e != null && this.e[0] != null) {
                int n2 = this.e[0].b;
                by = (byte)n2;
                if (n2 > this.l) {
                    this.l = by;
                }
            }
            this.l += this.t;
        }
        this.o = this.n / this.l;
        if (this.o > this.p) {
            this.o = this.p;
        }
        if (this.o < this.p) {
            this.r = true;
        }
        this.m = x.a.M - (this.s << 1);
        if (this.r) {
            this.m -= 6;
        }
        j.L.a(this);
    }

    public static a a(String[] stringArray, j j2, int n2, int n3) {
        if (stringArray == null || stringArray.length == 0) {
            return null;
        }
        a a2 = new a(11, 0, 15);
        new a(11, 0, 15).g = 0;
        a2.h = 14801599;
        a2.i = 14801599;
        a2.K = false;
        a2.k = true;
        a2.a(stringArray, null, null, false, n2, n3, -1, -1, 3, 0, null, false, m.j);
        a2.d = j2;
        a2.a(j2);
        a2.a((byte)0, true);
        s.a(a2);
        j.L.a(a2);
        return a2;
    }

    public final void c() {
        if (j.L.d(1024) || j.L.d(16)) {
            x.a.o = this.w[this.c];
            x.a(this.i == 0 ? this.g : this.h, this, this.O, this.P);
        } else if (j.L.d(2048) && this.f != null) {
            j.L.a(this.f);
        }
        if (j.L.d(1)) {
            --this.c;
            if (this.c < 0) {
                this.c = this.p - 1;
                this.q = this.p - this.o;
                if (this.q < 0) {
                    this.q = 0;
                    return;
                }
            } else if (this.c < this.q) {
                --this.q;
                return;
            }
        } else if (j.L.d(2)) {
            ++this.c;
            if (this.c >= this.p) {
                this.c = 0;
                this.q = 0;
                return;
            }
            if (this.c >= this.q + this.o) {
                ++this.q;
            }
        }
    }

    public final void a(Graphics graphics) {
        graphics.setFont(m.f);
        a.b(graphics);
        a.b(graphics, 0, 0, 11);
        graphics.setColor(0xFFFFFF);
        graphics.drawString(this.j, 5, 10, 0);
        int n2 = this.k;
        int n3 = this.s;
        int n4 = n2;
        int n5 = n3 + 3;
        for (int i2 = this.q; i2 < this.q + this.o; ++i2) {
            int n6;
            if (this.i == 1) {
                n6 = n4 + 6;
                this.u.a(graphics, n3, n4);
                int n7 = this.m - n3 - this.u.a;
                int n8 = n4;
                int n9 = n3 + this.u.a;
                Graphics graphics2 = graphics;
                x x2 = this;
                if (x2.v != null) {
                    graphics2.setClip(n9, n8, n7, x2.v.b);
                    for (int i3 = n9; i3 < n9 + n7; i3 += x2.v.a) {
                        x2.v.a(graphics2, i3, n8);
                    }
                    graphics2.setClip(0, 0, x2.M, x2.N);
                }
                if (i2 == this.c) {
                    graphics.setColor(16754688);
                    graphics.fillRect(n5, n6, this.m - n5, 20);
                    graphics.setColor(0xFFFFFF);
                } else {
                    graphics.setColor(0);
                }
                graphics.drawString(this.w[i2].q.f, n5 + 2, n6, 0);
                if (this.d != null) {
                    this.d.a(graphics, n3 + this.m - this.d.a, n4);
                }
            } else if (this.i == 0) {
                n6 = n3 + 2;
                if (i2 == this.c) {
                    graphics.setColor(16754688);
                } else {
                    graphics.setColor(7504223);
                }
                graphics.fillRect(0, n4 + this.t / 2 + 2, this.M, this.l - this.t - 4);
                if (this.e[i2] != null) {
                    this.e[i2].a(graphics, n6, n4 - 2 + (this.l >> 1) - (this.e[i2].b >> 1));
                    n6 += this.e[i2].a;
                }
                graphics.setColor(0);
                int n10 = n4 + (this.t >> 1) + (m.j - m.i >> 1);
                graphics.drawString(this.w[i2].q.e, n6, n10, 0);
                graphics.drawString(this.w[i2].p + 1 + "\u7ea7", n6, n10 + this.l / 2, 0);
            }
            n4 += this.l;
        }
        if (this.r) {
            ac.a(graphics, n2, this.n, this.M, 6, this.o, this.p, this.q);
        }
        if (j.L.a == this) {
            a.a(graphics, 0, (int)j.L.p, this.N);
            a.a(graphics, 1, (int)j.L.q, this.N);
        }
    }
}


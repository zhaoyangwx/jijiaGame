/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class w
extends i {
    public static r a;
    private i f;
    private String[] g = new String[]{i.b(24), i.b(31)};
    private String[] h = new String[]{i.b(28), i.b(29), i.b(30)};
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
    private v u;
    private v v;
    public v d;
    private c[] w;
    v[] e;

    public final void b() {
        i.L.a(i.b(3), i.b(4));
    }

    public w(byte by, String string, i i2) {
        this.i = by;
        this.j = string;
        this.r = false;
        this.f = i2;
        this.w = a.a(-1, -1, (byte)0);
        if (this.w == null || this.w.length == 0) {
            return;
        }
        this.p = this.w.length;
        this.k = 0;
        this.n = w.a.N;
        if (string != null) {
            by = (byte)(l.j + 10);
            this.n -= by;
            this.k += by;
        }
        if (this.i == 1) {
            this.u = v.a("macbar0");
            this.v = v.a("macbar1");
            this.d = v.a("mac");
            this.s = 1;
            this.t = 0;
            this.l = this.u.b + this.t;
        } else {
            this.s = 0;
            this.t = 4;
            this.l = l.j << 1;
            this.e = new v[this.w.length];
            for (by = 0; by < this.e.length; by = (byte)(by + 1)) {
                this.e[by] = r.d(this.w[by].a());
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
        this.m = w.a.M - (this.s << 1);
        if (this.r) {
            this.m -= 6;
        }
        i.L.a(this);
    }

    public static a a(String[] stringArray, i i2, int n2, int n3) {
        if (stringArray == null || stringArray.length == 0) {
            return null;
        }
        a a2 = new a(11, 0, 15);
        new a(11, 0, 15).g = 0;
        a2.h = 14801599;
        a2.i = 14801599;
        a2.K = false;
        a2.k = true;
        a2.a(stringArray, null, null, false, n2, n3, -1, -1, 3, 0, null, false, l.j);
        a2.d = i2;
        a2.a(i2);
        a2.a((byte)0, true);
        r.a(a2);
        i.L.a(a2);
        return a2;
    }

    public final void c() {
        if (i.L.d(1024) || i.L.d(16)) {
            w.a.o = this.w[this.c];
            w.a(this.i == 0 ? this.g : this.h, this, this.O, this.P);
        } else if (i.L.d(2048) && this.f != null) {
            i.L.a(this.f);
        }
        if (i.L.d(1)) {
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
        } else if (i.L.d(2)) {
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
        graphics.setFont(l.f);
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
                w w2 = this;
                if (w2.v != null) {
                    graphics2.setClip(n9, n8, n7, w2.v.b);
                    for (int i3 = n9; i3 < n9 + n7; i3 += w2.v.a) {
                        w2.v.a(graphics2, i3, n8);
                    }
                    graphics2.setClip(0, 0, w2.M, w2.N);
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
                int n10 = n4 + (this.t >> 1) + (l.j - l.i >> 1);
                graphics.drawString(this.w[i2].q.e, n6, n10, 0);
                graphics.drawString(this.w[i2].p + 1 + "\u7ea7", n6, n10 + this.l / 2, 0);
            }
            n4 += this.l;
        }
        if (this.r) {
            ac.a(graphics, n2, this.n, this.M, 6, this.o, this.p, this.q);
        }
        if (i.L.a == this) {
            a.a(graphics, 0, (int)i.L.o, this.N);
            a.a(graphics, 1, (int)i.L.p, this.N);
        }
    }
}


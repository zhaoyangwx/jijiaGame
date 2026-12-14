/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class d
extends j {
    public static s a;
    private String b;
    private String c;
    private String d = "QQ\u6e38\u620f\u4e2d\u5fc3";
    private String[] e = new String[]{j.b(14), j.b(15), j.b(16), j.b(20), j.b(17), j.b(89), j.b(96), j.b(18), j.b(19), this.d};
    private String[] f;
    private w[] g;
    private w h;
    private w i;
    private w j;
    private w k;
    private int l;
    private int m;
    private int n;
    private int o;
    private int p;
    private int q;
    private int r;
    private int s;
    private int t;
    private int u;
    private int v;
    private short[] w;
    private short[] x = null;

    public final void b() {
        j.L.a(this.b, this.c);
    }

    public d() {
        m.a(false, 5);
        m.a(false, 6);
        a.m();
        d d2 = this;
        int n2 = 0;
        byte[] byArray = new byte[d2.e.length];
        if (s.Y) {
            byArray[0] = 0;
        }
        int n3 = ++n2;
        byArray[n3] = 2;
        int n4 = ++n2;
        byArray[n4] = 1;
        int n5 = ++n2;
        byArray[n5] = 3;
        int n6 = ++n2;
        byArray[n6] = 4;
        int n7 = ++n2;
        byArray[n7] = 9;
        int n8 = ++n2;
        byArray[n8] = 6;
        int n9 = ++n2;
        byArray[n9] = 7;
        int n10 = ++n2;
        byArray[n10] = 8;
        d2.f = new String[++n2];
        d2.g = new w[n2];
        for (n2 = 0; n2 < d2.f.length; ++n2) {
            d2.f[n2] = d2.e[byArray[n2]];
            d2.g[n2] = w.a("ticon" + byArray[n2]);
        }
        d2.h = w.a("tpanel");
        d2.k = w.a("tText");
        d2.i = w.a("ticon_l");
        d2.j = w.a("ticon_s");
        m.c((byte)5);
        m.c((byte)6);
        this.l = 20 + m.j + 10;
        this.m = 10 + m.j - m.i;
        this.v = this.f.length;
        this.w = new short[this.v];
        this.p = 360 / this.v;
        for (int i2 = 0; i2 < this.v; ++i2) {
            this.w[i2] = (short)(this.p * i2);
        }
        this.s = this.h.a / 2 - 4;
        this.t = this.h.b / 2;
        this.n = d.a.O;
        this.o = d.a.P - 2 - 10;
        this.d();
        byArray = null;
        String string = j.b(3);
        d d3 = this;
        this.b = string;
        d3.c = null;
        j.L.a(this);
    }

    public final void c() {
        boolean bl = false;
        if (this.b != null && (j.L.d(1024) || j.L.d(16))) {
            bl = true;
            j.L.j();
        }
        if (j.L.d(4)) {
            this.r -= this.p;
            this.q += this.p;
            --this.u;
            if (this.u < 0) {
                this.u = this.v - 1;
            }
        } else if (j.L.d(8)) {
            this.r += this.p;
            this.q -= this.p;
            if (this.q < 0) {
                this.q += 360;
            }
            ++this.u;
            if (this.u >= this.v) {
                this.u = 0;
            }
        }
        if (this.r != 0) {
            int n2 = -this.r / 2;
            this.r = n2 == 0 ? 0 : (this.r += n2);
        }
        String string = this.f[this.u];
        if (bl) {
            if (string.equals(j.b(14))) {
                j.L.a(a);
                byte[] byArray = s.ar;
                if (s.ar == null) {
                    byArray = m.a("jijia", 1);
                }
                a.a(byArray, false);
                return;
            }
            if (string.equals(j.b(15))) {
                k k2 = new k(1, string, s.ap);
                k2.b(j.b(3), j.b(4));
                k2.a(this);
                j.L.a(k2);
                return;
            }
            if (string.equals(j.b(16))) {
                j.L.a(a);
                a.k();
                return;
            }
            if (string.equals(j.b(20))) {
                a.a(j.b(20), j.b(53), (byte)1, (j)this);
                return;
            }
            if (string.equals(j.b(17))) {
                Object object = m.d;
                object = new k(2, string, (String[])object);
                ((k)object).b(j.b(3), j.b(4));
                ((k)object).a(this);
                j.L.a((j)object);
                return;
            }
            if (this.d.equals(string)) {
                d.a.an = a.a(null, "\u60a8\u786e\u5b9a\u8981\u9000\u51fa\u6e38\u620f\u5e76\u8bbf\u95eeQQ\u6e38\u620f\u4e2d\u5fc3\u5417\uff1f", (j)this, (j)this);
            }
            if (string.equals(j.b(18))) {
                String string2 = j.b(52);
                a.a(j.b(18), string2, (byte)3, (j)this);
                return;
            }
            if (string.equals(j.b(96))) {
                a.a(j.b(96), j.b(97), (byte)2, (j)this);
                return;
            }
            if (string.equals(j.b(19))) {
                d.a.am = a.a(null, j.a(44, new String[]{string, ""}), (j)this, (j)this);
                return;
            }
        }
    }

    public final void a(Graphics graphics) {
        a.b(graphics);
        if (this.k != null) {
            this.k.a(graphics, d.a.O - (this.k.a >> 1), 0);
        }
        if (this.h != null) {
            this.h.a(graphics, this.n - (this.h.a >> 1), this.o + 2 - (this.h.b >> 1));
        }
        int n2 = this.q + this.r;
        for (int i2 = this.w.length - 1; i2 >= 0; --i2) {
            int n3 = (this.w[i2] + n2) % 360;
            if (n3 < 0) {
                n3 += 360;
            }
            int n4 = n3;
            d d2 = this;
            int n5 = this.n + (d2.x[n4 %= 360] * this.s >> 10);
            n4 = n3;
            d2 = this;
            n4 = (n4 + 90) % 360;
            n3 = this.o + (d2.x[n4] * this.t >> 10);
            int n6 = Math.abs(this.u - i2);
            if (this.u == i2) {
                this.g[i2].a(graphics, n5 - (this.g[i2].a >> 1), n3 - (this.g[i2].b >> 1), 0);
                continue;
            }
            if (n6 == 1 || n6 == this.v - 1) {
                this.i.a(graphics, n5 - (this.i.a >> 1), n3 - (this.i.b >> 1), 0);
                continue;
            }
            this.j.a(graphics, n5 - (this.j.a >> 1), n3 - (this.j.b >> 1), 0);
        }
        a.b(graphics, 0, d.a.N - this.l, 0);
        graphics.setColor(0xFFFFFF);
        s.a(graphics, this.f[this.u], d.a.O, d.a.N - this.l + this.m - 1, 17, 0xFFFFFF, 685436);
        if (j.L.a == this && this.b != null) {
            a.a(graphics, 0, (int)j.L.p, this.N);
        }
    }

    private void d() {
        this.x = new short[360];
        int n2 = 1024 * 57;
        int n3 = 0;
        for (int i2 = 0; i2 < 360; ++i2) {
            int n4 = n3 / 57;
            this.x[i2] = (short)n4;
            n3 += (n2 -= n4) / 57;
        }
        this.x[180] = 0;
        this.x[270] = -1024;
    }
}


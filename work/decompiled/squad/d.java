/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class d
extends i {
    public static r a;
    private String b;
    private String c;
    private String[] d = new String[]{i.b(14), i.b(15), i.b(16), i.b(20), i.b(17), "\u62c9\u9614\u793e\u533a", i.b(96), i.b(18), i.b(19)};
    private static String[] e;
    private String[] f;
    private String[] g;
    private v[] h;
    private v i;
    private v j;
    private v k;
    private v l;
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
    private int w;
    private short[] x;
    private int y;
    private boolean z = true;
    private short[] A = null;

    public final void b() {
        i.L.a(this.b, this.c);
    }

    public d() {
        l.a(false, 5);
        l.a(false, 6);
        a.n();
        d d2 = this;
        int n2 = 0;
        byte[] byArray = new byte[d2.d.length];
        if (r.W) {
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
        byArray[n7] = 6;
        int n8 = ++n2;
        byArray[n8] = 7;
        int n9 = ++n2;
        byArray[n9] = 8;
        d2.f = new String[++n2];
        d2.g = new String[n2];
        d2.h = new v[n2];
        for (n2 = 0; n2 < d2.f.length; ++n2) {
            d2.f[n2] = d2.d[byArray[n2]];
            d2.g[n2] = e[byArray[n2]];
            d2.h[n2] = v.a("ticon" + byArray[n2]);
        }
        d2.i = v.a("tpanel");
        d2.l = v.a("tText");
        d2.j = v.a("ticon_l");
        d2.k = v.a("ticon_s");
        l.c((byte)5);
        l.c((byte)6);
        this.m = 20 + l.j + 10;
        this.n = 10 + l.j - l.i;
        this.w = this.f.length;
        this.x = new short[this.w];
        this.q = 360 / this.w;
        for (int i2 = 0; i2 < this.w; ++i2) {
            this.x[i2] = (short)(this.q * i2);
        }
        this.t = this.i.a / 2 - 4;
        this.u = this.i.b / 2;
        this.o = d.a.O;
        this.p = d.a.P - 2 - 10;
        this.d();
        byArray = null;
        String string = i.b(3);
        d d3 = this;
        this.b = string;
        d3.c = null;
        i.L.a(this);
    }

    public final void c() {
        boolean bl = false;
        if (this.b != null && (i.L.d(1024) || i.L.d(16))) {
            bl = true;
            i.L.j();
        }
        if (i.L.d(4)) {
            this.s -= this.q;
            this.r += this.q;
            --this.v;
            if (this.v < 0) {
                this.v = this.w - 1;
            }
            this.y = 0;
            this.z = true;
        } else if (i.L.d(8)) {
            this.s += this.q;
            this.r -= this.q;
            if (this.r < 0) {
                this.r += 360;
            }
            ++this.v;
            if (this.v >= this.w) {
                this.v = 0;
            }
            this.y = 0;
            this.z = true;
        }
        if (this.s != 0) {
            int n2 = -this.s / 2;
            this.s = n2 == 0 ? 0 : (this.s += n2);
        }
        String string = this.f[this.v];
        if (bl) {
            if (string.equals(i.b(14))) {
                i.L.a(a);
                byte[] byArray = r.ao;
                if (r.ao == null) {
                    byArray = l.a("jijia", 1);
                }
                a.a(byArray, false);
                return;
            }
            if (string.equals(i.b(15))) {
                j j2 = new j(1, string, r.am);
                j2.b(i.b(3), i.b(4));
                j2.a(this);
                i.L.a(j2);
                return;
            }
            if (string.equals(i.b(16))) {
                i.L.a(a);
                a.l();
                return;
            }
            if (string.equals(i.b(20))) {
                a.a(i.b(20), i.b(53), (byte)1, (i)this);
                return;
            }
            if (string.equals(i.b(17))) {
                Object object = l.d;
                object = new j(2, string, (String[])object);
                ((j)object).b(i.b(3), i.b(4));
                ((j)object).a(this);
                i.L.a((i)object);
                return;
            }
            if (string.equals(i.b(18))) {
                i.b(52);
                String string2 = null;
                string2 = "\u5317\u4eac\u6625\u817e\u7f51\u7edc\u79d1\u6280\u6709\u9650\u516c\u53f8\n\u4e2d\u56fd\u5730\u533a\u72ec\u5bb6\u53d1\u884c\n\u5ba2\u670d\u7535\u8bdd\uff1a010-84195175\n\u5ba2\u670d\u90ae\u7bb1\uff1aservice@chuntent.com\n\u4f20\u771f\uff1a010-84195328";
                a.a(i.b(18), string2, (byte)3, (i)this);
                return;
            }
            if (string.equals(i.b(96))) {
                String string3 = i.b(97);
                a.a(i.b(96), string3, (byte)2, (i)this);
                return;
            }
            if (string.equals(i.b(19))) {
                d.a.ak = a.a(null, i.a(44, new String[]{string, ""}), (i)this, (i)this);
                return;
            }
        }
    }

    public final void a(Graphics graphics) {
        int n2;
        int n3;
        a.b(graphics);
        if (this.l != null) {
            this.l.a(graphics, d.a.O - (this.l.a >> 1), 0);
        }
        if (this.M >= 160) {
            n3 = 0;
            if (this.l != null) {
                n3 = this.l.b;
            }
            graphics.setColor(0xFFFFFF);
            n2 = l.f.stringWidth(this.g[this.v]) - this.M;
            if (n2 > 0) {
                this.y = this.z ? (this.y -= 2) : (this.y += 2);
                if (this.y > 0 || this.y < -n2) {
                    this.z = !this.z;
                }
                graphics.drawString(this.g[this.v], this.y, n3, 0);
            } else {
                graphics.drawString(this.g[this.v], this.O, n3, 17);
            }
        }
        if (this.i != null) {
            this.i.a(graphics, this.o - (this.i.a >> 1), this.p + 2 - (this.i.b >> 1));
        }
        n3 = this.r + this.s;
        for (n2 = this.x.length - 1; n2 >= 0; --n2) {
            int n4 = (this.x[n2] + n3) % 360;
            if (n4 < 0) {
                n4 += 360;
            }
            int n5 = n4;
            d d2 = this;
            int n6 = this.o + (d2.A[n5 %= 360] * this.t >> 10);
            n5 = n4;
            d2 = this;
            n5 = (n5 + 90) % 360;
            n4 = this.p + (d2.A[n5] * this.u >> 10);
            int n7 = Math.abs(this.v - n2);
            if (this.v == n2) {
                this.h[n2].a(graphics, n6 - (this.h[n2].a >> 1), n4 - (this.h[n2].b >> 1), 0);
                continue;
            }
            if (n7 == 1 || n7 == this.w - 1) {
                this.j.a(graphics, n6 - (this.j.a >> 1), n4 - (this.j.b >> 1), 0);
                continue;
            }
            this.k.a(graphics, n6 - (this.k.a >> 1), n4 - (this.k.b >> 1), 0);
        }
        a.b(graphics, 0, d.a.N - this.m, 0);
        graphics.setColor(0xFFFFFF);
        r.a(graphics, this.f[this.v], d.a.O, d.a.N - this.m + this.n - 1, 17, 0xFFFFFF, 685436);
        if (i.L.a == this && this.b != null) {
            a.a(graphics, 0, (int)i.L.o, this.N);
        }
    }

    private void d() {
        this.A = new short[360];
        int n2 = 1024 * 57;
        int n3 = 0;
        for (int i2 = 0; i2 < 360; ++i2) {
            int n4 = n3 / 57;
            this.A[i2] = (short)n4;
            n3 += (n2 -= n4) / 57;
        }
        this.A[180] = 0;
        this.A[270] = -1024;
    }

    static {
        e = new String[]{"\u91cd\u56de\u4e2d\u65ad\u7684\u6218\u573a", "\u8bfb\u53d6\u4fdd\u5b58\u7684\u8d44\u6599", "\u91cd\u65b0\u5f00\u59cb\u6e38\u620f", "\u6e38\u620f\u64cd\u4f5c\u8bf4\u660e", "\u6e38\u620f\u7684\u97f3\u4e50\u548c\u63d0\u793a\u8bbe\u7f6e", "", "\u6e38\u620f\u5236\u4f5c\u4eba\u5458\u540d\u5355", "\u6e38\u620f\u5ba2\u670d\u7684\u8054\u7cfb\u65b9\u5f0f", "\u9000\u51fa\u5e94\u7528\u7a0b\u5e8f"};
    }
}


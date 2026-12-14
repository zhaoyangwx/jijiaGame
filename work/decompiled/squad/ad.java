/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class ad
extends i {
    public static r a;
    private i c;
    private c d;
    private c e;
    private v[] f;
    private int g;
    private int h;
    private boolean i;
    private int j;
    private boolean k = false;
    private int l;
    public static boolean b;

    public final void b() {
        i.L.a(i.b(3), i.b(4));
    }

    public ad(c c2, c c3, i i2) {
        b = true;
        this.j = (l.j << 1) + 52;
        v v2 = v.a("atc");
        this.h = v2.b;
        this.g = v2.a / 3;
        this.f = new v[3];
        for (int i3 = 0; i3 < 3; ++i3) {
            this.f[i3] = new v(v2, i3, 0, this.g, this.h);
        }
        this.d = c2;
        this.e = c3;
        if (this.e.r != null && this.e.r.b() == 9) {
            this.k = true;
        }
        this.l = l.a((byte)0, "" + this.d.i);
        this.i = this.e.a(this.e.r, this.d, this.d.l, this.d.m);
        this.c = i2;
        i.L.a(this);
    }

    public final void a(Graphics graphics) {
        a.a(graphics);
        graphics.setFont(l.f);
        int n2 = (this.M - 119) / 2;
        int n3 = (this.N - this.j) / 2;
        a.a(graphics, n2, n3, 119, this.j, 15, 7237464, 7237464, 0, 5, false);
        graphics.setClip(0, 0, this.M, this.N);
        graphics.setColor(0);
        graphics.drawRect(n2, n3, 118, this.j - 1);
        ad.a.b.a(graphics, 0, n2, n3 + 1 - ad.a.b.g, 20);
        ad.a.b.a(graphics, 3, n2 + 119 - ad.a.b.f, n3 + this.j - 1, 20);
        graphics.setColor(0xFFFFFF);
        graphics.drawString(this.d.q.e, n2 + 2, n3, 0);
        graphics.setColor(0xFF3300);
        graphics.drawString(this.e.q.e, n2 + 119, n3 + this.j - l.j, 24);
        c.a(graphics, this.d.i, this.d.j, (n2 += 53) - 24, (n3 += l.j) + 6 - 3, 0);
        this.d.a(graphics, n2 - this.l - 24, n3 + 6 - (l.b((byte)0) >> 1), 0, this.d.i, false, false, true, false);
        ad.a.c.a(graphics, n2 + (13 - ad.a.c.a >> 1), n3 + 6 - (ad.a.c.b >> 1));
        this.e.a(graphics, n2 + 13, n3 + 6 - (l.b((byte)0) >> 1), 0, this.e.i, false, true, true, false);
        int n4 = c.a(this.d.r, 2);
        String string = String.valueOf(c.a(this.d, this.d.r, this.e, false)) + "*" + (n4 += s.a(this.d, this.d.r, (byte)30));
        l.a(graphics, string, n2 - l.a((byte)0, string), (n3 += 13) + 6 - (l.b((byte)0) >> 1), 0);
        this.f[0].a(graphics, n2 + (13 - this.g >> 1), n3 + (13 - this.h >> 1));
        if (!this.k) {
            string = "--";
            if (this.i) {
                int n5 = c.a(this.e.r, 2);
                string = String.valueOf(c.a(this.e, this.e.r, this.d, false)) + "*" + (n5 += s.a(this.e, this.e.r, (byte)30));
            }
            l.a(graphics, string, n2 + 13, n3 + 6 - (l.b((byte)0) >> 1), 0);
        }
        string = String.valueOf(c.a(this.d, this.d.r, this.e)) + ".";
        l.a(graphics, string, n2 - l.a((byte)0, string), (n3 += 13) + 6 - (l.b((byte)0) >> 1), 0);
        this.f[1].a(graphics, n2 + (13 - this.g >> 1), n3 + (13 - this.h >> 1));
        if (!this.k) {
            string = "--";
            if (this.i) {
                string = String.valueOf(c.a(this.e, this.e.r, this.d)) + ".";
            }
            l.a(graphics, string, n2 + 13, n3 + 6 - (l.b((byte)0) >> 1), 0);
        }
        string = String.valueOf(c.a(this.d, this.d.r)) + ".";
        l.a(graphics, string, n2 - l.a((byte)0, string), (n3 += 13) + 6 - (l.b((byte)0) >> 1), 0);
        this.f[2].a(graphics, n2 + (13 - this.g >> 1), n3 + (13 - this.h >> 1));
        if (!this.k) {
            string = "--";
            if (this.i) {
                string = String.valueOf(c.a(this.e, this.e.r)) + ".";
            }
            l.a(graphics, string, n2 + 13, n3 + 6 - (l.b((byte)0) >> 1), 0);
        } else {
            graphics.setColor(0xFF3300);
            graphics.drawString("\u9632\u5fa1", n2 + 13, n3 - 6 - (l.j >> 1) - 1, 0);
        }
        if (i.L.a == this) {
            a.a(graphics, 0, (int)i.L.o, this.N);
            a.a(graphics, 1, (int)i.L.p, this.N);
        }
    }

    public final void c() {
        a.e();
        if (i.L.d(1024) || i.L.d(16)) {
            b = false;
            i.L.a(a);
            a.a(ad.a.o, ad.a.z[ad.a.y]);
            ad.a.K = false;
            ad.a.aw = null;
            a.k();
            i.L.l();
            return;
        }
        if (i.L.d(2048)) {
            b = false;
            if (this.c != null) {
                i.L.a(this.c);
            }
        }
    }

    static {
        b = false;
    }
}


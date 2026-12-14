/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class ae
extends j {
    public static s a;
    private j c;
    private c d;
    private c e;
    private w[] f;
    private int g;
    private int h;
    private boolean i;
    private int j;
    private boolean k = false;
    private int l;
    public static boolean b;

    public final void b() {
        j.L.a(j.b(3), j.b(4));
    }

    public ae(c c2, c c3, j j2) {
        b = true;
        this.j = (m.j << 1) + 52;
        w w2 = w.a("atc");
        this.h = w2.b;
        this.g = w2.a / 3;
        this.f = new w[3];
        for (int i2 = 0; i2 < 3; ++i2) {
            this.f[i2] = new w(w2, i2, 0, this.g, this.h);
        }
        this.d = c2;
        this.e = c3;
        if (this.e.r != null && this.e.r.b() == 9) {
            this.k = true;
        }
        this.l = m.a((byte)0, "" + this.d.i);
        this.i = this.e.a(this.e.r, this.d, this.d.l, this.d.m);
        this.c = j2;
        j.L.a(this);
    }

    public final void a(Graphics graphics) {
        a.a(graphics);
        graphics.setFont(m.f);
        int n2 = (this.M - 119) / 2;
        int n3 = (this.N - this.j) / 2;
        a.a(graphics, n2, n3, 119, this.j, 15, 7237464, 7237464, 0, 5, false);
        graphics.setClip(0, 0, this.M, this.N);
        graphics.setColor(0);
        graphics.drawRect(n2, n3, 118, this.j - 1);
        ae.a.b.a(graphics, 0, n2, n3 + 1 - ae.a.b.g, 20);
        ae.a.b.a(graphics, 3, n2 + 119 - ae.a.b.f, n3 + this.j - 1, 20);
        graphics.setColor(0xFFFFFF);
        graphics.drawString(this.d.q.e, n2 + 2, n3, 0);
        graphics.setColor(0xFF3300);
        graphics.drawString(this.e.q.e, n2 + 119, n3 + this.j - m.j, 24);
        c.a(graphics, this.d.i, this.d.j, (n2 += 53) - 24, (n3 += m.j) + 6 - 3, 0);
        this.d.a(graphics, n2 - this.l - 24, n3 + 6 - (m.b((byte)0) >> 1), 0, this.d.i, false, false, true, false);
        ae.a.c.a(graphics, n2 + (13 - ae.a.c.a >> 1), n3 + 6 - (ae.a.c.b >> 1));
        this.e.a(graphics, n2 + 13, n3 + 6 - (m.b((byte)0) >> 1), 0, this.e.i, false, true, true, false);
        int n4 = c.a(this.d.r, 2);
        String string = String.valueOf(c.a(this.d, this.d.r, this.e, false)) + "*" + (n4 += t.a(this.d, this.d.r, (byte)30));
        m.a(graphics, string, n2 - m.a((byte)0, string), (n3 += 13) + 6 - (m.b((byte)0) >> 1), 0);
        this.f[0].a(graphics, n2 + (13 - this.g >> 1), n3 + (13 - this.h >> 1));
        if (!this.k) {
            string = "--";
            if (this.i) {
                int n5 = c.a(this.e.r, 2);
                string = String.valueOf(c.a(this.e, this.e.r, this.d, false)) + "*" + (n5 += t.a(this.e, this.e.r, (byte)30));
            }
            m.a(graphics, string, n2 + 13, n3 + 6 - (m.b((byte)0) >> 1), 0);
        }
        string = String.valueOf(c.a(this.d, this.d.r, this.e)) + ".";
        m.a(graphics, string, n2 - m.a((byte)0, string), (n3 += 13) + 6 - (m.b((byte)0) >> 1), 0);
        this.f[1].a(graphics, n2 + (13 - this.g >> 1), n3 + (13 - this.h >> 1));
        if (!this.k) {
            string = "--";
            if (this.i) {
                string = String.valueOf(c.a(this.e, this.e.r, this.d)) + ".";
            }
            m.a(graphics, string, n2 + 13, n3 + 6 - (m.b((byte)0) >> 1), 0);
        }
        string = String.valueOf(c.a(this.d, this.d.r)) + ".";
        m.a(graphics, string, n2 - m.a((byte)0, string), (n3 += 13) + 6 - (m.b((byte)0) >> 1), 0);
        this.f[2].a(graphics, n2 + (13 - this.g >> 1), n3 + (13 - this.h >> 1));
        if (!this.k) {
            string = "--";
            if (this.i) {
                string = String.valueOf(c.a(this.e, this.e.r)) + ".";
            }
            m.a(graphics, string, n2 + 13, n3 + 6 - (m.b((byte)0) >> 1), 0);
        } else {
            graphics.setColor(0xFF3300);
            graphics.drawString("\u9632\u5fa1", n2 + 13, n3 - 6 - (m.j >> 1) - 1, 0);
        }
        if (j.L.a == this) {
            a.a(graphics, 0, (int)j.L.p, this.N);
            a.a(graphics, 1, (int)j.L.q, this.N);
        }
    }

    public final void c() {
        a.e();
        if (j.L.d(1024) || j.L.d(16)) {
            b = false;
            j.L.a(a);
            a.a(ae.a.o, ae.a.z[ae.a.y]);
            ae.a.R = false;
            ae.a.aA = null;
            a.j();
            j.L.k();
            return;
        }
        if (j.L.d(2048)) {
            b = false;
            if (this.c != null) {
                j.L.a(this.c);
            }
        }
    }

    static {
        b = false;
    }
}


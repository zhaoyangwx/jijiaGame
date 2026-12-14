/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class af
extends j {
    public static s a;
    private j c;
    private String d;
    private int e;
    private int f;
    private int g;
    private int h = 2;
    private int i;
    private int j;
    private int k;
    private int l;
    private int m;
    private boolean n;
    private static c o;
    private ad p;
    private byte q;
    private static int r;
    private static int s;
    private w t;
    private String[] u;
    private int[] v;
    private int[] w;
    private int[] x;
    private int[] y;
    private int[] z;
    private static final int[] A;
    private static int B;
    private int C;
    private int D;
    private int E = m.f.charWidth('\u91d1');
    private int F = this.E * "\u653b\u51fb".length();
    private boolean G;
    public static a b;
    private String H = String.valueOf(this.D);
    private int I = m.a((byte)0, this.H) + 5;

    public af(c c2, String string, w w2, j j2, byte by, ad ad2) {
        if (c2 == null) {
            return;
        }
        o = c2;
        this.q = by;
        this.p = ad2;
        this.G = true;
        this.n = false;
        this.c = j2;
        this.d = string;
        this.e = 0;
        this.D = 0;
        this.i = af.a.N;
        this.t = w2;
        if (this.M >= 200) {
            r = 8;
            s = 16;
        } else if (this.M >= 176) {
            r = 4;
            s = 8;
        }
        int n2 = m.j + 10;
        this.i -= n2;
        this.e += n2;
        this.f = m.j + this.h;
        n2 = 12 + (this.h << 1);
        if (this.f < n2) {
            this.f = n2;
        }
        this.i -= this.f;
        this.C = this.N - this.f;
        this.i -= this.f;
        this.j = this.i / this.f;
        if (this.q == 1) {
            this.k = 4;
            this.u = new String[4];
            this.v = new int[4];
            this.w = new int[4];
            this.x = new int[4];
            this.y = new int[4];
            this.z = new int[4];
            for (n2 = 0; n2 < 4; ++n2) {
                this.z[n2] = 0;
                switch (n2) {
                    case 0: {
                        this.u[0] = "\u8010\u529b";
                        this.w[0] = af.o.j;
                        this.y[0] = af.o.e;
                        break;
                    }
                    case 1: {
                        this.u[1] = c.a((byte)0);
                        this.w[1] = af.o.d[0];
                        this.y[1] = af.o.f;
                        break;
                    }
                    case 2: {
                        this.u[2] = c.a((byte)1);
                        this.w[2] = af.o.d[1];
                        this.y[2] = af.o.g;
                        break;
                    }
                    default: {
                        this.u[3] = c.a((byte)3);
                        this.w[3] = af.o.d[3];
                        this.y[3] = af.o.h;
                    }
                }
                this.v[n2] = this.w[n2];
                this.x[n2] = this.y[n2];
            }
        } else if (this.q == 2) {
            if (this.p == null) {
                return;
            }
            B = this.p.a.a[8];
            this.k = 2;
            this.u = new String[2];
            this.v = new int[2];
            this.w = new int[2];
            this.x = new int[2];
            this.y = new int[2];
            this.z = new int[2];
            for (n2 = 0; n2 < 2; ++n2) {
                this.z[n2] = 0;
                switch (n2) {
                    case 0: {
                        this.u[0] = "\u653b\u51fb";
                        this.w[0] = (this.p.a.a[0] & 0xFF) + this.p.c * B;
                        this.y[0] = this.p.c;
                        break;
                    }
                    default: {
                        this.u[1] = "\u547d\u4e2d";
                        this.w[1] = this.p.a.a[1] + this.p.d * 5;
                        this.y[1] = this.p.d;
                    }
                }
                this.v[n2] = this.w[n2];
                this.x[n2] = this.y[n2];
            }
        }
        if (this.j > this.k) {
            this.j = this.k;
        }
        if (this.j < this.k) {
            this.n = true;
        }
        this.g = af.a.M;
        if (this.n) {
            this.g -= 6;
        }
        if (this.j > this.k) {
            this.j = this.k;
        }
        if (this.j < this.k) {
            this.n = true;
        }
        this.g = af.a.M;
        if (this.n) {
            this.g -= 6;
        }
        j.L.a(this);
    }

    /*
     * Enabled aggressive block sorting
     */
    public final void c() {
        if (j.L.d(1024) || j.L.d(16)) {
            int n2 = c.b - this.D;
            if (n2 >= 0) {
                if (this.D == 0) {
                    return;
                }
                b = a.a(null, "\u786e\u8ba4\u6539\u9020\u5b8c\u4e86\u5417\uff1f", this, this, this.N);
            } else {
                af.a.ay = a.a(null, "\u4f60\u7684\u94b1\u4e0d\u591f\uff0c\u53ef\u5151\u6362100,000\u91d1\u5e01\uff0c\u662f\u5426\u5151\u6362\uff1f", this, this, this.N);
            }
        } else if (j.L.d(2048) && this.c != null) {
            j.L.a(this.c);
        }
        if (j.L.d(1)) {
            --this.m;
            if (this.m < 0) {
                this.m = this.k - 1;
                this.l = this.k - this.j;
                if (this.l >= 0) return;
                this.l = 0;
                return;
            }
            if (this.m >= this.l) return;
            --this.l;
            return;
        }
        if (j.L.d(2)) {
            ++this.m;
            if (this.m >= this.k) {
                this.m = 0;
                this.l = 0;
                return;
            }
            if (this.m < this.l + this.j) return;
            ++this.l;
            return;
        }
        if (j.L.d(4)) {
            if (this.y[this.m] == 5) return;
            if (this.x[this.m] <= this.y[this.m]) return;
            if (this.x[this.m] <= 0) return;
            if (this.x[this.m] > 5) return;
            int n3 = this.m;
            this.x[n3] = this.x[n3] - 1;
            this.a((byte)-1);
            this.e();
            return;
        }
        if (!j.L.d(8)) return;
        if (this.y[this.m] == 5) return;
        if (this.x[this.m] < 0) return;
        if (this.x[this.m] >= 5) return;
        int n4 = this.m;
        this.x[n4] = this.x[n4] + 1;
        this.a((byte)1);
        this.e();
    }

    public final void a(Graphics graphics) {
        int n2;
        int n3;
        graphics.setFont(m.f);
        a.b(graphics);
        a.b(graphics, 0, 0, 7);
        graphics.setColor(14671788);
        graphics.drawString(af.o.q.f, 5, 10, 0);
        graphics.setColor(15792073);
        graphics.fillRect(0, this.e, this.M, this.N);
        graphics.setColor(0);
        graphics.drawLine(0, this.e, this.M, this.e);
        graphics.drawString(this.d, this.O, this.e + this.h, 17);
        graphics.drawLine(0, this.e + this.f, this.M, this.e + this.f);
        if (this.t != null) {
            this.t.a(graphics, this.M - this.t.a, 2);
        }
        int n4 = this.e + this.f;
        for (n3 = this.l; n3 < this.l + this.j; ++n3) {
            int n5;
            int n6;
            if (n3 == this.m) {
                graphics.setColor(16754688);
                graphics.fillRect(0, n4 + 1, this.M, this.f);
            }
            graphics.setColor(0);
            n2 = this.h;
            int n7 = n4 + (this.f - m.j) / 2;
            graphics.setColor(0);
            graphics.drawString(this.u[n3], n2, n7, 0);
            int n8 = m.a((byte)0, 1);
            int n9 = m.b((byte)0);
            n2 = n2 + this.F + s;
            n9 = n4 + (this.f - n9) / 2;
            m.a(graphics, "-", n2, n9, 0, 0);
            n2 = n2 + n8 + s;
            int n10 = n4 + (this.f - 12) / 2;
            for (n6 = 0; n6 < 5; ++n6) {
                n5 = n2 + n6 * (r + 6);
                graphics.setColor(5391668);
                graphics.fillRect(n5, n10, 6, 12);
            }
            for (n6 = 0; n6 < this.x[n3]; ++n6) {
                n5 = n2 + n6 * (r + 6);
                graphics.setColor(16769866);
                graphics.fillRect(n5, n10, 6, 12);
            }
            for (n6 = 0; n6 < this.y[n3]; ++n6) {
                n5 = n2 + n6 * (r + 6);
                graphics.setColor(16138240);
                graphics.fillRect(n5, n10, 6, 12);
            }
            graphics.setColor(0);
            for (n6 = 0; n6 < 5; ++n6) {
                n5 = n2 + n6 * (r + 6);
                graphics.drawRect(n5, n10, 6, 12);
            }
            n2 = n2 + 30 + (r << 2) + s;
            m.a(graphics, "+", n2, n9, 0, 0);
            n6 = n2 + n8 + s;
            graphics.setColor(0);
            if (this.v[n3] != this.w[n3]) {
                graphics.setColor(255);
            }
            graphics.drawString(String.valueOf(this.v[n3]), n6, n7, 0);
            n4 += this.f;
        }
        n3 = this.C;
        graphics.setColor(4280110);
        graphics.fillRect(0, this.C, this.M, this.f);
        graphics.setColor(12894124);
        n2 = this.h << 1;
        m.a(graphics, String.valueOf(c.b), n2, n3 + this.h, 0, 0);
        this.H = String.valueOf(this.D);
        this.I = m.a((byte)0, this.H);
        graphics.setColor(12894124);
        n2 = this.M - this.I - (this.h << 1);
        if (this.G) {
            m.a(graphics, this.H, n2, n3 + this.h, 0, 0);
        } else {
            m.a(graphics, this.H, n2, n3 + this.h, 1, 0);
        }
        if (this.n) {
            ac.a(graphics, this.e + this.f, this.i, this.M, 6, this.j, this.k, this.l);
        }
        if (j.L.a == this) {
            a.a(graphics, 0, (int)j.L.p, this.N);
            a.a(graphics, 1, (int)j.L.q, this.N);
        }
    }

    /*
     * Enabled force condition propagation
     * Lifted jumps to return sites
     */
    private void a(byte n2) {
        if (this.q == 1) {
            switch (this.m) {
                case 0: {
                    if (n2 == 1) {
                        this.v[this.m] = this.v[this.m] + n2 * (this.v[this.m] / 20);
                        return;
                    }
                    if (n2 != -1) return;
                    n2 = this.x[this.m] - this.y[this.m];
                    this.v[this.m] = this.w[this.m];
                    for (int i2 = 0; i2 < n2; ++i2) {
                        this.v[this.m] = this.v[this.m] + this.v[this.m] / 20;
                    }
                    return;
                }
                case 1: {
                    this.v[this.m] = this.v[this.m] + (n2 << 1);
                    return;
                }
                case 2: {
                    this.v[this.m] = this.v[this.m] + (n2 << 1);
                    return;
                }
                case 3: {
                    this.v[this.m] = this.v[this.m] + (n2 << 1);
                }
                default: {
                    return;
                }
            }
        }
        if (this.q != 2) return;
        switch (this.m) {
            case 0: {
                this.v[this.m] = this.v[this.m] + n2 * B;
                return;
            }
            case 1: {
                this.v[this.m] = this.v[this.m] + n2 * 5;
            }
        }
    }

    private void e() {
        this.D = 0;
        for (int i2 = 0; i2 < this.z.length; ++i2) {
            int n2 = this.x[i2] - this.y[i2];
            if (this.x[i2] != this.y[i2]) {
                n2 = this.x[i2];
            }
            if (n2 == 0) continue;
            int n3 = n2;
            n2 = this.y[i2];
            int n4 = 0;
            while (n2 < n3) {
                if (n2 >= 0 && n2 < A.length) {
                    n4 += A[n2];
                }
                ++n2;
            }
            this.z[i2] = n4;
            this.D += this.z[i2];
        }
        if (c.b - this.D >= 0) {
            this.G = true;
            return;
        }
        this.G = false;
    }

    public final void d() {
        int n2;
        if (this.q == 1) {
            block16: for (n2 = 0; n2 < 4; ++n2) {
                switch (n2) {
                    case 0: {
                        af.o.e = (byte)this.x[0];
                        af.o.j = (short)this.v[0];
                        continue block16;
                    }
                    case 1: {
                        af.o.f = (byte)this.x[1];
                        af.o.d[0] = (byte)this.v[1];
                        continue block16;
                    }
                    case 2: {
                        af.o.g = (byte)this.x[2];
                        af.o.d[1] = (byte)this.v[2];
                        continue block16;
                    }
                    default: {
                        af.o.h = (byte)this.x[3];
                        af.o.d[3] = (byte)this.v[3];
                    }
                }
            }
        } else if (this.q == 2) {
            block17: for (n2 = 0; n2 < 2; ++n2) {
                switch (n2) {
                    case 0: {
                        this.p.c = (byte)this.x[0];
                        continue block17;
                    }
                    default: {
                        this.p.d = (byte)this.x[1];
                    }
                }
            }
        }
        c.b -= this.D;
        v0.D = 0;
        if (this.q == 1) {
            for (n2 = 0; n2 < 4; ++n2) {
                this.z[n2] = 0;
                switch (n2) {
                    case 0: {
                        this.w[0] = af.o.j;
                        this.y[0] = af.o.e;
                        break;
                    }
                    case 1: {
                        this.w[1] = af.o.d[0];
                        this.y[1] = af.o.f;
                        break;
                    }
                    case 2: {
                        this.w[2] = af.o.d[1];
                        this.y[2] = af.o.g;
                        break;
                    }
                    default: {
                        this.w[3] = af.o.d[3];
                        this.y[3] = af.o.h;
                    }
                }
                this.v[n2] = this.w[n2];
                this.x[n2] = this.y[n2];
            }
            return;
        }
        if (this.q == 2 && this.p != null) {
            B = this.p.a.a[8];
            for (n2 = 0; n2 < 2; ++n2) {
                this.z[n2] = 0;
                switch (n2) {
                    case 0: {
                        this.w[0] = (this.p.a.a[0] & 0xFF) + this.p.c * B;
                        this.y[0] = this.p.c;
                        break;
                    }
                    default: {
                        this.w[1] = this.p.a.a[1] + this.p.d * 5;
                        this.y[1] = this.p.d;
                    }
                }
                this.v[n2] = this.w[n2];
                this.x[n2] = this.y[n2];
            }
        }
    }

    static {
        r = 2;
        s = 2;
        A = new int[]{2000, 4000, 8000, 16000, 30000};
        B = 0;
    }
}


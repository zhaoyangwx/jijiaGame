/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class b
extends j {
    public static s a;
    public j b;
    private String g;
    private String h;
    private w i;
    private String j = "\u5c5e\u6027\u70b9\u5206\u914d,'\u5de6/\u53f3'\u589e\u52a0\u6216\u51cf\u5c11.";
    private String k = "'\u5de6/\u53f3'\u9009\u62e9\u662f\u5426\u5b66\u4e60.";
    private byte[] l;
    private String[] m = new String[]{"<-->", "<\u5b66\u4e60>"};
    private String n = "";
    private int o;
    private int p;
    c c;
    private int q;
    private int r;
    private int s;
    private int t;
    private int u;
    private int v;
    private int w;
    private int x;
    private boolean y;
    int d;
    private byte z;
    private byte A;
    private byte B;
    private byte C;
    private int D;
    private boolean E = true;
    public static a e;
    public static a f;
    private String F = "   ";

    private void b(String string, String string2) {
        this.g = string;
        this.h = string2;
    }

    public final void b() {
        j.L.a(this.g, this.h);
    }

    private final void e() {
        if (this.r < 4) {
            String string = "";
            switch (this.r) {
                case 0: {
                    string = ac.b[2];
                    break;
                }
                case 1: {
                    string = ac.b[3];
                    break;
                }
                case 2: {
                    string = ac.b[4];
                    break;
                }
                case 3: {
                    string = ac.b[5];
                }
            }
            this.n = this.j + string;
        } else {
            this.n = this.k;
            int n2 = this.r - 4;
            g g2 = (g)this.c.v.elementAt(n2);
            if (g2 != null) {
                this.n = this.n + "[" + g2.d + "]";
            }
        }
        this.D = 0;
        this.E = true;
    }

    public b(c c2, w w2, j j2) {
        if (c2 == null) {
            return;
        }
        this.c = c2;
        this.d = this.c.x;
        this.z = this.c.d[5];
        this.A = this.c.d[6];
        this.B = this.c.d[7];
        this.C = this.c.d[8];
        this.l = new byte[this.c.v.size()];
        this.x = 4 + this.c.v.size();
        this.e();
        if (this.M > 128) {
            this.i = w2;
        }
        this.p = m.j;
        this.q = this.p << 1;
        if (this.i != null && this.q < this.i.b) {
            this.q = this.i.b;
            this.p = this.q / 2;
        }
        this.o = this.p - m.i >> 1;
        this.v = m.j;
        if (this.v < b.a.h.g) {
            this.v = b.a.h.g;
        }
        this.w = (this.v - m.i) / 2;
        this.t = this.N - this.q - m.j;
        this.u = this.t / this.v;
        if (this.u > this.x) {
            this.u = this.x;
        }
        this.y = false;
        if (this.u < this.x) {
            this.y = true;
        }
        this.b = j2;
        if (j2 instanceof a) {
            this.b(j.b(3), j.b(4));
            return;
        }
        this.b(j.b(3), null);
    }

    private final void f() {
        int n2 = this.r - 4;
        g g2 = (g)this.c.v.elementAt(n2);
        if (this.l[n2] == 0) {
            if (this.d >= g2.o) {
                this.d -= g2.o;
                this.l[n2] = 1;
                return;
            }
            this.n = "\u5347\u7ea7\u70b9\u6570\u4e0d\u591f.";
            this.g();
            return;
        }
        this.l[n2] = 0;
        this.d += g2.o;
    }

    /*
     * Enabled force condition propagation
     * Lifted jumps to return sites
     */
    public final void c() {
        boolean bl;
        boolean bl2;
        block36: {
            block37: {
                block38: {
                    block39: {
                        block34: {
                            block35: {
                                bl2 = false;
                                if (this.g != null && (j.L.d(1024) || j.L.d(16))) {
                                    bl2 = true;
                                    j.L.j();
                                }
                                bl = false;
                                if (this.h != null && j.L.d(2048)) {
                                    bl = true;
                                }
                                if (!j.L.d(4)) break block34;
                                if (this.r >= 4) break block35;
                                switch (this.r) {
                                    case 0: {
                                        if (this.z > this.c.d[5]) {
                                            this.z = (byte)(this.z - 1);
                                            ++this.d;
                                            break;
                                        }
                                        break block36;
                                    }
                                    case 1: {
                                        if (this.A > this.c.d[6]) {
                                            this.A = (byte)(this.A - 1);
                                            ++this.d;
                                            break;
                                        }
                                        break block36;
                                    }
                                    case 2: {
                                        if (this.B > this.c.d[7]) {
                                            this.B = (byte)(this.B - 1);
                                            ++this.d;
                                            break;
                                        }
                                        break block36;
                                    }
                                    case 3: {
                                        if (this.C > this.c.d[8]) {
                                            this.C = (byte)(this.C - 1);
                                            ++this.d;
                                        } else {
                                            break;
                                        }
                                    }
                                }
                                break block36;
                            }
                            this.f();
                            break block36;
                        }
                        if (!j.L.d(8)) break block37;
                        if (this.r >= 4) break block38;
                        if (this.d <= 0) break block39;
                        switch (this.r) {
                            case 0: {
                                if (this.z < c.c((byte)5)) {
                                    this.z = (byte)(this.z + 1);
                                    --this.d;
                                    break;
                                }
                                break block36;
                            }
                            case 1: {
                                if (this.A < c.c((byte)6)) {
                                    this.A = (byte)(this.A + 1);
                                    --this.d;
                                    break;
                                }
                                break block36;
                            }
                            case 2: {
                                if (this.B < c.c((byte)7)) {
                                    this.B = (byte)(this.B + 1);
                                    --this.d;
                                    break;
                                }
                                break block36;
                            }
                            case 3: {
                                if (this.C < c.c((byte)8)) {
                                    this.C = (byte)(this.C + 1);
                                    --this.d;
                                } else {
                                    break;
                                }
                            }
                        }
                        break block36;
                    }
                    this.g();
                    break block36;
                }
                this.f();
                break block36;
            }
            if (j.L.d(1)) {
                --this.r;
                if (this.r < 0) {
                    this.r = this.x - 1;
                    this.s = this.x - this.u;
                    if (this.s < 0) {
                        this.s = 0;
                    }
                } else if (this.r < this.s) {
                    --this.s;
                }
                this.e();
            } else if (j.L.d(2)) {
                ++this.r;
                if (this.r >= this.x) {
                    this.r = 0;
                    this.s = 0;
                } else if (this.r >= this.s + this.u) {
                    ++this.s;
                }
                this.e();
            }
        }
        if (bl2) {
            if (this.c.x <= 0) {
                if (this.b == null) return;
                j.L.a(this.b);
                return;
            }
            e = a.a(null, "\u786e\u8ba4\u70b9\u6570\u5206\u914d\u5b8c\u6210\u4e86\u5417\uff1f", this, this, this.N);
            return;
        }
        if (!bl || this.b == null) return;
        j.L.a(this.b);
    }

    private void g() {
        f = a.a(null, "\u4f60\u7684\u6280\u80fd\u70b9\u4e0d\u591f\uff0c\u53ef\u4e3a\u8be5\u89d2\u8272\u8d2d\u4e7010\u4e2a\u6280\u80fd\u70b9\u6570\uff0c\u662f\u5426\u6fc0\u6d3b?", this, this, this.N);
    }

    public final void d() {
        this.c.x = (short)this.d;
        this.c.d[5] = this.z;
        this.c.d[6] = this.A;
        this.c.d[7] = this.B;
        this.c.d[8] = this.C;
        for (int i2 = this.c.v.size() - 1; i2 >= 0; --i2) {
            g g2 = (g)this.c.v.elementAt(i2);
            if (this.l[i2] != 1) continue;
            this.c.a(g2);
        }
    }

    public final void a(Graphics graphics) {
        graphics.setFont(m.f);
        a.b(graphics);
        Graphics graphics2 = graphics;
        b b2 = this;
        int n2 = 0;
        if (b2.i != null) {
            graphics2.setClip(0, 0, b2.i.a, b2.q);
            b2.i.a(graphics2, 0, (b2.q >> 1) - (b2.i.b >> 1));
            graphics2.setClip(0, 0, b2.M, b2.N);
            n2 = 0 + (b2.i.a + 1);
        }
        int n3 = b2.o;
        graphics2.setColor(0xFFFFFF);
        int n4 = n2;
        graphics2.drawString(b2.c.q.e + b2.F + (b2.c.p + 1) + "\u7ea7", n4, n3, 20);
        n4 = n2;
        graphics2.setColor(0xFFFF00);
        graphics2.drawString("\u5269\u4f59" + b2.d + "\u70b9", n4, n3 += b2.p, 20);
        int n5 = this.q;
        graphics.setColor(0);
        graphics.fillRect(-1, n5, this.M + 2, this.t);
        graphics.setColor(15792073);
        graphics.fillRect(-1, n5 + 1, this.M + 2, this.t - 2);
        int n6 = n5 + this.w;
        for (n2 = this.s; n2 < this.s + this.u; ++n2) {
            if (n2 == this.r) {
                graphics.setColor(16754688);
                graphics.fillRect(2, n5 + 1, this.M - 6 - 2, this.v - 2);
            }
            if (n2 < 4) {
                m.a(graphics, "-", 62 - m.a((byte)0, 1) - 10, n5 + 1 + (this.v - m.b((byte)0) >> 1), 0, 4);
                m.a(graphics, "+", 2 + m.f.stringWidth("999") + 1 + 60, n5 + 1 + (this.v - m.b((byte)0) >> 1), 0, 4);
                switch (n2) {
                    case 0: {
                        graphics.setColor(0);
                        graphics.drawString(c.a((byte)5), 2, n6, 0);
                        if (this.z != this.c.d[5]) {
                            graphics.setColor(255);
                        }
                        graphics.drawString(String.valueOf(this.z), 62, n6, 0);
                        break;
                    }
                    case 1: {
                        graphics.setColor(0);
                        graphics.drawString(c.a((byte)6), 2, n6, 0);
                        if (this.A != this.c.d[6]) {
                            graphics.setColor(255);
                        }
                        graphics.drawString(String.valueOf(this.A), 62, n6, 0);
                        break;
                    }
                    case 2: {
                        graphics.setColor(0);
                        graphics.drawString(c.a((byte)7), 2, n6, 0);
                        if (this.B != this.c.d[7]) {
                            graphics.setColor(255);
                        }
                        graphics.drawString(String.valueOf(this.B), 62, n6, 0);
                        break;
                    }
                    case 3: {
                        graphics.setColor(0);
                        graphics.drawLine(0, n5 + this.v, this.M, n5 + this.v);
                        graphics.drawString(c.a((byte)8), 2, n6, 0);
                        if (this.C != this.c.d[8]) {
                            graphics.setColor(255);
                        }
                        graphics.drawString(String.valueOf(this.C), 62, n6, 0);
                    }
                }
            } else {
                n3 = n2 - 4;
                g g2 = (g)this.c.v.elementAt(n3);
                if (g2 != null) {
                    w w2 = g2.a();
                    if (w2 != null) {
                        w2.a(graphics, 2, n5 + (this.v >> 1) - 7 + 1, 0);
                    }
                    int n7 = 0;
                    graphics.setColor(0);
                    graphics.drawString(g2.c, 18, n6, 0);
                    n7 = 18 + m.f.stringWidth(g2.c);
                    graphics.drawString(this.F + g2.o, n7, n6, 0);
                    n7 += m.f.stringWidth(this.F + g2.o) + 5;
                    if (this.l[n3] == 1) {
                        graphics.setColor(255);
                    }
                    graphics.drawString(this.m[this.l[n3]], n7, n6, 0);
                }
            }
            n6 += this.v;
            n5 += this.v;
        }
        if (this.y) {
            ac.a(graphics, this.q, this.t, this.M, 6, this.u, this.x, this.s);
        }
        graphics.setColor(10140277);
        graphics.fillRect(-1, this.N - m.j, this.M + 2, m.j);
        graphics.setColor(0);
        n2 = m.f.stringWidth(this.n) - this.M;
        if (n2 > 0) {
            this.D = this.E ? (this.D -= 2) : (this.D += 2);
            if (this.D > 0 || this.D < -n2) {
                this.E = !this.E;
            }
        }
        graphics.drawString(this.n, this.D, this.N, 36);
        if (j.L.a == this) {
            if (this.g != null) {
                a.a(graphics, 0, (int)j.L.p, this.N);
            }
            if (this.h != null) {
                a.a(graphics, 1, (int)j.L.q, this.N);
            }
        }
    }
}


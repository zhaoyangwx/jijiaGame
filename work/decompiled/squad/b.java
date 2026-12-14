/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class b
extends i {
    public static r a;
    public i b;
    private String d;
    private String e;
    private v f;
    private String g = "\u5c5e\u6027\u70b9\u5206\u914d,'\u5de6/\u53f3'\u589e\u52a0\u6216\u51cf\u5c11.";
    private String h = "'\u5de6/\u53f3'\u9009\u62e9\u662f\u5426\u5b66\u4e60.";
    private byte[] i;
    private String[] j = new String[]{"<-->", "<\u5b66\u4e60>"};
    private String k = "";
    private int l;
    private int m;
    private c n;
    private int o;
    private int p;
    private int q;
    private int r;
    private int s;
    private int t;
    private int u;
    private int v;
    private boolean w;
    private int x;
    private byte y;
    private byte z;
    private byte A;
    private byte B;
    private int C;
    private boolean D = true;
    public static a c;
    private String E = "   ";

    private void b(String string, String string2) {
        this.d = string;
        this.e = string2;
    }

    public final void b() {
        i.L.a(this.d, this.e);
    }

    private final void e() {
        if (this.p < 4) {
            String string = "";
            switch (this.p) {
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
            this.k = this.g + string;
        } else {
            this.k = this.h;
            int n2 = this.p - 4;
            g g2 = (g)this.n.v.elementAt(n2);
            if (g2 != null) {
                this.k = this.k + "[" + g2.d + "]";
            }
        }
        this.C = 0;
        this.D = true;
    }

    public b(c c2, v v2, i i2) {
        if (c2 == null) {
            return;
        }
        this.n = c2;
        this.x = this.n.x;
        this.y = this.n.d[5];
        this.z = this.n.d[6];
        this.A = this.n.d[7];
        this.B = this.n.d[8];
        this.i = new byte[this.n.v.size()];
        this.v = 4 + this.n.v.size();
        this.e();
        if (this.M > 128) {
            this.f = v2;
        }
        this.m = l.j;
        this.o = this.m << 1;
        if (this.f != null && this.o < this.f.b) {
            this.o = this.f.b;
            this.m = this.o / 2;
        }
        this.l = this.m - l.i >> 1;
        this.t = l.j;
        if (this.t < b.a.h.g) {
            this.t = b.a.h.g;
        }
        this.u = (this.t - l.i) / 2;
        this.r = this.N - this.o - l.j;
        this.s = this.r / this.t;
        if (this.s > this.v) {
            this.s = this.v;
        }
        this.w = false;
        if (this.s < this.v) {
            this.w = true;
        }
        this.b = i2;
        if (i2 instanceof a) {
            this.b(i.b(3), i.b(4));
            return;
        }
        this.b(i.b(3), null);
    }

    private final void f() {
        int n2 = this.p - 4;
        g g2 = (g)this.n.v.elementAt(n2);
        if (this.i[n2] == 0) {
            if (this.x >= g2.o) {
                this.x -= g2.o;
                this.i[n2] = 1;
                return;
            }
            this.k = "\u5347\u7ea7\u70b9\u6570\u4e0d\u591f.";
            return;
        }
        this.i[n2] = 0;
        this.x += g2.o;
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
                    block34: {
                        block35: {
                            bl2 = false;
                            if (this.d != null && (i.L.d(1024) || i.L.d(16))) {
                                bl2 = true;
                                i.L.j();
                            }
                            bl = false;
                            if (this.e != null && i.L.d(2048)) {
                                bl = true;
                            }
                            if (!i.L.d(4)) break block34;
                            if (this.p >= 4) break block35;
                            switch (this.p) {
                                case 0: {
                                    if (this.y > this.n.d[5]) {
                                        this.y = (byte)(this.y - 1);
                                        ++this.x;
                                        break;
                                    }
                                    break block36;
                                }
                                case 1: {
                                    if (this.z > this.n.d[6]) {
                                        this.z = (byte)(this.z - 1);
                                        ++this.x;
                                        break;
                                    }
                                    break block36;
                                }
                                case 2: {
                                    if (this.A > this.n.d[7]) {
                                        this.A = (byte)(this.A - 1);
                                        ++this.x;
                                        break;
                                    }
                                    break block36;
                                }
                                case 3: {
                                    if (this.B > this.n.d[8]) {
                                        this.B = (byte)(this.B - 1);
                                        ++this.x;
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
                    if (!i.L.d(8)) break block37;
                    if (this.p >= 4) break block38;
                    if (this.x <= 0) break block36;
                    switch (this.p) {
                        case 0: {
                            if (this.y < c.c((byte)5)) {
                                this.y = (byte)(this.y + 1);
                                --this.x;
                                break;
                            }
                            break block36;
                        }
                        case 1: {
                            if (this.z < c.c((byte)6)) {
                                this.z = (byte)(this.z + 1);
                                --this.x;
                                break;
                            }
                            break block36;
                        }
                        case 2: {
                            if (this.A < c.c((byte)7)) {
                                this.A = (byte)(this.A + 1);
                                --this.x;
                                break;
                            }
                            break block36;
                        }
                        case 3: {
                            if (this.B < c.c((byte)8)) {
                                this.B = (byte)(this.B + 1);
                                --this.x;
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
            if (i.L.d(1)) {
                --this.p;
                if (this.p < 0) {
                    this.p = this.v - 1;
                    this.q = this.v - this.s;
                    if (this.q < 0) {
                        this.q = 0;
                    }
                } else if (this.p < this.q) {
                    --this.q;
                }
                this.e();
            } else if (i.L.d(2)) {
                ++this.p;
                if (this.p >= this.v) {
                    this.p = 0;
                    this.q = 0;
                } else if (this.p >= this.q + this.s) {
                    ++this.q;
                }
                this.e();
            }
        }
        if (bl2) {
            if (this.n.x <= 0) {
                if (this.b == null) return;
                i.L.a(this.b);
                return;
            }
            c = a.a(null, "\u786e\u8ba4\u70b9\u6570\u5206\u914d\u5b8c\u6210\u4e86\u5417\uff1f", this, this, this.N);
            return;
        }
        if (!bl || this.b == null) return;
        i.L.a(this.b);
    }

    public final void d() {
        this.n.x = (short)this.x;
        this.n.d[5] = this.y;
        this.n.d[6] = this.z;
        this.n.d[7] = this.A;
        this.n.d[8] = this.B;
        for (int i2 = this.n.v.size() - 1; i2 >= 0; --i2) {
            g g2 = (g)this.n.v.elementAt(i2);
            if (this.i[i2] != 1) continue;
            this.n.a(g2);
        }
    }

    public final void a(Graphics graphics) {
        graphics.setFont(l.f);
        a.b(graphics);
        Graphics graphics2 = graphics;
        b b2 = this;
        int n2 = 0;
        if (b2.f != null) {
            graphics2.setClip(0, 0, b2.f.a, b2.o);
            b2.f.a(graphics2, 0, (b2.o >> 1) - (b2.f.b >> 1));
            graphics2.setClip(0, 0, b2.M, b2.N);
            n2 = 0 + (b2.f.a + 1);
        }
        int n3 = b2.l;
        graphics2.setColor(0xFFFFFF);
        int n4 = n2;
        graphics2.drawString(b2.n.q.e + b2.E + (b2.n.p + 1) + "\u7ea7", n4, n3, 20);
        n4 = n2;
        graphics2.setColor(0xFFFF00);
        graphics2.drawString("\u5269\u4f59" + b2.x + "\u70b9", n4, n3 += b2.m, 20);
        int n5 = this.o;
        graphics.setColor(0);
        graphics.fillRect(-1, n5, this.M + 2, this.r);
        graphics.setColor(15792073);
        graphics.fillRect(-1, n5 + 1, this.M + 2, this.r - 2);
        int n6 = n5 + this.u;
        for (n2 = this.q; n2 < this.q + this.s; ++n2) {
            if (n2 == this.p) {
                graphics.setColor(16754688);
                graphics.fillRect(2, n5 + 1, this.M - 6 - 2, this.t - 2);
            }
            if (n2 < 4) {
                l.a(graphics, "-", 62 - l.a((byte)0, 1) - 10, n5 + 1 + (this.t - l.b((byte)0) >> 1), 0, 4);
                l.a(graphics, "+", 2 + l.f.stringWidth("999") + 1 + 60, n5 + 1 + (this.t - l.b((byte)0) >> 1), 0, 4);
                switch (n2) {
                    case 0: {
                        graphics.setColor(0);
                        graphics.drawString(c.a((byte)5), 2, n6, 0);
                        if (this.y != this.n.d[5]) {
                            graphics.setColor(255);
                        }
                        graphics.drawString(String.valueOf(this.y), 62, n6, 0);
                        break;
                    }
                    case 1: {
                        graphics.setColor(0);
                        graphics.drawString(c.a((byte)6), 2, n6, 0);
                        if (this.z != this.n.d[6]) {
                            graphics.setColor(255);
                        }
                        graphics.drawString(String.valueOf(this.z), 62, n6, 0);
                        break;
                    }
                    case 2: {
                        graphics.setColor(0);
                        graphics.drawString(c.a((byte)7), 2, n6, 0);
                        if (this.A != this.n.d[7]) {
                            graphics.setColor(255);
                        }
                        graphics.drawString(String.valueOf(this.A), 62, n6, 0);
                        break;
                    }
                    case 3: {
                        graphics.setColor(0);
                        graphics.drawLine(0, n5 + this.t, this.M, n5 + this.t);
                        graphics.drawString(c.a((byte)8), 2, n6, 0);
                        if (this.B != this.n.d[8]) {
                            graphics.setColor(255);
                        }
                        graphics.drawString(String.valueOf(this.B), 62, n6, 0);
                    }
                }
            } else {
                n3 = n2 - 4;
                g g2 = (g)this.n.v.elementAt(n3);
                if (g2 != null) {
                    v v2 = g2.a();
                    if (v2 != null) {
                        v2.a(graphics, 2, n5 + (this.t >> 1) - 7 + 1, 0);
                    }
                    int n7 = 0;
                    graphics.setColor(0);
                    graphics.drawString(g2.c, 18, n6, 0);
                    n7 = 18 + l.f.stringWidth(g2.c);
                    graphics.drawString(this.E + g2.o, n7, n6, 0);
                    n7 += l.f.stringWidth(this.E + g2.o) + 5;
                    if (this.i[n3] == 1) {
                        graphics.setColor(255);
                    }
                    graphics.drawString(this.j[this.i[n3]], n7, n6, 0);
                }
            }
            n6 += this.t;
            n5 += this.t;
        }
        if (this.w) {
            ac.a(graphics, this.o, this.r, this.M, 6, this.s, this.v, this.q);
        }
        graphics.setColor(10140277);
        graphics.fillRect(-1, this.N - l.j, this.M + 2, l.j);
        graphics.setColor(0);
        n2 = l.f.stringWidth(this.k) - this.M;
        if (n2 > 0) {
            this.C = this.D ? (this.C -= 2) : (this.C += 2);
            if (this.C > 0 || this.C < -n2) {
                this.D = !this.D;
            }
        }
        graphics.drawString(this.k, this.C, this.N, 36);
        if (i.L.a == this) {
            if (this.d != null) {
                a.a(graphics, 0, (int)i.L.o, this.N);
            }
            if (this.e != null) {
                a.a(graphics, 1, (int)i.L.p, this.N);
            }
        }
    }
}


/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class ac
extends i {
    public static r a;
    private i c;
    private static boolean d;
    private String e;
    private String f;
    private c g;
    private int h;
    private int i;
    private int j;
    private int k;
    private int l;
    private int m;
    private int n;
    private int o;
    private boolean p;
    private int q;
    private int r;
    private int s;
    private int t;
    private int u;
    private int v;
    private v[] w;
    private v[] x;
    private v y;
    private static byte[] z;
    private int A;
    private int B;
    public static final String[] b;
    private static String[] C;
    private byte D;
    private int E;
    private int F = 0;
    private int G = 0;
    private boolean H = true;
    private String I = "   ";

    public final void b() {
        i.L.a(this.e, this.f);
    }

    private final void d() {
        this.j = 0;
        this.k = 0;
        this.o = z[this.D];
        this.l = this.N - this.h - this.i - l.j;
        this.m = this.l / this.n;
        if (this.m > this.o) {
            this.m = this.o;
        }
        this.p = false;
        if (this.m < this.o) {
            this.p = true;
        }
    }

    public ac(c object, v object2, i i2) {
        if (object == null) {
            return;
        }
        this.g = object;
        System.gc();
        object = v.a("kitbag");
        this.s = ((v)object).a / 2;
        this.t = ((v)object).b;
        this.w = new v[2];
        for (int i3 = 0; i3 < 2; ++i3) {
            this.w[i3] = new v((v)object, i3, 0, this.s, this.t);
        }
        Object object3 = v.a("kitbagText");
        this.u = ((v)object3).a;
        this.v = ((v)object3).b / 4;
        this.x = new v[4];
        for (int i4 = 0; i4 < 4; ++i4) {
            this.x[i4] = new v((v)object3, 0, i4, this.u, this.v);
        }
        this.y = object2;
        this.D = 0;
        this.E = (this.M - this.s) / 3;
        if (this.E >= this.s - 10) {
            this.E = this.s - 10;
        }
        this.r = l.j;
        this.h = this.r << 1;
        if (this.y != null && this.h < this.y.b) {
            this.h = this.y.b;
            if (this.h > 45) {
                this.h = 45;
            }
            this.r = this.h / 2;
        }
        this.q = this.r - l.i >> 1;
        this.h = this.r << 1;
        this.i = this.t;
        byte[] byArray = new byte[4];
        z = byArray;
        byArray[0] = 9;
        ac.z[2] = 5;
        ac.z[3] = (byte)this.g.t.size();
        this.A = this.g.u.size();
        this.B = this.g.v.size();
        this.F = 0;
        if (this.g.w.size() > 0) {
            this.F = 1;
        }
        ac.z[1] = (byte)(this.A + this.B + this.F);
        this.n = l.j;
        this.d();
        object3 = i.b(4);
        object2 = i.b(3);
        ac ac2 = this;
        this.e = object2;
        ac2.f = object3;
        object2 = i2;
        ac2 = this;
        this.c = object2;
        if (object2 != null && ac2.f == null) {
            ac2.f = i.b(4);
        }
        i.L.a(this);
    }

    public final void c() {
        a.e();
        ++this.G;
        if (this.G >= 12) {
            this.G = 0;
            this.H = !this.H;
        }
        boolean bl = false;
        if (this.e != null && (i.L.d(1024) || i.L.d(16))) {
            bl = true;
            i.L.j();
        }
        boolean bl2 = false;
        if (this.f != null && i.L.d(2048)) {
            bl2 = true;
        }
        if (i.L.d(4)) {
            if (this.D > 0) {
                this.D = (byte)(this.D - 1);
                this.d();
            }
        } else if (i.L.d(8)) {
            if (this.D < 3) {
                this.D = (byte)(this.D + 1);
                this.d();
            }
        } else if (i.L.d(1)) {
            --this.j;
            if (this.j < 0) {
                this.j = this.o - 1;
                this.k = this.o - this.m;
                if (this.k < 0) {
                    this.k = 0;
                }
            } else if (this.j < this.k) {
                --this.k;
            }
        } else if (i.L.d(2)) {
            ++this.j;
            if (this.j >= this.o) {
                this.j = 0;
                this.k = 0;
            } else if (this.j >= this.k + this.m) {
                ++this.k;
            }
        }
        if (bl && this.o > 0) {
            a a2 = new a(10, 12, 15);
            String string = i.b(7);
            switch (this.D) {
                case 0: {
                    if (this.j < 0 || this.j >= b.length) break;
                    string = b[this.j];
                    break;
                }
                case 1: {
                    Object object = null;
                    if (this.j < this.F) {
                        string = "\u5df2\u89e6\u53d1\u6280\u80fd\uff0c\u6216\u8005\u654c\u4eba\u5bf9\u81ea\u5df1\u4f5c\u7528\u7684\u6280\u80fd\u6548\u679c";
                    } else if (this.j < this.A + this.F) {
                        object = (g)this.g.u.elementAt(this.j - this.F);
                        string = i.a("[\u5df2\u638c\u63e1\u6280\u80fd]", 6816541);
                    } else {
                        object = (g)this.g.v.elementAt(this.j - this.A - this.F);
                        string = i.a("[\u53ef\u5b66\u4e60\u7684\u65b0\u6280\u80fd\uff0c\u672a\u638c\u63e1]", 6816541);
                    }
                    if (object == null) break;
                    string = string + "\n" + ((g)object).b();
                    break;
                }
                case 2: {
                    if (this.j < 0 || this.j >= b.length) break;
                    string = C[this.j];
                    break;
                }
                case 3: {
                    Object object = (ab)this.g.t.elementAt(this.j);
                    if (object == null) break;
                    string = ((ab)object).a(false);
                }
            }
            int n2 = (l.j << 1) + (a.J << 1) + 2;
            a2.a(null, null, string, this.M, n2, (byte)2);
            a2.a(0, this.N - a2.q, 0);
            a2.h = 10140277;
            a2.i = 10140277;
            a2.K = false;
            a2.E = true;
            a2.g = 0;
            a2.A = 1;
            a2.d = this;
            a2.a(this);
            a2.w = false;
            i.L.a(a2);
            return;
        }
        if (bl2 && this.c != null) {
            i.L.a(this.c);
        }
    }

    public final void a(Graphics graphics) {
        a.b(graphics);
        graphics.setFont(l.f);
        Graphics graphics2 = graphics;
        ac ac2 = this;
        int n2 = 0;
        if (ac2.y != null) {
            graphics2.setClip(0, 0, ac2.y.a, ac2.h);
            ac2.y.a(graphics2, 0, (ac2.h >> 1) - (ac2.y.b >> 1));
            graphics2.setClip(0, 0, ac2.M, ac2.N);
            n2 = 0 + (ac2.y.a + 1);
        }
        if (ac2.g.A == 2) {
            graphics2.setColor(0xFF3300);
        } else {
            graphics2.setColor(0xFFFFFF);
        }
        int n3 = ac2.q;
        int n4 = n2;
        graphics2.drawString(ac2.g.q.e, n4, n3, 20);
        graphics2.setColor(16246586);
        graphics2.drawString(ac2.g.z.c, n4 += l.f.stringWidth(ac2.g.q.e), n3, 0);
        n4 = n2;
        graphics2.setColor(0xFFFFFF);
        graphics2.drawString(ac2.g.q.f, n4, n3 += ac2.r, 20);
        int n5 = this.h;
        int n6 = 0;
        n2 = 0;
        for (n3 = 0; n3 < 4; ++n3) {
            if (n3 != this.D) {
                this.w[1].a(graphics, n6, n5);
                this.x[n3].a(graphics, n6 + (this.s - this.u >> 1), n5 + (this.t - this.v >> 1));
            } else {
                n2 = n6;
            }
            n6 += this.E;
        }
        this.w[0].a(graphics, n2, n5);
        this.x[this.D].a(graphics, n2 + (this.s - this.u >> 1), n5 + (this.t - this.v >> 1));
        graphics.setColor(0);
        graphics.fillRect(-1, n5 += this.i, this.M + 2, this.l);
        graphics.setColor(15792073);
        graphics.fillRect(-1, n5 + 1, this.M + 2, this.l - 2);
        n3 = (this.n - l.i) / 2;
        n5 += n3;
        for (n6 = this.k; n6 < this.k + this.m; ++n6) {
            if (n6 == this.j) {
                graphics.setColor(16754688);
                graphics.fillRect(2, n5 - n3 + 1, this.M - 6 - 2, this.n - 2);
            }
            graphics.setColor(0);
            switch (this.D) {
                case 0: {
                    switch (n6) {
                        case 0: {
                            graphics.drawString("\u7b49\u7ea7" + this.I + (this.g.p + 1), 2, n5, 0);
                            break;
                        }
                        case 1: {
                            String string = "" + r.a(this.g, (int)this.g.p);
                            if (this.g.p + 1 >= 20) {
                                string = "--";
                            }
                            graphics.drawString("\u7ecf\u9a8c" + this.I + this.g.y + "(" + string + ")", 2, n5, 0);
                            break;
                        }
                        case 2: {
                            graphics.drawString(c.a((byte)5) + this.I + c.b(this.g, (byte)5), 2, n5, 0);
                            break;
                        }
                        case 3: {
                            graphics.drawString(c.a((byte)6) + this.I + c.b(this.g, (byte)6), 2, n5, 0);
                            break;
                        }
                        case 4: {
                            graphics.drawString(c.a((byte)7) + this.I + c.b(this.g, (byte)7), 2, n5, 0);
                            break;
                        }
                        case 5: {
                            graphics.drawString(c.a((byte)8) + this.I + c.b(this.g, (byte)8), 2, n5, 0);
                            break;
                        }
                        case 6: {
                            graphics.drawString(c.a((byte)9) + this.I + c.b(this.g, (byte)9), 2, n5, 0);
                            break;
                        }
                        case 7: {
                            graphics.drawString(c.a((byte)10) + this.I + c.b(this.g, (byte)10), 2, n5, 0);
                            break;
                        }
                        case 8: {
                            graphics.drawString("\u5269\u4f59\u5347\u7ea7\u70b9\u6570" + this.I + this.g.x, 2, n5, 0);
                        }
                    }
                    break;
                }
                case 1: {
                    g g2 = null;
                    if (n6 < this.F) {
                        n4 = 2;
                        for (int i2 = 0; i2 < this.g.w.size(); ++i2) {
                            Object object = (s)this.g.w.elementAt(i2);
                            if (object == null || (object = ((s)object).a.a()) == null) continue;
                            ((v)object).a(graphics, n4, n5 - n3 + (this.n >> 1) - 7 + 1, 0);
                            n4 += 15;
                        }
                    } else if (n6 < this.A + this.F) {
                        g2 = (g)this.g.u.elementAt(n6 - this.F);
                    } else {
                        if (this.H) {
                            graphics.setColor(r.a(255, 15792073, this.G, 11));
                        } else {
                            graphics.setColor(r.a(15792073, 255, this.G, 11));
                        }
                        g2 = (g)this.g.v.elementAt(n6 - this.A - this.F);
                    }
                    if (g2 == null) break;
                    v v2 = g2.a();
                    if (v2 != null) {
                        v2.a(graphics, 2, n5 - n3 + (this.n >> 1) - 7 + 1, 0);
                    }
                    graphics.drawString(g2.c, 18, n5, 0);
                    break;
                }
                case 2: {
                    switch (n6) {
                        case 0: {
                            graphics.drawString("\u8010\u529b" + this.I + this.g.j, 2, n5, 0);
                            break;
                        }
                        case 1: {
                            graphics.drawString(c.a((byte)0) + this.I + c.b(this.g, (byte)0), 2, n5, 0);
                            break;
                        }
                        case 2: {
                            graphics.drawString(c.a((byte)1) + this.I + c.b(this.g, (byte)1), 2, n5, 0);
                            break;
                        }
                        case 3: {
                            graphics.drawString(c.a((byte)2) + this.I + c.b(this.g, (byte)2), 2, n5, 0);
                            break;
                        }
                        case 4: {
                            graphics.drawString(c.a((byte)3) + this.I + c.b(this.g, (byte)3), 2, n5, 0);
                            break;
                        }
                        case 5: {
                            graphics.drawString(c.a((byte)4) + this.I + c.b(this.g, (byte)4), 2, n5, 0);
                        }
                    }
                    break;
                }
                case 3: {
                    ab ab2 = (ab)this.g.t.elementAt(n6);
                    if (ab2 == null) break;
                    v v3 = c.c(ab2);
                    if (v3 != null) {
                        v3.a(graphics, 2, n5 - n3 + (this.n >> 1) - 6 + 1, 0);
                    }
                    graphics.drawString(ab2.a.e, 34, n5, 0);
                }
            }
            n5 += this.n;
        }
        if (this.p) {
            ac.a(graphics, this.i + this.h, this.l, this.M, 6, this.m, this.o, this.k);
        }
        graphics.setColor(10140277);
        graphics.fillRect(-1, this.N - l.j, this.M + 2, l.j);
        graphics.setColor(0);
        graphics.drawString("\u6309\u786e\u5b9a\u952e\u67e5\u770b\u8bf4\u660e", this.O, this.N - l.j, 17);
        if (i.L.a == this) {
            if (this.e != null) {
                a.a(graphics, 0, (int)i.L.o, this.N);
            }
            if (this.f != null) {
                a.a(graphics, 1, (int)i.L.p, this.N);
            }
        }
    }

    public static void a(Graphics graphics, int n2, int n3, int n4, int n5, int n6, int n7, int n8) {
        n4 -= 6;
        if ((n3 -= 2) > 2) {
            graphics.setColor(0);
            graphics.fillRect(n4 - 1, n2, 8, n3 + 2);
            graphics.setColor(3231036);
            graphics.fillRect(n4, n2 + 1, 6, n3);
            n5 = (n3 - 2) * n6 / n7;
            if (n5 < 1) {
                n5 = 1;
            }
            graphics.setColor(10993997);
            graphics.fillRect(n4 + 1, n2 + (n3 - 2) * n8 / n7 + 2, 4, n5);
        }
    }

    static {
        d = false;
        b = new String[]{"\u9a7e\u9a76\u5458\u7684\u7b49\u7ea7\uff0c\u5f71\u54cd\u53ef\u6b66\u5668\u7684\u88c5\u5907\u6761\u4ef6\u548c\u6280\u80fd\u5b66\u4e60", "\u9a7e\u9a76\u5458\u6218\u6597\u6240\u83b7\u5f97\u7684\u603b\u7ecf\u9a8c/\u4e0b\u6b21\u5347\u7ea7\u6240\u9700\u7ecf\u9a8c", "\u5f71\u54cd\u683c\u6597\u653b\u51fb\u7684\u547d\u4e2d\u7387\uff0c\u653b\u51fb\u529b\uff0c\u5fc5\u6740\u7387", "\u5f71\u54cd\u5c04\u51fb\u653b\u51fb\u7684\u547d\u4e2d\u7387\uff0c\u653b\u51fb\u529b\uff0c\u5fc5\u6740\u7387", "\u9a7e\u9a76\u5458\u7684\u6280\u672f\uff0c\u5f71\u54cd\u547d\u4e2d\u7387", "\u9a7e\u9a76\u5458\u7684\u53cd\u5e94\uff0c\u5f71\u54cd\u56de\u907f\u7387", "AP\u7684\u6700\u5927\u4e0a\u9650\uff0c\u89d2\u8272\u7684\u79fb\u52a8\uff0c\u4f7f\u7528\u7269\u54c1\uff0c\u6280\u80fd\uff0c\u653b\u51fb\u90fd\u4f1a\u6d88\u8017AP", "\u6bcf\u56de\u5408\u56de\u590d\u7684AP\u91cf", "\u9a7e\u9a76\u5458\u5b66\u4e60\u6280\u80fd\u6216\u63d0\u5347\u5c5e\u6027\u53ef\u4f7f\u7528\u7684\u70b9\u6570"};
        C = new String[]{"\u673a\u4f53\u7684\u751f\u547d\u503c\uff0c\u51cf\u52300\u65f6\u6b7b\u4ea1", "\u673a\u4f53\u7684\u9632\u5fa1\u529b\uff0c\u5bf9\u653b\u51fb\u7684\u4f24\u5bb3\u51cf\u5c11\u91cf", "\u5f71\u54cd\u56de\u907f\u7387", "\u673a\u4f53\u6bcf\u56de\u5408\u6700\u5927\u79fb\u52a8\u8ddd\u79bb", "\u673a\u4f53\u80fd\u642d\u8f7d\u7684\u88c5\u5907\u603b\u91cd\u91cf"};
    }
}


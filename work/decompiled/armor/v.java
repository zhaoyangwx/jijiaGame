/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import java.util.Vector;
import javax.microedition.lcdui.Graphics;

public final class v
extends j {
    public static s a;
    private j e;
    private int f;
    private int g;
    private int h;
    private int i;
    private int j;
    private int k;
    private int l;
    public int b;
    private boolean m;
    private static c n;
    private w o;
    private String[] p = new String[]{j.b(39), j.b(40), j.b(38), j.b(99)};
    private String[] q = new String[]{j.b(39), j.b(38)};
    private int r = 1;
    private static ad[] s;
    private static ad[] t;
    public static int c;
    public static ad d;

    public final void b() {
        j.L.a(j.b(3), j.b(4));
    }

    private static ad[] a(c c2) {
        Vector<ad> vector = new Vector<ad>();
        for (int i2 = 0; i2 < c2.t.size(); ++i2) {
            ad ad2 = (ad)c2.t.elementAt(i2);
            if (ad2.a.a()) continue;
            vector.addElement(ad2);
        }
        Object[] objectArray = new ad[vector.size()];
        vector.copyInto(objectArray);
        return objectArray;
    }

    public v(c c2, w w2, j j2) {
        if (c2 == null) {
            return;
        }
        c = 4;
        n = c2;
        v.a.o = c2;
        this.m = false;
        this.e = j2;
        this.o = w2;
        v.d();
        this.i = v.a.N;
        int n2 = m.j + 10;
        this.i -= n2;
        this.f += n2;
        this.g = m.j + this.r;
        if (this.g < 13) {
            this.g = 13;
        }
        this.i -= this.g;
        this.j = this.i / this.g;
        this.k = 7;
        if (this.j > this.k) {
            this.j = this.k;
        }
        if (this.j < this.k) {
            this.m = true;
        }
        this.h = v.a.M;
        if (this.m) {
            this.h -= 6;
        }
        this.f();
        j.L.a(this);
    }

    public static void d() {
        d = null;
        s = null;
        t = null;
        c c2 = n;
        Vector<ad> vector = new Vector<ad>();
        for (int i2 = 0; i2 < c2.t.size(); ++i2) {
            ad ad2 = (ad)c2.t.elementAt(i2);
            if (!ad2.a.a()) continue;
            vector.addElement(ad2);
        }
        Object[] objectArray = new ad[vector.size()];
        vector.copyInto(objectArray);
        s = objectArray;
        t = v.a(n);
    }

    public final void c() {
        if (j.L.d(1024) || j.L.d(16)) {
            d = null;
            String[] stringArray = this.q;
            if (this.b >= 1 && this.b <= 2) {
                if (v.a(s, this.b, 1)) {
                    stringArray = this.p;
                    d = s[this.b - 1];
                }
            } else if (this.b >= c && this.b <= this.k - 1 && v.a(t, this.b, c)) {
                stringArray = this.p;
                d = t[this.b - c];
            }
            a a2 = new a(11, 0, 15);
            new a(11, 0, 15).g = 0;
            a2.h = 14801599;
            a2.i = 14801599;
            a2.K = false;
            a2.k = true;
            a2.a(stringArray, null, null, false, this.O, this.P, -1, -1, 3, 0, null, false, m.j);
            a2.d = this;
            a2.a(this);
            a2.a((byte)0, true);
            s.a(a2);
            j.L.a(a2);
        } else if (j.L.d(2048) && this.e != null) {
            j.L.a(this.e);
            s = null;
            t = null;
            n = null;
        }
        if (j.L.d(1)) {
            this.e();
            if (this.b == 0 || this.b == 3) {
                this.e();
                return;
            }
        } else if (j.L.d(2)) {
            this.f();
            if (this.b == 0 || this.b == 3) {
                this.f();
            }
        }
    }

    private void e() {
        --this.b;
        if (this.b < 0) {
            this.b = this.k - 1;
            this.l = this.k - this.j;
            if (this.l < 0) {
                this.l = 0;
                return;
            }
        } else if (this.b < this.l) {
            --this.l;
        }
    }

    private void f() {
        ++this.b;
        if (this.b >= this.k) {
            this.b = 0;
            this.l = 0;
            return;
        }
        if (this.b >= this.l + this.j) {
            ++this.l;
        }
    }

    public final void a(Graphics graphics) {
        int n2;
        graphics.setFont(m.f);
        a.b(graphics);
        a.b(graphics, 0, 0, 7);
        graphics.setColor(14671788);
        graphics.drawString(v.n.q.f, 5, 10, 0);
        graphics.setColor(4280110);
        graphics.fillRect(0, this.f, this.M, this.g);
        graphics.setColor(12894124);
        graphics.drawString("\u673a\u4f53\u88c5\u5907", this.O, this.f, 17);
        graphics.setColor(0);
        graphics.drawLine(0, this.f + this.g - 1, this.M, this.f + this.g - 1);
        if (this.o != null) {
            this.o.a(graphics, this.M - this.o.a, 2);
        }
        int n3 = this.f + this.g;
        for (n2 = this.l; n2 < this.l + this.j; ++n2) {
            int n4;
            int n5;
            if (n2 == 0 || n2 == 3) {
                graphics.setColor(5991238);
                graphics.fillRect(0, n3, this.M, this.g);
                graphics.setColor(0);
                graphics.drawLine(0, n3 + this.g - 1, this.M, n3 + this.g - 1);
                graphics.setColor(12894124);
                if (n2 == 0) {
                    graphics.drawString("\u6b66\u5668(" + f.a(n) + "/" + c.b(n, (byte)3) + ")", 2, n3, 0);
                } else if (n2 == 3) {
                    graphics.drawString("\u80cc\u5305\u9053\u5177", 2, n3, 0);
                }
                n3 += this.g;
                continue;
            }
            if (n2 == this.b) {
                graphics.setColor(16754688);
                graphics.fillRect(0, n3, this.M, this.g);
                graphics.setColor(0);
                graphics.drawLine(0, n3 + this.g - 1, this.M, n3 + this.g - 1);
            } else {
                graphics.setColor(14801599);
                graphics.fillRect(0, n3, this.M, this.g);
                graphics.setColor(0);
                graphics.drawLine(0, n3 + this.g - 1, this.M, n3 + this.g - 1);
            }
            graphics.setColor(0);
            w w2 = null;
            if (n2 >= 1 && n2 <= 2) {
                if (v.a(s, n2, 1)) {
                    w2 = c.c(s[n2 - 1]);
                    n5 = 0;
                    n4 = 0;
                    if (w2 != null) {
                        n4 = w2.b;
                        n5 = w2.a;
                        w2.a(graphics, 2, n3 + (this.g - n4 >> 1));
                    }
                    graphics.drawString(v.s[n2 - 1].a.e, n5 + 2 + 2, n3 + (this.g - 1 - m.i >> 1), 0);
                }
            } else if (n2 >= c && n2 <= this.k - 1 && v.a(t, n2, c)) {
                w2 = c.c(t[n2 - c]);
                n5 = 0;
                n4 = 0;
                if (w2 != null) {
                    n4 = w2.b;
                    n5 = w2.a;
                    w2.a(graphics, 2, n3 + (this.g - n4 >> 1));
                }
                graphics.drawString(v.t[n2 - v.c].a.e, n5 + 2 + 2, n3 + (this.g - 1 - m.i >> 1), 0);
            }
            n3 += this.g;
        }
        if (this.m) {
            n2 = this.f + this.g;
            ac.a(graphics, n2, this.i, this.M, 6, this.j, this.k, this.l);
        }
        if (j.L.a == this) {
            a.a(graphics, 0, (int)j.L.p, this.N);
            a.a(graphics, 1, (int)j.L.q, this.N);
        }
    }

    private static boolean a(ad[] adArray, int n2, int n3) {
        if (adArray == null) {
            return false;
        }
        int n4 = adArray.length;
        return n4 > 0 && n4 > n2 - n3;
    }

    static {
        c = 4;
    }
}


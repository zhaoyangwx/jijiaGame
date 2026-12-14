/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import java.util.Vector;
import javax.microedition.lcdui.Graphics;

public final class u
extends i {
    public static r a;
    private i e;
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
    private v o;
    private String[] p = new String[]{i.b(39), i.b(40), i.b(38), i.b(99)};
    private String[] q = new String[]{i.b(39), i.b(38)};
    private int r = 1;
    private static ab[] s;
    private static ab[] t;
    public static int c;
    public static ab d;

    public final void b() {
        i.L.a(i.b(3), i.b(4));
    }

    private static ab[] a(c c2) {
        Vector<ab> vector = new Vector<ab>();
        for (int i2 = 0; i2 < c2.t.size(); ++i2) {
            ab ab2 = (ab)c2.t.elementAt(i2);
            if (ab2.a.a()) continue;
            vector.addElement(ab2);
        }
        Object[] objectArray = new ab[vector.size()];
        vector.copyInto(objectArray);
        return objectArray;
    }

    public u(c c2, v v2, i i2) {
        if (c2 == null) {
            return;
        }
        c = 4;
        n = c2;
        u.a.o = c2;
        this.m = false;
        this.e = i2;
        this.o = v2;
        u.d();
        this.i = u.a.N;
        int n2 = l.j + 10;
        this.i -= n2;
        this.f += n2;
        this.g = l.j + this.r;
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
        this.h = u.a.M;
        if (this.m) {
            this.h -= 6;
        }
        this.f();
        i.L.a(this);
    }

    public static void d() {
        d = null;
        s = null;
        t = null;
        c c2 = n;
        Vector<ab> vector = new Vector<ab>();
        for (int i2 = 0; i2 < c2.t.size(); ++i2) {
            ab ab2 = (ab)c2.t.elementAt(i2);
            if (!ab2.a.a()) continue;
            vector.addElement(ab2);
        }
        Object[] objectArray = new ab[vector.size()];
        vector.copyInto(objectArray);
        s = objectArray;
        t = u.a(n);
    }

    public final void c() {
        if (i.L.d(1024) || i.L.d(16)) {
            d = null;
            String[] stringArray = this.q;
            if (this.b >= 1 && this.b <= 2) {
                if (u.a(s, this.b, 1)) {
                    stringArray = this.p;
                    d = s[this.b - 1];
                }
            } else if (this.b >= c && this.b <= this.k - 1 && u.a(t, this.b, c)) {
                stringArray = this.p;
                d = t[this.b - c];
            }
            a a2 = new a(11, 0, 15);
            new a(11, 0, 15).g = 0;
            a2.h = 14801599;
            a2.i = 14801599;
            a2.K = false;
            a2.k = true;
            a2.a(stringArray, null, null, false, this.O, this.P, -1, -1, 3, 0, null, false, l.j);
            a2.d = this;
            a2.a(this);
            a2.a((byte)0, true);
            r.a(a2);
            i.L.a(a2);
        } else if (i.L.d(2048) && this.e != null) {
            i.L.a(this.e);
            s = null;
            t = null;
            n = null;
        }
        if (i.L.d(1)) {
            this.e();
            if (this.b == 0 || this.b == 3) {
                this.e();
                return;
            }
        } else if (i.L.d(2)) {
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
        graphics.setFont(l.f);
        a.b(graphics);
        a.b(graphics, 0, 0, 7);
        graphics.setColor(14671788);
        graphics.drawString(u.n.q.f, 5, 10, 0);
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
            v v2 = null;
            if (n2 >= 1 && n2 <= 2) {
                if (u.a(s, n2, 1)) {
                    v2 = c.c(s[n2 - 1]);
                    n5 = 0;
                    n4 = 0;
                    if (v2 != null) {
                        n4 = v2.b;
                        n5 = v2.a;
                        v2.a(graphics, 2, n3 + (this.g - n4 >> 1));
                    }
                    graphics.drawString(u.s[n2 - 1].a.e, n5 + 2 + 2, n3 + (this.g - 1 - l.i >> 1), 0);
                }
            } else if (n2 >= c && n2 <= this.k - 1 && u.a(t, n2, c)) {
                v2 = c.c(t[n2 - c]);
                n5 = 0;
                n4 = 0;
                if (v2 != null) {
                    n4 = v2.b;
                    n5 = v2.a;
                    v2.a(graphics, 2, n3 + (this.g - n4 >> 1));
                }
                graphics.drawString(u.t[n2 - u.c].a.e, n5 + 2 + 2, n3 + (this.g - 1 - l.i >> 1), 0);
            }
            n3 += this.g;
        }
        if (this.m) {
            n2 = this.f + this.g;
            ac.a(graphics, n2, this.i, this.M, 6, this.j, this.k, this.l);
        }
        if (i.L.a == this) {
            a.a(graphics, 0, (int)i.L.o, this.N);
            a.a(graphics, 1, (int)i.L.p, this.N);
        }
    }

    private static boolean a(ab[] abArray, int n2, int n3) {
        if (abArray == null) {
            return false;
        }
        int n4 = abArray.length;
        return n4 > 0 && n4 > n2 - n3;
    }

    static {
        c = 4;
    }
}


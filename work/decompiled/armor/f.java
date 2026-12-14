/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import java.util.Vector;
import javax.microedition.lcdui.Graphics;

public final class f
extends j {
    public static s a;
    private j e;
    private byte f;
    private String g;
    private int h;
    private int i;
    private int j;
    private int k;
    private int l;
    private int m;
    private int n;
    private int o;
    private int p;
    private boolean q;
    private Vector r;
    private int s;
    private int t = 1;
    private int[] u;
    private boolean[] v;
    private a w;
    private int x = m.f.charWidth('\u91d1');
    public static byte b;
    public static byte c;
    public static byte d;
    private Vector y;

    public f(byte by, String object, j object2, byte by2) {
        this.f = by;
        this.g = object;
        this.q = false;
        this.e = object2;
        this.h = 0;
        this.l = f.a.N;
        if (object != null) {
            by = (byte)(m.j + 10);
            this.l -= by;
            this.h += by;
        }
        this.j = m.j + this.t;
        if (this.j < 13) {
            this.j = 13;
        }
        this.s = (m.j << 1) + 2;
        this.l -= this.s;
        this.m = this.l / this.j;
        Vector vector = new Vector();
        if (this.f == 0) {
            this.r = vector = q.d(f.a.aj);
        } else if (this.f == 1) {
            vector = ad.f;
        }
        this.y = f.a(f.a.o, vector, by2);
        if (this.y != null) {
            this.n = this.y.size();
            this.u = new int[this.n];
            this.v = new boolean[this.n];
            for (int i2 = 0; i2 < this.y.size(); ++i2) {
                this.u[i2] = 0;
                this.v[i2] = true;
                object = (ad)this.y.elementAt(i2);
                if (((ad)object).a.a()) {
                    boolean bl;
                    Object object3 = object;
                    object2 = f.a.o;
                    if (object2 == null || object3 == null) {
                        bl = false;
                    } else {
                        int n2 = c.b((c)object2, (byte)3);
                        int n3 = f.a((c)object2);
                        if (v.d != null && v.d.a.a()) {
                            n3 -= v.d.a.a[3];
                        }
                        int n4 = 0;
                        if (((ad)object3).a.a()) {
                            n4 = ((ad)object3).a.a[3];
                        }
                        bl = n3 + n4 <= n2;
                    }
                    if (!bl) {
                        this.u[i2] = 0xFF0000;
                        this.v[i2] = false;
                    }
                }
                if (f.a.o.p + 1 >= ((ad)object).a.l) continue;
                this.u[i2] = 0xFF0000;
            }
        }
        if (this.m > this.n) {
            this.m = this.n;
        }
        if (this.m < this.n) {
            this.q = true;
        }
        this.k = f.a.M;
        if (this.q) {
            this.k -= 6;
        }
        if (this.y != null && this.y.size() > 0) {
            this.w = new a(10, 12, 15);
            object = ((ad)this.y.elementAt(0)).a(true);
            int n5 = (m.j << 1) + (a.J << 1) + 2;
            this.w.a(null, null, (String)object, this.M, n5, (byte)2);
            this.w.a(0, this.N - this.w.q, 0);
            this.w.h = 10140277;
            this.w.i = 10140277;
            this.w.K = false;
            this.w.E = true;
            this.w.g = 0;
            this.w.H = true;
            this.w.A = 1;
            this.w.w = false;
        }
        j.L.a(this);
    }

    public final void c() {
        int n2;
        Object object;
        j j2;
        if (j.L.d(1024) || j.L.d(16)) {
            if (this.y == null || this.y.size() <= 0) {
                return;
            }
            if (this.e != null && this.e instanceof a) {
                j2 = (a)this.e;
                if (j2.b != null && j2.b instanceof v) {
                    j2 = (v)j2.b;
                    if (this.f == 0) {
                        if (v.d != null) {
                            if (ad.f.size() >= 20) {
                                a.a("\u4ed3\u5e93\u5df2\u6ee1\uff01", this, (j)this, 1200);
                                return;
                            }
                            object = (ad)this.y.elementAt(this.p);
                            n2 = c.b - ((ad)object).a.i;
                            if (n2 < 0) {
                                f.a.ay = a.a(null, "\u4f60\u7684\u94b1\u4e0d\u591f\uff0c\u53ef\u5151\u6362100,000\u91d1\u5e01\uff0c\u662f\u5426\u5151\u6362\uff1f", this, this, this.N);
                                return;
                            }
                            if (!this.d()) {
                                return;
                            }
                            f.a((ad)object, v.d, this.r, f.a.o.t);
                            ad.f.addElement(v.d);
                            c.b = n2;
                        } else {
                            object = (ad)this.y.elementAt(this.p);
                            n2 = c.b - ((ad)object).a.i;
                            if (n2 < 0) {
                                f.a.ay = a.a(null, "\u4f60\u7684\u94b1\u4e0d\u591f\uff0c\u53ef\u5151\u6362100,000\u91d1\u5e01\uff0c\u662f\u5426\u5151\u6362\uff1f", this, this, this.N);
                                return;
                            }
                            if (!this.d()) {
                                return;
                            }
                            f.a.o.t.addElement(object);
                            c.b = n2;
                        }
                    } else if (v.d != null) {
                        if (!this.d()) {
                            return;
                        }
                        object = (ad)this.y.elementAt(this.p);
                        f.a((ad)object, v.d, ad.f, f.a.o.t);
                    } else {
                        if (!this.d()) {
                            return;
                        }
                        object = (ad)this.y.elementAt(this.p);
                        ad.f.removeElement(object);
                        f.a.o.t.addElement(object);
                    }
                    v.d();
                    j.L.a(j2);
                }
            }
        } else if (j.L.d(2048) && this.e != null && this.e instanceof a) {
            j2 = (a)this.e;
            if (j2.b != null && j2.b instanceof v) {
                j2 = (v)j2.b;
                j.L.a(j2);
            }
        }
        boolean bl = false;
        if (j.L.d(1)) {
            f f2 = this;
            --f2.p;
            if (f2.p < 0) {
                f2.p = f2.n - 1;
                f2.o = f2.n - f2.m;
                if (f2.o < 0) {
                    f2.o = 0;
                }
            } else if (f2.p < f2.o) {
                --f2.o;
            }
            bl = true;
        } else if (j.L.d(2)) {
            f f3 = this;
            ++f3.p;
            if (f3.p >= f3.n) {
                f3.p = 0;
                f3.o = 0;
            } else if (f3.p >= f3.o + f3.m) {
                ++f3.o;
            }
            bl = true;
        }
        try {
            if (this.w != null) {
                if (bl) {
                    object = ((ad)this.y.elementAt(this.p)).a(true);
                    n2 = (m.j << 1) + (a.J << 1) + 2;
                    this.w.a(null, null, (String)object, this.M, n2, (byte)2);
                }
                this.w.c();
            }
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    private final boolean d() {
        if (!this.v[this.p]) {
            a.a("\u6b66\u5668\u592a\u91cd\uff0c\u4e0d\u80fd\u88c5\u5907\uff01", this, (j)this, 1200);
            return false;
        }
        if (this.u[this.p] != 0) {
            a.a("\u7b49\u7ea7\u4e0d\u591f\uff0c\u4e0d\u80fd\u88c5\u5907\uff01", this, (j)this, 1200);
            return false;
        }
        return true;
    }

    public final void a(Graphics graphics) {
        int n2;
        graphics.setFont(m.f);
        a.b(graphics);
        a.b(graphics, 0, 0, 11);
        graphics.setColor(14671788);
        graphics.drawString(this.g, 5, 10, 0);
        if (this.f == 0) {
            String string = String.valueOf(c.b);
            n2 = m.a((byte)0, string) + 5;
            m.a(graphics, string, this.M - 6 - this.x - n2, 17, 0, 0);
            graphics.drawString(j.b(33), this.M - 6 - this.x, 10, 0);
        }
        int n3 = this.h;
        graphics.setColor(15792073);
        graphics.fillRect(0, n3, this.M, this.N);
        this.i = 2;
        for (n2 = this.o; n2 < this.o + this.m; ++n2) {
            ad ad2;
            if (n2 == this.p) {
                graphics.setColor(16754688);
                graphics.fillRect(0, n3, this.M, this.j);
            }
            graphics.setColor(0);
            graphics.drawLine(0, n3 - 1, this.M, n3 - 1);
            graphics.drawLine(0, n3 + this.j - 1, this.M, n3 + this.j - 1);
            int n4 = 0;
            int n5 = 0;
            if (this.y != null && this.y.size() > 0 && (ad2 = (ad)this.y.elementAt(n2)) != null) {
                w w2 = c.c(ad2);
                if (w2 != null) {
                    n5 = w2.b;
                    n4 = w2.a;
                    w2.a(graphics, this.i, n3 + (this.j - n5 >> 1));
                }
                graphics.setColor(this.u[n2]);
                graphics.drawString(ad2.a.e, this.i + n4 + 2, n3 + (this.j - 1 - m.i >> 1), 0);
            }
            n3 += this.j;
        }
        if (this.q) {
            ac.a(graphics, this.h, this.l, this.M, 6, this.m, this.n, this.o);
        }
        if (this.w != null) {
            this.w.a(graphics);
        }
        if (j.L.a == this) {
            a.a(graphics, 0, (int)j.L.p, this.N);
            a.a(graphics, 1, (int)j.L.q, this.N);
        }
    }

    public static Vector a(c c2, Vector vector, byte by) {
        Vector<ad> vector2 = new Vector<ad>();
        if (c2 == null) {
            return vector2;
        }
        if (vector == null) {
            return vector2;
        }
        for (int i2 = 0; i2 < vector.size(); ++i2) {
            ad ad2 = (ad)vector.elementAt(i2);
            if (by == b) {
                if (!c2.b(ad2.b())) continue;
                vector2.addElement(ad2);
                continue;
            }
            if (by == c) {
                if (ad2.a.a()) continue;
                vector2.addElement(ad2);
                continue;
            }
            if (by != d || !c.a(c2, ad2, (byte)3)) continue;
            vector2.addElement(ad2);
        }
        return vector2;
    }

    public static int a(c c2) {
        int n2 = 0;
        for (int i2 = 0; i2 < c2.t.size(); ++i2) {
            ad ad2 = (ad)c2.t.elementAt(i2);
            if (!ad2.a.a()) continue;
            n2 += ad2.a.a[3];
        }
        return n2;
    }

    private static boolean a(ad ad2, ad ad3, Vector vector, Vector vector2) {
        if (ad2 == null) {
            return false;
        }
        int n2 = vector.indexOf(ad2);
        int n3 = vector2.indexOf(ad3);
        vector.setElementAt(ad3, n2);
        vector2.setElementAt(ad2, n3);
        return true;
    }

    static {
        b = 1;
        c = (byte)2;
        d = (byte)3;
    }
}


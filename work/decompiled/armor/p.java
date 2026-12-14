/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import java.io.InputStream;
import javax.microedition.lcdui.Graphics;

public class p {
    public byte a;
    public w[] b;
    public byte[] c;
    public int d;
    public byte[][] e;
    public int f;
    public int g;
    public short h;
    public short i;
    public boolean j;
    public short k;
    public short l;
    public int m;
    public int n;
    public short o;
    public byte p;
    public byte q;
    public boolean r;
    public boolean s;
    public byte t;
    private String w;
    private byte x;
    public w u;
    public int[] v;

    public final void a() {
        this.d = 0;
        this.h = 0;
        this.i = 0;
        this.j = true;
        this.a = 0;
        this.m = -1;
        this.r = true;
        this.t = (byte)-1;
    }

    private p(String string, String string2, byte by) {
        this.a();
        this.a(string, null, -2);
    }

    public p(String string) {
        this(string, null, -2);
    }

    public p(w[] wArray) {
        this.a();
        this.b = wArray;
        int n2 = this.b.length;
        this.c = new byte[n2];
        for (int n3 = 0; n3 < n2; n3 = (int)((byte)(n3 + 1))) {
            this.c[n3] = n3;
        }
        this.f = this.b[0].a;
        this.g = this.b[0].b;
    }

    public p(int n2, int n3) {
        this.a();
        this.f = n2;
        this.g = n3;
    }

    public p(p p2) {
        this.a();
        this.b = p2.b;
        this.c = p2.c;
        this.d = p2.d;
        this.h = p2.h;
        this.i = p2.i;
        this.l = p2.l;
        this.j = p2.j;
        this.f = p2.f;
        this.g = p2.g;
        this.o = p2.o;
        this.e = p2.e;
    }

    public final void a(int n2) {
        if (n2 < this.c.length) {
            this.d = (byte)n2;
        }
    }

    public void b() {
        ++this.d;
        if (this.d >= this.c.length) {
            this.d = 0;
        }
    }

    public final void a(byte[] byArray) {
        this.c = byArray;
        this.d = 0;
        this.n = 0;
    }

    public final void a(int n2, int n3) {
        this.h = (short)n2;
        this.i = (short)n3;
    }

    private final void a(String string, String object, int n2) {
        try {
            int n3;
            int n4;
            byte by;
            int n5;
            int n6;
            if (object == null) {
                object = string;
            }
            object = m.c((String)object + ".sp");
            int n7 = ((InputStream)object).read();
            this.f = (byte)((InputStream)object).read();
            this.g = (byte)((InputStream)object).read();
            this.b = new w[n7];
            w[] wArray = new w[n7];
            try {
                w w2 = w.a(string, n2);
                n6 = w2.a / this.f;
                n5 = w2.b / this.g;
                by = 0;
                for (n4 = 0; n4 < n5; ++n4) {
                    for (int i2 = 0; i2 < n6; ++i2) {
                        wArray[by] = new w(w2, i2, n4, this.f, this.g);
                        by = (byte)(by + 1);
                    }
                }
            }
            catch (Exception exception) {
                try {
                    for (n6 = 0; n6 < n7; ++n6) {
                        StringBuffer stringBuffer = new StringBuffer(string);
                        stringBuffer.append('_');
                        if (n6 < 10) {
                            stringBuffer.append('0');
                        }
                        stringBuffer.append(n6);
                        wArray[n6] = n2 == -2 ? w.a(stringBuffer.toString()) : w.a(stringBuffer.toString(), n2);
                    }
                }
                catch (Exception exception2) {}
            }
            for (n3 = 0; n3 < n7; ++n3) {
                n6 = ((InputStream)object).read();
                n5 = ((InputStream)object).read();
                this.b[n3] = new w(wArray[n6], n5);
            }
            n3 = ((InputStream)object).read();
            if (n3 > 0) {
                for (n6 = 0; n6 < n7; ++n6) {
                    this.b[n6].a(n3, this.f, this.g);
                }
            }
            if ((n6 = ((InputStream)object).read()) > 0) {
                this.e = new byte[n6][];
                this.o = (short)(((InputStream)object).read() * 50);
                for (n4 = 0; n4 < n6; ++n4) {
                    n5 = ((InputStream)object).read();
                    this.e[n4] = new byte[n5];
                    for (by = 0; by < n5; by = (byte)(by + 1)) {
                        this.e[n4][by] = (byte)((InputStream)object).read();
                    }
                }
            }
            for (n5 = 0; n5 < n7; ++n5) {
                by = (byte)((InputStream)object).read();
                n4 = (byte)((InputStream)object).read();
                if (by == -1 || n4 == -1) break;
                this.b[n5].a(by, n4);
            }
            ((InputStream)object).close();
            if (this.e != null) {
                this.c = this.e[0];
                return;
            }
            this.c = new byte[n7];
            for (by = 0; by < n7; by = (byte)(by + 1)) {
                this.c[by] = by;
            }
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public final void a(Graphics graphics, int n2, int n3, int n4, int n5) {
        if (!this.j) {
            return;
        }
        n3 = this.h + n3;
        n4 = this.i + n4;
        this.b[n2].a(graphics, n3, n4, n5);
    }

    public void a(Graphics graphics, int n2, int n3) {
        if (!this.j) {
            return;
        }
        n2 = this.h + n2;
        n3 = this.i + n3;
        if (this.a == 1) {
            return;
        }
        if (this.w != null) {
            int n4;
            if (this.x == -1) {
                graphics.setFont(m.f);
                n4 = this.f;
                if (this.u != null) {
                    n4 += 14;
                }
                a.a(graphics, n2 - (n4 >> 1) - a.I, n3 - this.g - a.J, n4 + (a.I << 1), this.g + (a.J << 1), 0, 0x395959, 0x395959, 0, 5, false);
                graphics.setColor(0xFFFF00);
                n4 = n2 - (n4 >> 1);
                if (this.u != null) {
                    this.u.a(graphics, n4, n3 - this.g + 1);
                    n4 += 14;
                }
                graphics.drawString(this.w, n4, n3 - this.g, 0);
            } else {
                m.a(graphics, this.w, n2, n3, this.x, 33);
            }
            if (this.v != null) {
                this.v[0] = s.a(this.v[0], this.v[1], false);
                n4 = 0;
                graphics.setColor(5253120);
                graphics.fillRect(n2 - 12, n3 - this.l, 24, 2);
                if (this.v[2] == 0) {
                    return;
                }
                n4 = 24 * this.v[0] / this.v[2];
                if (this.v[0] > 0 && n4 == 0) {
                    n4 = 1;
                }
                graphics.setColor(16760371);
                graphics.fillRect(n2 - 12, n3 - this.l, n4, 2);
            }
            return;
        }
        if (this.t > 0) {
            n2 += m.a(-4, 5);
            n3 += m.a(-1, 2);
        }
        byte by = this.c[this.d];
        this.b[by].a(graphics, n2, n3);
    }

    public static p a(String string, int n2, int n3, byte by) {
        int n4 = m.f.stringWidth(string);
        int n5 = m.j;
        if (by != -1) {
            n4 = m.a(by, string);
            n5 = m.b(by);
        }
        p p2 = new p(n4, n5);
        new p(n4, n5).x = by;
        p2.w = string;
        p2.p = (byte)n2;
        p2.k = (short)n3;
        p2.a = (byte)6;
        return p2;
    }

    public void c() {
        if (this.r) {
            this.n += 50;
            if (this.t >= 0) {
                this.t = (byte)(this.t - 1);
            }
            switch (this.a) {
                case 1: 
                case 10: {
                    this.k = (short)(this.k + 1);
                    if (this.k < 16) break;
                    this.r = false;
                    return;
                }
                case 5: {
                    if (this.m == -1) {
                        if (this.v != null) {
                            this.v[0] = s.a(this.v[0], this.v[1], false);
                        }
                        boolean bl = true;
                        for (int i2 = 0; i2 < (null).length; ++i2) {
                            int n2 = i2;
                            null[n2] = (byte)(null[n2] + null[i2]);
                            if (null[i2] >= 0) {
                                null[i2] = false;
                                null[i2] = (byte)(-null[i2] / 2);
                                if (null[i2] == false) continue;
                                bl = false;
                                continue;
                            }
                            int n3 = i2;
                            null[n3] = (byte)(null[n3] + true);
                            bl = false;
                        }
                        if (!bl) break;
                        this.m = 1;
                        this.n = 0;
                        return;
                    }
                    if (this.n < 400) break;
                    this.r = false;
                    return;
                }
                case 6: {
                    if (this.m == -1) {
                        this.a(this.h + this.p, this.i);
                        this.l = (short)(this.l + this.k);
                        if (this.l >= 0) {
                            this.l = 0;
                            this.k = (short)(-this.k / 2);
                            if (this.k != 0) break;
                            this.m = 1;
                            this.n = 0;
                            return;
                        }
                        this.k = (short)(this.k + 1);
                        if (this.k == 4) {
                            this.m = 1;
                            this.n = 0;
                            return;
                        }
                        return;
                    }
                    if (this.n < 400) break;
                    this.r = false;
                    return;
                }
                default: {
                    this.a(this.h + this.p, this.i + this.q);
                    this.l = (short)(this.l + this.k);
                    if (this.m == 0 || this.n < this.o) break;
                    this.b();
                    if (this.a == 0 && this.d == 0 && this.m > 0) {
                        --this.m;
                        if (this.m <= 0) {
                            p p2 = this;
                            this.a(p2.c.length - 1);
                            if (this.s) {
                                this.r = false;
                            }
                        }
                    }
                    this.n = 0;
                }
            }
        }
    }
}


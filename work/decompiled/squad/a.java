/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Font
 *  javax.microedition.lcdui.Graphics
 */
import java.util.Vector;
import javax.microedition.lcdui.Font;
import javax.microedition.lcdui.Graphics;

public final class a
extends i {
    public static r a;
    public i b;
    private v R;
    private v[] S;
    public v c;
    private v T;
    private boolean U = true;
    private v V;
    public i d;
    private boolean[] W = new boolean[]{false, false};
    private boolean X = false;
    private String[] Y;
    public Vector e;
    private int Z;
    private int aa;
    private boolean ab = true;
    public boolean f = false;
    public int g = 0xFFFFFF;
    public int h = 6061751;
    public int i = 6061751;
    private static int ac;
    public byte j = (byte)2;
    private short ad = (short)3;
    private int ae;
    private int af;
    private boolean ag = true;
    private boolean ah = true;
    public boolean k = true;
    private String[] ai;
    public int l;
    public int m;
    public int n;
    public int o;
    public int p;
    public int q;
    public int r;
    public int s;
    private int aj;
    private Font ak = l.f;
    public int t;
    private int al;
    private int am;
    private int an;
    private int ao;
    public byte u;
    private byte ap;
    public boolean v = false;
    public boolean w = true;
    private int aq;
    private int ar;
    private int as;
    private int at;
    private int au;
    private String[] av;
    public int x = -1;
    private int aw = 4;
    private boolean ax = false;
    private Vector ay;
    private int az = -1;
    private boolean aA;
    public boolean y;
    private int aB;
    private int aC;
    private int[] aD;
    public int z;
    public int A = -1;
    private boolean aE = true;
    public int B = 30;
    public int C = 13;
    public int D;
    boolean E = false;
    boolean F = false;
    int G = 10;
    public boolean H;
    private int aF;
    public static byte I;
    public static byte J;
    boolean K = true;
    private Vector aG;

    public a(byte by, int n2, int n3) {
        this.u = by;
        this.aF = n2;
        if (by == 15) {
            this.z = a.a.B;
            if (a.a.g != null) {
                this.z -= a.a.g.g;
            }
            this.ag = true;
            return;
        }
        if (by == 11) {
            this.W[0] = true;
            this.W[1] = true;
        }
    }

    public final void a(a a2, int n2, int n3, int n4) {
        int n5;
        if (this.ay == null) {
            this.ay = new Vector();
        }
        if (this.aD == null) {
            this.aD = new int[5];
            for (n5 = 0; n5 < 5; ++n5) {
                this.aD[n5] = this.z;
                if (n5 <= 0 || a.a.g == null) continue;
                int n6 = n5;
                this.aD[n6] = this.aD[n6] - a.a.g.g;
            }
        }
        a2.a(n2, n3, n4);
        n5 = a2.o;
        for (n2 = 0; n2 < 5; ++n2) {
            if (n5 < this.aD[n2]) {
                if (n5 + a2.q <= this.aD[n2]) break;
                this.aD[n2] = n5;
                if (n2 + 1 <= this.aC) break;
                this.aC = n2 + 1;
                break;
            }
            n5 -= this.aD[n2];
        }
        n4 = 0;
        n3 = 0;
        a a3 = a2;
        a3.W[n3] = n4;
        n4 = 0;
        n3 = 1;
        a3 = a2;
        a3.W[n3] = n4;
        this.ay.addElement(a2);
    }

    public final void a(int n2, int n3, int n4) {
        this.n = n2;
        this.o = n3;
        if ((n4 & 1) != 0) {
            this.n -= this.p >> 1;
        } else if ((n4 & 8) != 0) {
            this.n -= this.p;
        }
        if ((n4 & 2) != 0) {
            this.o -= this.q >> 1;
        } else if ((n4 & 0x20) != 0) {
            this.o -= this.q;
        }
        this.l = this.n;
        this.m = this.o;
    }

    public final void a(String string, int n2, int n3, byte by, boolean bl) {
        this.A = 2;
        this.aE = bl;
        if (by != -1) {
            this.V = r.d(by);
        }
        by = (byte)(n2 - this.at - 2);
        if ((this.aF & 4) == 0) {
            by = (byte)(by - I);
        }
        if ((this.aF & 8) == 0) {
            by = (byte)(by - I);
        }
        string = this.b(string);
        this.ai = i.a(string, by, l.f);
        this.a(null, this.ai, n2, n3, l.j, (byte)0);
        this.ax = false;
        this.ag = true;
        this.u = (byte)7;
    }

    public final void a(v v2, String string, String string2, int n2, int n3, byte by) {
        int n4 = n2 - this.at;
        if ((this.aF & 4) == 0) {
            n4 -= I;
        }
        if ((this.aF & 8) == 0) {
            n4 -= I;
        }
        string2 = this.b(string2);
        this.ai = i.a(string2, n4, l.f);
        this.a(string, this.ai, n2, n3, l.j, by);
        if (this.ax) {
            this.ai = i.a(string2, n4 -= 8, l.f);
            this.a(string, this.ai, n2, n3, l.j, by);
        }
    }

    public final void a(String string, String string2, int n2, int n3) {
        this.a(null, string, string2, n2, n3, (byte)3);
    }

    private void a(String string, String[] stringArray, int n2, int n3, int n4, byte by) {
        this.ag = false;
        this.p = n2;
        this.q = n3;
        this.al = stringArray.length;
        this.t = 0;
        this.ao = 0;
        this.au = 0;
        this.ax = false;
        n2 = n2 - this.at - (I << 1);
        if (this.R != null) {
            n2 -= this.R.a;
            this.at += this.R.a;
        }
        if (string != null) {
            this.av = i.a(string, n2, l.f);
        }
        this.ai = stringArray;
        this.aj = n4;
        this.aq = this.aj - l.i;
        this.as = this.aq / 2;
        int n5 = n3 <= 0 ? a.a.B : n3;
        if ((this.aF & 1) == 0) {
            n5 -= J;
        }
        if ((this.aF & 2) == 0) {
            n5 -= J;
        }
        if (string != null) {
            n5 -= this.av.length * this.aj;
        }
        this.am = (n5 - 2) / this.aj;
        if (this.u == 11 && n3 >= 0) {
            this.q = n5 = this.am * this.aj + 2;
            if ((this.aF & 1) == 0) {
                this.q += J;
            }
            if ((this.aF & 2) == 0) {
                this.q += J;
            }
        }
        this.an = this.am;
        if (this.am > this.ai.length) {
            this.am = this.ai.length;
        } else if (this.am < this.ai.length) {
            this.ax = true;
        }
        if (n3 < 0) {
            if (this.av != null) {
                this.q = this.av.length * this.aj;
            }
            this.q += this.am * this.aj;
            if (this.R != null && this.q < this.R.b) {
                this.q = this.R.b + this.aq;
            }
            if ((this.aF & 1) == 0) {
                this.q += J;
            }
            if ((this.aF & 2) == 0) {
                this.q += J;
                this.q += this.as;
            }
            if (this.q > a.a.B) {
                this.q = a.a.B;
            }
        } else {
            this.ar = by == 2 ? (string != null ? this.av.length * this.aj + this.as : this.as) : (n5 - this.am * this.aj) / 2;
        }
        this.u = (byte)10;
        this.j = (byte)2;
    }

    public final void a(String[] stringArray, int n2, int n3, int n4, int n5, int n6, int n7, v v2, int n8) {
        this.a(stringArray, null, null, false, n2, n3, -1, n5, n6, 0, null, false, n8);
    }

    public final void a(String[] stringArray, v[] vArray, String[] stringArray2, boolean bl, int n2, int n3, int n4, int n5, int n6, int n7, v v2, boolean bl2, int n8) {
        this.ai = stringArray;
        this.Y = null;
        this.S = vArray;
        this.al = this.ai.length;
        this.X = false;
        this.aj = n8;
        this.aq = this.aj - l.i;
        if (this.S != null && this.C > this.aj) {
            this.aj = this.C + 2;
        }
        int n9 = this.a(this.ai) + this.D;
        this.p = n9 + 4 + (I << 1);
        if (v2 != null) {
            this.T = v2;
            this.p = n9 + 4 + (v2.a << 1);
            this.A = v2.a;
        }
        if (this.S != null) {
            if (v2 == null) {
                this.p = n9 + 4 + this.B + (I << 1);
                this.A = this.B + I + 2;
            } else {
                this.p += this.B;
                this.A += this.B;
            }
        }
        if (this.p > this.M) {
            this.p = this.M;
        } else if (this.p < n4) {
            if (n7 == 4) {
                this.A = (n4 - this.p) / 2;
            } else if (n7 == 0) {
                this.A = I;
                if (v2 != null) {
                    this.A = v2.a;
                }
                if (this.S != null) {
                    this.A = v2 == null ? this.B : this.B + v2.a;
                }
            }
            this.p = n4;
        }
        n9 = this.D == 0 ? this.aq : 2;
        this.q = this.aj * this.ai.length + n9 + (J << 1);
        if (this.q > n5 && n5 > 0) {
            this.q = n5;
        }
        this.a(null, this.ai, this.p, this.q, this.aj, (byte)3);
        if (this.p < this.M && this.ax) {
            this.p += 8;
        }
        this.u = (byte)11;
        this.a(n2, n3, n6);
    }

    public final void a(String[] stringArray, int n2, int n3) {
        boolean bl = false;
        a a2 = null;
        n3 = -1;
        a2 = this;
        this.ai = stringArray;
        a2.al = a2.ai.length;
        a2.t = 0;
        a2.ap = 0;
        a2.aA = true;
        a2.ag = false;
        a2.q = n3;
        int n4 = a2.a(a2.ai);
        a2.p = n4 + 16;
        a2.p += a.a.h.f << 1;
        if (a2.p < n2) {
            a2.p = n2;
        }
        a2.aj = l.j;
        if (a2.q < 0) {
            a2.q = a2.aj;
            if (a.a.h.g > a2.q) {
                a2.q = a.a.h.g;
            }
            if ((a2.aF & 1) == 0) {
                a2.q += J;
            }
            if ((a2.aF & 2) == 0) {
                a2.q += J;
            }
        }
        a2.u = (byte)14;
        a2.j = (byte)2;
    }

    public final void a() {
        this.v = true;
        if (a != null) {
            a.a();
        }
        if (this.d != null && this.d instanceof a) {
            ((a)this.d).a(true);
        }
        this.a(false);
    }

    private final void a(boolean bl) {
        if (this.u == 15) {
            for (int i2 = 0; i2 < this.ay.size(); ++i2) {
                a a2 = (a)this.ay.elementAt(i2);
                if (!bl) {
                    a2.a();
                }
                a2.v = false;
            }
        }
    }

    public final void b() {
        Object object;
        boolean bl;
        i.L.l();
        boolean bl2 = this.W[0];
        boolean bl3 = bl = this.W[1];
        if (this.u == 15) {
            for (int i2 = 0; i2 < this.ay.size(); ++i2) {
                object = (a)this.ay.elementAt(i2);
                if (((a)object).W[0]) {
                    bl2 = true;
                }
                if (!((a)object).W[1]) continue;
                bl = true;
            }
        }
        String string = bl2 ? i.b(3) : null;
        object = bl ? i.b(4) : null;
        i.L.a(string, (String)object);
    }

    public final void a(byte by, boolean bl) {
        this.W[by] = bl;
    }

    public final void a(i i2) {
        this.b = i2;
        this.W[1] = i2 != null;
    }

    private int c(int n2) {
        int n3;
        int n4 = n3 = this.az;
        int n5 = this.ay.size();
        do {
            if ((n3 += n2) < 0) {
                n3 = n5 - 1;
                continue;
            }
            if (n3 < n5) continue;
            if (n4 < 0) {
                return -1;
            }
            n3 = 0;
        } while (!((a)this.ay.elementAt((int)n3)).aA);
        return n3;
    }

    private void a(a a2) {
        int n2 = a2.o;
        for (int i2 = 0; i2 < 5; ++i2) {
            if (n2 < this.aD[i2]) {
                if (this.aB == i2) break;
                this.a();
                this.aB = i2;
                return;
            }
            n2 -= this.aD[i2];
        }
    }

    public final void c() {
        this.b(true);
    }

    private void d() {
        if (this.b != null) {
            i.L.a(this.b);
        }
        if (this.ai != null && this.ai.length != 0) {
            a.a(this, this.t, this.ai[this.t], (byte)1);
            return;
        }
        a.a(this, -1, null, (byte)1);
    }

    private void b(boolean bl) {
        int n2;
        if (this.j == 3) {
            return;
        }
        a.e();
        if (this.u == 10 && this.x > 0 && this.x <= 250) {
            ++this.aw;
        } else if (this.aw > 0) {
            --this.aw;
        }
        if (!this.ah) {
            return;
        }
        if (this.ag && ++this.ae >= this.ad) {
            this.af = this.af == 0 ? 2 : 0;
            this.ae = 0;
        }
        if (bl && this.j == 2) {
            bl = false;
            if (this.W[0] && (i.L.d(1024) || i.L.d(16))) {
                bl = true;
                i.L.j();
            }
            if (this.E && i.L.d(16)) {
                i.L.c(2048);
            }
            if (this.u == 15) {
                a a2;
                if (!this.y && this.az >= 0) {
                    if (this.u == 15 && i.L.d(1)) {
                        n2 = 0;
                        if (this.u == 15) {
                            this.ay.elementAt(this.az);
                            a2 = null;
                            this.az = this.c(-1);
                            a a3 = (a)this.ay.elementAt(this.az);
                            this.a(a3);
                        }
                    } else if (this.u == 15 && i.L.d(2)) {
                        this.ay.elementAt(this.az);
                        Object var2_4 = null;
                        this.az = this.c(1);
                        a2 = (a)this.ay.elementAt(this.az);
                        if (this.u == 15) {
                            this.a(a2);
                        }
                    }
                }
                if (bl) {
                    a.a(this, this.az, "", (byte)0);
                    return;
                }
                for (n2 = 0; n2 < this.ay.size(); ++n2) {
                    boolean bl2;
                    a a4;
                    a2 = (a)this.ay.elementAt(n2);
                    if (this.y) {
                        a4 = a2;
                        bl2 = true;
                    } else {
                        a4 = a2;
                        bl2 = n2 == this.az;
                    }
                    a4.b(bl2);
                }
            } else if (this.u == 14) {
                if (i.L.d(4)) {
                    --this.t;
                    if (this.t < 0) {
                        this.t = this.al - 1;
                    }
                    if (this.u == 14) {
                        a.a(this, this.t, null, (byte)2);
                    }
                } else if (i.L.d(8)) {
                    ++this.t;
                    if (this.t >= this.al) {
                        this.t = 0;
                    }
                    if (this.u == 14) {
                        a.a(this, this.t, null, (byte)3);
                    }
                } else if (bl) {
                    a.a(this, this.t, this.ai[this.t], (byte)0);
                    return;
                }
            } else if (this.u == 10 || this.u == 7 || this.u == 11) {
                if (this.x != -1) {
                    if (this.x > 0) {
                        this.x -= 50;
                    } else {
                        i.L.a(this.b);
                    }
                }
                if (this.au > 0) {
                    this.au -= this.aj / 3 + 1;
                    if (this.au < 0) {
                        this.au = 0;
                    }
                } else if (this.au < 0) {
                    this.au += this.aj / 3 + 1;
                    if (this.au > 0) {
                        this.au = 0;
                    }
                }
                if (this.au == 0) {
                    if ((this.u == 11 || this.u == 10) && bl) {
                        if (this.ai.length != 0) {
                            a.a(this, this.t, this.ai[this.t], (byte)0);
                        }
                        return;
                    }
                    if (this.u != 7 && !this.H && i.L.d(1) || this.H && i.L.d(128)) {
                        if (this.u == 11) {
                            --this.t;
                            if (this.t < 0) {
                                this.t = this.al - 1;
                                this.ao = this.al - this.an;
                                if (this.ao < 0) {
                                    this.ao = 0;
                                }
                            } else if (this.t < this.ao) {
                                --this.ao;
                            }
                            a.a(this, this.t, null, (byte)2);
                        } else if (this.ao > 0) {
                            --this.ao;
                        }
                        i.L.j();
                    }
                    if (!this.H && i.L.d(2) || this.H && i.L.d(512) || this.u == 7 && (i.L.d(2048) || i.L.d(16))) {
                        if (this.u == 11) {
                            ++this.t;
                            if (this.t >= this.al) {
                                this.t = 0;
                                this.ao = 0;
                            } else if (this.t >= this.ao + this.an) {
                                ++this.ao;
                            }
                            a.a(this, this.t, null, (byte)3);
                        } else if (this.ao + this.am < this.ai.length) {
                            if (this.u == 7) {
                                if (this.aa != 0) {
                                    ++this.Z;
                                    this.aa = 0;
                                }
                                this.au = this.aj;
                            }
                            ++this.ao;
                        } else if (this.u == 7) {
                            if (this.aa != 0) {
                                this.Z = -1;
                                this.aa = 0;
                                return;
                            }
                            a.a(this, 0, null, (byte)0);
                            return;
                        }
                        i.L.j();
                    }
                }
            }
            if (this.j == 2 && this.W[1] && i.L.d(2048)) {
                i.L.g(2048);
                i.L.j();
                if (this.F) {
                    this.n = this.n + (this.p >> 1) - 6;
                    this.o = this.o + (this.q >> 1) - 3;
                    this.s = 6;
                    this.r = 12;
                    this.G = 16;
                    this.j = (byte)4;
                } else {
                    this.d();
                }
            }
        }
        switch (this.j) {
            case 0: {
                bl = true;
                if (this.p < this.r) {
                    n2 = (this.r - this.p) / 2;
                    if (n2 < 3) {
                        n2 = 3;
                    }
                    this.l -= n2;
                    this.p += n2 << 1;
                    this.G <<= 1;
                    if (this.p >= this.r) {
                        this.l = this.n;
                        this.p = this.r;
                        this.G = 10;
                    }
                    bl = false;
                } else if (this.q < this.s) {
                    n2 = (this.s - this.q) / 2;
                    if (n2 < 3) {
                        n2 = 3;
                    }
                    this.m -= n2;
                    this.q += n2 << 1;
                    this.G <<= 1;
                    if (this.q >= this.s) {
                        this.m = this.o;
                        this.q = this.s;
                    } else {
                        bl = false;
                    }
                }
                if (bl) {
                    this.j = (byte)2;
                }
                return;
            }
            case 1: {
                this.j = (byte)3;
                return;
            }
            case 4: {
                bl = true;
                if (this.q > this.s) {
                    n2 = this.G << 1;
                    this.m += n2;
                    this.q -= n2 << 1;
                    this.G <<= 1;
                    if (this.q <= this.s) {
                        this.m = this.o;
                        this.q = this.s;
                        this.G = 16;
                    }
                    bl = false;
                } else if (this.p > this.r) {
                    n2 = this.G << 1;
                    this.l += n2;
                    this.p -= n2 << 1;
                    this.G <<= 1;
                    if (this.p <= this.r) {
                        this.l = this.n;
                        this.p = this.r;
                    } else {
                        bl = false;
                    }
                }
                if (!bl) break;
                this.d();
            }
        }
    }

    public final void a(Graphics graphics) {
        this.a(graphics, 0, 0, false);
    }

    private void a(Graphics graphics, int n2, int n3, boolean n4) {
        if (this.j == 3) {
            return;
        }
        if (i.L.a == this && (this.w || this.v)) {
            a.a(graphics);
        }
        this.v = false;
        graphics.setClip(0, 0, this.M, this.N);
        if (this.d != null) {
            this.d.a(graphics);
        }
        n2 = this.l;
        n3 = this.m + n3;
        int n5 = 0;
        int n6 = 0;
        if (this.f) {
            r.a(graphics, n2, n3, this.p, this.q);
        } else if (this.ab) {
            a.a(graphics, n2, n3, this.p, this.q, this.aF, this.i, this.h, this.aw, 5, this.K);
            graphics.setClip(0, 0, this.M, this.N);
        }
        if (this.j == 0 || this.j == 4) {
            return;
        }
        n5 = this.p;
        n6 = this.q;
        if ((this.aF & 1) == 0) {
            n6 -= J;
            n3 += J;
        }
        if ((this.aF & 2) == 0) {
            n6 -= J;
        }
        if ((this.aF & 4) == 0) {
            n2 += I;
            n5 -= I;
        }
        if ((this.aF & 8) == 0) {
            n5 -= I;
        }
        graphics.translate(n2, n3);
        graphics.setFont(this.ak);
        if (this.R != null && (this.ai == null || this.ak.stringWidth(this.ai[0]) < n5 - (this.R.a << 1))) {
            this.R.a(graphics, 0, n6 / 2 - (this.R.b >> 1), 20);
        }
        if (n4 != 0) {
            graphics.setColor(16754688);
            if (n6 > l.j) {
                a.a(graphics, 0, n6 - l.j >> 1, n5, l.j);
            } else {
                a.a(graphics, 0, 0, n5, n6);
            }
        }
        block0 : switch (this.u) {
            default: {
                break;
            }
            case 15: {
                int n7;
                n4 = 0;
                n5 = 0;
                n6 = this.aD[0];
                for (n7 = 1; n7 <= this.aB; ++n7) {
                    n5 = n6;
                    n6 += this.aD[n7];
                }
                if (this.aB > 0) {
                    n4 = -n5;
                }
                for (n7 = 0; n7 < this.ay.size(); ++n7) {
                    a a2 = (a)this.ay.elementAt(n7);
                    if (a2.o < n5 || a2.o >= n6) continue;
                    a2.a(graphics, 0, n4, n7 == this.az);
                }
                graphics.setClip(0, 0, a.a.A, a.a.B);
                if (this.aB > 0) {
                    a.a.i.a(graphics, 1, a.a.A / 2, -this.af, 17);
                }
                if (this.aB >= this.aC) break;
                graphics.setColor(2370117);
                n7 = this.aD[this.aB];
                if (this.aB > 0 && a.a.g != null) {
                    n7 += a.a.g.g;
                }
                graphics.fillRect(0, n7, this.M, a.a.B - n7);
                a.a.i.a(graphics, 0, a.a.A / 2, a.a.B + this.af, 33);
                break;
            }
            case 14: {
                graphics.setFont(this.ak);
                if (this.ap != 0) break;
                graphics.setColor(this.g);
                int n8 = n6 / 2;
                l.b(graphics, this.ai[this.t], n5 / 2, (n6 - l.i) / 2 - 1, 17);
                a.a.h.a(graphics, 0, 0, n8, 6);
                a.a.h.a(graphics, 1, n5, n8, 10);
                break;
            }
            case 7: 
            case 10: 
            case 11: {
                int n9;
                int n10;
                graphics.setFont(this.ak);
                if (this.V != null) {
                    if (this.u == 7) {
                        graphics.setClip((int)(-I), 0 - J - this.V.b, a.a.A + (I << 1), this.V.b);
                        if (this.aE) {
                            this.V.a(graphics, -I, -J, 36);
                        } else {
                            this.V.a(graphics, n5 + I, -J, 40);
                        }
                    } else {
                        this.V.a(graphics, -8, n6, 36);
                    }
                }
                int n11 = 0;
                n4 = 0;
                graphics.setClip(0, 0, n5 -= this.at, this.q - 10);
                if (this.av != null) {
                    graphics.setColor(0xFFFFFF);
                    for (n10 = 0; n10 < this.av.length; ++n10) {
                        l.b(graphics, this.av[n10], this.at + n5 / 2, n4 + this.as, 17);
                        n4 += this.aj;
                    }
                    graphics.setColor(10463131);
                    n11 = n4;
                }
                graphics.setColor(this.g);
                n10 = this.ao;
                int n12 = this.ao + this.am;
                if (this.u == 11) {
                    n12 = this.ao + this.an;
                }
                if (this.au > 0) {
                    --n10;
                    n4 -= this.aj;
                } else if (this.au < 0) {
                    ++n12;
                }
                if (n12 > this.al) {
                    n12 = this.al;
                }
                n4 += this.au + this.ar;
                graphics.setClip(this.at, n11, n5, n6 - n11);
                int n13 = n5;
                if (this.ax) {
                    n13 -= 8;
                }
                int n14 = this.at + n13 / 2;
                int n15 = 0;
                if (this.aG != null) {
                    for (n9 = 0; n9 < n10; ++n9) {
                        n15 += this.ai[n9].length();
                    }
                }
                for (n9 = n10; n9 < n12; ++n9) {
                    n10 = 0;
                    if (this.u == 11) {
                        if (this.D != 0) {
                            graphics.setColor(3618852);
                            graphics.fillRect(this.A, n4, n13 - this.A, this.aj);
                            graphics.setColor(14408353);
                            graphics.fillRect(this.A + 1, n4 + 1, n13 - this.A - 2, this.aj - 2);
                            graphics.setColor(7961677);
                            graphics.fillRect(this.A + 2, n4 + 2, n13 - this.A - 4, this.aj - 4);
                        } else {
                            graphics.setColor(0);
                            graphics.drawRect(1, n4, n13 - 2, this.aj);
                        }
                    }
                    if (this.u == 11 && n9 == this.t) {
                        graphics.setColor(16754688);
                        if (this.T != null && this.U) {
                            if (this.C > 20) {
                                this.T.a(graphics, 0 + this.af, n4 - this.au + (this.aj >> 1), 6);
                            } else {
                                this.T.a(graphics, 0 + this.af, n4 - this.au + this.aj, 36);
                            }
                        }
                        if (this.k) {
                            if (this.D != 0) {
                                graphics.setColor(3618852);
                                graphics.fillRect(this.A, n4, n13 - this.A, this.aj);
                                graphics.setColor(12893817);
                                graphics.fillRect(this.A + 1, n4 + 1, n13 - this.A - 2, this.aj - 2);
                                graphics.setColor(15857096);
                                graphics.fillRect(this.A + 2, n4 + 2, n13 - this.A - 4, this.aj - 4);
                            } else {
                                graphics.fillRect(2, n4 + 1, n13 - 3, this.aj - 2);
                            }
                            if (this.ai.length == 0) break block0;
                        }
                        if (this.al > this.ai.length && n9 == this.al - 1) continue;
                        n10 = this.g;
                    } else {
                        if (this.al > this.ai.length && n9 == this.al - 1) continue;
                        n10 = this.g;
                    }
                    graphics.setColor(n10);
                    if (this.A >= 0) {
                        if (this.u == 7 && this.Z == n9) {
                            graphics.drawString(this.ai[n9].substring(0, this.aa), this.A, n4 + this.as, 20);
                            if (++this.aa < this.ai[n9].length()) break;
                            ++this.Z;
                            this.aa = 0;
                            break;
                        }
                        this.b(graphics, n9, n4, n15, n14);
                    } else {
                        if (this.u == 10 && this.X) {
                            l.a(graphics, this.ai[n9], n14, n4 + (this.aj >> 1), 0, 3);
                        } else {
                            this.b(graphics, n9, n4, n15, n14);
                        }
                        if (this.c != null && n9 == 0) {
                            this.c.a(graphics, n14 - 1 - (this.ak.stringWidth(this.ai[n9]) >> 1), n4 + this.as, 24);
                        }
                    }
                    if (this.Y != null) {
                        if (this.X) {
                            l.a(graphics, this.Y[n9], this.at + n13, n4 + (this.aj >> 1), 0, 10);
                        } else {
                            l.b(graphics, this.Y[n9], this.at + n13, n4 + this.as, 24);
                        }
                    }
                    n4 += this.aj;
                    n15 += this.ai[n9].length();
                }
                if (!this.ax) break;
                n9 = n11;
                n10 = n6;
                n4 = n6 - 2;
                n6 = n5 - 6;
                if (n4 > 2 && !this.H) {
                    graphics.setColor(0);
                    a.a(graphics, n6 - 1, 0, 6, n4 + 2);
                    graphics.setColor(3231036);
                    a.a(graphics, n6, 1, 4, n4);
                    n5 = (n4 - 2) * this.am / this.al;
                    if (n5 < 1) {
                        n5 = 1;
                    }
                    graphics.setColor(10993997);
                    a.a(graphics, n6 + 1, 0 + (n4 - 2) * this.ao / this.al + 2, 2, n5);
                    break;
                }
                if (this.ao > 0 && this.H) {
                    l.a(graphics, "3", n5 - 1 - (l.a((byte)1, 1) >> 1), n9, 1, 17);
                }
                if (this.ao + this.am >= this.al || !this.H) break;
                l.a(graphics, "9", n5 - 1 - (l.a((byte)1, 1) >> 1), n10 - 8, 1, 33);
            }
        }
        graphics.translate(-n2, -n3);
        graphics.setClip(0, 0, this.M, this.N);
        if (i.L.a == this && this.j == 2) {
            if (this.W[0]) {
                a.a(graphics, 0, (int)i.L.o, this.N);
            }
            if (this.W[1]) {
                a.a(graphics, 1, (int)i.L.p, this.N);
            }
        }
    }

    private void b(Graphics graphics, int n2, int n3, int n4, int n5) {
        if (this.aG != null) {
            int n6 = graphics.getClipX();
            int n7 = graphics.getClipY();
            int n8 = graphics.getClipWidth();
            int n9 = graphics.getClipHeight();
            n5 -= this.ak.stringWidth(this.ai[n2]) >> 1;
            if (this.A >= 0) {
                n5 = this.A;
            }
            graphics.drawString(this.ai[n2], n5, n3 + this.as, 20);
            int n10 = n4 + this.ai[n2].length();
            for (int i2 = 0; i2 < this.aG.size(); ++i2) {
                int[] nArray = (int[])this.aG.elementAt(i2);
                int n11 = nArray[0];
                int n12 = nArray[1];
                int n13 = n10;
                int n14 = n4;
                int n15 = n12;
                int n16 = n11;
                if (!(n15 > n14 && n16 < n13)) continue;
                n11 = n11 >= n4 ? n11 : n4;
                n12 = n12 <= n10 ? n12 : n10;
                graphics.clipRect(n5 + this.ak.stringWidth(this.ai[n2].substring(0, n11 -= n4)), n3 + this.as, this.ak.stringWidth(this.ai[n2].substring(n11, n12 -= n4)), this.aj);
                graphics.setColor(nArray[2]);
                graphics.drawString(this.ai[n2], n5, n3 + this.as, 20);
                graphics.setClip(n6, n7, n8, n9);
            }
            return;
        }
        try {
            if (this.S != null && this.S[n2] != null) {
                this.S[n2].a(graphics, this.A - this.B, n3 + (this.aj >> 1) + 1 - this.C / 2, 0);
            }
        }
        catch (Exception exception) {}
        if (this.A >= 0) {
            graphics.drawString(this.ai[n2], this.A, n3 + this.as, 20);
            return;
        }
        graphics.drawString(this.ai[n2], n5, n3 + this.as, 17);
    }

    private final int a(String[] stringArray) {
        boolean bl = false;
        String[] stringArray2 = stringArray;
        if (stringArray == null) {
            return 0;
        }
        int n2 = 0;
        int n3 = stringArray2.length;
        for (int i2 = 0; i2 < n3; ++i2) {
            int n4 = bl ? l.a((byte)0, stringArray2[i2]) : l.f.stringWidth(stringArray2[i2]);
            if (n4 <= n2) continue;
            n2 = n4;
        }
        return n2;
    }

    public static void a(Graphics graphics, int n2, int n3, int n4, int n5) {
        if (n5 <= 2) {
            graphics.fillRect(n2, n3, n4, n5);
            return;
        }
        graphics.fillRect(n2, n3 + 1, n4, n5 - 2);
        graphics.fillRect(n2 + 1, n3, n4 - 2, n5);
    }

    public static void a(Graphics graphics, int n2, int n3, int n4, int n5, int n6, int n7, int n8, int n9, int n10, boolean n11) {
        int n12;
        int n13;
        o o2 = a.a.j;
        int n14 = n3;
        if ((n6 & 1) == 0) {
            n14 += 4;
        }
        if (n11 != 0) {
            if (n4 > 16 && n5 > 16) {
                r.a(graphics, n2, n3, n4, n5, o2.b[8]);
            }
        } else {
            graphics.setClip(n2, n3, n4, n5);
            graphics.setColor(n7);
            graphics.fillRect(n2, n3, n4, n5);
        }
        int n15 = 12;
        if (n8 != n7 && n11 == 0) {
            n11 = n5 / 4;
            n13 = n11 / 12;
            if (12 > n11) {
                n15 = n11;
                n13 = 1;
            }
            for (n11 = 0; n11 < n15; ++n11) {
                n12 = r.a(n8, n7, n11, n15);
                n12 = r.a(n12, n7, n9, 5);
                graphics.setColor(n12);
                graphics.fillRect(n2, n14, n4, n13);
                n14 += n13;
            }
        }
        if (n6 != 15) {
            o o3 = o2;
            n8 = (n6 & 4) == 0 ? 1 : 0;
            n9 = (n6 & 8) == 0 ? 1 : 0;
            boolean bl = (n6 & 1) == 0;
            n6 = (n6 & 2) == 0 ? 1 : 0;
            n11 = n4 / o3.f - 2;
            if (n4 % o3.f != 0) {
                ++n11;
            }
            if (n8 == 0) {
                ++n11;
            }
            if (n9 == 0) {
                ++n11;
            }
            n14 = n5 / o3.g - 2;
            if (n5 % o3.g != 0) {
                ++n14;
            }
            if (!bl) {
                ++n14;
            }
            if (n6 == 0) {
                ++n14;
            }
            n15 = n2;
            if (n8 != 0) {
                n15 += o3.f;
            }
            n13 = n3 + n5 - o3.g;
            for (n12 = 0; n12 < n11; ++n12) {
                if (bl) {
                    o3.a(graphics, 1, n15, n3, 0);
                }
                if (n6 != 0) {
                    o3.a(graphics, 6, n15, n13, 0);
                }
                n15 += o3.f;
            }
            n12 = n3;
            if (bl) {
                n12 += o3.g;
            }
            n11 = n2 + n4 - o3.f;
            for (n15 = 0; n15 < n14; ++n15) {
                if (n8 != 0) {
                    o3.a(graphics, 3, n2, n12, 0);
                }
                if (n9 != 0) {
                    o3.a(graphics, 4, n11, n12, 0);
                }
                n12 += o3.g;
            }
            graphics.setClip(0, 0, a.a.M, a.a.N);
            if (n4 <= 16 || n5 <= 16) {
                return;
            }
            if (n8 != 0 && bl) {
                o3.a(graphics, 0, n2, n3, 0);
            }
            if (n9 != 0 && bl) {
                o3.a(graphics, 2, n11, n3, 0);
            }
            if (n8 != 0 && n6 != 0) {
                o3.a(graphics, 5, n2, n13, 0);
            }
            if (n9 != 0 && n6 != 0) {
                o3.a(graphics, 7, n11, n13, 0);
            }
        }
    }

    private String b(String string) {
        int n2;
        StringBuffer stringBuffer = new StringBuffer();
        if (string == null || string.equals("")) {
            return string;
        }
        this.aG = null;
        Vector<String> vector = new Vector<String>();
        int n3 = "/c".length();
        String string2 = null;
        do {
            if ((n2 = string.indexOf("/c")) != -1) {
                string2 = string.substring(0, n2);
                if (string2.length() > 0) {
                    vector.addElement(string2);
                }
                string = string.substring(n2 + n3);
            }
            if ((n2 = string.indexOf("/c")) == -1) continue;
            string2 = string.substring(0, n2);
            if (string2.length() > 0) {
                vector.addElement(string2);
            }
            string = string.substring(n2 + n3);
        } while (string.indexOf("/c") != -1);
        if (string.length() > 0) {
            vector.addElement(string);
        }
        n2 = 0;
        for (int i2 = 0; i2 < vector.size(); ++i2) {
            string2 = (String)vector.elementAt(i2);
            int n4 = string2.indexOf("/i");
            if (n4 == -1) {
                stringBuffer.append(string2);
                n2 += string2.length() - i.a(string2, "\n");
                continue;
            }
            if (this.aG == null) {
                this.aG = new Vector();
            }
            String string3 = string2.substring(n4 + n3);
            int n5 = string3.length();
            if ((n5 -= i.a(string3, "\n")) <= 0) continue;
            int[] nArray = new int[3];
            int[] nArray2 = nArray;
            nArray[0] = n2;
            nArray2[1] = n2 + n5;
            nArray2[2] = Integer.parseInt(string2.substring(0, n4));
            this.aG.addElement(nArray2);
            stringBuffer.append(string3);
            n2 += n5;
        }
        return stringBuffer.toString();
    }

    static {
        ac = l.c > 143 ? 2 : 1;
        I = (byte)4;
        J = (byte)2;
    }
}


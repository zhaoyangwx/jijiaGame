/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;
import java.util.Vector;

public final class r {
    public static s a;
    private byte f = 0;
    private i g;
    z b;
    private r[] h;
    private c i;
    byte c = (byte)-1;
    private boolean j = false;
    private short[] k;
    private byte[] l;
    private byte[] m;
    private byte[] n;
    private byte[] o;
    private byte[] p;
    private byte[] q;
    private String r;
    private byte[] s;
    private String t;
    private String[] u;
    private byte[] v;
    private byte[] w;
    private String x;
    private byte[] y;
    private byte[] z;
    private byte[] A;
    private byte[] B;
    private byte[] C;
    private byte[] D;
    private byte[] E;
    public static byte[] d;
    private static byte F;
    private byte[] G;
    private byte[] H;
    private byte[] I;
    private byte[] J;
    private byte[] K;
    private byte[] L;
    private byte[] M;
    private byte[] N;
    private short[] O;
    private byte[] P;
    private byte[] Q;
    private byte[] R;
    private byte[] S;
    private byte[] T;
    private byte[] U;
    private byte[] V;
    private byte[] W;
    private byte[] X;
    private byte[] Y;
    private byte[] Z;
    private byte[] aa;
    private byte[] ab;
    private byte[] ac;
    private byte[] ad;
    private byte[] ae;
    private byte[] af;
    private byte[] ag;
    private byte[] ah;
    private byte[] ai;
    private byte[] aj;
    private byte[] ak;
    private byte[] al;
    private byte[] am;
    private byte[] an;
    private byte[] ao;
    private String ap;
    public static Vector e;

    public static void a() {
        if (!r.b()) {
            return;
        }
        r r2 = (r)e.firstElement();
        r2.c();
        if (r2.j) {
            e.removeElement(r2);
            if (e.size() == 0) {
                r.a.K = true;
            }
        }
    }

    public static boolean b() {
        return e.size() > 0;
    }

    public static r a(DataInputStream dataInputStream, i i2) {
        try {
            r r2 = new r();
            new r().g = i2;
            r2.c = dataInputStream.readByte();
            switch (r2.c) {
                case 0: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    break;
                }
                case 1: {
                    r2.l = new byte[3];
                    dataInputStream.read(r2.l);
                    break;
                }
                case 2: {
                    r2.m = new byte[2];
                    dataInputStream.read(r2.m);
                    break;
                }
                case 3: {
                    r2.n = new byte[6];
                    dataInputStream.read(r2.n);
                    break;
                }
                case 4: {
                    r2.o = new byte[1];
                    dataInputStream.read(r2.o);
                    break;
                }
                case 5: {
                    r2.p = new byte[2];
                    dataInputStream.read(r2.p);
                    break;
                }
                case 6: {
                    r2.q = new byte[2];
                    dataInputStream.read(r2.q);
                    r2.r = dataInputStream.readUTF();
                    break;
                }
                case 7: {
                    r2.s = new byte[1];
                    dataInputStream.read(r2.s);
                    r2.t = dataInputStream.readUTF();
                    break;
                }
                case 8: {
                    int n2 = dataInputStream.readByte();
                    r2.k = new short[n2];
                    r2.u = new String[n2];
                    for (int i3 = 0; i3 < n2; ++i3) {
                        r2.k[i3] = dataInputStream.readShort();
                        r2.u[i3] = dataInputStream.readUTF();
                    }
                    break;
                }
                case 9: {
                    r2.v = new byte[2];
                    dataInputStream.read(r2.v);
                    break;
                }
                case 10: {
                    r2.w = new byte[1];
                    dataInputStream.read(r2.w);
                    break;
                }
                case 11: {
                    r2.x = dataInputStream.readUTF();
                    r.a.az = a.a(null, r2.x, r.a.B, -1);
                    r.a.az.F = false;
                    r.a.az.a((byte)0, true);
                    r.a.az.a((byte)1, false);
                    break;
                }
                case 12: {
                    r2.y = new byte[4];
                    dataInputStream.read(r2.y);
                    break;
                }
                case 13: {
                    r2.z = new byte[2];
                    dataInputStream.read(r2.z);
                    r2.A = r2.z[0] == 0 ? new byte[1] : new byte[5];
                    dataInputStream.read(r2.A);
                    break;
                }
                case 14: {
                    r2.B = new byte[7];
                    dataInputStream.read(r2.B);
                    break;
                }
                case 15: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.C = new byte[5];
                    dataInputStream.read(r2.C);
                    break;
                }
                case 16: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.D = new byte[3];
                    dataInputStream.read(r2.D);
                    break;
                }
                case 17: {
                    r2.E = new byte[4];
                    dataInputStream.read(r2.E);
                    break;
                }
                case 18: {
                    r2.G = new byte[6];
                    dataInputStream.read(r2.G);
                    break;
                }
                case 19: {
                    r2.H = new byte[7];
                    dataInputStream.read(r2.H);
                    break;
                }
                case 20: {
                    r2.I = new byte[4];
                    dataInputStream.read(r2.I);
                    break;
                }
                case 21: {
                    r2.J = new byte[1];
                    dataInputStream.read(r2.J);
                    r2.K = r2.J[0] == 0 ? new byte[1] : new byte[5];
                    dataInputStream.read(r2.K);
                    break;
                }
                case 22: {
                    r2.L = new byte[1];
                    dataInputStream.read(r2.L);
                    break;
                }
                case 23: {
                    r2.M = new byte[2];
                    dataInputStream.read(r2.M);
                    break;
                }
                case 24: {
                    r2.N = new byte[5];
                    dataInputStream.read(r2.N);
                    break;
                }
                case 25: {
                    r2.O = new short[1];
                    r2.O[0] = dataInputStream.readShort();
                    break;
                }
                case 30: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.P = new byte[dataInputStream.readByte()];
                    dataInputStream.read(r2.P);
                    r2.Q = new byte[dataInputStream.readByte()];
                    dataInputStream.read(r2.Q);
                    break;
                }
                case 31: 
                case 32: 
                case 61: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    break;
                }
                case 33: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.R = new byte[5];
                    dataInputStream.read(r2.R);
                    break;
                }
                case 34: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.S = new byte[4];
                    dataInputStream.read(r2.S);
                    break;
                }
                case 35: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.T = new byte[3];
                    dataInputStream.read(r2.T);
                    break;
                }
                case 36: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.U = new byte[1];
                    dataInputStream.read(r2.U);
                    break;
                }
                case 37: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.V = new byte[4];
                    dataInputStream.read(r2.V);
                    break;
                }
                case 38: {
                    r2.W = new byte[5];
                    dataInputStream.read(r2.W);
                    break;
                }
                case 39: {
                    r2.X = new byte[4];
                    dataInputStream.read(r2.X);
                    break;
                }
                case 40: {
                    r2.Y = new byte[3];
                    dataInputStream.read(r2.Y);
                    break;
                }
                case 41: {
                    r2.Z = new byte[1];
                    dataInputStream.read(r2.Z);
                    break;
                }
                case 42: 
                case 43: 
                case 44: 
                case 47: 
                case 55: {
                    break;
                }
                case 45: {
                    r2.aa = new byte[2];
                    dataInputStream.read(r2.aa);
                    break;
                }
                case 46: {
                    r2.ab = new byte[5];
                    dataInputStream.read(r2.ab);
                    break;
                }
                case 48: {
                    r2.ac = new byte[3];
                    dataInputStream.read(r2.ac);
                    break;
                }
                case 49: 
                case 51: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.ad = new byte[1];
                    dataInputStream.read(r2.ad);
                    break;
                }
                case 50: {
                    r2.ae = new byte[2];
                    dataInputStream.read(r2.ae);
                    break;
                }
                case 52: {
                    r2.af = new byte[3];
                    dataInputStream.read(r2.af);
                    break;
                }
                case 53: {
                    r2.ag = new byte[2];
                    dataInputStream.read(r2.ag);
                    break;
                }
                case 54: {
                    r2.ah = new byte[1];
                    dataInputStream.read(r2.ah);
                    break;
                }
                case 56: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.ai = new byte[2];
                    dataInputStream.read(r2.ai);
                    break;
                }
                case 57: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.aj = new byte[1];
                    dataInputStream.read(r2.aj);
                    break;
                }
                case 58: {
                    r2.ak = new byte[1];
                    dataInputStream.read(r2.ak);
                    break;
                }
                case 59: {
                    r2.al = new byte[5];
                    dataInputStream.read(r2.al);
                    break;
                }
                case 60: {
                    r2.am = new byte[1];
                    dataInputStream.read(r2.am);
                    break;
                }
                case 62: {
                    r2.an = new byte[2];
                    dataInputStream.read(r2.an);
                    break;
                }
                case 63: {
                    r2.k = new short[1];
                    r2.k[0] = dataInputStream.readShort();
                    r2.ao = new byte[2];
                    dataInputStream.read(r2.ao);
                    break;
                }
                case 64: {
                    r2.ap = dataInputStream.readUTF();
                }
            }
            return r2;
        }
        catch (Exception exception) {
            return null;
        }
    }

    public final void c() {
        block0 : switch (this.c) {
            case -99: {
                this.j = this.b.a();
                return;
            }
            case 0: {
                if (this.g.d()) {
                    r.a.J = true;
                }
                this.g.a(this.k[0]);
                this.g.b();
                return;
            }
            case 1: {
                switch (this.f) {
                    case 0: {
                        if (this.l[0] == 0) {
                            a.b((int)this.l[1], this.l[2]);
                        } else {
                            a.c(this.l[1], this.l[2]);
                        }
                        this.f = (byte)2;
                        break block0;
                    }
                    case 2: {
                        if (!r.a.au) break;
                        this.a(true);
                    }
                }
                return;
            }
            case 2: {
                byte by;
                this.i = a.d(this.m[0]);
                if (this.i != null && (by = this.i.D.c(this.m[1])) >= 0) {
                    this.i.D.b(by);
                    this.i.D.x = (byte)8;
                    this.i.D.m = 1;
                }
                this.a(true);
                return;
            }
            case 3: {
                if (this.f == 0) {
                    this.i = a.d(this.n[0]);
                    this.f = 1;
                    return;
                }
                if (this.f == 1) {
                    if (this.b != null && !this.b.a()) break;
                    c c2 = a.d(this.n[1]);
                    z z2 = new z(3);
                    new z(3).t = this.i;
                    z2.u = this.i.r;
                    if (this.i.r != null) {
                        z2.v = this.i.r.b();
                    }
                    boolean bl = false;
                    if (this.n[2] == 1) {
                        bl = true;
                    } else if (this.n[2] == 2 && m.b(100) < 50) {
                        bl = true;
                    }
                    int n2 = c.a(this.i.r, 2);
                    if (n2 <= 0) {
                        n2 = 1;
                    }
                    for (int i2 = 0; i2 < n2; ++i2) {
                        z2.a(c2, this.n[3], m.b(this.n, 4), (byte)0, bl);
                    }
                    this.b = z2;
                    this.f = (byte)2;
                    return;
                }
                this.d();
                return;
            }
            case 4: {
                switch (this.f) {
                    case 0: {
                        a.e(this.o[0], 0);
                        this.f = (byte)2;
                        break block0;
                    }
                    case 2: {
                        if (r.a.ax) break;
                        this.a(true);
                    }
                }
                return;
            }
            case 5: {
                switch (this.f) {
                    case 0: {
                        a.b(this.p[0] * 50, false);
                        this.f = (byte)2;
                        break block0;
                    }
                    case 2: {
                        if (r.a.aw) break;
                        this.a(true);
                    }
                }
                return;
            }
            case 6: {
                if (this.q[1] == 0 && !m.e[0]) {
                    this.a(true);
                    return;
                }
                if (this.f == 0) {
                    this.i = a.d(this.q[0]);
                    if (this.i != null && r.a.D != 20) {
                        int n3 = Math.abs(this.i.l - r.a.ab);
                        int n4 = Math.abs(this.i.m - r.a.ac);
                        if (n3 >= 6 || n4 >= 6) {
                            a.b((int)this.i.l, this.i.m);
                        } else {
                            a.c(this.i.l, this.i.m);
                        }
                        r.a.r = null;
                    }
                    this.f = (byte)2;
                    return;
                }
                if (!r.a.au) break;
                if (this.i != null) {
                    a.a(this.r, this.i);
                } else {
                    y y2 = y.a(this.q[0]);
                    if (y2 != null) {
                        int n5 = 0;
                        if (y2.b == 5) {
                            n5 = 1;
                        }
                        a.a(this.r, y2.d, n5);
                    } else {
                        a.a(this.r, (byte)-1, -1);
                    }
                }
                this.a(true);
                return;
            }
            case 7: {
                this.i = a.d(this.s[0]);
                a.a(this.i, this.t);
                this.a(true);
                return;
            }
            case 8: {
                return;
            }
            case 9: {
                ab.a(this.v[0], this.v[1]);
                this.a(true);
                return;
            }
            case 10: {
                switch (this.f) {
                    case 0: {
                        this.b = new z(1);
                        this.b.b = this.w[0];
                        this.f = (byte)2;
                        break block0;
                    }
                    case 2: {
                        this.d();
                    }
                }
                return;
            }
            case 11: {
                if (this.f == 0) {
                    if (r.a.az != null) {
                        j.L.a(r.a.az);
                    }
                    r.a.K = true;
                    r.a.J = true;
                    this.f = (byte)2;
                    return;
                }
                if (j.L.a != a) break;
                if (!(r.a.V != 1 && r.a.V != 2 && r.a.V != 5 && r.a.V != 6 || q.a(r.a.E))) {
                    m.g("AP\u4e0d\u591f\uff0c\u53ef\u63090\u952e\u8d2d\u4e70AP\u56de\u590d\u5242,\u4f7f\u6240\u6709\u961f\u5458AP\u52a0\u5230\u6700\u5927.");
                }
                this.a(true);
                return;
            }
            case 12: {
                return;
            }
            case 13: {
                byte by = this.z[1];
                if (this.z[0] == 0) {
                    c c3 = a.d(this.A[0]);
                    a.d(this.A[0]).c = by;
                } else {
                    byte by2;
                    byte by3 = this.A[0];
                    byte by4 = this.A[1];
                    byte by5 = this.A[2];
                    byte by6 = this.A[3];
                    byte by7 = by2 = this.A[4];
                    by2 = 0;
                    byte by8 = by7;
                    r r2 = this;
                    Vector vector = r2.a(by8, (byte)-1, (byte)-1, (byte)-1, (byte)-1, false, false);
                    for (int i3 = 0; i3 < vector.size(); ++i3) {
                        c c4 = (c)vector.elementAt(i3);
                        if (c4.l < by3 || c4.l > by5 || c4.m < by4 || c4.m > by6) continue;
                        c4.c = by;
                    }
                }
                this.a(true);
                return;
            }
            case 14: {
                if (this.f == 0) {
                    this.i = a.d(this.B[0]);
                    if (this.i == null) {
                        this.a(true);
                        return;
                    }
                    if (this.B[6] == 0) {
                        a.c(this.i.l, this.i.m);
                    }
                    this.f = (byte)2;
                    return;
                }
                if (!r.a.au) break;
                byte by = this.B[2];
                byte by9 = this.B[1];
                if (!(by9 == -1 && by == -1)) {
                    this.i.a((int)this.B[1], (int)this.B[2]);
                }
                if (this.B[5] == 0) {
                    this.i.e((byte)1);
                } else {
                    this.i.f((byte)1);
                }
                this.i.c = this.B[4];
                r.a(this.i, this.B[3]);
                this.a(true);
                return;
            }
            case 15: {
                boolean bl = false;
                if (this.f == 0) {
                    this.i = a.d(this.C[0]);
                    this.f = (byte)2;
                    return;
                }
                if (r.a.D != 0) break;
                if (this.i != null && this.i.C == 2 && this.i.l >= this.C[1] && this.i.l <= this.C[3] && this.i.m >= this.C[2] && this.i.m <= this.C[4]) {
                    bl = true;
                }
                this.b(bl);
                return;
            }
            case 16: {
                if (this.f == 0) {
                    this.i = a.d(this.D[0]);
                    this.f = (byte)2;
                    return;
                }
                if (r.a.D != 0) break;
                boolean bl = false;
                if (this.i != null && this.i.C == 2 && this.i.l == this.D[1] && this.i.m == this.D[2]) {
                    bl = true;
                }
                this.b(bl);
                return;
            }
            case 17: {
                if (this.f == 0) {
                    F = 0;
                    byte[] byArray = new byte[4];
                    d = byArray;
                    byArray[0] = this.E[0];
                    r.d[1] = this.E[1];
                    r.d[2] = this.E[2];
                    r.d[3] = this.E[3];
                    this.f = 1;
                    return;
                }
                if ((F = (byte)(F + 1)) < 40) break;
                d = null;
                this.a(true);
                return;
            }
            case 18: {
                if (this.f == 0) {
                    this.i = a.d(this.G[0]);
                    this.b = r.a(this, this.i, this.G[1], this.G[2], this.G[4]);
                    if (this.b != null) {
                        this.b.p = (short)(12 / this.G[5]);
                    }
                    r.a(this.i, this.G[3]);
                    this.f = (byte)2;
                    return;
                }
                this.d();
                return;
            }
            case 19: {
                if (this.f == 0) {
                    Object object;
                    this.i = a.d(this.H[0]);
                    if (this.H[6] == 0) {
                        this.i = c.a(this.i, (byte)6, (byte)2);
                    }
                    r.a(this.i, this.H[3]);
                    z z3 = r.a(this, this.i, this.H[1], this.H[2], this.H[4]);
                    if (z3 != null) {
                        z3.p = (short)(12 / this.H[5]);
                    }
                    if (this.i.n == this.H[1] && this.i.o == this.H[2] && (object = a.d(this.H[1], this.H[2])) != null) {
                        this.i.C = 0;
                        if (this.H[6] == 0) {
                            this.i.e();
                        }
                        this.a(true);
                        return;
                    }
                    object = aa.a(this.i.D.h, this.i.D.i, (byte)16);
                    s.at.addElement(object);
                    this.b = z3;
                    this.f = (byte)2;
                    return;
                }
                this.d();
                return;
            }
            case 20: {
                this.i = a.d(this.I[0]);
                this.i.i = this.i.j;
                r.a(this.i, this.I[3]);
                this.a(true);
                return;
            }
            case 21: {
                Vector vector = new Vector();
                if (this.J[0] == 0) {
                    vector.addElement(a.d(this.K[0]));
                } else {
                    vector = this.a(this.K[4], this.K[0], this.K[1], this.K[2], this.K[3], true, true);
                }
                for (int i4 = 0; i4 < vector.size(); ++i4) {
                    c c5 = (c)vector.elementAt(i4);
                    c5.e((byte)1);
                    aa aa2 = aa.a(c5.D.h, c5.D.i, (byte)17);
                    s.at.addElement(aa2);
                }
                this.a(true);
                return;
            }
            case 22: {
                switch (this.f) {
                    case 0: {
                        this.i = a.d(this.L[0]);
                        if (this.i == null) {
                            this.a(true);
                            break block0;
                        }
                        a.c(this.i.l, this.i.m);
                        this.f = (byte)2;
                        break block0;
                    }
                    case 2: {
                        if (!r.a.au) break;
                        this.a(true);
                    }
                }
                return;
            }
            case 23: {
                c c6 = a.d(this.M[0]);
                ad ad2 = ad.a(this.M[1]);
                if (c6 == null) {
                    ad.a(ad2);
                    a.a(j.b(32), ad2.a.e, c6, c.c(ad2), 0xFFFF00, -1);
                } else {
                    a.a(c6, ad2);
                }
                this.a(true);
                return;
            }
            case 24: {
                ad ad3 = ad.a(this.N[0]);
                ad ad4 = ad.a(this.N[1]);
                ad ad5 = ad.a(this.N[2]);
                int n6 = m.b(this.N, 3);
                c.a(n6);
                boolean bl = ad.a(ad3);
                boolean bl2 = ad.a(ad4);
                boolean bl3 = ad.a(ad5);
                String string = n6 + j.b(33) + "\n";
                if (bl) {
                    string = string + ad3.a.e + "\n";
                }
                if (bl2) {
                    string = string + ad4.a.e + "\n";
                }
                if (bl3) {
                    string = string + ad5.a.e;
                }
                a.a(j.b(32), string, null, null, 0xFFFF00, -1);
                this.a(true);
                return;
            }
            case 25: {
                int n7;
                if (this.f == 0) {
                    int n8;
                    short s2 = this.O[0];
                    i i5 = this.g;
                    this.g.d = s2;
                    Vector<r> vector = new Vector<r>();
                    for (n8 = this.g.b + 1; n8 < this.O[0]; ++n8) {
                        vector.addElement(this.g.a[n8]);
                    }
                    this.h = new r[vector.size()];
                    for (n8 = 0; n8 < vector.size(); ++n8) {
                        this.h[n8] = (r)vector.elementAt(n8);
                    }
                    this.f = (byte)2;
                    return;
                }
                boolean bl = true;
                boolean bl4 = false;
                for (n7 = 0; n7 < this.h.length; ++n7) {
                    if (this.h[n7].b != null) {
                        this.h[n7].b.s = false;
                        this.h[n7].b.q = true;
                        if (this.h[n7].b.f == 0) {
                            bl4 = true;
                        }
                    }
                    if (this.h[n7].f == 3) continue;
                    this.h[n7].c();
                    bl = false;
                }
                if (bl4) {
                    r.a.m = s.a(r.a.m);
                }
                if (!bl) break;
                for (n7 = 0; n7 < this.h.length; ++n7) {
                    this.h[n7].f = 0;
                }
                this.g.a(this.O[0]);
                return;
            }
            case 30: {
                int n9;
                boolean bl = true;
                for (n9 = 0; n9 < this.P.length; ++n9) {
                    if (ab.c[this.P[n9]] == 1) continue;
                    bl = false;
                    break;
                }
                n9 = 1;
                for (int i6 = 0; i6 < this.Q.length; ++i6) {
                    if (ab.c[this.Q[i6]] == 0) continue;
                    n9 = 0;
                    break;
                }
                if (!bl || n9 == 0) {
                    this.g.b();
                }
                this.b(bl && n9 != 0);
                return;
            }
            case 31: {
                this.b(r.a.S);
                return;
            }
            case 32: {
                this.b(r.a.T);
                return;
            }
            case 61: {
                this.b((r.a.X & 0x10) != 0);
                return;
            }
            case 33: {
                if (r.a.D != 0) break;
                if (this.f == 0) {
                    this.i = a.d(this.R[0]);
                    this.f = (byte)2;
                    return;
                }
                int n10 = m.b(this.R, 3);
                byte by = this.R[1];
                boolean bl = false;
                if (this.i != null) {
                    switch (this.R[2]) {
                        case 2: {
                            if (by == 12) {
                                if (this.i.i >= n10) break;
                                if (n10 == 0) {
                                    if (!this.i.d((byte)1)) break;
                                    bl = true;
                                    break;
                                }
                                bl = true;
                                break;
                            }
                            if (c.b(this.i, by) >= n10) break;
                            bl = true;
                            break;
                        }
                        case 5: {
                            if (by == 12) {
                                if (this.i.i < n10) break;
                                bl = true;
                                break;
                            }
                            if (c.b(this.i, by) < n10) break;
                            bl = true;
                            break;
                        }
                        case 0: {
                            if (by == 12) {
                                if (this.i.i != n10) break;
                                if (n10 == 0) {
                                    if (!this.i.d((byte)1)) break;
                                    bl = true;
                                    break;
                                }
                                bl = true;
                                break;
                            }
                            if (c.b(this.i, by) != n10) break;
                            bl = true;
                        }
                    }
                }
                this.b(bl);
                return;
            }
            case 34: {
                return;
            }
            case 35: {
                if (!r.a.av) break;
                boolean bl = false;
                int n11 = m.b(this.T, 1);
                switch (this.T[0]) {
                    case 0: {
                        if (n11 < 0) {
                            if (r.a.H % -n11 != 0) break;
                            bl = true;
                            break;
                        }
                        if (r.a.H != n11) break;
                        bl = true;
                        break;
                    }
                    case 2: {
                        if (r.a.H >= n11) break;
                        bl = true;
                        break;
                    }
                    case 5: {
                        if (r.a.H < n11) break;
                        bl = true;
                    }
                }
                this.b(bl);
                return;
            }
            case 36: {
                if (r.a.D != 0) break;
                boolean bl = false;
                if (r.a.G == this.U[0]) {
                    bl = true;
                }
                this.b(bl);
                return;
            }
            case 37: {
                if (r.a.D != 0) break;
                boolean bl = false;
                int n12 = m.b(this.V, 2);
                boolean bl5 = true;
                byte by = this.V[0];
                r r3 = this;
                int n13 = r3.b(by, (byte)-1, (byte)-1, (byte)-1, (byte)-1, false, true);
                switch (this.V[1]) {
                    case 0: {
                        if (n13 != n12) break;
                        bl = true;
                        break;
                    }
                    case 2: {
                        if (n13 >= n12) break;
                        bl = true;
                        break;
                    }
                    case 5: {
                        if (n13 < n12) break;
                        bl = true;
                    }
                }
                this.b(bl);
                return;
            }
            case 38: {
                this.i = a.d(this.W[0]);
                int n14 = m.b(this.W, 3);
                byte by = this.W[1];
                if (this.i != null) {
                    switch (this.W[2]) {
                        case 6: {
                            if (by == 12) {
                                int n15 = this.i.i + n14;
                                c.a(this.i, n15);
                                break;
                            }
                            int n16 = this.i.d[by] + n14;
                            c.a(this.i, by, n16);
                            break;
                        }
                        case 7: {
                            if (by == 12) {
                                int n17 = this.i.i - n14;
                                c.a(this.i, n17);
                                break;
                            }
                            int n18 = this.i.d[by] - n14;
                            c.a(this.i, by, n18);
                            break;
                        }
                        case 0: {
                            if (by == 12) {
                                c.a(this.i, n14);
                                break;
                            }
                            c.a(this.i, by, n14);
                        }
                    }
                }
                this.a(true);
                return;
            }
            case 39: {
                byte by = this.X[0];
                int n19 = m.b(this.X, 2);
                switch (this.X[1]) {
                    case 6: {
                        if (by != 0) break;
                        c.a(n19);
                        a.a(j.b(36), "+" + n19, null, null, 0xFFFF00, -1);
                        break;
                    }
                    case 7: {
                        if (by != 0) break;
                        c.a(-n19);
                        a.a(j.b(36), "" + -n19, null, null, 0xFFFF00, -1);
                        break;
                    }
                    case 0: {
                        if (by != 0) break;
                        c.b = n19;
                        c.a(0);
                    }
                }
                this.a(true);
                return;
            }
            case 40: {
                return;
            }
            case 41: {
                if (this.Z[0] == 0) {
                    r.a.J = true;
                    r.a.K = true;
                    a.d();
                } else {
                    r.a.J = false;
                }
                this.a(true);
                return;
            }
            case 42: {
                this.g.e.a = false;
                r.a.J = true;
                this.g.b();
                this.a(true);
                return;
            }
            case 43: {
                this.g.c = false;
                r.a.J = true;
                this.g.b();
                this.a(true);
                return;
            }
            case 44: {
                a.h();
                this.a(true);
                return;
            }
            case 45: {
                return;
            }
            case 46: {
                if (this.f == 0) {
                    Vector<byte[]> vector = new Vector<byte[]>();
                    for (byte by = 0; by < this.ab[1]; by = (byte)(by + 1)) {
                        byte[] byArray = new byte[]{this.ab[2]};
                        vector.addElement(byArray);
                    }
                    this.b = r.b(a.d(this.ab[0]), vector, this.ab[3]);
                    if (this.b != null) {
                        this.b.p = (short)(12 / this.ab[4]);
                    }
                    this.f = (byte)2;
                    return;
                }
                this.d();
                return;
            }
            case 47: {
                a.f();
                this.a(true);
                return;
            }
            case 55: {
                a.g();
                this.a(true);
                return;
            }
            case 48: {
                c c7 = a.d(this.ac[0]);
                if (c7 != null) {
                    c7.a((int)this.ac[1], (int)this.ac[2]);
                }
                this.a(true);
                return;
            }
            case 49: {
                if (this.f == 0) {
                    this.i = a.d(this.ad[0]);
                    this.f = (byte)2;
                    return;
                }
                boolean bl = false;
                if (r.a.x && this.i != null && !this.i.d((byte)1) && (this.i == r.a.s || this.i == r.a.w)) {
                    this.g.a();
                    bl = true;
                }
                this.b(bl);
                return;
            }
            case 51: {
                if (this.f == 0) {
                    this.i = a.d(this.ad[0]);
                    this.f = (byte)2;
                    return;
                }
                boolean bl = false;
                if (this.i != null && !this.i.d((byte)1) && this.i.F != null) {
                    this.g.a();
                    bl = true;
                }
                this.b(bl);
                return;
            }
            case 50: {
                if (this.f == 0) {
                    this.b = r.a(this.ae[0], this.ae[1]);
                    this.f = (byte)2;
                    return;
                }
                this.d();
                return;
            }
            case 52: {
                if (this.f == 0) {
                    this.i = a.d(this.af[0]);
                    if (this.af[2] == 0) {
                        a.c(this.i.l, this.i.m);
                    }
                    this.f = (byte)2;
                    return;
                }
                if (!r.a.au) break;
                r.a(this.i, this.af[1]);
                this.a(true);
                return;
            }
            case 53: {
                q q2 = q.c(this.ag[0]);
                if (q2 != null) {
                    q2.c = this.ag[1];
                }
                this.a(true);
                return;
            }
            case 62: {
                this.a(true);
                return;
            }
            case 54: {
                a.b(this.ah[0]);
                this.a(true);
                return;
            }
            case 56: {
                boolean bl = false;
                q q3 = q.c(this.ai[0]);
                if (q3 != null && q3.c == this.ai[1]) {
                    bl = true;
                }
                this.b(bl);
                return;
            }
            case 63: {
                boolean bl = false;
                this.b(false);
                return;
            }
            case 57: {
                boolean bl = false;
                if (r.a.ak == this.aj[0]) {
                    bl = true;
                }
                this.b(bl);
                return;
            }
            case 58: {
                if (this.f == 0) {
                    if (r.a.D == 20) {
                        r.a.k.a(q.a((int)this.ak[0], (byte)0), q.a((int)this.ak[0], (byte)1));
                    }
                    a.a(this.ak[0]);
                    this.f = (byte)2;
                    return;
                }
                if (!r.a.au) break;
                this.a(true);
                return;
            }
            case 59: {
                for (int i7 = this.al[0]; i7 <= this.al[2]; ++i7) {
                    for (int i8 = this.al[1]; i8 <= this.al[3]; ++i8) {
                        byte by = this.al[4];
                        aa aa3 = aa.a(i7 * 24, i8 * 24, by);
                        s.at.addElement(aa3);
                    }
                }
                this.a(true);
                return;
            }
            case 60: {
                r.a.U = this.am[0] == 0;
                this.a(true);
                return;
            }
            case 64: {
                a.b(null, this.ap);
                this.a(true);
            }
        }
    }

    private final void a(boolean bl) {
        if (bl) {
            ((r)((Object)i2)).f = ((r)((Object)i2)).g.c() ? (byte)3 : (byte)0;
        }
        if (((r)((Object)i2)).b != null && ((r)((Object)i2)).b.q) {
            return;
        }
        if (!((r)((Object)i2)).g.c()) {
            if (((r)((Object)i2)).g.d()) {
                r.a.J = true;
            }
            i i2 = ((r)((Object)i2)).g;
            i2.b = (short)(i2.b + 1);
            if (i2.b >= i2.d) {
                i2.d = (short)-1;
            }
        }
    }

    private final void d() {
        if (this.b != null && this.b.a()) {
            r r2 = this;
            r2.a(true);
            this.b = null;
        }
    }

    private final Vector a(byte by, byte by2, byte by3, byte by4, byte by5, boolean bl, boolean bl2) {
        Vector vector = new Vector();
        for (int i2 = 0; i2 < r.a.m.size(); ++i2) {
            c c2 = (c)r.a.m.elementAt(i2);
            if (c2 == null || bl2 && c2.d((byte)1) || bl && (c2.l < by2 || c2.l > by4 || c2.m < by3 || c2.m > by5)) continue;
            if (c2.A == 0) {
                if (!(r.b(by, (byte)1) | r.b(by, (byte)2))) continue;
                vector.addElement(c2);
                continue;
            }
            if (c2.A == 2) {
                if (!(r.b(by, (byte)1) | r.b(by, (byte)8) | c2.q.b == 6)) continue;
                vector.addElement(c2);
                continue;
            }
            if (c2.A != 1 || !(r.b(by, (byte)1) | r.b(by, (byte)4))) continue;
            vector.addElement(c2);
        }
        return vector;
    }

    private final int b(byte by, byte by2, byte by3, byte by4, byte by5, boolean bl, boolean bl2) {
        int n2 = 0;
        for (by2 = 0; by2 < r.a.m.size(); by2 = (byte)(by2 + 1)) {
            c c2 = (c)r.a.m.elementAt(by2);
            if (c2 == null || bl2 && c2.d((byte)1)) continue;
            if (c2.A == 0) {
                if (!(r.b(by, (byte)1) | r.b(by, (byte)2))) continue;
                ++n2;
                continue;
            }
            if (c2.A == 2) {
                if (!(r.b(by, (byte)1) | r.b(by, (byte)8) | c2.q.b == 6)) continue;
                ++n2;
                continue;
            }
            if (c2.A != 1 || !(r.b(by, (byte)1) | r.b(by, (byte)4))) continue;
            ++n2;
        }
        return n2;
    }

    private static boolean b(byte by, byte by2) {
        return (by & by2) != 0;
    }

    public static void a(c c2, Vector vector, byte by) {
        r r2 = new r();
        new r().c = (byte)-99;
        r2.b = r.b(c2, vector, (byte)0);
        r2.b.r = true;
        r2.b.s = false;
        e.addElement(r2);
    }

    public static z a(byte by, byte by2) {
        z z2 = new z(4);
        new z(4).g = by;
        z2.h = by2;
        return z2;
    }

    private static z b(c c2, Vector vector, byte by) {
        z z2 = new z(0);
        new z(0).i = vector;
        z2.j = c2;
        z2.o = by;
        return z2;
    }

    private static z a(r object, c c2, byte by, byte by2, byte by3) {
        if (by == -1 && by2 == -1) {
            by = c2.l;
            by2 = c2.m;
        }
        object = c2.a(by, by2, false, true);
        return r.b(c2, (Vector)object, by3);
    }

    /*
     * Enabled aggressive block sorting
     */
    private void b(boolean bl) {
        if (!bl) {
            this.g.a(this.k[0]);
            return;
        }
        this.a(false);
        Object object = this.g;
        object = ((i)object).a[((i)object).b];
        if (object == null) return;
        if (object == this) return;
        if (((r)object).k != null && this.k.length == 1) {
            object = this.g;
            ((i)object).a((byte)-1);
            return;
        }
        r.a.J = false;
    }

    private static final void a(c c2, byte by) {
        if (c2 == null) {
            return;
        }
        if (by != 0) {
            if (by == 1) {
                c2.D.y = 0;
            }
            if (by == 3) {
                c2.D.y = 1;
            }
        }
    }

    static {
        e = new Vector();
    }
}


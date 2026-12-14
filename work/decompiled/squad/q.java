/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;
import java.util.Vector;

public final class q {
    public static r a;
    private byte f = 0;
    private h g;
    x b;
    private q[] h;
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
        if (!q.b()) {
            return;
        }
        q q2 = (q)e.firstElement();
        q2.c();
        if (q2.j) {
            e.removeElement(q2);
            if (e.size() == 0) {
                q.a.J = true;
            }
        }
    }

    public static boolean b() {
        return e.size() > 0;
    }

    public static q a(DataInputStream dataInputStream, h h2) {
        try {
            q q2 = new q();
            new q().g = h2;
            q2.c = dataInputStream.readByte();
            switch (q2.c) {
                case 0: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    break;
                }
                case 1: {
                    q2.l = new byte[3];
                    dataInputStream.read(q2.l);
                    break;
                }
                case 2: {
                    q2.m = new byte[2];
                    dataInputStream.read(q2.m);
                    break;
                }
                case 3: {
                    q2.n = new byte[6];
                    dataInputStream.read(q2.n);
                    break;
                }
                case 4: {
                    q2.o = new byte[1];
                    dataInputStream.read(q2.o);
                    break;
                }
                case 5: {
                    q2.p = new byte[2];
                    dataInputStream.read(q2.p);
                    break;
                }
                case 6: {
                    q2.q = new byte[2];
                    dataInputStream.read(q2.q);
                    q2.r = dataInputStream.readUTF();
                    break;
                }
                case 7: {
                    q2.s = new byte[1];
                    dataInputStream.read(q2.s);
                    q2.t = dataInputStream.readUTF();
                    break;
                }
                case 8: {
                    int n2 = dataInputStream.readByte();
                    q2.k = new short[n2];
                    q2.u = new String[n2];
                    for (int i2 = 0; i2 < n2; ++i2) {
                        q2.k[i2] = dataInputStream.readShort();
                        q2.u[i2] = dataInputStream.readUTF();
                    }
                    break;
                }
                case 9: {
                    q2.v = new byte[2];
                    dataInputStream.read(q2.v);
                    break;
                }
                case 10: {
                    q2.w = new byte[1];
                    dataInputStream.read(q2.w);
                    break;
                }
                case 11: {
                    q2.x = dataInputStream.readUTF();
                    q.a.av = a.a(null, q2.x, q.a.B, -1);
                    q.a.av.F = false;
                    q.a.av.a((byte)0, true);
                    q.a.av.a((byte)1, false);
                    break;
                }
                case 12: {
                    q2.y = new byte[4];
                    dataInputStream.read(q2.y);
                    break;
                }
                case 13: {
                    q2.z = new byte[2];
                    dataInputStream.read(q2.z);
                    q2.A = q2.z[0] == 0 ? new byte[1] : new byte[5];
                    dataInputStream.read(q2.A);
                    break;
                }
                case 14: {
                    q2.B = new byte[7];
                    dataInputStream.read(q2.B);
                    break;
                }
                case 15: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.C = new byte[5];
                    dataInputStream.read(q2.C);
                    break;
                }
                case 16: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.D = new byte[3];
                    dataInputStream.read(q2.D);
                    break;
                }
                case 17: {
                    q2.E = new byte[4];
                    dataInputStream.read(q2.E);
                    break;
                }
                case 18: {
                    q2.G = new byte[6];
                    dataInputStream.read(q2.G);
                    break;
                }
                case 19: {
                    q2.H = new byte[7];
                    dataInputStream.read(q2.H);
                    break;
                }
                case 20: {
                    q2.I = new byte[4];
                    dataInputStream.read(q2.I);
                    break;
                }
                case 21: {
                    q2.J = new byte[1];
                    dataInputStream.read(q2.J);
                    q2.K = q2.J[0] == 0 ? new byte[1] : new byte[5];
                    dataInputStream.read(q2.K);
                    break;
                }
                case 22: {
                    q2.L = new byte[1];
                    dataInputStream.read(q2.L);
                    break;
                }
                case 23: {
                    q2.M = new byte[2];
                    dataInputStream.read(q2.M);
                    break;
                }
                case 24: {
                    q2.N = new byte[5];
                    dataInputStream.read(q2.N);
                    break;
                }
                case 25: {
                    q2.O = new short[1];
                    q2.O[0] = dataInputStream.readShort();
                    break;
                }
                case 30: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.P = new byte[dataInputStream.readByte()];
                    dataInputStream.read(q2.P);
                    q2.Q = new byte[dataInputStream.readByte()];
                    dataInputStream.read(q2.Q);
                    break;
                }
                case 31: 
                case 32: 
                case 61: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    break;
                }
                case 33: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.R = new byte[5];
                    dataInputStream.read(q2.R);
                    break;
                }
                case 34: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.S = new byte[4];
                    dataInputStream.read(q2.S);
                    break;
                }
                case 35: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.T = new byte[3];
                    dataInputStream.read(q2.T);
                    break;
                }
                case 36: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.U = new byte[1];
                    dataInputStream.read(q2.U);
                    break;
                }
                case 37: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.V = new byte[4];
                    dataInputStream.read(q2.V);
                    break;
                }
                case 38: {
                    q2.W = new byte[5];
                    dataInputStream.read(q2.W);
                    break;
                }
                case 39: {
                    q2.X = new byte[4];
                    dataInputStream.read(q2.X);
                    break;
                }
                case 40: {
                    q2.Y = new byte[3];
                    dataInputStream.read(q2.Y);
                    break;
                }
                case 41: {
                    q2.Z = new byte[1];
                    dataInputStream.read(q2.Z);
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
                    q2.aa = new byte[2];
                    dataInputStream.read(q2.aa);
                    break;
                }
                case 46: {
                    q2.ab = new byte[5];
                    dataInputStream.read(q2.ab);
                    break;
                }
                case 48: {
                    q2.ac = new byte[3];
                    dataInputStream.read(q2.ac);
                    break;
                }
                case 49: 
                case 51: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.ad = new byte[1];
                    dataInputStream.read(q2.ad);
                    break;
                }
                case 50: {
                    q2.ae = new byte[2];
                    dataInputStream.read(q2.ae);
                    break;
                }
                case 52: {
                    q2.af = new byte[3];
                    dataInputStream.read(q2.af);
                    break;
                }
                case 53: {
                    q2.ag = new byte[2];
                    dataInputStream.read(q2.ag);
                    break;
                }
                case 54: {
                    q2.ah = new byte[1];
                    dataInputStream.read(q2.ah);
                    break;
                }
                case 56: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.ai = new byte[2];
                    dataInputStream.read(q2.ai);
                    break;
                }
                case 57: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.aj = new byte[1];
                    dataInputStream.read(q2.aj);
                    break;
                }
                case 58: {
                    q2.ak = new byte[1];
                    dataInputStream.read(q2.ak);
                    break;
                }
                case 59: {
                    q2.al = new byte[5];
                    dataInputStream.read(q2.al);
                    break;
                }
                case 60: {
                    q2.am = new byte[1];
                    dataInputStream.read(q2.am);
                    break;
                }
                case 62: {
                    q2.an = new byte[2];
                    dataInputStream.read(q2.an);
                    break;
                }
                case 63: {
                    q2.k = new short[1];
                    q2.k[0] = dataInputStream.readShort();
                    q2.ao = new byte[2];
                    dataInputStream.read(q2.ao);
                    break;
                }
                case 64: {
                    q2.ap = dataInputStream.readUTF();
                }
            }
            return q2;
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
                    q.a.I = true;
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
                        if (!q.a.ar) break;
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
                    x x2 = new x(3);
                    new x(3).t = this.i;
                    x2.u = this.i.r;
                    if (this.i.r != null) {
                        x2.v = this.i.r.b();
                    }
                    boolean bl = false;
                    if (this.n[2] == 1) {
                        bl = true;
                    } else if (this.n[2] == 2 && l.b(100) < 50) {
                        bl = true;
                    }
                    int n2 = c.a(this.i.r, 2);
                    if (n2 <= 0) {
                        n2 = 1;
                    }
                    for (int i2 = 0; i2 < n2; ++i2) {
                        x2.a(c2, this.n[3], l.b(this.n, 4), (byte)0, bl);
                    }
                    this.b = x2;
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
                        if (q.a.au) break;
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
                        if (q.a.at) break;
                        this.a(true);
                    }
                }
                return;
            }
            case 6: {
                if (this.q[1] == 0 && !l.e[1]) {
                    this.a(true);
                    return;
                }
                if (this.f == 0) {
                    this.i = a.d(this.q[0]);
                    if (this.i != null && q.a.D != 20) {
                        int n3 = Math.abs(this.i.l - q.a.Z);
                        int n4 = Math.abs(this.i.m - q.a.aa);
                        if (n3 >= 6 || n4 >= 6) {
                            a.b((int)this.i.l, this.i.m);
                        } else {
                            a.c(this.i.l, this.i.m);
                        }
                        q.a.r = null;
                    }
                    this.f = (byte)2;
                    return;
                }
                if (!q.a.ar) break;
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
                aa.a(this.v[0], this.v[1]);
                this.a(true);
                return;
            }
            case 10: {
                switch (this.f) {
                    case 0: {
                        this.b = new x(1);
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
                    if (q.a.av != null) {
                        i.L.a(q.a.av);
                    }
                    q.a.J = true;
                    q.a.I = true;
                    l.b(a.j(), 0);
                    this.f = (byte)2;
                    return;
                }
                if (i.L.a != a) break;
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
                    q q2 = this;
                    Vector vector = q2.a(by8, (byte)-1, (byte)-1, (byte)-1, (byte)-1, false, false);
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
                if (!q.a.ar) break;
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
                q.a(this.i, this.B[3]);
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
                if (q.a.D != 0) break;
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
                if (q.a.D != 0) break;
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
                    q.d[1] = this.E[1];
                    q.d[2] = this.E[2];
                    q.d[3] = this.E[3];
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
                    this.b = q.a(this, this.i, this.G[1], this.G[2], this.G[4]);
                    if (this.b != null) {
                        this.b.p = (short)(12 / this.G[5]);
                    }
                    q.a(this.i, this.G[3]);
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
                    q.a(this.i, this.H[3]);
                    x x3 = q.a(this, this.i, this.H[1], this.H[2], this.H[4]);
                    if (x3 != null) {
                        x3.p = (short)(12 / this.H[5]);
                    }
                    if (this.i.n == this.H[1] && this.i.o == this.H[2] && (object = a.d(this.H[1], this.H[2])) != null) {
                        this.i.C = 0;
                        if (this.H[6] == 0) {
                            this.i.e();
                        }
                        this.a(true);
                        return;
                    }
                    object = z.a(this.i.D.h, this.i.D.i, (byte)16);
                    r.aq.addElement(object);
                    this.b = x3;
                    this.f = (byte)2;
                    return;
                }
                this.d();
                return;
            }
            case 20: {
                this.i = a.d(this.I[0]);
                this.i.i = this.i.j;
                q.a(this.i, this.I[3]);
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
                    z z2 = z.a(c5.D.h, c5.D.i, (byte)17);
                    r.aq.addElement(z2);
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
                        if (!q.a.ar) break;
                        this.a(true);
                    }
                }
                return;
            }
            case 23: {
                c c6 = a.d(this.M[0]);
                ab ab2 = ab.a(this.M[1]);
                if (c6 == null) {
                    ab.a(ab2);
                    a.a(i.b(32), ab2.a.e, c6, c.c(ab2), 0xFFFF00, -1);
                } else {
                    a.a(c6, ab2);
                }
                this.a(true);
                return;
            }
            case 24: {
                ab ab3 = ab.a(this.N[0]);
                ab ab4 = ab.a(this.N[1]);
                ab ab5 = ab.a(this.N[2]);
                int n6 = l.b(this.N, 3);
                c.a(n6);
                boolean bl = ab.a(ab3);
                boolean bl2 = ab.a(ab4);
                boolean bl3 = ab.a(ab5);
                String string = n6 + i.b(33) + "\n";
                if (bl) {
                    string = string + ab3.a.e + "\n";
                }
                if (bl2) {
                    string = string + ab4.a.e + "\n";
                }
                if (bl3) {
                    string = string + ab5.a.e;
                }
                a.a(i.b(32), string, null, null, 0xFFFF00, -1);
                this.a(true);
                return;
            }
            case 25: {
                int n7;
                if (this.f == 0) {
                    int n8;
                    short s2 = this.O[0];
                    h h2 = this.g;
                    this.g.d = s2;
                    Vector<q> vector = new Vector<q>();
                    for (n8 = this.g.b + 1; n8 < this.O[0]; ++n8) {
                        vector.addElement(this.g.a[n8]);
                    }
                    this.h = new q[vector.size()];
                    for (n8 = 0; n8 < vector.size(); ++n8) {
                        this.h[n8] = (q)vector.elementAt(n8);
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
                    q.a.m = r.a(q.a.m);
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
                    if (aa.c[this.P[n9]] == 1) continue;
                    bl = false;
                    break;
                }
                n9 = 1;
                for (int i5 = 0; i5 < this.Q.length; ++i5) {
                    if (aa.c[this.Q[i5]] == 0) continue;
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
                this.b(q.a.R);
                return;
            }
            case 32: {
                this.b(q.a.S);
                return;
            }
            case 61: {
                this.b((q.a.V & 0x10) != 0);
                return;
            }
            case 33: {
                if (q.a.D != 0) break;
                if (this.f == 0) {
                    this.i = a.d(this.R[0]);
                    this.f = (byte)2;
                    return;
                }
                int n10 = l.b(this.R, 3);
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
                if (!q.a.as) break;
                boolean bl = false;
                int n11 = l.b(this.T, 1);
                switch (this.T[0]) {
                    case 0: {
                        if (n11 < 0) {
                            if (q.a.G % -n11 != 0) break;
                            bl = true;
                            break;
                        }
                        if (q.a.G != n11) break;
                        bl = true;
                        break;
                    }
                    case 2: {
                        if (q.a.G >= n11) break;
                        bl = true;
                        break;
                    }
                    case 5: {
                        if (q.a.G < n11) break;
                        bl = true;
                    }
                }
                this.b(bl);
                return;
            }
            case 36: {
                if (q.a.D != 0) break;
                boolean bl = false;
                if (q.a.F == this.U[0]) {
                    bl = true;
                }
                this.b(bl);
                return;
            }
            case 37: {
                if (q.a.D != 0) break;
                boolean bl = false;
                int n12 = l.b(this.V, 2);
                boolean bl5 = true;
                byte by = this.V[0];
                q q3 = this;
                int n13 = q3.b(by, (byte)-1, (byte)-1, (byte)-1, (byte)-1, false, true);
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
                int n14 = l.b(this.W, 3);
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
                int n19 = l.b(this.X, 2);
                switch (this.X[1]) {
                    case 6: {
                        if (by != 0) break;
                        c.a(n19);
                        a.a(i.b(36), "+" + n19, null, null, 0xFFFF00, -1);
                        break;
                    }
                    case 7: {
                        if (by != 0) break;
                        c.a(-n19);
                        a.a(i.b(36), "" + -n19, null, null, 0xFFFF00, -1);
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
                    q.a.I = true;
                    q.a.J = true;
                    a.d();
                } else {
                    q.a.I = false;
                }
                this.a(true);
                return;
            }
            case 42: {
                this.g.e.a = false;
                q.a.I = true;
                this.g.b();
                this.a(true);
                return;
            }
            case 43: {
                this.g.c = false;
                q.a.I = true;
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
                    this.b = q.b(a.d(this.ab[0]), vector, this.ab[3]);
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
                if (q.a.x && this.i != null && !this.i.d((byte)1) && (this.i == q.a.s || this.i == q.a.w)) {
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
                    this.b = q.a(this.ae[0], this.ae[1]);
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
                if (!q.a.ar) break;
                q.a(this.i, this.af[1]);
                this.a(true);
                return;
            }
            case 53: {
                p p2 = p.c(this.ag[0]);
                if (p2 != null) {
                    p2.c = this.ag[1];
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
                p p3 = p.c(this.ai[0]);
                if (p3 != null && p3.c == this.ai[1]) {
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
                if (q.a.ai == this.aj[0]) {
                    bl = true;
                }
                this.b(bl);
                return;
            }
            case 58: {
                if (this.f == 0) {
                    if (q.a.D == 20) {
                        q.a.k.a(p.a((int)this.ak[0], (byte)0), p.a((int)this.ak[0], (byte)1));
                    }
                    a.a(this.ak[0]);
                    this.f = (byte)2;
                    return;
                }
                if (!q.a.ar) break;
                this.a(true);
                return;
            }
            case 59: {
                for (int i6 = this.al[0]; i6 <= this.al[2]; ++i6) {
                    for (int i7 = this.al[1]; i7 <= this.al[3]; ++i7) {
                        byte by = this.al[4];
                        z z3 = z.a(i6 * 24, i7 * 24, by);
                        r.aq.addElement(z3);
                    }
                }
                this.a(true);
                return;
            }
            case 60: {
                q.a.T = this.am[0] == 0;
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
            ((q)((Object)h2)).f = ((q)((Object)h2)).g.c() ? (byte)3 : (byte)0;
        }
        if (((q)((Object)h2)).b != null && ((q)((Object)h2)).b.q) {
            return;
        }
        if (!((q)((Object)h2)).g.c()) {
            if (((q)((Object)h2)).g.d()) {
                q.a.I = true;
            }
            h h2 = ((q)((Object)h2)).g;
            h2.b = (short)(h2.b + 1);
            if (h2.b >= h2.d) {
                h2.d = (short)-1;
            }
        }
    }

    private final void d() {
        if (this.b != null && this.b.a()) {
            q q2 = this;
            q2.a(true);
            this.b = null;
        }
    }

    private final Vector a(byte by, byte by2, byte by3, byte by4, byte by5, boolean bl, boolean bl2) {
        Vector vector = new Vector();
        for (int i2 = 0; i2 < q.a.m.size(); ++i2) {
            c c2 = (c)q.a.m.elementAt(i2);
            if (c2 == null || bl2 && c2.d((byte)1) || bl && (c2.l < by2 || c2.l > by4 || c2.m < by3 || c2.m > by5)) continue;
            if (c2.A == 0) {
                if (!(q.b(by, (byte)1) | q.b(by, (byte)2))) continue;
                vector.addElement(c2);
                continue;
            }
            if (c2.A == 2) {
                if (!(q.b(by, (byte)1) | q.b(by, (byte)8) | c2.q.b == 6)) continue;
                vector.addElement(c2);
                continue;
            }
            if (c2.A != 1 || !(q.b(by, (byte)1) | q.b(by, (byte)4))) continue;
            vector.addElement(c2);
        }
        return vector;
    }

    private final int b(byte by, byte by2, byte by3, byte by4, byte by5, boolean bl, boolean bl2) {
        int n2 = 0;
        for (by2 = 0; by2 < q.a.m.size(); by2 = (byte)(by2 + 1)) {
            c c2 = (c)q.a.m.elementAt(by2);
            if (c2 == null || bl2 && c2.d((byte)1)) continue;
            if (c2.A == 0) {
                if (!(q.b(by, (byte)1) | q.b(by, (byte)2))) continue;
                ++n2;
                continue;
            }
            if (c2.A == 2) {
                if (!(q.b(by, (byte)1) | q.b(by, (byte)8) | c2.q.b == 6)) continue;
                ++n2;
                continue;
            }
            if (c2.A != 1 || !(q.b(by, (byte)1) | q.b(by, (byte)4))) continue;
            ++n2;
        }
        return n2;
    }

    private static boolean b(byte by, byte by2) {
        return (by & by2) != 0;
    }

    public static void a(c c2, Vector vector, byte by) {
        q q2 = new q();
        new q().c = (byte)-99;
        q2.b = q.b(c2, vector, (byte)0);
        q2.b.r = true;
        q2.b.s = false;
        e.addElement(q2);
    }

    public static x a(byte by, byte by2) {
        x x2 = new x(4);
        new x(4).g = by;
        x2.h = by2;
        return x2;
    }

    private static x b(c c2, Vector vector, byte by) {
        x x2 = new x(0);
        new x(0).i = vector;
        x2.j = c2;
        x2.o = by;
        return x2;
    }

    private static x a(q object, c c2, byte by, byte by2, byte by3) {
        if (by == -1 && by2 == -1) {
            by = c2.l;
            by2 = c2.m;
        }
        object = c2.a(by, by2, false, true);
        return q.b(c2, (Vector)object, by3);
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
        object = ((h)object).a[((h)object).b];
        if (object == null) return;
        if (object == this) return;
        if (((q)object).k != null && this.k.length == 1) {
            object = this.g;
            ((h)object).a((byte)-1);
            return;
        }
        q.a.I = false;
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


/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 *  javax.microedition.lcdui.Image
 */
import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.DataInputStream;
import java.io.DataOutputStream;
import java.io.FilterInputStream;
import java.io.InputStream;
import java.io.OutputStream;
import java.util.Calendar;
import java.util.Date;
import java.util.Vector;
import javax.microedition.lcdui.Graphics;
import javax.microedition.lcdui.Image;

public final class r
extends i {
    private v ax;
    public v a;
    public o b;
    public v c;
    public v d;
    private v ay;
    private v az;
    public o e;
    public o f;
    public o g;
    public o h;
    public o i;
    public o j;
    private v aA;
    public o k;
    private o aB;
    public o l;
    public Vector m = new Vector();
    public c[][] n;
    public c o;
    public c p;
    public c q;
    public c r;
    private c aC;
    public c s;
    public c t;
    public c u;
    public c v;
    public c w;
    private c aD;
    private o aE;
    public boolean x = false;
    public int y;
    public c[] z;
    private static byte aF = (byte)38;
    public int A;
    public int B;
    private int aG;
    private int aH;
    public byte C;
    public byte D;
    private byte aI;
    private byte aJ = (byte)-1;
    public byte[] E = new byte[]{0, 0, 1};
    private byte aK = (byte)3;
    public byte F;
    public byte G;
    public byte H;
    public boolean I;
    public boolean J;
    private boolean aL;
    public boolean K;
    public boolean R;
    public boolean S;
    private boolean aM;
    public boolean T;
    private int aN;
    private int aO;
    private byte aP;
    private byte aQ;
    public byte U;
    public byte V;
    public static boolean W;
    private byte[] aR = new byte[]{1, 0, 0};
    public int X;
    public int Y;
    public int Z;
    public int aa;
    private int aS;
    public long ab;
    private long aT;
    private long aU;
    private long aV;
    public boolean ac;
    private boolean aW;
    private boolean aX;
    private int aY;
    private boolean aZ;
    private int ba;
    private boolean bb;
    private byte bc;
    private g bd;
    private ab be;
    private ab bf;
    private v[] bg;
    private byte[][] bh;
    private Vector bi;
    public byte[][][] ad;
    public byte ae;
    public int af;
    public int ag;
    private int bj;
    private int bk;
    private byte bl;
    private byte bm;
    private boolean[] bn;
    private v bo;
    private byte bp;
    public byte ah;
    private byte bq;
    public byte ai = (byte)-1;
    private byte br = (byte)-1;
    private byte bs = (byte)-1;
    private byte[] bt;
    private int bu;
    private boolean bv = true;
    private static String[] bw;
    private StringBuffer bx = new StringBuffer();
    private int by = 0;
    private x bz;
    private boolean bA;
    private boolean bB;
    private static byte[][] bC;
    private String bD;
    public byte[][] aj;
    private byte[][] bE;
    private a bF;
    private a bG;
    private a bH;
    private byte bI;
    private a bJ;
    private a bK;
    private a bL;
    private byte bM;
    private a bN;
    private a bO;
    public a ak;
    public a al;
    private a bP;
    private a bQ;
    private a bR;
    private a bS;
    private String[] bT = new String[]{i.b(10), i.b(11)};
    private String[] bU = new String[]{i.b(48), i.b(47), i.b(13), i.b(20), i.b(17), i.b(49)};
    private String[] bV;
    public static String[] am;
    public static byte[] an;
    private static byte[] bW;
    private static byte[] bX;
    public static byte[] ao;
    private boolean bY;
    private byte[][] bZ;
    private byte ca;
    private int cb;
    private int cc;
    private int cd;
    private int ce;
    private int cf;
    private static boolean cg;
    private static short ch;
    private String[] ci;
    private int cj;
    private int ck;
    private v cl;
    private z cm;
    private byte cn;
    private v co;
    private c cp;
    public static Vector ap;
    public static Vector aq;
    private boolean cq;
    private boolean cr;
    private int[] cs;
    private static byte[][] ct;
    private int cu;
    private int cv;
    public boolean ar;
    private c[][] cw;
    private byte cx;
    private int cy;
    private int cz;
    private int cA;
    private c cB;
    private c cC;
    private c[] cD;
    private c[] cE;
    private c cF;
    private int[][] cG;
    private int cH;
    private int cI;
    private int cJ;
    private byte cK;
    private byte cL;
    public boolean as;
    private Vector cM;
    public boolean at;
    private boolean cN;
    private long cO;
    private long cP;
    public boolean au;
    private int cQ;
    private int cR;
    public a av;
    public a aw;
    private Image cS;
    private Graphics cT;
    private boolean[] cU;
    private boolean[] cV;
    private int cW;
    private int cX;
    private int cY;
    private int cZ;
    private int da;
    private int db;
    private int dc;
    private int dd;
    private int de;
    private int df;
    private int[] dg;
    private byte dh;
    private static v di;
    private v dj;
    private v dk;
    private byte dl;
    private v dm;
    private v[] dn;

    public r() {
        String[] stringArray = new String[]{i.b(48), i.b(47), i.b(94), i.b(20), i.b(17), i.b(49)};
        this.bV = new String[]{i.b(23), i.b(98), i.b(101), i.b(24), i.b(25), i.b(26)};
        this.bY = false;
        this.bZ = new byte[][]{{0, 1}, {2, 3}, {0, 1}, {2}};
        this.cs = new int[3];
        this.cu = 1;
        this.cv = 12;
        this.as = false;
        this.cS = null;
        this.cT = null;
        this.cU = null;
        this.cV = null;
        this.cW = 0;
        this.cX = 0;
        this.cY = 0;
        this.cZ = 0;
        this.da = 0;
        this.db = 0;
        this.dg = new int[32];
        String[] stringArray2 = new String[]{i.b(69), i.b(70)};
        this.A = this.M;
        this.B = this.N;
        this.aG = this.A >> 1;
        this.aH = this.B >> 1;
        if (this.B >= 260) {
            aF = (byte)45;
        }
        this.C = (byte)3;
    }

    public final void c(int n2) {
        try {
            this.I = false;
            this.ai = (byte)-1;
            this.aJ = (byte)n2;
            i.L.l();
            this.aW = true;
            this.aX = true;
            i.L.h();
            this.t();
            r r2 = this;
            if (r2.D == 20) {
                r2.bs = aa.e;
                r2.bt = aa.c;
            }
            this.A();
            this.a(this.aJ, false, true, false);
            this.B();
            this.H();
            this.aW = false;
            this.aX = false;
            this.aS = 0;
            this.a((byte)39, (byte)0);
            this.n();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    private int p() {
        if (this.ah < 5) {
            return 0;
        }
        return 1;
    }

    public final void a(byte by) {
        if (this.D != 20) {
            this.ah = by;
            return;
        }
        int n2 = this.p();
        this.ah = by;
        if (this.p() != n2) {
            this.bo = null;
            System.gc();
            this.bo = v.a("world" + this.p());
            if (this.bo != null) {
                this.bj = this.bo.a;
                this.bk = this.bo.b;
            }
        }
        if (this.p() == 1) {
            i.L.l();
        }
    }

    private void q() {
        this.bo = null;
        this.o();
        System.gc();
    }

    public final void b(byte by) {
        this.I = false;
        this.br = by;
    }

    private void r() {
        int n2;
        if (this.D != 20) {
            return;
        }
        for (n2 = 0; n2 < this.bs; ++n2) {
            aa.d[n2] = null;
        }
        aa.e = this.bs;
        if (this.bt != null) {
            for (n2 = 0; n2 < this.bt.length; ++n2) {
                aa.a(n2, this.bt[n2]);
            }
        }
    }

    public final void d() {
        if (this.D != 20) {
            return;
        }
        this.k.a(p.a((int)this.ah, (byte)0), p.a((int)this.ah, (byte)1));
    }

    private void a(boolean bl) {
        this.aA = null;
        ap = new Vector();
        this.p = null;
        this.r = null;
        this.aD = null;
        this.F = 0;
        this.B = this.N - aF - 20 - l.j;
        this.aH = this.B >> 1;
        this.C = (byte)11;
        this.D = (byte)20;
        this.bu = 0;
        this.I();
        n.b();
        this.bg = null;
        System.gc();
        if (this.bo == null) {
            this.bo = v.a("world" + this.p());
        }
        System.gc();
        this.n();
        this.bj = this.M;
        this.bk = this.N;
        if (this.bo != null) {
            this.bj = this.bo.a;
            this.bk = this.bo.b;
        }
        this.g(p.a((int)this.ah, (byte)0), p.a((int)this.ah, (byte)1));
        this.d();
        if (p.a(this.aJ)) {
            this.I = true;
            this.J = true;
        }
        if (bl) {
            aa.a(-1, this.bs, true);
        }
        this.ai = (byte)-1;
        this.bq = this.ah;
        this.b();
        i.L.j();
        l.b(5, 0);
    }

    private void s() {
        if (i.L.d(4) || i.L.d(1)) {
            this.bq = (byte)p.a(-1, (int)this.bq);
            this.k.a(p.a((int)this.bq, (byte)0), p.a((int)this.bq, (byte)1));
            this.bu = 0;
            this.bv = true;
            return;
        }
        if (i.L.d(8) || i.L.d(2)) {
            this.bq = (byte)p.a(1, (int)this.bq);
            this.k.a(p.a((int)this.bq, (byte)0), p.a((int)this.bq, (byte)1));
            this.bu = 0;
            this.bv = true;
            return;
        }
        if (i.L.d(2048)) {
            this.bP = this.a(null, i.a(44, new String[]{i.b(49), ""}), null, this, this.N);
            return;
        }
        if (i.L.d(16)) {
            switch (this.bq) {
                case 0: {
                    new w(0, p.b(this.bq), this);
                    break;
                }
                case 1: {
                    new w(1, p.b(this.bq), this);
                    break;
                }
                case 2: {
                    if (this.aP <= 0) break;
                    int n2 = this.aP;
                    if (n2 >= 6) {
                        n2 = 6;
                    }
                    String[] stringArray = new String[n2];
                    for (int i2 = 0; i2 < stringArray.length; ++i2) {
                        stringArray[i2] = "\u6f14\u4e60 " + (i2 + 1);
                    }
                    j j2 = new j(4, p.b(this.bq), stringArray);
                    j2.b(i.b(3), i.b(4));
                    j2.a(this);
                    i.L.a(j2);
                    break;
                }
                case 3: {
                    Object object = new String[]{i.b(65), i.b(15)};
                    object = new j(3, p.b(this.bq), (String[])object);
                    ((j)object).b(i.b(3), i.b(4));
                    ((j)object).a(this);
                    i.L.a((i)object);
                }
            }
            v0.ai = this.bq;
            this.ah = this.bq;
        }
    }

    private void c(Graphics graphics) {
        graphics.setFont(l.f);
        graphics.setClip(0, 0, this.M, this.N);
        this.b(graphics);
        int n2 = 20 + l.j;
        int n3 = 1;
        if (i.L.a != null && i.L.a instanceof a && ((a)i.L.a).u == 7) {
            n3 = 0;
        }
        if (n3 != 0) {
            a.a(graphics, 0, this.N - aF, this.A, aF, 0, 0, 0, 0, 5, true);
            if (this.p() == 0) {
                graphics.setClip((int)a.I, this.N - aF + a.J, this.M - (a.I << 1), l.j);
                graphics.setColor(0xFFFFFF);
                n3 = l.f.stringWidth(p.a[this.bq]) - (this.M - (a.I << 1) - 6);
                if (n3 > 0) {
                    this.bu = this.bv ? (this.bu -= 2) : (this.bu += 2);
                    if (this.bu > 0 || this.bu < -n3) {
                        this.bv = !this.bv;
                    }
                }
                graphics.drawString(p.a[this.bq], a.I + this.bu, this.N - aF + a.J, 20);
            }
        }
        graphics.setClip(0, n2, this.M, this.B);
        if (this.bo != null) {
            this.bo.a(graphics, this.X, this.Y + n2);
        }
        if (this.p() == 1) {
            block4: for (n3 = 0; n3 < p.b.length; ++n3) {
                if (p.b[n3] == null) continue;
                int n4 = p.a(n3, (byte)0);
                int n5 = p.a(n3, (byte)1);
                if (n4 == -1 && n5 == -1 || n3 < 5) continue;
                if (n3 == this.ah) {
                    v v2 = this.bo;
                    int n6 = n5;
                    int n7 = n4;
                    int n8 = n5 + this.Y + n2;
                    int n9 = n4 + this.X;
                    Graphics graphics2 = graphics;
                    r r2 = this;
                    graphics2.setColor(65280);
                    n7 = n9 - n7;
                    int n10 = r2.M;
                    n6 = n8 - n6;
                    int n11 = r2.N;
                    if (v2 != null) {
                        n10 = v2.a;
                        n11 = v2.b;
                    }
                    graphics2.drawLine(n7, n8, n7 + n10, n8);
                    graphics2.drawLine(n9, n6, n9, n6 + n11);
                }
                switch (p.b[n3].c) {
                    case 1: {
                        if (this.ac) {
                            graphics.setColor(16733184);
                        } else {
                            graphics.setColor(0xB32222);
                        }
                        graphics.fillArc(n4 + this.X - 5, n5 + this.Y + n2 - 5, 10, 10, 0, 360);
                        continue block4;
                    }
                    case 2: {
                        graphics.setColor(6442810);
                        graphics.fillArc(n4 + this.X - 5, n5 + this.Y + n2 - 5, 10, 10, 0, 360);
                    }
                }
            }
        }
        graphics.setClip(0, 0, this.M, this.N);
        this.b(graphics, 0, 0, 10);
        graphics.setFont(l.f);
        graphics.setColor(0xFFFFFF);
        n3 = 10 + (l.j - l.i) / 2;
        if (this.p() == 0) {
            graphics.drawString(p.b(this.bq), this.M - 5, n3, 24);
        } else {
            graphics.drawString(p.b(this.ah), this.O, n3, 17);
        }
        graphics.setClip(0, 0, this.M, this.N);
        if (this.p() == 0) {
            if (this.ac) {
                graphics.setColor(0xFFFAAB);
            } else {
                graphics.setColor(16733184);
            }
            graphics.drawRect(this.k.h + this.X, this.k.i + this.Y + n2, 77, 31);
        }
    }

    public final void a(int n2) {
        boolean bl = false;
        this.bx.append(n2);
        String string = this.bx.toString();
        for (int i2 = 0; i2 < bw.length; ++i2) {
            if (string.equals(bw[i2])) {
                c c2;
                int n3;
                if (i2 == 0) {
                    if (this.C != 11 || this.F != 0 || this.D != 0) continue;
                    this.b(i.b(64), i.b(8));
                    for (n3 = 0; n3 < this.m.size(); ++n3) {
                        c2 = (c)this.m.elementAt(n3);
                        if (c2.A != 2) continue;
                        c2.i = 0;
                        c2.e((byte)1);
                    }
                    continue;
                }
                if (i2 != 1 || this.C != 11 || this.D != 0) continue;
                for (n3 = 0; n3 < this.m.size(); ++n3) {
                    c2 = (c)this.m.elementAt(n3);
                    if (c2.A != 0) continue;
                    c2.C = 0;
                    c2.k = c2.d[9];
                }
                continue;
            }
            if (!bw[i2].startsWith(string)) continue;
            bl = true;
        }
        if (!bl) {
            this.bx = new StringBuffer();
        }
    }

    public final void e() {
        this.ab += 50L;
        if (this.ab - this.aU >= 300L) {
            this.ac = !this.ac;
            this.aU = this.ab;
        }
    }

    public final void c() {
        int n2;
        block208: {
            block212: {
                block210: {
                    block211: {
                        block209: {
                            Object object;
                            ((r)object).e();
                            if (((r)object).C == 39) {
                                ++((r)object).aS;
                                if (((r)object).aS == 1) {
                                    l.b(((r)object).j(), 0);
                                }
                                int n3 = 40;
                                if (((r)object).bD == null) {
                                    n3 = 4;
                                }
                                if (((r)object).aS >= n3) {
                                    ((r)object).o();
                                    ((r)object).aS = 0;
                                    ((r)object).b(0, 0);
                                    ((r)object).c((byte)11);
                                    ((r)object).I = false;
                                    ((r)object).J = false;
                                    ((r)object).m = r.a(((r)object).m);
                                }
                                return;
                            }
                            if (((r)object).C == 38) {
                                r r2 = object;
                                try {
                                    int n4;
                                    r2.f(0);
                                    l.g();
                                    for (int i2 = 0; i2 < 5; ++i2) {
                                        l.a(false, i2);
                                        r2.f(i2 + 2);
                                    }
                                    r2.f(18);
                                    l.e();
                                    r2.f(28);
                                    n.a = r2;
                                    a.a = r2;
                                    c.a = r2;
                                    q.a = r2;
                                    af.a = r2;
                                    x.a = r2;
                                    j.a = r2;
                                    r2.f(30);
                                    d.a = r2;
                                    u.a = r2;
                                    ae.a = r2;
                                    f.a = r2;
                                    m.a = r2;
                                    ac.a = r2;
                                    g.a = r2;
                                    ad.a = r2;
                                    w.a = r2;
                                    b.a = r2;
                                    r2.f(32);
                                    l.a("/fe");
                                    r2.f(34);
                                    l.c();
                                    r2.f(36);
                                    v[] vArray = new v[11];
                                    for (int i3 = 0; i3 < vArray.length; ++i3) {
                                        vArray[i3] = v.a("item" + i3);
                                    }
                                    r2.f(38);
                                    r2.e = new o(vArray);
                                    r2.f = new o("skill");
                                    r2.f(40);
                                    r2.k = new o("cursor");
                                    r2.k.a(r2.bZ[0]);
                                    r2.aB = new o(r2.k);
                                    r2.aB.a(r2.bZ[3]);
                                    v v2 = v.a("miss");
                                    r2.l = new o(new v[]{v2});
                                    r2.f(42);
                                    r2.g = new o("buttons");
                                    r2.f(44);
                                    r2.i = new o("arrow");
                                    r2.n();
                                    r2.f(46);
                                    r2.h = new o("side_arrow");
                                    vArray = new v[9];
                                    for (int i4 = 0; i4 < vArray.length; ++i4) {
                                        vArray[i4] = v.a("menu_0" + i4);
                                    }
                                    r2.j = new o(vArray);
                                    r2.f(48);
                                    r2.a = v.a("equip");
                                    r2.c = v.a("hp");
                                    r2.d = v.a("ap");
                                    r2.az = v.a("flicon");
                                    r2.f(49);
                                    r2.ax = v.a("alpha");
                                    r2.f(50);
                                    v[] vArray2 = new v[4];
                                    for (n4 = 0; n4 < vArray2.length; ++n4) {
                                        vArray2[n4] = v.a("corner_0" + n4);
                                    }
                                    r2.b = new o(vArray2);
                                    n.c = l.e("all.fr");
                                    r2.f(60);
                                    l.c((byte)1);
                                    new z(String.valueOf(99), 0);
                                    new z(String.valueOf(100), 0);
                                    new z(String.valueOf(101), 0);
                                    new z(String.valueOf(102), 0);
                                    r2.f(68);
                                    am = new String[2];
                                    an = new byte[2];
                                    for (n4 = 0; n4 < 2; ++n4) {
                                        r.an[n4] = -1;
                                        r.am[n4] = "";
                                    }
                                    bX = new byte[2];
                                    bW = new byte[2];
                                    try {
                                        r.a(l.a("jijia", 0));
                                    }
                                    catch (Exception exception) {}
                                    i.L.j();
                                    r2.f(100);
                                    j j2 = new j(0, i.b(0), r2.bT);
                                    new j(0, i.b(0), r2.bT).c = 1;
                                    j2.b(i.b(3), null);
                                    i.L.a(j2);
                                    return;
                                }
                                catch (Exception exception) {
                                    return;
                                }
                            }
                            if (((r)object).C == 35) {
                                r r3 = object;
                                if (cg) {
                                    r3.c(r3.ca);
                                    r3.cp = null;
                                    r3.co = null;
                                    r3.cl = null;
                                    r3.ci = null;
                                    return;
                                }
                                boolean bl = false;
                                if (r3.cp != null) {
                                    r3.cp.D.c();
                                    if (r3.cp.D.m != -1) {
                                        bl = true;
                                    }
                                }
                                if (!bl) {
                                    if (r3.cj > 0) {
                                        --r3.cj;
                                    }
                                    if ((ch = (short)(ch + 1)) == 118) {
                                        ch = 0;
                                        r3.ce += r3.cd;
                                        if (r3.ce >= r3.ci.length) {
                                            cg = true;
                                        }
                                    }
                                }
                                return;
                            }
                            if (((r)object).C == 8) {
                                r r4 = object;
                                if (r4.cm != null) {
                                    r4.cm.c();
                                    if (r4.cn == 0) {
                                        if (r4.cm.m == 0) {
                                            n.a(50);
                                            r4.cm = new z("mov2");
                                            r4.cm.b(0);
                                            r4.cm.m = 1;
                                            r4.cn = 1;
                                        }
                                    } else if (r4.cn == 1) {
                                        if (r4.cm.m == 0) {
                                            r4.aS = 0;
                                            r4.cn = (byte)2;
                                        }
                                    } else if (r4.cn == 2) {
                                        ++r4.aS;
                                        if (r4.aS >= 14) {
                                            r4.cn = (byte)3;
                                        }
                                    }
                                }
                                if (cg) {
                                    --r4.ba;
                                    if (r4.ba < 0) {
                                        r4.ba = 0;
                                        r4.aS = 0;
                                        n.a();
                                        r4.c(r4.ca);
                                        r4.cm = null;
                                        r4.ci = null;
                                        return;
                                    }
                                } else {
                                    if (r4.cj == 2 && r4.ba < 40 || r4.cj != 2 && r4.ba < 6) {
                                        ++r4.ba;
                                    } else {
                                        --r4.cb;
                                        if (r4.cb < r4.cc) {
                                            r4.cb = r4.cc + r4.cf - (r4.cc - r4.cb);
                                            ++r4.ce;
                                        }
                                    }
                                    if (r4.cn == 3 || i.L.k()) {
                                        cg = true;
                                        if (r4.ce < r4.ci.length) {
                                            if (r4.ck == 2) {
                                                r4.ba = 40;
                                                return;
                                            }
                                            r4.ba = 6;
                                            return;
                                        }
                                        r4.ba = 0;
                                        i.L.j();
                                    }
                                }
                                return;
                            }
                            if (((r)object).C == 17) {
                                r r5 = object;
                                if (r5.aS == 100) {
                                    r5.C = r5.ca;
                                    if (r5.D == 20) {
                                        i.L.a(j.b);
                                    } else {
                                        i.L.a(r5);
                                    }
                                    r5.aS = 0;
                                    if (r5.bY) {
                                        i.L.a((byte)-1);
                                    }
                                    return;
                                }
                                r5.aS += 10;
                                if (r5.aS >= 100) {
                                    r5.aS = 100;
                                }
                                return;
                            }
                            if (((r)object).C == 4) {
                                r r6 = object;
                                switch (r6.by) {
                                    case 0: {
                                        int n5 = 3;
                                        int n6 = 3;
                                        r r7 = r6;
                                        r6.cj = 3;
                                        r7.ck = 3;
                                        if (r7.cj == 3) {
                                            r7.cj = 1;
                                        }
                                        if (r7.ck == 3) {
                                            r7.ck = 1;
                                        }
                                        r7.ca = r7.C;
                                        System.gc();
                                        r7.cn = 0;
                                        n.a(40);
                                        r7.cm = new z("mov1");
                                        r7.cm.b(0);
                                        r7.cm.m = 1;
                                        r7.cf = l.h;
                                        if (r7.cm != null) {
                                            r7.cc = 80;
                                            r7.ba = 0;
                                            r7.cd = (r7.N - 80) / r7.cf;
                                        } else {
                                            r7.cc = 0;
                                            r7.ba = 6;
                                            r7.cd = r7.N / r7.cf;
                                        }
                                        r7.ci = i.a("\u968f\u7740\u4e0d\u65ad\u7684\u6218\u4e89\uff0c\u4eba\u7c7b\u5f00\u59cb\u5f00\u53d1\u66f4\u5f3a\u7684\u5175\u5668\u2026\nPN173\u5e74\uff0c\u666e\u96f7\u4e9a\u5e1d\u56fd\u5411\u5fb7\u8d5b\u7eb3\u8054\u76df\u56fd\u5ba3\u6218\uff0c\u666e\u96f7\u4e9a\u9760\u7740\u65b0\u5f00\u53d1\u7684\u673a\u7532\uff08\u5168\u79f0\u4e3a\u673a\u52a8\u6218\u6597\u88c5\u7532\uff09\u638c\u63e1\u7740\u6218\u4e89\u7684\u4e3b\u52a8\u3002\n\u7136\u800c\uff0c\u5fb7\u8d5b\u7eb3\u4e5f\u5f00\u53d1\u51fa\u4e86\u80fd\u4e0e\u4e4b\u6297\u8861\u7684\u540c\u7c7b\u578b\u5175\u5668\uff0c\u5728\u6218\u4e89\u50f5\u6301\u4e0d\u4e0b\u7684\u72b6\u51b5\u4e0b\uff0c\u53cc\u65b9\u7b7e\u5b9a\u4e86\u548c\u5e73\u534f\u8bae\u3002\nPN176\u5e74\uff0c\u666e\u96f7\u4e9a\u7a81\u7136\u6253\u7834\u4e86\u548c\u5e73\u534f\u8bae\uff0c\u518d\u6b21\u5411\u5fb7\u8d5b\u7eb3\u5ba3\u6218\uff0c\u6218\u4e89\u518d\u5ea6\u7206\u53d1\u3002\n", r7.M, l.g);
                                        r7.cb = r7.N - r7.cf;
                                        r7.ce = 0;
                                        cg = false;
                                        i.L.j();
                                        r7.c((byte)8);
                                        ++r6.by;
                                        return;
                                    }
                                    case 1: 
                                    case 2: {
                                        r6.aW = true;
                                        i.L.j();
                                        ++r6.by;
                                        return;
                                    }
                                    case 3: {
                                        n.c = l.e("all.fr");
                                        r6.v();
                                        r6.aW = false;
                                        ++r6.by;
                                        return;
                                    }
                                    case 4: {
                                        if (!i.L.i()) break;
                                        r6.aA = null;
                                        System.gc();
                                        new d();
                                    }
                                }
                                return;
                            }
                            if (i.L.a != object) {
                                return;
                            }
                            if (((r)object).at && ((r)object).ab - ((r)object).cO >= ((r)object).cP) {
                                ((r)object).at = false;
                            }
                            if (((r)object).au) {
                                --((r)object).cQ;
                                if (((r)object).cQ <= 0) {
                                    ((r)object).au = false;
                                }
                            }
                            if (((r)object).aZ) {
                                ++((r)object).ba;
                                if (((r)object).ba > 6) {
                                    if (((r)object).D == 10 || ((r)object).D == 14) {
                                        ((r)object).aY = 1;
                                    } else if (((r)object).D == 11) {
                                        ((r)object).u();
                                    }
                                    ((r)object).aZ = false;
                                }
                                return;
                            }
                            if (((r)object).J && ((r)object).ab - ((r)object).aT >= 200L) {
                                ((r)object).k.b();
                                ((r)object).aT = ((r)object).ab;
                            }
                            if (((r)object).br != -1) {
                                ((r)object).c((int)((r)object).br);
                                ((r)object).br = (byte)-1;
                                return;
                            }
                            if (((r)object).aM) {
                                aa.c();
                                ((r)object).aY = 1;
                                ((r)object).V = (byte)(((r)object).V | 0x10);
                                ((r)object).f((byte)14);
                                ((r)object).aM = false;
                            }
                            if (((r)object).R) {
                                aa.c();
                                ((r)object).aY = 0;
                                ((r)object).f((byte)10);
                                ((r)object).R = false;
                                return;
                            }
                            if (((r)object).S) {
                                aa.c();
                                ((r)object).aZ = true;
                                ((r)object).ba = 0;
                                ((r)object).f((byte)11);
                                ((r)object).S = false;
                                return;
                            }
                            if (q.b() && !aa.b) {
                                q.a();
                            } else {
                                aa.b();
                            }
                            ((r)object).ai = (byte)-1;
                            ((r)object).as = false;
                            ((r)object).D();
                            if (((r)object).x) {
                                int n7;
                                if (c.a(((r)object).s.r, 10) != 0) {
                                    byte by = 4;
                                    if (s.a(((r)object).s, 0)) {
                                        by = 2;
                                    }
                                    ((r)object).z = ((r)object).a(((r)object).w, -1, -1, by, ((r)object).s.r);
                                    int n8 = -1;
                                    int n9 = ((r)object).z.length;
                                    for (int i5 = 0; i5 < n9; ++i5) {
                                        if (((r)object).z[i5] != ((r)object).w) continue;
                                        n8 = i5;
                                        break;
                                    }
                                    if (n8 > 0) {
                                        c c2 = ((r)object).z[0];
                                        ((r)object).z[0] = ((r)object).w;
                                        ((r)object).z[n8] = c2;
                                    }
                                    ((r)object).bA = true;
                                    n9 = ((r)object).z.length;
                                    for (n7 = 0; n7 < n9; ++n7) {
                                        ((r)object).z[n7].r = null;
                                        ((r)object).e(((r)object).s, ((r)object).z[n7]);
                                    }
                                    for (n7 = 0; n7 < ((r)object).z.length; ++n7) {
                                        if (((r)object).z[n7].i > 0) continue;
                                        ((r)object).bB = true;
                                    }
                                    ((r)object).s.r.a(1, false);
                                    c.b(((r)object).s, ((r)object).s.k - ((r)object).s.r.a.h);
                                    ((r)object).y();
                                } else {
                                    c c3 = ((r)object).s;
                                    c c4 = ((r)object).w;
                                    ((r)object).d(((r)object).s, ((r)object).w);
                                    if (s.a(c3, 2) && ((r)object).s.i > 0 && ((r)object).w.i > 0) {
                                        for (n7 = 0; n7 < c3.t.size(); ++n7) {
                                            ab ab2 = (ab)c3.t.elementAt(n7);
                                            if (!c.a(c3, ab2, (byte)3) || ab2 == c3.r) continue;
                                            c3.r = ab2;
                                            ((r)object).d(c3, c4);
                                            break;
                                        }
                                    }
                                }
                                object = new q();
                                new q().c = (byte)-99;
                                x x2 = new x(6);
                                new x(6).t = ((r)object).s;
                                x2.n = ((r)object).w;
                                ((q)object).b = x2;
                                q.e.addElement(object);
                                ((r)object).k.a(((r)object).bZ[0]);
                                ((r)object).x = false;
                            } else if (((r)object).aE != null) {
                                if (((r)object).ar) {
                                    ((r)object).p = null;
                                    if (!((r)object).aE.r) {
                                        ((r)object).aw = ((r)object).a((byte)0, ((r)object).d(((r)object).o), ((r)object).bV, ((r)object).o.D, (i)object);
                                        ((r)object).aE = null;
                                    }
                                }
                            } else if (((r)object).D == 8) {
                                if (((r)object).bc == 0) {
                                    if (q.e.size() == 0 && ((r)object).I) {
                                        m m2;
                                        ((r)object).F();
                                        Object var2_24 = null;
                                        if (((r)object).F == 2) {
                                            l.f();
                                            l.b(3, 0);
                                            m2 = new m(30, i.b(51));
                                            i.L.a(m2);
                                        } else if (((r)object).F == 0) {
                                            l.f();
                                            l.b(((r)object).j(), 0);
                                            m2 = new m(30, i.b(50));
                                            i.L.a(m2);
                                        }
                                        ((r)object).bc = 1;
                                    }
                                } else if (((r)object).bc == 1) {
                                    ((r)object).G();
                                    ((r)object).bc = (byte)2;
                                } else if (((r)object).bc == 2 && ap.size() <= 0) {
                                    ((r)object).D = 0;
                                    if (((r)object).aR[((r)object).F] == 1) {
                                        ((r)object).b();
                                    }
                                    ((r)object).bc = 0;
                                }
                            } else if (((r)object).D == 10 || ((r)object).D == 14) {
                                object = object;
                                if (((r)object).aY == 0) {
                                    ((r)object).aZ = true;
                                    ((r)object).ba = 0;
                                } else if (((r)object).aY == 1) {
                                    ((r)object).t();
                                    ++((r)object).aY;
                                } else if (((r)object).aY == 2) {
                                    ++((r)object).aY;
                                } else {
                                    ((r)object).T = false;
                                    ((r)object).aW = true;
                                    i.L.h();
                                    super.a(true);
                                    super.r();
                                    ((r)object).aW = false;
                                }
                            } else if (!((r)object).R) {
                                if (((r)object).D == 2) {
                                    if (((r)object).o.C != 1 && ((r)object).ar) {
                                        c c5 = ((r)object).o;
                                        object = object;
                                        ((r)object).p = null;
                                        super.a(((r)object).aj, 0);
                                        ((r)object).K = false;
                                        if (((r)object).aR[((r)object).F] == 1) {
                                            ((r)object).cu = 1;
                                            ((r)object).J = true;
                                            ((r)object).k.a(((r)object).bZ[0]);
                                            ((r)object).D = (byte)3;
                                            ((r)object).aw = super.a((byte)0, super.d(c5), ((r)object).bV, c5.D, (i)object);
                                            ((r)object).b();
                                        } else if (((r)object).aR[((r)object).F] == 0) {
                                            ((r)object).cx = (byte)4;
                                            ((r)object).D = 0;
                                        }
                                    }
                                } else if (((r)object).aR[((r)object).F] == 0) {
                                    try {
                                        ((r)object).E();
                                    }
                                    catch (Exception exception) {}
                                } else if (((r)object).z()) {
                                    if (((r)object).D != 0 && i.L.m && i.L.f(1024)) {
                                        i.L.c(16);
                                        i.L.g(1024);
                                    }
                                    if (((r)object).D == 20) {
                                        ((r)object).s();
                                    } else if (((r)object).D == 22) {
                                        if (i.L.d(16)) {
                                            ((r)object).a(((r)object).o, ((r)object).z[((r)object).y]);
                                            ((r)object).K = false;
                                            ((r)object).aw = null;
                                            ((r)object).k();
                                        }
                                    } else if (((r)object).D == 6 || ((r)object).D == 7 || ((r)object).D == 9) {
                                        if (i.L.d(4) || i.L.d(1)) {
                                            --((r)object).y;
                                            if (((r)object).y < 0) {
                                                ((r)object).y = ((r)object).z.length - 1;
                                            }
                                            ((r)object).aL = true;
                                        } else if (i.L.d(8) || i.L.d(2)) {
                                            ++((r)object).y;
                                            if (((r)object).y >= ((r)object).z.length) {
                                                ((r)object).y = 0;
                                            }
                                            ((r)object).aL = true;
                                        }
                                        ((r)object).c(((r)object).z[((r)object).y].l, ((r)object).z[((r)object).y].m);
                                        if (((r)object).aL) {
                                            ((r)object).r = ((r)object).d(((r)object).Z, ((r)object).aa);
                                        }
                                        if (i.L.d(16)) {
                                            if (((r)object).D == 7 || ((r)object).D == 9) {
                                                if (((r)object).D == 7 && ((r)object).bd != null) {
                                                    c.b(((r)object).o, ((r)object).o.k - ((r)object).bd.e);
                                                    object = new q();
                                                    new q().c = (byte)-99;
                                                    x x3 = new x(7);
                                                    new x(7).d = ((r)object).o;
                                                    x3.e = ((r)object).z[((r)object).y];
                                                    x3.c = ((r)object).bd;
                                                    ((q)object).b = x3;
                                                    q.e.addElement(object);
                                                }
                                                ((r)object).D = 0;
                                                ((r)object).b();
                                                ((r)object).k.a(((r)object).bZ[0]);
                                                ((r)object).aw = null;
                                                ((r)object).k();
                                            } else if (((r)object).z[((r)object).y].C == 4) {
                                                ((r)object).a(((r)object).o, ((r)object).z[((r)object).y]);
                                                ((r)object).K = false;
                                                ((r)object).aw = null;
                                                ((r)object).k();
                                            } else if (c.a(((r)object).o.r, 10) != 0) {
                                                ((r)object).D = (byte)22;
                                                super.a(((r)object).aj, 0);
                                                ((r)object).o.a(((r)object).aj, (int)((r)object).z[((r)object).y].l, (int)((r)object).z[((r)object).y].m, -1, -1, ((r)object).o.r);
                                            } else {
                                                r.c(((r)object).z[((r)object).y], ((r)object).o);
                                                new ad(((r)object).o, ((r)object).z[((r)object).y], (i)object);
                                            }
                                        }
                                        ((r)object).aL = false;
                                    } else {
                                        if (((r)object).k.h % 24 == 0 && ((r)object).k.i % 24 == 0) {
                                            if (i.L.d(4) || i.L.e(4)) {
                                                if (((r)object).Z > 0) {
                                                    --((r)object).Z;
                                                }
                                                ((r)object).aL = true;
                                            } else if (i.L.d(8) || i.L.e(8)) {
                                                if (((r)object).Z < ((r)object).ag - 1) {
                                                    ++((r)object).Z;
                                                }
                                                ((r)object).aL = true;
                                            }
                                            if (i.L.d(1) || i.L.e(1)) {
                                                if (((r)object).aa > 0) {
                                                    --((r)object).aa;
                                                }
                                                ((r)object).aL = true;
                                            } else if (i.L.d(2) || i.L.e(2)) {
                                                if (((r)object).aa < ((r)object).af - 1) {
                                                    ++((r)object).aa;
                                                }
                                                ((r)object).aL = true;
                                            }
                                            if (((r)object).aL && ((r)object).D != 1) {
                                                ((r)object).r = ((r)object).d(((r)object).Z, ((r)object).aa);
                                            }
                                            ((r)object).aL = false;
                                        }
                                        if ((((r)object).D == 0 || ((r)object).D == 1) && i.L.d(524288)) {
                                            object = ((r)object).d(((r)object).Z, ((r)object).aa);
                                            if (object != null) {
                                                new ac((c)object, r.d(((c)object).a()), (i)object);
                                            }
                                            i.L.g(524288);
                                        }
                                        if (((r)object).D == 23) {
                                            if (i.L.d(16)) {
                                                ((r)object).be.b = (byte)(((r)object).be.b - 1);
                                                if (((r)object).be.b <= 0) {
                                                    ((r)object).o.a(((r)object).be, false, false);
                                                }
                                                ((r)object).b(400, false);
                                                x.a(((r)object).Z, ((r)object).aa, 0, 1, -c.b(((r)object).be, 2) * 10);
                                                ((r)object).o.f();
                                                ((r)object).i();
                                                ((r)object).D = 0;
                                                ((r)object).b();
                                                ((r)object).aw = null;
                                                ((r)object).k();
                                                i.L.j();
                                            }
                                        } else if (((r)object).D == 1) {
                                            if (i.L.d(16) && ((r)object).o != null) {
                                                object = ((r)object).d(((r)object).Z, ((r)object).aa);
                                                if (((r)object).aR[((r)object).o.A] != 1) {
                                                    i.L.c(2048);
                                                } else if (((r)object).aj[((r)object).aa][((r)object).Z] > 0 && (object == null || object == ((r)object).o)) {
                                                    ((r)object).aN = ((r)object).o.l;
                                                    ((r)object).aO = ((r)object).o.m;
                                                    Vector vector = ((r)object).o.a(((r)object).Z, ((r)object).aa, true);
                                                    q.a(((r)object).o, vector, (byte)0);
                                                    ((r)object).o.K = true;
                                                    if (((r)object).o.n == ((r)object).aN && ((r)object).o.o == ((r)object).aO) {
                                                        ((r)object).o.K = false;
                                                    }
                                                    int n10 = vector.size();
                                                    c.b(((r)object).o, ((r)object).o.k - n10);
                                                    ((r)object).J = false;
                                                    ((r)object).K = false;
                                                    ((r)object).aw = null;
                                                    ((r)object).k();
                                                    super.f((byte)2);
                                                }
                                                i.L.g(16);
                                            }
                                        } else if (((r)object).D == 0) {
                                            if (i.L.d(262144)) {
                                                c c6;
                                                int n11;
                                                int n12;
                                                object = new Vector();
                                                for (n12 = 0; n12 < ((r)object).m.size(); ++n12) {
                                                    c c7 = (c)((r)object).m.elementAt(n12);
                                                    if (c7 == null || c7.C != 0 || c7.d((byte)1) || c7.A != 0) continue;
                                                    ((Vector)object).addElement(c7);
                                                }
                                                n12 = 0;
                                                int n13 = ((Vector)object).size();
                                                for (n11 = 0; n11 < n13; ++n11) {
                                                    c6 = (c)((Vector)object).elementAt(n11);
                                                    if (((r)object).r == null || ((r)object).r.A != 0 || c6.q.c != ((r)object).r.q.c) continue;
                                                    n12 = n11;
                                                    break;
                                                }
                                                for (n11 = 0; n11 < n13; ++n11) {
                                                    ++n12;
                                                    c6 = (c)((Vector)object).elementAt(n12 %= n13);
                                                    if (c6 == null) continue;
                                                    ((r)object).b((int)c6.l, c6.m);
                                                    break;
                                                }
                                            } else if (i.L.d(16)) {
                                                ((r)object).o = ((r)object).d(((r)object).Z, ((r)object).aa);
                                                if (((r)object).o != null) {
                                                    if (((r)object).o.C == 0) {
                                                        super.b(((r)object).o);
                                                    }
                                                    i.L.j();
                                                } else {
                                                    i.L.j();
                                                    i.L.c(1024);
                                                }
                                            } else if (i.L.m && i.L.d(1024)) {
                                                a a2;
                                                ((r)object).o = null;
                                                Object object2 = null;
                                                String[] stringArray = ((r)object).bU;
                                                object2 = object;
                                                object = object;
                                                if (stringArray == null || stringArray.length == 0) {
                                                    a2 = null;
                                                } else {
                                                    a a3 = new a(11, 12, 3);
                                                    new a(11, 12, 3).D = 2;
                                                    if (((i)object).N <= 128) {
                                                        a3.a(stringArray, ((r)object).aG, ((i)object).P, -1, ((i)object).N - 14, 3, 0, null, l.j + 2);
                                                    } else {
                                                        a3.a(stringArray, ((r)object).aG, ((r)object).aH, -1, ((r)object).B - 14, 3, 0, null, l.j + 2);
                                                    }
                                                    a3.k = true;
                                                    a3.g = 0;
                                                    a3.h = 1848415;
                                                    a3.a((i)object2);
                                                    object = a3;
                                                    r.a((a)object, true);
                                                    i.L.a(a3);
                                                    a2 = a3;
                                                }
                                                ((r)object).aw = a2;
                                                i.L.j();
                                            }
                                        }
                                    }
                                }
                            }
                            if (((r)object).D != 20) {
                                int n14 = ((r)object).m.size();
                                for (int i6 = 0; i6 < n14; ++i6) {
                                    ((c)((r)object).m.elementAt(i6)).d();
                                }
                            }
                            int n15 = ((r)object).Z * 24;
                            int n16 = ((r)object).aa * 24;
                            int n17 = ((r)object).k.h;
                            int n18 = ((r)object).k.i;
                            if (n15 > n17) {
                                n17 += 12;
                            } else if (n15 < n17) {
                                n17 -= 12;
                            }
                            if (n16 > n18) {
                                n18 += 12;
                            } else if (n16 < n18) {
                                n18 -= 12;
                            }
                            if (((r)object).D != 20) {
                                ((r)object).k.a(n17, n18);
                            }
                            r r8 = object;
                            if (r8.p == null) {
                                r8.h(r8.k.h + 12, r8.k.i + 12);
                            } else {
                                r8.h(r8.p.D.h + 12, r8.p.D.i + 12);
                            }
                            if (!i.L.n || !i.L.f(2048)) break block208;
                            if (((r)object).D != 1) break block209;
                            ((r)object).D = 0;
                            ((r)object).a(((r)object).aj, 0);
                            ((r)object).k.a(((r)object).bZ[0]);
                            if (((r)object).o.A == 0) {
                                ((r)object).c(((r)object).o.l, ((r)object).o.m);
                            } else {
                                ((r)object).r = null;
                            }
                            ((r)object).o = null;
                            break block210;
                        }
                        if (((r)object).D != 22) break block211;
                        ((r)object).D = (byte)6;
                        ((r)object).a(((r)object).aj, 0);
                        ((r)object).o.a(((r)object).aj, (int)((r)object).o.l, (int)((r)object).o.m, -1, -1, null);
                        break block212;
                    }
                    if (((r)object).D != 6 && ((r)object).D != 7 && ((r)object).D != 23 && ((r)object).D != 9) break block212;
                    ((r)object).D = ((r)object).aI;
                    super.a(((r)object).aj, 0);
                    ((r)object).k.a(((r)object).bZ[0]);
                    ((r)object).c(((r)object).o.l, ((r)object).o.m);
                    if (((r)object).bF != null && ((r)object).bH != null) {
                        i.L.a(((r)object).bF);
                    } else {
                        i.L.a(((r)object).aw);
                    }
                }
                ((r)object).K = false;
            }
            i.L.g(2048);
            ((r)object).b();
        }
        for (n2 = ap.size() - 1; n2 >= 0; --n2) {
            Object object = ap.elementAt(n2);
            if (object instanceof o) {
                object = (o)object;
                ((o)object).c();
                if (((o)object).r) continue;
                ap.removeElement(object);
                continue;
            }
            object = (z)object;
            ((z)object).c();
            if (((o)object).r) continue;
            ap.removeElement(object);
        }
        int n19 = aq.size();
        for (n2 = 0; n2 < n19; ++n2) {
            ap.addElement(aq.elementAt(n2));
        }
        aq.removeAllElements();
    }

    private void t() {
        z.f();
        for (int i2 = this.m.size() - 1; i2 >= 0; --i2) {
            c c2 = (c)this.m.elementAt(i2);
            if (c2.A == 2) {
                c2.e();
                continue;
            }
            if (c2.q.b == 1) {
                c2.e();
                continue;
            }
            if (c2.q.b == 2 && c2.i <= 0) {
                c2.e();
                continue;
            }
            c.b(c2);
            if (c2.A == 1) {
                c2.e();
            }
            if (c2.A != 0) continue;
            c2.e((byte)1);
        }
    }

    private void u() {
        l.f();
        i.L.l();
        this.aW = true;
        i.L.h();
        this.q();
        this.bg = null;
        this.I();
        n.b();
        z.f();
        this.v();
        this.C = (byte)4;
        this.b();
        this.B = this.N;
        this.aH = this.B >> 1;
        this.I = true;
        this.R = false;
        this.S = false;
        this.aM = false;
        this.aW = false;
        l.b(0, 0);
    }

    private void v() {
        System.gc();
        if (this.aA == null) {
            this.aA = v.a("splash");
        }
    }

    public final void f() {
        if (!p.a(this.aJ)) {
            this.aP = (byte)(this.aP + 1);
        } else {
            this.aQ = (byte)(this.aQ | 1 << this.aJ - 50);
        }
        this.w();
        l.b(6, 1);
        i.L.a(this.a(null, i.b(45), this.B, 3700));
        this.R = true;
    }

    public final void g() {
        this.aM = true;
        this.w();
    }

    public final void h() {
        this.w();
        l.f();
        l.b(7, 1);
        i.L.a(this.a(null, i.b(46), this.B, 2000));
        this.S = true;
    }

    private void w() {
        this.F = 0;
        this.I = false;
        this.J = false;
    }

    private void a(byte by, int n2, int n3, byte by2, byte by3) {
        this.a(this.aj, 0);
        this.aI = this.D;
        this.D = by2;
        this.aL = true;
        this.z = by == 2 || by == 3 || by3 == 1 ? this.a(this.o, n2, n3, by, null) : this.o.a((int)this.o.l, (int)this.o.m, by);
        this.y = 0;
        this.K = true;
        if (by == 2 || by == 3 || by3 == 1) {
            if (n3 != 99) {
                this.o.a(this.aj, (int)this.o.l, (int)this.o.m, n2, n3, null);
            }
        } else {
            this.o.a(this.aj, (int)this.o.l, (int)this.o.m, -1, -1, null);
        }
        this.k.a(this.bZ[1]);
        this.c(this.z[this.y].l, this.z[this.y].m);
        i.L.a(this);
    }

    public final void i() {
        this.y = 0;
        this.o = null;
        this.z = new c[0];
        this.a(this.aj, 0);
        this.K = false;
    }

    private void x() {
        this.bc = 0;
        this.f((byte)8);
    }

    public final void a(c object, c c2) {
        if (c2.C == 4) {
            object = new q();
            new q().c = (byte)-99;
            ((q)object).b = q.a(c2.l, c2.m);
            q.e.addElement(object);
            this.o.f();
            this.D = 0;
            this.b();
            this.i();
            this.k.a(this.bZ[0]);
            if (this.aR[this.F] == 0) {
                this.aV = this.ab;
                this.cx = (byte)6;
                return;
            }
            return;
        }
        this.s = object;
        this.w = c2;
        this.r = null;
        this.x = true;
    }

    private static void a(c c2) {
        c2.f((byte)4);
        c2.f((byte)6);
    }

    private final void y() {
        q q2 = new q();
        new q().c = (byte)-99;
        q2.b = this.bz;
        q.e.addElement(q2);
        this.bz = null;
    }

    public final void b(c c2, c c3) {
        r.a(c2);
        r.a(c3);
        c c4 = c3;
        c c5 = c2;
        r r2 = this;
        if (c5.i <= 0) {
            r2.aD = c5;
        }
        if (c4.i <= 0) {
            r2.aD = c4;
        }
        if (r2.aD != null && r2.aD.A == 2 && (c5 = r2.aD == c5 ? c4 : c5) != null && r2.aD.s != null) {
            r2.a(c5, r2.aD.s);
            r2.aD.s = null;
        }
        if (this.bA) {
            if (this.s.A != 2) {
                this.a(this.s, this.w, this.bB, true, false);
            }
        } else {
            boolean bl;
            boolean bl2 = true;
            if (this.aD != null && this.aD.A != 2) {
                bl2 = false;
            }
            if (c2.A == 2 && c3.A == 2) {
                bl2 = false;
            }
            boolean bl3 = bl = this.aD != null && this.aD.A == 2;
            if (bl2) {
                c c6 = c2;
                c4 = c3;
                if (c2.A == 2) {
                    c6 = c3;
                    c4 = c2;
                }
                this.a(c6, c4, bl, c.G, false);
            }
            this.aD = null;
        }
        this.i();
        this.k.a(this.bZ[0]);
        this.f((byte)0);
        if (this.F == c2.A) {
            c2.f();
        } else if (this.F == c3.A) {
            c3.f();
        }
        c2.I = true;
        c3.I = true;
        this.w = null;
        this.s = null;
        this.aD = null;
        c.G = false;
        this.bA = false;
        this.bB = false;
    }

    public static int a(c c2, int n2) {
        int n3 = 0;
        if (c2 != null) {
            for (int i2 = 0; i2 <= n2; ++i2) {
                n3 += 100 + i2 * 25;
            }
        }
        return n3;
    }

    public final void a(c c2, c c3, boolean bl, boolean bl2, boolean bl3) {
        if (c2.p == 19) {
            return;
        }
        int n2 = 0;
        if (i3.bA && i3.z != null && i3.z.length > 0) {
            for (int i2 = 0; i2 < i3.z.length; ++i2) {
                if (i3.z[i2] == null) continue;
                n2 += c2.a(i3.z[i2], i3.z[i2].i <= 0, bl2, bl3);
            }
        } else {
            n2 = c2.a(c3, bl, bl2, bl3);
        }
        q q2 = new q();
        o o2 = o.a("\u7ecf\u9a8c+" + n2, 0, 0, (byte)-1);
        o2.a(c2.D.h + 12, c2.D.i - 6);
        q2.c = (byte)-99;
        x x2 = new x(2);
        new x(2).k = c2;
        x2.m = o2;
        q2.b = x2;
        q.e.addElement(q2);
        int n3 = 0;
        byte by = c2.p;
        boolean bl4 = false;
        while (c2.y + n2 >= r.a(c2, (int)c2.p)) {
            ++n3;
            c2.p = (byte)(c2.p + 1);
            c2.x = (short)(c2.x + 5);
            bl3 = c2.a(true);
            if (bl3) {
                bl4 = true;
            }
            if (c2.p != 19) continue;
        }
        c2.y = (short)(c2.y + n2);
        if (n3 > 0) {
            String string = "\u7b49\u7ea7" + (by + 1) + " -- " + "\u7b49\u7ea7" + (c2.p + 1);
            if (bl4) {
                string = string + "\n" + i.a("(\u83b7\u5f97\u65b0\u6280\u80fd)", 0xFFFF00);
            }
            a a2 = i3.a(i.b(41), string, i3.B, 1500);
            i3.a(i.b(41), string, i3.B, 1500).g = 0xFFFF00;
            q q3 = new q();
            new q().c = (byte)-99;
            x x3 = new x(2);
            new x(2).k = c2;
            x3.l = a2;
            q3.b = x3;
            q.e.addElement(q3);
            i i3 = new b(c2, r.d(c2.a()), i3);
            q3 = new q();
            new q().c = (byte)-99;
            x3 = new x(2);
            new x(2).k = c2;
            x3.l = i3;
            q3.b = x3;
            q.e.addElement(q3);
        }
    }

    private static final void c(c c2, c c3) {
        if (c2 == null) {
            return;
        }
        c2.r = null;
        int n2 = 0;
        for (int i2 = 0; i2 < c2.t.size(); ++i2) {
            int n3;
            ab ab2 = (ab)c2.t.elementAt(i2);
            if (!ab2.a.a()) continue;
            int n4 = 0;
            if (ab2.b() == 9) {
                if (c2.k < ab2.a.h) continue;
                n4 = 10;
                n3 = c.a(c3, c3.r, c2);
                if (n3 > 45 + c2.i / 30) {
                    n3 = c.a(c3, c3.r, c2, false) * c.a(ab2, 2);
                    int n5 = l.a(100);
                    if (n3 > c2.i) {
                        if (n5 < 80) {
                            c2.r = ab2;
                            return;
                        }
                    } else if (n5 < 20) {
                        c2.r = ab2;
                        return;
                    }
                }
            } else {
                if (!c.a(c2, ab2, (byte)3)) continue;
                boolean bl = c2.a(ab2, c3, c3.l, c3.m);
                n3 = bl ? 1 : 0;
                if (!bl) continue;
                n4 = c.a(ab2, 2) * (c.a(ab2, 0) * c.a(ab2, 1) / 100);
            }
            if (n4 <= n2) continue;
            n2 = n4;
            c2.r = ab2;
        }
    }

    private void d(c c2, c c3) {
        int n2;
        int n3;
        int n4;
        this.bA = false;
        c2.I = true;
        c3.I = true;
        c2.H = 0;
        c3.H = 0;
        boolean bl = c3.a(c3.r, c2, c2.l, c2.m);
        boolean bl2 = false;
        if (s.a(c3, 3) && bl && !s.a(c2, 3)) {
            bl2 = true;
        } else if ((s.a(c2, 8) || s.a(c2, 9)) && bl) {
            bl2 = true;
        }
        if (bl2) {
            c c4 = this.s;
            this.s = this.w;
            this.w = c4;
            c2 = this.s;
            c3 = this.w;
        }
        int n5 = 1;
        int n6 = 1;
        if (s.a(c2, 1)) {
            n5 = 2;
        }
        if (s.a(c3, 1)) {
            n6 = 2;
        }
        for (n4 = 0; !(n4 >= n5 || c2.r.a() && c2.r.e <= 0); ++n4) {
            n3 = c.a(c2.r, 2);
            n3 += s.a(c2, c2.r, (byte)30);
            for (n2 = 0; n2 < n3; ++n2) {
                this.e(c2, c3);
                if (c3.i <= 0) break;
            }
            c2.r.a(1, false);
            c.b(c2, c2.k - c2.r.a.h);
            if (c3.r != null && c3.r.b() == 9) {
                c.b(c3, c3.k - c3.r.a.h);
            }
            this.y();
            if (c3.i > 0) continue;
            return;
        }
        if (bl && c3.I) {
            for (n4 = 0; !(n4 >= n6 || c3.r.a() && c3.r.e <= 0); ++n4) {
                n3 = c.a(c3.r, 2);
                n3 += s.a(c3, c3.r, (byte)30);
                for (n2 = 0; n2 < n3; ++n2) {
                    this.e(c3, c2);
                    if (c2.i <= 0) break;
                }
                c3.r.a(1, false);
                c.b(c3, c3.k - c3.r.a.h);
                this.y();
                if (c2.i > 0) continue;
                return;
            }
        }
    }

    private int e(c c2, c c3) {
        byte by;
        int n2;
        boolean bl;
        if (c2.r == null) {
            return 0;
        }
        boolean bl2 = bl = l.b(100) < c.a(c2, c2.r, c3);
        if (c.a(c2.r, 10) == 7 && c3.q.b == 5) {
            bl = false;
        }
        boolean bl3 = false;
        if (bl) {
            n2 = c.a(c2, c2.r);
            if (c2.A == 2 && n2 <= 10) {
                n2 = 0;
            }
            bl3 = l.b(100) < n2;
        }
        n2 = 0;
        if (bl) {
            if (s.a(c2, 10)) {
                c3.I = false;
            }
            if (s.a(c2, 11) && c3.q.b != 5) {
                for (by = 0; by < 80; ++by) {
                    g g2 = g.b(by);
                    if (g2 == null || !g2.a(13)) continue;
                    c.a(c3, g2.b);
                    break;
                }
            }
            if (c2.A != 2) {
                c.G = true;
            }
            n2 = c.a(c2, c2.r, c3, bl3);
            if (this.bA) {
                if (c2.r.b() == 3) {
                    if (c3 != this.w) {
                        n2 /= 2;
                    }
                } else if (c2.r.b() == 4 && c3 != this.w) {
                    n2 /= 3;
                }
            } else if (s.a(c2, 8)) {
                n2 = n2 * 15 / 10;
            } else if (s.a(c2, 9)) {
                n2 <<= 1;
            }
            if (n2 > c3.i) {
                n2 = c3.i;
            }
            c2.H = (short)(c2.H + n2);
            c3.i = (short)(c3.i - n2);
            if (c3.i <= 0) {
                c3.i = 0;
            }
        }
        by = 0;
        by = c3.i <= 0 ? (byte)2 : (bl ? (byte)0 : 1);
        if (this.bz == null) {
            this.bz = new x(3);
            this.bz.v = c2.r.b();
        }
        this.bz.t = c2;
        this.bz.u = c2.r;
        this.bz.a(c3, by, -n2, (byte)0, bl3);
        if (this.bA) {
            this.bz.w = true;
        }
        return n2;
    }

    private boolean z() {
        return q.e.size() == 0 && this.I && i.L.a == this;
    }

    /*
     * WARNING - void declaration
     */
    private void a(int n2, boolean bl, boolean bl2, boolean bl3) {
        void var4_7;
        l.f();
        ap = new Vector();
        this.J = true;
        this.bb = false;
        this.aZ = false;
        this.aC = null;
        this.n = null;
        this.cs[2] = 0;
        this.cs[1] = 0;
        this.G = 1;
        this.F = 0;
        this.b(bl);
        this.cM = null;
        this.cD = null;
        this.cE = null;
        this.cB = null;
        this.cC = null;
        this.cG = null;
        this.cw = null;
        this.ad = null;
        this.aj = null;
        this.bE = null;
        this.aL = true;
        this.bD = null;
        if (n2 != 99) {
            this.bp = this.ah;
            this.bD = r.a((int)this.ah, false, (int)this.V);
        }
        this.av = null;
        if (var4_7 == false) {
            this.e(n2);
            this.f(10);
            if (bl2) {
                int dataInputStream = n2;
                r r2 = this;
                try {
                    DataInputStream dataInputStream2 = new DataInputStream(l.c("p" + dataInputStream));
                    r2.a(dataInputStream2);
                    if (p.a(r2.aJ)) {
                        r2.C();
                    }
                    dataInputStream2.close();
                }
                catch (Exception exception) {}
            }
            this.f(20);
            aa.c();
            aa.a(n2);
            this.f(30);
        }
        this.R = false;
        this.S = false;
        this.aM = false;
        this.T = false;
    }

    private void e(byte by) {
        if (by == -1) {
            return;
        }
        this.bn[by & 0xFF] = true;
    }

    private void A() {
        this.aA = null;
        this.q();
        System.gc();
        this.B = this.N - aF;
        this.aH = this.B >> 1;
        l.f();
        this.C = (byte)11;
        this.D = 0;
        this.f(0);
    }

    private void B() {
        int n2;
        this.bg = null;
        System.gc();
        bC = new byte[255][];
        try {
            int n3;
            InputStream inputStream = "".getClass().getResourceAsStream("/m.p");
            DataInputStream dataInputStream = new DataInputStream(inputStream);
            n2 = dataInputStream.readShort();
            int[] nArray = new int[n2];
            for (n3 = 0; n3 < n2; ++n3) {
                nArray[n3] = dataInputStream.readShort();
            }
            for (n3 = 0; n3 < n2; ++n3) {
                r.bC[n3] = new byte[nArray[n3]];
                dataInputStream.read(bC[n3]);
            }
        }
        catch (Exception exception) {
            bC = new byte[255][];
        }
        this.f(35);
        n2 = 0;
        try {
            this.bg = new v[255];
            for (int i2 = 0; i2 < 255; ++i2) {
                int n4 = i2;
                r r2 = this;
                if (!(n4 >= r2.bn.length ? false : r2.bn[n4])) continue;
                this.bg[i2] = i2 < 10 ? v.a("map_0" + i2, -2, bC[i2]) : v.a("map_" + i2, -2, bC[i2]);
                if (++n2 % 10 != 0) continue;
                this.f(n2 + 40);
            }
            bC = null;
            System.gc();
            this.f(92);
            n.c(2);
            this.f(100);
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public final int j() {
        if (this.aJ == 99) {
            return 5;
        }
        if (this.F == 2) {
            return 3;
        }
        if (this.aJ >= 80) {
            return 0;
        }
        return 2;
    }

    private void b(boolean bl) {
        if (bl) {
            this.m = new Vector();
            this.n = null;
            ab.f = new Vector();
            c.b = 5000;
        }
        this.z = null;
        this.p = null;
        this.o = null;
    }

    private int a(int n2, int n3, int n4) {
        if (this.ad[n2][n4][n3] == -1) {
            return -1;
        }
        return this.ad[n2][n4][n3] & 0xFF;
    }

    private void e(int n2) {
        try {
            int n3;
            int n4;
            int n5;
            DataInputStream dataInputStream = new DataInputStream(l.c("m" + n2));
            this.ad = null;
            this.aj = null;
            this.bE = null;
            this.ae = dataInputStream.readByte();
            this.ag = dataInputStream.readByte();
            this.af = dataInputStream.readByte();
            this.ad = new byte[this.ae][this.af][this.ag];
            this.aj = new byte[this.af][this.ag];
            this.bE = new byte[this.af][this.ag];
            this.bn = new boolean[af.d];
            int n6 = 0;
            byte[][] byArray = new byte[40][3];
            for (n5 = 0; n5 < this.ae; ++n5) {
                for (n4 = 0; n4 < this.af; ++n4) {
                    for (int i2 = 0; i2 < this.ag; ++i2) {
                        this.ad[n5][n4][i2] = dataInputStream.readByte();
                        if (n2 == -1) continue;
                        this.e(this.ad[n5][n4][i2]);
                        af af2 = af.a(this.ad[n5][n4][i2]);
                        if (af2 == null || af2.b == null || (n3 = af2.b[0]) == 0) continue;
                        this.e(af.a(i2, n4, (byte)1));
                        byArray[n6][0] = (byte)i2;
                        byArray[n6][1] = (byte)n4;
                        byArray[n6][2] = (byte)n5;
                        ++n6;
                    }
                }
            }
            if (n2 != -1) {
                this.bi = new Vector();
                this.bh = new byte[n6][];
                for (n5 = 0; n5 < n6; n5 = (int)((short)(n5 + 1))) {
                    this.bh[n5] = byArray[n5];
                }
                n5 = dataInputStream.read();
                if (n5 > 0) {
                    ct = new byte[n5][7];
                    block12: for (n4 = 0; n4 < n5; ++n4) {
                        boolean bl = false;
                        int n7 = 0;
                        r.ct[n4][0] = dataInputStream.readByte();
                        r.ct[n4][1] = dataInputStream.readByte();
                        r.ct[n4][2] = dataInputStream.readByte();
                        switch (ct[n4][0]) {
                            case 1: {
                                r.ct[n4][3] = dataInputStream.readByte();
                                continue block12;
                            }
                            case 4: {
                                n7 = dataInputStream.readInt();
                                bl = true;
                            }
                            case 2: {
                                n3 = dataInputStream.readInt();
                                if (bl) {
                                    n3 = l.a(n7, n3);
                                }
                                r.ct[n4][3] = (byte)(n3 >>> 24);
                                r.ct[n4][4] = (byte)(n3 >> 16);
                                r.ct[n4][5] = (byte)(n3 >> 8);
                                r.ct[n4][6] = (byte)n3;
                                continue block12;
                            }
                            case 3: {
                                n2 = l.b(100);
                                n6 = -1;
                                byte by = dataInputStream.readByte();
                                byte[] byArray2 = new byte[by];
                                byte[] byArray3 = new byte[by];
                                for (n3 = 0; n3 < by; ++n3) {
                                    byArray2[n3] = dataInputStream.readByte();
                                    byArray3[n3] = dataInputStream.readByte();
                                    if (n2 >= 0 && n2 < byArray3[n3]) {
                                        n6 = byArray2[n3];
                                    }
                                    n2 -= byArray3[n3];
                                }
                                r.ct[n4][3] = n6;
                            }
                        }
                    }
                }
                this.bl = dataInputStream.readByte();
                this.bm = dataInputStream.readByte();
            }
            this.bj = this.ag * 24;
            this.bk = this.af * 24;
            dataInputStream.close();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    private void C() {
        int n2;
        int n3;
        if (((r)object).bl == -1 && ((r)object).bm == -1) {
            return;
        }
        Vector<c> vector = new Vector<c>();
        for (int i2 = 0; i2 < ((r)object).m.size(); ++i2) {
            c c2 = (c)((r)object).m.elementAt(i2);
            if (c2 == null || c2.q.b != 0) continue;
            vector.addElement(c2);
        }
        Vector<int[]> vector2 = new Vector<int[]>();
        for (n3 = ((r)object).bl; n3 < ((r)object).bl + 5; ++n3) {
            n2 = ((r)object).bm;
            while (n2 < ((r)object).bm + 5) {
                vector2.addElement(new int[]{n3, n2++});
            }
        }
        for (n3 = 0; n3 < vector.size(); ++n3) {
            if (vector2.size() <= 0) {
                return;
            }
            n2 = l.a(vector2.size() - 1);
            Object object = (int[])vector2.elementAt(n2);
            c c3 = (c)vector.elementAt(n3);
            c3.a((int)object[0], (int)object[1]);
            c3.f((byte)1);
            vector2.removeElementAt(n2);
        }
    }

    private void a(DataInputStream dataInputStream) {
        byte[][] byArray = new byte[this.af][this.ag];
        int n2 = dataInputStream.readByte();
        block0: for (int i2 = 0; i2 < n2; ++i2) {
            int n3;
            int n4;
            byte by;
            byte by2 = dataInputStream.readByte();
            byte by3 = dataInputStream.readByte();
            byte[] byArray2 = new byte[11];
            if (by2 == 0) {
                dataInputStream.read(byArray2);
            }
            by2 = dataInputStream.readByte();
            short s2 = dataInputStream.readShort();
            byte by4 = dataInputStream.readByte();
            byte by5 = dataInputStream.readByte();
            if (by5 > 0) {
                by5 = (byte)(by5 - 1);
            }
            byte by6 = dataInputStream.readByte();
            byte by7 = dataInputStream.readByte();
            byte by8 = dataInputStream.readByte();
            byte by9 = dataInputStream.readByte();
            byte[] byArray3 = new byte[2];
            dataInputStream.read(byArray3);
            if (by9 == 1) {
                by9 = l.a(1);
                for (by = 0; by < byArray3.length; ++by) {
                    if (by == by9) continue;
                    byArray3[by] = -1;
                }
            }
            by9 = dataInputStream.readByte();
            by = dataInputStream.readByte();
            int n5 = dataInputStream.readByte();
            int n6 = -1;
            int n7 = -1;
            if (n5 == 0) {
                n6 = dataInputStream.readByte();
                n7 = dataInputStream.readByte();
            } else {
                byte by10;
                byte by11;
                int n8 = 0;
                for (n4 = 0; n4 < n5; ++n4) {
                    n3 = dataInputStream.readByte();
                    by11 = dataInputStream.readByte();
                    by10 = dataInputStream.readByte();
                    byte by12 = dataInputStream.readByte();
                    while (n3 <= by10) {
                        for (byte by13 = by11; by13 <= by12; by13 = (byte)(by13 + 1)) {
                            if (byArray[by13][n3] == 1 || byArray[by13][n3] == 2) continue;
                            byArray[by13][n3] = 2;
                            ++n8;
                        }
                        n3 = (byte)(n3 + 1);
                    }
                }
                if (n8 != 0) {
                    n4 = l.b(n8);
                    n3 = 0;
                    for (by11 = 0; by11 < this.ag; by11 = (byte)(by11 + 1)) {
                        for (by10 = 0; by10 < this.af; by10 = (byte)(by10 + 1)) {
                            if (byArray[by10][by11] != 2) continue;
                            if (n3 == n4) {
                                n6 = by11;
                                n7 = by10;
                            }
                            ++n3;
                            byArray[by10][by11] = 0;
                        }
                    }
                }
            }
            if (n6 == -1 || n7 == -1) continue;
            byArray[n7][n6] = 1;
            c c2 = null;
            if (by6 != 2) {
                c2 = this.d(by2);
            }
            if (c2 != null) {
                c2.B = by7;
                c2.a(n6, n7);
                for (n4 = 0; n4 < c2.t.size(); ++n4) {
                    ab ab2;
                    ab ab3 = (ab)c2.t.elementAt(n4);
                    if (ab3 == null || !ab3.a.a(1) || (ab2 = ab.a((byte)(ab3.a.c + 1), (byte)-1)) == null) continue;
                    ab2.d = ab3.d;
                    ab2.c = ab3.c;
                    c2.b(ab2);
                    c2.s = ab2;
                    continue block0;
                }
                continue;
            }
            c c3 = c.a(by2, by3, by6, n6, n7);
            c.a(by2, by3, by6, n6, n7).p = by5;
            c3.j = s2;
            c3.d = byArray2;
            for (n3 = 0; n3 < byArray3.length; ++n3) {
                ab ab4;
                ab ab5 = ab.a(byArray3[n3], (byte)-1);
                if (ab5 == null) continue;
                ab5.d = by4;
                ab5.c = by4;
                c3.b(ab5);
                if (c3.s != null || !ab5.a.a(1) || (ab4 = ab.a((byte)(byArray3[n3] + 1), (byte)-1)) == null) continue;
                ab4.d = by4;
                ab4.c = by4;
                c3.b(ab4);
                c3.s = ab4;
            }
            c3.a(by9, (byte)-1);
            if (c3.A == 2) {
                c3.s = ab.a(by);
            }
            c3.B = by7;
            c3.c = by8;
            c3.a(false);
            c.a(c3);
        }
    }

    private void a(byte[][] byArray, int n2) {
        for (n2 = 0; n2 < this.af; ++n2) {
            for (int i2 = 0; i2 < this.ag; ++i2) {
                byArray[n2][i2] = 0;
            }
        }
    }

    private void b(c c2) {
        this.f((byte)1);
        this.aL = true;
        this.a(this.aj, 0);
        c2.a(this.aj);
        this.K = true;
        this.k.a(this.bZ[2]);
    }

    private final Vector c(c c2) {
        Vector<g> vector = new Vector<g>();
        if (c2 != null) {
            for (int i2 = 0; i2 < c2.u.size(); ++i2) {
                g g2 = (g)c2.u.elementAt(i2);
                if (g2.f == -1 || c2.k < g2.e || g2.n != 0 && (g2.p == 0 ? this.a(this.o, (int)g2.m, (int)g2.n, (byte)0, null).length <= 0 : this.a(this.o, (int)g2.m, (int)g2.n, (byte)2, null).length <= 0)) continue;
                boolean bl = false;
                for (int i3 = 0; i3 < c2.w.size(); ++i3) {
                    s s2 = (s)c2.w.elementAt(i3);
                    if (s2.a.n != 0 || s2.a.b != g2.b) continue;
                    bl = true;
                    break;
                }
                if (bl) continue;
                vector.addElement(g2);
            }
        }
        return vector;
    }

    private byte[] d(c c2) {
        int n2 = 0;
        byte[] byArray = new byte[((r)object).bV.length];
        if (((r)object).a(c2, (byte)0).size() > 0 && !s.a(c2, 15)) {
            ++n2;
            byArray[0] = 0;
        }
        if (((r)object).c(c2).size() > 0 && !s.a(c2, 14)) {
            byArray[n2++] = 1;
        }
        if (c2.k >= 2 && r.e(c2).size() > 0) {
            byArray[n2++] = 2;
        }
        byArray[n2++] = 3;
        if (r.a(c2, c2.t, (byte)3).size() > 0) {
            byArray[n2++] = 4;
        }
        byArray[n2++] = 5;
        Object object = new byte[n2];
        System.arraycopy(byArray, 0, object, 0, n2);
        return object;
    }

    private static Vector a(c c2, Vector vector, byte by) {
        Vector<ab> vector2 = new Vector<ab>();
        for (int i2 = 0; i2 < vector.size(); ++i2) {
            ab ab2 = (ab)vector.elementAt(i2);
            if (!c.a(c2, ab2, (byte)0)) continue;
            vector2.addElement(ab2);
        }
        return vector2;
    }

    private static Vector e(c c2) {
        Vector<ab> vector = new Vector<ab>();
        if (c2 != null) {
            for (int i2 = 0; i2 < c2.t.size(); ++i2) {
                ab ab2 = (ab)c2.t.elementAt(i2);
                if (!ab2.a() || ab2.e >= c.a(ab2, 6)) continue;
                vector.addElement(ab2);
            }
        }
        return vector;
    }

    private static Vector f(c c2, c c3) {
        Vector<Object> vector = new Vector<Object>();
        if (c2 != null && c3 != null) {
            for (int i2 = 0; i2 < c2.t.size(); ++i2) {
                ab ab2 = (ab)c2.t.elementAt(i2);
                if (!(ab2.b() == 9 ? c2.k >= ab2.a.h : c.a(c2, ab2, (byte)3) && c2.a(ab2, c3, c3.l, c3.m))) continue;
                vector.addElement(ab2);
            }
        }
        vector.addElement(new String("------"));
        return vector;
    }

    private Vector a(c c2, byte by) {
        Vector vector = new Vector();
        for (by = 0; by < c2.t.size(); by = (byte)(by + 1)) {
            int n2;
            ab ab2 = (ab)c2.t.elementAt(by);
            if (!c.a(c2, ab2, (byte)3) || (!s.a(c2, 6) ? c.a(ab2, 9) == 1 && !s.a(c2, 5) && c2.K : c2.K)) continue;
            int n3 = c.a(ab2, 4);
            if (c2.a(ab2, (int)c2.l, (int)c2.m, n3, n2 = c.a(ab2, 5), (byte)0).length <= 0) continue;
            vector.addElement(ab2);
        }
        return vector;
    }

    private c[] a(c c2, int n2, int n3, byte by, ab ab2) {
        Vector<c> vector = new Vector<c>();
        int n4 = this.m.size();
        for (int i2 = 0; i2 < n4; ++i2) {
            c c3 = (c)this.m.elementAt(i2);
            if (c3.d((byte)1) || (by != 4 ? by == 0 && this.E[c3.A] == this.E[c2.A] || by == 2 && this.E[c3.A] != this.E[c2.A] || by == 3 && c3.A != c2.A : c3 == this.s)) continue;
            int n5 = Math.abs(c3.l - c2.l) + Math.abs(c3.m - c2.m);
            if (ab2 != null) {
                int n6 = c.a(ab2, 10);
                if (n6 == 4) {
                    if (Math.abs(c3.l - c2.l) > 1 || Math.abs(c3.m - c2.m) > 1) {
                        continue;
                    }
                } else if (n6 == 6) {
                    if (Math.abs(c3.l - c2.l) > 2 || Math.abs(c3.m - c2.m) > 2) {
                        continue;
                    }
                } else if (n6 == 3) {
                    if (n5 < 0 || n5 > 1) {
                        continue;
                    }
                } else if (n6 == 5) {
                    if (n5 < 0 || n5 > 2) {
                        continue;
                    }
                } else if (n6 != 2 ? n6 == 1 && this.s != null && !r.a((int)c3.l, (int)c3.m, c2, this.s) : this.s != null && !r.b(c3.l, c3.m, c2, this.s)) continue;
                vector.addElement(c3);
                continue;
            }
            if (n5 < n2 || n5 > n3) continue;
            vector.addElement(c3);
        }
        Object[] objectArray = new c[vector.size()];
        vector.copyInto(objectArray);
        return objectArray;
    }

    public static boolean a(int n2, int n3, c c2, c c3) {
        if (n2 == c2.l && n3 == c2.m) {
            return true;
        }
        return c2.l < c3.l ? n2 == c2.l - 1 && Math.abs(n3 - c2.m) <= 1 : (c2.l > c3.l ? n2 == c2.l + 1 && Math.abs(n3 - c2.m) <= 1 : (c2.m < c3.m ? n3 == c2.m - 1 && Math.abs(n2 - c2.l) <= 1 : c2.m > c3.m && n3 == c2.m + 1 && Math.abs(n2 - c2.l) <= 1));
    }

    public static boolean b(int n2, int n3, c c2, c c3) {
        if (c2.l < c3.l) {
            if (n3 != c2.m) {
                return false;
            }
            if (n2 != c2.l && n2 != c2.l - 1 && n2 != c2.l - 2) {
                return false;
            }
        } else if (c2.l > c3.l) {
            if (n3 != c2.m) {
                return false;
            }
            if (n2 != c2.l && n2 != c2.l + 1 && n2 != c2.l + 2) {
                return false;
            }
        } else if (c2.m < c3.m) {
            if (n2 != c2.l) {
                return false;
            }
            if (n3 != c2.m && n3 != c2.m - 1 && n3 != c2.m - 2) {
                return false;
            }
        } else if (c2.m > c3.m) {
            if (n2 != c2.l) {
                return false;
            }
            if (n3 != c2.m && n3 != c2.m + 1 && n3 != c2.m + 2) {
                return false;
            }
        }
        return true;
    }

    private a a(byte by, byte[] byArray, String[] stringArray, z z2, i i2) {
        int n2;
        String[] stringArray2 = null;
        if (byArray != null) {
            stringArray2 = new String[byArray.length];
            for (n2 = 0; n2 < byArray.length; ++n2) {
                stringArray2[n2] = stringArray[byArray[n2]];
            }
        } else {
            stringArray2 = stringArray;
        }
        n2 = 0;
        int n3 = 20;
        int n4 = 11;
        if (z2.h + i3.X > i3.O) {
            n2 = i3.M;
            n3 = 24;
            n4 = 7;
        }
        a a2 = new a(11, 12, n4);
        int n5 = 0;
        n5 = l.j + 2;
        a2.D = 14;
        a2.g = 0;
        a2.h = 1848415;
        a2.k = true;
        a2.a(stringArray2, n2, 14, -1, i3.B - 14, n3, 0, null, n5);
        i i3 = a2;
        r.a((a)i3, true);
        a2.a(i2);
        i.L.a(a2);
        return a2;
    }

    public final void k() {
        this.bF = null;
        this.bG = null;
        this.bH = null;
    }

    private final void b(String string) {
        if (this.bG == null) {
            return;
        }
        int n2 = (l.j << 1) + (a.J << 1) + 2;
        if (n2 < aF) {
            n2 = aF;
        }
        this.bG.a(null, null, string, this.M, n2, (byte)2);
        this.bG.h = 10140277;
        this.bG.i = 10140277;
        this.bG.K = false;
        this.bG.g = 0;
        this.bG.H = true;
        this.bG.A = 1;
    }

    private void a(c c2, i i2, byte by) {
        Object object;
        if (c2 == null) {
            return;
        }
        this.bI = by;
        this.bF = new a(15, 15, 15);
        this.bF.z = this.N;
        this.bF.w = false;
        by = 0;
        int n2 = 20;
        if (this.o.D.h + this.X > this.O) {
            by = (byte)this.M;
            n2 = 24;
        }
        Vector vector = null;
        if (this.bI == 0) {
            vector = this.a(c2, (byte)0);
        } else if (this.bI == 1) {
            vector = r.a(c2, c2.t, (byte)3);
        } else if (this.bI == 2) {
            vector = this.c(c2);
        } else if (this.bI == 3) {
            vector = r.e(c2);
        } else if (this.bI == 4) {
            vector = r.f(c2, this.o);
        }
        int n3 = vector.size();
        Vector<Object> vector2 = new Vector<Object>(n3);
        Vector<v> vector3 = new Vector<v>(n3);
        new Vector();
        for (int i3 = 0; i3 < n3; ++i3) {
            if (this.bI == 4 && i3 == n3 - 1) {
                object = (String)vector.elementAt(i3);
                vector2.addElement(object);
                vector3.addElement(null);
                continue;
            }
            if (this.bI == 2) {
                object = (g)vector.elementAt(i3);
                vector2.addElement(((g)object).c);
                vector3.addElement(((g)object).a());
                continue;
            }
            object = (ab)vector.elementAt(i3);
            vector2.addElement(((ab)object).a.e);
            vector3.addElement(c.c((ab)object));
        }
        Object[] objectArray = new String[vector2.size()];
        object = new v[vector3.size()];
        vector2.copyInto(objectArray);
        vector3.copyInto((Object[])object);
        this.bH = new a(11, 12, 15);
        this.bH.g = 0;
        this.bH.h = 14801599;
        this.bH.i = 14801599;
        this.bH.K = false;
        this.bH.k = true;
        if (this.bI == 2) {
            this.bH.B = 14;
        }
        this.bH.a((String[])objectArray, (v[])object, null, false, by, 14, -1, this.B - 14, n2, 0, null, false, l.j);
        this.bH.e = vector;
        this.bG = new a(10, 0, 15);
        Object object2 = null;
        if (this.bI == 2) {
            object2 = (g)vector.elementAt(0);
            object2 = ((g)object2).b();
        } else if (this.bI == 4) {
            if (vector.size() == 1) {
                object2 = (String)vector.elementAt(0);
                object2 = "[\u53cd\u51fb\u6b66\u5668\u9009\u62e9]\n" + (String)object2;
            } else {
                object2 = (ab)vector.elementAt(0);
                object2 = "[\u53cd\u51fb\u6b66\u5668\u9009\u62e9]\n" + ((ab)object2).a(false);
            }
        } else {
            object2 = (ab)vector.elementAt(0);
            object2 = ((ab)object2).a(false);
        }
        this.b((String)object2);
        this.bF.a(this.bH, this.bH.n, this.bH.o, 0);
        this.bF.a(this.bG, 0, this.N, 36);
        if (this.bI != 4) {
            this.bF.a(i2);
        }
        this.bF.a((byte)0, true);
        this.bF.y = true;
        i.L.a(this.bF);
    }

    public final void a(Graphics graphics) {
        if (this.C == 39) {
            if (this.bD != null) {
                this.b(graphics);
                graphics.setFont(l.f);
                int n2 = this.P - l.j / 2 - 10;
                this.b(graphics, 0, n2, 10);
                graphics.setColor(0xFFFFFF);
                graphics.drawString(this.bD, this.O, this.P - l.i / 2, 17);
            }
            return;
        }
        if (this.C == 38) {
            int n3;
            int n4;
            Graphics graphics2 = graphics;
            r r2 = this;
            r2.b(graphics2);
            if (r2.dk != null) {
                n4 = r2.O - (r2.dk.b >> 1);
                n3 = r2.P - r2.dk.b - 2;
                graphics2.setClip(n4, n3, r2.dk.b, r2.dk.b);
                r2.dk.a(graphics2, n4 - r2.dl * r2.dk.b, n3);
                graphics2.setClip(0, 0, r2.M, r2.N);
            }
            graphics2.setColor(12445022);
            if (r2.dj != null) {
                n4 = r2.O - (r2.dj.a >> 1);
                n3 = r2.P + 2;
                r2.dj.a(graphics2, n4, n3);
                graphics2.fillRect(n4 + 1 + 1, n3 + 13 + 1, r2.aS * (r2.dj.a - 4) / 100, 5);
            } else {
                graphics2.fillRect(r2.O - 50, r2.P + 2, r2.aS, 5);
            }
            if (this.aS > 0) {
                graphics.setColor(16225309);
                graphics.drawString(this.aS + "%", this.O, this.N, 33);
            }
            return;
        }
        if (this.C == 3) {
            this.d(graphics);
            graphics.setFont(l.f);
            int n5 = 0;
            boolean bl = false;
            boolean bl2 = false;
            boolean bl3 = false;
            n5 = this.P;
            graphics.setColor(16225309);
            if (this.aS > 0) {
                graphics.drawString(this.aS + "%", this.O, n5, 33);
            }
            a.a(graphics, 2, n5 + 2, this.aS * (this.M - 6) / 100, 3);
            return;
        }
        if (this.C == 35) {
            this.g(graphics);
            return;
        }
        if (this.C == 8) {
            this.f(graphics);
            return;
        }
        if (this.C == 4) {
            Graphics graphics3 = graphics;
            r r3 = this;
            if (r3.by != 0) {
                if (r3.by < 4 || r3.aW) {
                    r3.i(graphics3);
                    return;
                }
                graphics3.setFont(l.f);
                r3.b(graphics3);
                if (r3.aA != null) {
                    if (r3.aA.b > r3.N) {
                        r3.aA.a(graphics3, r3.O, 0, 17);
                    } else {
                        r3.aA.a(graphics3, r3.O, r3.P, 3);
                    }
                }
                if (r3.ac) {
                    r.a(graphics3, i.b(21), r3.aG, r3.N - l.j - 2, 33, 0xFFFFFF, 0);
                }
                graphics3.setColor(0xFFFFFF);
                graphics3.drawString(i.b(22), r3.aG, r3.B - 2, 33);
            }
            return;
        }
        if (this.C == 17) {
            Graphics graphics4 = graphics;
            r r4 = this;
            r4.d(graphics4);
            graphics4.setFont(l.f);
            String string = i.b(12);
            if (r4.C == 17) {
                string = i.b(61);
            }
            int n6 = r4.M - 100 >> 1;
            int n7 = r4.P + 10;
            graphics4.setColor(0xFFFFFF);
            graphics4.drawString(string, r4.O, n7, 33);
            graphics4.setColor(28364);
            graphics4.fillRect(n6 - 2, n7 += 2, 104, 8);
            graphics4.setColor(15659249);
            graphics4.fillRect(n6 - 1, n7 + 1, 102, 6);
            graphics4.setColor(1848415);
            graphics4.fillRect(n6, n7 + 2, r4.aS, 4);
            return;
        }
        if (this.aW) {
            this.i(graphics);
            return;
        }
        if (this.aZ) {
            if (this.ba >= 6) {
                this.i(graphics);
                return;
            }
            int n8 = this.N;
            int n9 = this.M;
            boolean bl = false;
            bl = false;
            int n10 = 0;
            int n11 = 6;
            int n12 = this.ba;
            boolean bl4 = false;
            Graphics graphics5 = graphics;
            r.a(graphics5, 0, n12, 6, n10, 0, 0, n9, n8, false);
            return;
        }
        if (this.T) {
            graphics.setClip(0, 0, this.M, this.N);
            this.d(graphics);
        } else if (this.D == 14 && this.aY >= 1) {
            graphics.setClip(0, 0, this.M, this.N);
            this.d(graphics);
        } else if (this.D == 10 && this.aY >= 1) {
            graphics.setClip(0, 0, this.M, this.N);
            this.d(graphics);
        } else {
            graphics.setClip(0, 0, this.A, this.B);
            if (this.bj < this.A || this.bk < this.B) {
                graphics.setColor(0);
                graphics.fillRect(0, 0, this.A, this.B);
            }
            if (this.D == 20) {
                this.c(graphics);
            } else {
                int n13;
                int n14;
                int n15;
                if (this.at) {
                    n15 = l.d() % 10;
                    if (this.cN) {
                        n15 = 0;
                    }
                    n14 = l.d() % 4;
                    graphics.translate(n15, n14);
                    this.h(graphics);
                    graphics.translate(-n15, -n14);
                } else {
                    this.h(graphics);
                }
                for (n15 = this.bi.size() - 1; n15 >= 0; --n15) {
                    n14 = 0;
                    if (this.ac) {
                        n14 = -1;
                    }
                    byte[] byArray = (byte[])this.bi.elementAt(n15);
                    this.az.a(graphics, byArray[0] * 24 + this.X + 12, byArray[1] * 24 + this.Y + n14 + 12, 3);
                }
                n15 = 0;
                int n16 = this.m.size();
                for (n14 = 0; n14 < n16; ++n14) {
                    c c2 = (c)this.m.elementAt(n14);
                    if (c2.d((byte)1)) continue;
                    if (c2 == this.u && this.v != null && c2.m == this.v.m) {
                        n15 = 1;
                        continue;
                    }
                    c2.a(graphics, this.X, this.Y);
                }
                if (n15 != 0 && this.u != null) {
                    this.u.a(graphics, this.X, this.Y);
                    if (this.t != null) {
                        this.t.a(graphics, this.X, this.Y);
                    }
                }
                graphics.setClip(0, 0, this.M, this.N);
                for (n16 = 0; n16 < this.af; ++n16) {
                    if (this.ae <= 1) continue;
                    for (int i2 = 0; i2 < this.ag; ++i2) {
                        int n17;
                        n15 = this.a(1, i2, n16);
                        af af2 = af.a(this.ad[1][n16][i2]);
                        if (af2 == null || af2.c == 0 || !z.a(n17 = i2 * 24 + this.X, n13 = n16 * 24 + this.Y, 24, 24, 0, 0, this.A, this.B) || n15 == -1) continue;
                        this.bg[n15].a(graphics, n17, n13);
                    }
                }
                if (this.J) {
                    graphics.setClip(0, 0, this.M, this.N);
                    n13 = 3;
                    int n18 = this.Y + 12;
                    n16 = this.X + 12;
                    Graphics graphics6 = graphics;
                    o o2 = this.k;
                    o2.a(graphics6, o2.c[o2.d], n16, n18, 3);
                }
            }
            int n19 = ap.size();
            for (int i3 = 0; i3 < n19; ++i3) {
                o o3;
                Object e2 = ap.elementAt(i3);
                if (e2 instanceof o) {
                    graphics.setClip(0, 0, this.M, this.N);
                    o3 = (o)e2;
                    ((o)o3).a(graphics, this.X, this.Y + o3.l);
                    continue;
                }
                o3 = (z)e2;
                o3.a(graphics, this.X, this.Y);
            }
            graphics.setClip(0, 0, this.M, this.N);
            if (this.g != null) {
                this.a(graphics, this.g.f);
            } else {
                this.a(graphics, 2);
            }
        }
        if (this.z()) {
            Graphics graphics7 = graphics;
            r r5 = this;
            if (i.L.m) {
                r5.a(graphics7, 0, (int)i.L.o, r5.N);
            }
            if (i.L.n) {
                r5.a(graphics7, 1, (int)i.L.p, r5.N);
            }
        }
        if (this.au && (this.cQ & 1) == 0) {
            graphics.setColor(this.cR);
            graphics.fillRect(0, 0, this.M, this.N);
        }
    }

    private void a(Graphics graphics, int n2) {
        if (this.D == 20) {
            return;
        }
        graphics.setFont(l.f);
        int n3 = n2;
        int n4 = this.B;
        int n5 = 0;
        n5 = 0xFFFFFF;
        int n6 = 11380621;
        int n7 = 7237464;
        if (this.r != null && this.r.A == 2) {
            n5 = 0xFF3300;
        }
        a.a(graphics, 0, n4, this.A, aF, 15, n7, n6, 0, 5, false);
        graphics.setClip(0, 0, this.M, this.N);
        if (ad.b) {
            return;
        }
        graphics.setColor(0);
        graphics.drawRect(0, n4, this.A - 1, aF - 1);
        this.b.a(graphics, 0, 0, n4 + 1, 36);
        if (this.r != null) {
            l.a(graphics, n5);
            l.b(graphics, this.r.q.e, n3, this.B + (aF >> 1) - (l.i >> 1), 0);
            if ((n3 += l.f.stringWidth(this.r.q.e) + 5) < 40) {
                n3 = 40;
            }
            n4 = 1;
            if (this.M <= 128) {
                n4 = 0;
            }
            n5 = this.B + (aF >> 1) - 7;
            this.r.a(graphics, n3, n5, 0, this.r.i, true, true, true, n4 != 0);
            this.r.b(graphics, n3, n5 += 8, 0, this.r.k, true, true, true, n4 != 0);
            return;
        }
        n3 = n2;
        n5 = this.N - (n4 += 5) - 24 >> 1;
        n4 += n5;
        for (n2 = 0; n2 < this.ae; ++n2) {
            n5 = this.a(n2, this.Z, this.aa);
            if (n5 == -1) continue;
            this.bg[n5].a(graphics, n3, n4);
        }
        graphics.setColor(0);
        graphics.drawString("\u9632", n3 += 29, (n4 += 24) - 12 - (l.i >> 1), 20);
        n3 += l.f.stringWidth("\u9632");
        n2 = af.c(this.Z, this.aa);
        String string = String.valueOf(n2);
        if (n2 >= 0) {
            graphics.drawString("+", n3, n4 - 12 - (l.i >> 1), 20);
            n3 += l.f.stringWidth("+");
        }
        graphics.drawString(string, n3, n4 - 12 - (l.i >> 1), 20);
        graphics.drawString("\u907f", n3 += l.f.stringWidth(string) + 5, n4 - 12 - (l.i >> 1), 20);
        n3 += l.f.stringWidth("\u907f");
        n2 = af.b(this.Z, this.aa);
        string = String.valueOf(n2);
        if (n2 >= 0) {
            graphics.drawString("+", n3, n4 - 12 - (l.i >> 1), 20);
            n3 += l.f.stringWidth("+");
        }
        graphics.drawString(string, n3, n4 - 12 - (l.i >> 1), 20);
    }

    public static v d(int n2) {
        if (n2 < 0) {
            return null;
        }
        v v2 = null;
        System.gc();
        v2 = n2 < 10 ? v.a("portraits_0" + n2) : v.a("portraits_" + n2);
        return v2;
    }

    /*
     * WARNING - void declaration
     */
    public final void a(String string, String string2, byte by, i i2) {
        byte by2;
        void var5_10;
        this.bM = by;
        this.bJ = new a(15, 15, 15);
        this.bJ.z = this.N;
        this.bJ.w = false;
        this.bJ.v = true;
        boolean by3 = true;
        if (by == 1) {
            int n2 = 8;
        } else if (by == 4) {
            int n3 = ((Vector)null).size();
        }
        String[] stringArray = new String[var5_10];
        for (by2 = 1; by2 <= var5_10; ++by2) {
            stringArray[by2 - 1] = string + " " + by2 + "/" + (int)var5_10;
        }
        this.bK = new a(14, 15, 15);
        this.bK.a(stringArray, this.A, -1);
        this.bK.f = true;
        this.bL = new a(10, 15, 15);
        this.bL.f = true;
        by2 = 3;
        if (this.bM == 4) {
            this.bL.A = 1;
            by2 = 2;
        }
        this.bL.a(null, null, string2, this.A, this.N - this.bK.q, by2);
        int n2 = 0;
        this.bJ.a(this.bK, this.aG, 0, 17);
        n2 = 0 + this.bK.q;
        this.bJ.a(this.bL, this.aG, n2, 17);
        this.bJ.a(i2);
        this.bJ.y = true;
        i.L.a(this.bJ);
    }

    public final a a(String string, String string2, i i2, i i3, int n2) {
        i i4 = ((r)i4).a(string, string2, n2, -1);
        ((a)i4).a((byte)0, true);
        ((a)i4).a(i3);
        ((a)i4).d = i2;
        i.L.a(i4);
        return i4;
    }

    public final a a(String string, String string2, i i2, i i3) {
        return this.a(null, string2, i2, i3, this.B);
    }

    public final void a(a a2, int n2, String object, byte by) {
        block101: {
            if (a2 == w.b) {
                if (by == 0) {
                    this.U = (byte)w.b.t;
                    i.L.a(a2.b);
                    w.b = null;
                }
                if (by == 1) {
                    w.b = null;
                }
                return;
            }
            if (a2 == this.bO) {
                if (by == 0) {
                    if (this.bO.t == 0) {
                        new ae(this.o, "\u673a\u4f53", ((w)((a)a2.b).b).d, a2, 1, null);
                    } else {
                        ab ab2 = (ab)this.bO.e.elementAt(this.bO.t - 1);
                        if (ab2 != null) {
                            new ae(this.o, ab2.a.e, ((w)((a)a2.b).b).d, a2, 2, ab2);
                        }
                    }
                }
                if (by == 1) {
                    this.bO = null;
                }
                return;
            }
            if (a2 == this.bN) {
                if (by == 0) {
                    n2 = ab.b(u.d);
                    c.a(n2);
                    this.o.t.removeElement(u.d);
                    u.d();
                    if (a2.b != null && a2.b instanceof a) {
                        a a3 = (a)a2.b;
                        if (a3.b != null && a3.b instanceof u) {
                            u u2 = (u)a3.b;
                            i.L.a(u2);
                        }
                    }
                }
                this.bN = null;
                return;
            }
            if (a2 == ae.b) {
                if (by == 0 && a2.d != null && a2.d instanceof ae) {
                    ((ae)a2.d).d();
                    i.L.a(a2.b);
                }
                ae.b = null;
                return;
            }
            if (a2 == this.bH) {
                if (by == 3 || by == 2) {
                    if (this.bI == 2) {
                        g g2 = (g)this.bH.e.elementAt(this.bH.t);
                        this.b(g2.b());
                        return;
                    }
                    if (this.bI == 4) {
                        if (this.bH.t == this.bH.e.size() - 1) {
                            String string = (String)this.bH.e.elementAt(this.bH.t);
                            this.b("[\u53cd\u51fb\u6b66\u5668\u9009\u62e9]\n" + string);
                            return;
                        }
                        ab ab3 = (ab)this.bH.e.elementAt(this.bH.t);
                        this.b("[\u53cd\u51fb\u6b66\u5668\u9009\u62e9]\n" + ab3.a(false));
                        return;
                    }
                    ab ab4 = (ab)this.bH.e.elementAt(this.bH.t);
                    this.b(ab4.a(false));
                }
                return;
            }
            if (a2 == this.bF) {
                if (by == 0 && this.bH != null) {
                    if (this.bI == 4) {
                        if (this.cB != null) {
                            this.cB.r = null;
                            if (this.bH.t < this.bH.e.size() - 1) {
                                this.cB.r = (ab)this.bH.e.elementAt(this.bH.t);
                            }
                        }
                        i.L.a(this);
                        this.k();
                        return;
                    }
                    if (this.bI == 2) {
                        this.bd = (g)this.bH.e.elementAt(this.bH.t);
                        if (this.bd.n != 0) {
                            n2 = 0;
                            if (this.bd.p != 0) {
                                n2 = 2;
                            }
                            this.a((byte)n2, (int)this.bd.m, (int)this.bd.n, (byte)7, (byte)1);
                            this.k();
                            return;
                        }
                        c.b(this.o, this.o.k - this.bd.e);
                        c.a(this.o, this.bd.b);
                        this.p = this.o;
                        o o2 = o.a(this.bd.c, 0, -2, (byte)-1);
                        o2.a(this.p.D.h + 12 - 7, this.p.D.i - 6);
                        o2.u = this.bd.a();
                        aq.addElement(o2);
                        z z2 = z.a(this.p.D.h, this.p.D.i, (byte)13);
                        aq.addElement(z2);
                        this.aE = o2;
                        i.L.a(this);
                        this.k();
                        return;
                    }
                    if (this.bI == 1) {
                        this.be = (ab)this.bH.e.elementAt(this.bH.t);
                        i.L.a(this);
                        if (this.be.a.a(2)) {
                            this.aI = this.D;
                            this.f((byte)23);
                            return;
                        }
                        c.a(this.o, this.be, true);
                        this.o.f();
                        this.i();
                        this.D = 0;
                        this.b();
                        this.aw = null;
                        this.k();
                        return;
                    }
                    if (this.bI == 0) {
                        this.o.r = this.be = (ab)this.bH.e.elementAt(this.bH.t);
                        this.a((byte)0, -1, -1, (byte)6, (byte)0);
                        this.k();
                        return;
                    }
                    if (this.bI == 3) {
                        c.b(this.o, this.o.k - 2);
                        this.be = (ab)this.bH.e.elementAt(this.bH.t);
                        this.be.a(0, true);
                        this.o.f();
                        this.i();
                        this.D = 0;
                        this.b();
                        this.aw = null;
                        this.k();
                        this.a(this.be.a.e + "\n" + "\u88c5\u5f39\u5b8c\u6bd5", this, (i)this, 1200);
                    }
                }
                return;
            }
            if (a2 == this.aw && by == 1) {
                if (this.D == 3) {
                    n2 = Math.abs(this.o.l - this.aN) + Math.abs(this.o.m - this.aO);
                    c.b(this.o, this.o.k + n2);
                    this.o.a(this.aN, this.aO);
                    this.m = r.a(this.m);
                    this.b(this.o);
                    this.aL = true;
                }
                return;
            }
            if (a2 == b.c) {
                if (by == 0 && a2.d != null && a2.d instanceof b) {
                    ((b)a2.d).d();
                    i.L.a(((b)a2.d).b);
                }
                b.c = null;
                return;
            }
            if (a2 == this.av) {
                if (by == 0) {
                    i.L.a(this);
                }
                return;
            }
            if (a2 == this.al) {
                if (by == 0) {
                    n2 = j.b.c;
                    this.a(n2, true);
                }
                this.al = null;
                return;
            }
            if (a2 == this.bQ) {
                if (by == 0) {
                    i.L.a(this);
                    W = true;
                    this.bY = true;
                    this.a(-1, false);
                    this.aw = null;
                }
                this.bQ = null;
                return;
            }
            if (a2 == this.bR) {
                if (by == 0) {
                    i.L.a(this);
                    byte[] byArray = ao;
                    if (ao == null) {
                        byArray = l.a("jijia", 1);
                    }
                    this.a(byArray, false);
                    this.aw = null;
                }
                this.bR = null;
                return;
            }
            if (a2 == this.bK) {
                if (by == 2 || by == 3) {
                    if (this.bM == 1) {
                        this.bL.a(null, i.b(n2 + 53), this.A, this.bL.q);
                    }
                    this.bL.a();
                }
                return;
            }
            if (a2 == this.bJ) {
                p.d = null;
                this.bJ = null;
                this.bK = null;
                this.bL = null;
                return;
            }
            if (a2 == this.bS) {
                if (by == 0) {
                    i.L.a(this);
                    this.x();
                    this.aw = null;
                }
                this.bS = null;
                return;
            }
            if (a2 == this.bP) {
                if (by == 0) {
                    i.L.a(this);
                    this.u();
                    this.aw = null;
                }
                this.bP = null;
                return;
            }
            if (a2 == this.ak) {
                if (by == 0) {
                    i.L.a((byte)4);
                }
                this.ak = null;
                return;
            }
            if (a2.u == 7) {
                i.L.a(this);
                i.L.j();
                return;
            }
            if (object != null && by == 0) break block101;
            return;
        }
        try {
            if (((String)object).equals(i.b(47))) {
                this.bS = this.a(null, i.a(44, new String[]{object, ""}), null, (i)a2);
                return;
            }
            if (((String)object).equals(i.b(48))) {
                if (this.av != null) {
                    this.av.a((byte)0, false);
                    this.av.a((i)a2);
                    r.a(this.av, false);
                    i.L.a(this.av);
                }
                return;
            }
            if (((String)object).equals(i.b(20))) {
                this.a(i.b(20), i.b(53), (byte)1, (i)this);
            }
            if (((String)object).equals(i.b(17))) {
                String[] stringArray = l.d;
                j j2 = new j(2, (String)object, stringArray);
                j2.b(i.b(3), i.b(4));
                j2.a(this);
                i.L.a(j2);
                return;
            }
            if (((String)object).equals(i.b(13))) {
                this.bQ = this.a(null, i.b(73), null, (i)a2);
                return;
            }
            if (((String)object).equals(i.b(14))) {
                if (this.C == 4) {
                    i.L.a(this);
                    byte[] byArray = ao;
                    if (ao == null) {
                        byArray = l.a("jijia", 1);
                    }
                    this.a(byArray, false);
                    return;
                }
                this.bR = this.a(null, i.a(44, new String[]{object, ""}), null, (i)a2);
                return;
            }
            if (((String)object).equals(i.b(49))) {
                this.bP = this.a(null, i.a(44, new String[]{object, ""}), null, (i)a2);
                return;
            }
            if (((String)object).equals(i.b(23))) {
                this.a(this.o, a2, (byte)0);
                return;
            }
            if (((String)object).equals(i.b(101))) {
                this.a(this.o, a2, (byte)3);
                return;
            }
            if (((String)object).equals(i.b(98))) {
                this.a(this.o, a2, (byte)2);
                return;
            }
            if (((String)object).equals(i.b(25))) {
                this.a(this.o, a2, (byte)1);
                return;
            }
            if (((String)object).equals(i.b(24))) {
                v v2 = null;
                if (a2.b != null && a2.b instanceof w) {
                    w w2 = (w)a2.b;
                    v2 = w2.e[w2.c];
                }
                if (v2 == null) {
                    v2 = r.d(this.o.a());
                }
                new ac(this.o, v2, a2);
                return;
            }
            if (((String)object).equals(i.b(28))) {
                new u(this.o, ((w)a2.b).d, a2);
                return;
            }
            if (((String)object).equals(i.b(29))) {
                if (this.o != null) {
                    Vector vector = f.a(this.o, this.o.t, f.d);
                    String[] stringArray = new String[vector.size() + 1];
                    int n3 = 0;
                    for (int i2 = 0; i2 < stringArray.length; ++i2) {
                        if (i2 == 0) {
                            stringArray[i2] = "\u673a\u4f53";
                            continue;
                        }
                        object = (ab)vector.elementAt(n3++);
                        stringArray[i2] = ((ab)object).a.e;
                    }
                    this.bO = w.a(stringArray, a2, this.O, this.P);
                    this.bO.e = vector;
                }
                return;
            }
            if (((String)object).equals(i.b(39)) || ((String)object).equals(i.b(38))) {
                n2 = 0;
                if (((String)object).equals(i.b(38))) {
                    n2 = 1;
                }
                by = 0;
                if (a2 instanceof a) {
                    a a4 = a2;
                    if (a4.b != null && a4.b instanceof u) {
                        u u3 = (u)a4.b;
                        if (u3.b >= 1 && u3.b <= 2) {
                            by = f.b;
                        } else if (u3.b >= u.c) {
                            by = f.c;
                        }
                    }
                }
                new f((byte)n2, (String)(n2 == 1 ? object : i.b(37)), a2, by);
                return;
            }
            if (((String)object).equals(i.b(40))) {
                n2 = ab.b(u.d);
                this.bN = this.a(null, i.a(100, new String[]{"" + n2, u.d.a.e}), a2, a2, this.N);
                return;
            }
            if (((String)object).equals(i.b(99))) {
                if (a2 instanceof a) {
                    a a5 = a2;
                    if (a5.b != null && a5.b instanceof u) {
                        u u4 = (u)a5.b;
                        if (ab.f.size() >= 20) {
                            this.a("\u4ed3\u5e93\u5df2\u6ee1\uff01", u4, (i)a2, 1200);
                            return;
                        }
                        if (u.d != null) {
                            this.o.t.removeElement(u.d);
                            ab.f.addElement(u.d);
                            u.d();
                            i.L.a(u4);
                        }
                    }
                }
                return;
            }
            if (((String)object).equals(i.b(31))) {
                b b2 = new b(this.o, ((w)a2.b).e[((w)a2.b).c], a2);
                i.L.a(b2);
                return;
            }
            if (((String)object).equals(i.b(30))) {
                int n4;
                w.b = new a(11, 12, 3);
                new a(11, 12, 3).g = 0;
                w.b.h = 14801599;
                w.b.i = 14801599;
                w.b.K = false;
                w.b.k = true;
                v[] vArray = null;
                Object object2 = v.a("pl");
                if (object2 != null) {
                    w.b.B = ((v)object2).a / 5;
                    w.b.C = ((v)object2).b;
                    vArray = new v[5];
                    for (int i3 = 0; i3 < vArray.length; ++i3) {
                        vArray[i3] = new v((v)object2, i3, 0, w.b.B, w.b.C);
                    }
                }
                String[] stringArray = new String[]{" \u9ed8 \u8ba4", "\u7a7a\u519b\u4e4b\u84dd", "\u6d77\u519b\u4e4b\u767d", "\u6c99\u6f20\u4e4b\u72fc", "\u68ee\u6797\u8ff7\u5f69"};
                String[] stringArray2 = new String[5];
                object = "<";
                object2 = ">";
                for (n4 = 0; n4 < stringArray2.length; ++n4) {
                    stringArray2[n4] = stringArray[n4];
                    if (n4 != this.U) continue;
                    stringArray2[n4] = (String)object + stringArray2[n4] + (String)object2;
                }
                n4 = -1;
                if (this.N <= 135) {
                    n4 = this.N;
                }
                w.b.a(stringArray2, vArray, null, false, this.O, this.P, -1, n4, 3, 0, null, false, l.j);
                w.b.a((byte)0, true);
                w.b.d = a2.b;
                w.b.a((i)a2);
                i.L.a(w.b);
                return;
            }
            if (((String)object).equals(i.b(26))) {
                i.L.a(this);
                this.cr = true;
                this.o.f();
                this.i();
                this.r = this.d(this.Z, this.aa);
                this.D = 0;
                this.b();
                return;
            }
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public final void l() {
        this.b(true);
        this.bs = 0;
        this.ah = 0;
        this.H = 0;
        this.U = 0;
        this.aJ = (byte)-1;
        this.aP = 0;
        this.aQ = 0;
        this.dh = 1;
        this.cs[0] = 0;
        this.V = 0;
        p.a();
        this.aW = true;
        i.L.h();
        this.a(true);
        this.ai = (byte)5;
        this.aW = false;
    }

    public final void a(Graphics graphics, int n2, int n3, int n4) {
        int n5 = 0;
        int n6 = 0;
        if (n2 == 0) {
            n6 = 36;
        } else if (n2 == 1) {
            n5 = this.M;
            n6 = 40;
        }
        if (this.D == 20 && n2 == 1 && i.L.a == this) {
            if (this.ay == null) {
                this.ay = v.a("q");
                return;
            }
            this.ay.a(graphics, n5, n4, n6);
            return;
        }
        if (this.g != null) {
            this.g.a(graphics, n3, n5, n4, n6);
        }
    }

    private static void a(Graphics graphics, int n2, int n3, int n4, int n5, int n6, int n7, int n8, int n9, boolean n10) {
        n8 = n8 / 10 + 1;
        for (n10 = 0; n10 < 10; ++n10) {
            int n11;
            int n12 = n3;
            if (n12 >= n4) {
                n11 = 0;
                n12 = n8;
            } else {
                n12 = n8 * n12 / n4;
            }
            if (n5 == 1) {
                n11 = n10 * n8 + n12;
                n12 = n8 - n12;
            } else {
                n11 = n10 * n8;
            }
            l.a(graphics, n2);
            graphics.fillRect(n6 + n11, n7, n12, n9);
        }
    }

    private void a(byte by, byte by2) {
        r r2;
        this.aS = 0;
        switch (this.C) {
            case 38: {
                r2 = this;
                this.dj = null;
                r2.dk = null;
                System.gc();
            }
        }
        switch (by) {
            case 38: {
                r2 = this;
                if (di == null) {
                    di = v.a("ground");
                }
                if (r2.dj == null) {
                    r2.dj = v.a("loading0");
                }
                if (r2.dk != null) break;
                r2.dk = v.a("loading1");
            }
        }
        this.C = by;
        this.D = by2;
        this.b();
    }

    private void f(byte by) {
        this.a(this.C, by);
    }

    public final void c(byte by) {
        this.a(by, this.D);
    }

    public final void b() {
        if (i.L.a != this) {
            return;
        }
        i.L.l();
        switch (this.C) {
            case 29: 
            case 32: 
            case 36: {
                i.L.a(null, i.b(4));
                return;
            }
            case 8: {
                i.L.a(i.b(5), null);
                return;
            }
            case 11: {
                if (this.aR[this.F] != 1) break;
                switch (this.D) {
                    case 0: {
                        i.L.a(i.b(6), null);
                        return;
                    }
                    case 20: {
                        i.L.a(i.b(3), "\u9000\u51fa");
                        return;
                    }
                    case 1: 
                    case 6: 
                    case 7: 
                    case 9: 
                    case 22: 
                    case 23: {
                        i.L.a(i.b(3), i.b(4));
                    }
                }
            }
        }
    }

    private void d(Graphics graphics) {
        graphics.setColor(0);
        graphics.fillRect(0, 0, this.M, this.N);
    }

    public static int a(int n2, int n3, int n4, int n5) {
        if (n4 == 0) {
            return n2;
        }
        if (n4 == n5) {
            return n3;
        }
        int n6 = n2 & 0xFF0000;
        int n7 = n2 & 0xFF00;
        n2 &= 0xFF;
        n6 = (((n3 & 0xFF0000) - n6) * n4 / n5 & 0xFF0000) + n6;
        n7 = (((n3 & 0xFF00) - n7) * n4 / n5 & 0xFF00) + n7;
        n2 = ((n3 & 0xFF) - n2) * n4 / n5 + n2;
        return n6 | n7 | n2;
    }

    public static void a(Graphics graphics, String string, int n2, int n3, int n4, int n5, int n6) {
        graphics.setFont(l.f);
        graphics.setColor(n6);
        graphics.drawString(string, n2 - 1, n3 - 1, n4);
        graphics.drawString(string, n2 - 1, n3 + 1, n4);
        graphics.drawString(string, n2 + 1, n3 + 1, n4);
        graphics.drawString(string, n2 + 1, n3 - 1, n4);
        graphics.setColor(n5);
        graphics.drawString(string, n2, n3, n4);
    }

    public static final int a(int n2, int n3, boolean n4) {
        if (n2 != n3 && (n4 = n2) == (n2 = n2 * 3 + n3 >> 2)) {
            n2 = n3;
        }
        return n2;
    }

    private void f(int n2) {
        this.aS = n2;
        this.dl = (byte)(this.dl + 1);
        if (this.dl >= 3) {
            this.dl = 0;
        }
        i.L.h();
    }

    public static byte[] m() {
        try {
            int n2;
            ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
            DataOutputStream dataOutputStream = new DataOutputStream(byteArrayOutputStream);
            int n3 = 0;
            for (n2 = 0; n2 < l.e.length; ++n2) {
                if (!l.e[n2]) continue;
                n3 = (byte)(n3 | 1 << n2);
            }
            dataOutputStream.writeByte(n3);
            for (n2 = 0; n2 < 2; ++n2) {
                dataOutputStream.writeByte(an[n2]);
                dataOutputStream.writeByte(bW[n2]);
                dataOutputStream.writeByte(bX[n2]);
                dataOutputStream.writeUTF(am[n2]);
            }
            dataOutputStream.writeBoolean(W);
            dataOutputStream.writeByte(l.l);
            byte[] byArray = byteArrayOutputStream.toByteArray();
            dataOutputStream.close();
            return byArray;
        }
        catch (Exception exception) {
            return null;
        }
    }

    private static void a(byte[] object) {
        int n2;
        if (object == null) {
            return;
        }
        DataInputStream dataInputStream = new DataInputStream(new ByteArrayInputStream((byte[])object));
        object = dataInputStream;
        byte by = dataInputStream.readByte();
        for (n2 = 0; n2 < l.e.length; ++n2) {
            l.e[n2] = (by & 1 << n2) != 0;
        }
        for (n2 = 0; n2 < 2; ++n2) {
            r.an[n2] = ((DataInputStream)object).readByte();
            r.bW[n2] = ((DataInputStream)object).readByte();
            r.bX[n2] = ((DataInputStream)object).readByte();
            r.am[n2] = ((DataInputStream)object).readUTF();
        }
        W = ((DataInputStream)object).readBoolean();
        l.l = ((DataInputStream)object).readByte();
        ((FilterInputStream)object).close();
    }

    private static String a(int n2, boolean bl, int n3) {
        String string = p.b((byte)n2);
        String string2 = "";
        return string2 + string;
    }

    private byte[] c(boolean n2) {
        Object object;
        int n3;
        ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
        DataOutputStream dataOutputStream = new DataOutputStream(byteArrayOutputStream);
        dataOutputStream.writeByte(this.aJ);
        if (n2 == 0) {
            dataOutputStream.writeByte(this.Z);
            dataOutputStream.writeByte(this.aa);
        }
        dataOutputStream.writeByte(3);
        dataOutputStream.writeByte(this.V);
        dataOutputStream.writeByte(this.H);
        dataOutputStream.writeByte(this.dh);
        dataOutputStream.writeByte(this.aQ);
        dataOutputStream.writeByte(this.U);
        dataOutputStream.writeByte(this.aP);
        dataOutputStream.writeByte(this.bp);
        dataOutputStream.writeByte(this.ah);
        for (n3 = 0; n3 < p.b.length; ++n3) {
            if (p.b[n3] == null) {
                dataOutputStream.writeByte(0);
                continue;
            }
            dataOutputStream.writeByte(p.b[n3].c);
        }
        if (n2 == 0) {
            for (n3 = 0; n3 < this.bh.length; ++n3) {
                dataOutputStream.writeByte(this.ad[this.bh[n3][2]][this.bh[n3][1]][this.bh[n3][0]]);
            }
            dataOutputStream.writeByte(this.bi.size());
            for (n3 = 0; n3 < this.bi.size(); ++n3) {
                byte[] byArray = (byte[])this.bi.elementAt(n3);
                dataOutputStream.writeByte(byArray[0]);
                dataOutputStream.writeByte(byArray[1]);
            }
            dataOutputStream.writeByte(this.G);
            dataOutputStream.writeInt(this.cs[1]);
            dataOutputStream.writeInt(this.cs[2]);
        }
        dataOutputStream.writeInt(c.b);
        dataOutputStream.writeByte(ab.f.size());
        n2 = ab.f.size();
        for (n3 = 0; n3 < n2; ++n3) {
            object = (ab)ab.f.elementAt(n3);
            dataOutputStream.writeByte(((ab)object).a.c);
            dataOutputStream.writeByte(((ab)object).b);
            dataOutputStream.writeByte(((ab)object).c);
            dataOutputStream.writeByte(((ab)object).d);
            dataOutputStream.writeByte(((ab)object).e);
        }
        dataOutputStream.writeByte(this.m.size());
        n2 = this.m.size();
        for (n3 = 0; n3 < n2; ++n3) {
            Object object2;
            int n4;
            object = (c)this.m.elementAt(n3);
            dataOutputStream.writeByte(((c)object).q.c);
            dataOutputStream.writeByte(((c)object).z.a);
            dataOutputStream.writeByte(((c)object).p);
            dataOutputStream.writeShort(((c)object).y);
            dataOutputStream.writeByte(((c)object).A);
            dataOutputStream.writeByte(((c)object).k);
            dataOutputStream.writeShort(((c)object).j);
            dataOutputStream.writeShort(((c)object).i);
            dataOutputStream.writeShort(((c)object).x);
            ((OutputStream)dataOutputStream).write(((c)object).d);
            if (((c)object).s == null) {
                dataOutputStream.writeByte(-1);
            } else {
                dataOutputStream.writeByte(((c)object).s.a.c);
            }
            if (((c)object).D == null) {
                dataOutputStream.writeByte(-1);
            } else {
                dataOutputStream.writeByte(((c)object).D.y);
            }
            dataOutputStream.writeByte(((c)object).B);
            dataOutputStream.writeByte(((c)object).C);
            dataOutputStream.writeByte(((c)object).l);
            dataOutputStream.writeByte(((c)object).m);
            dataOutputStream.writeByte(((c)object).e);
            dataOutputStream.writeByte(((c)object).f);
            dataOutputStream.writeByte(((c)object).g);
            dataOutputStream.writeByte(((c)object).h);
            dataOutputStream.writeByte(((c)object).c);
            dataOutputStream.writeByte(((c)object).t.size());
            for (n4 = 0; n4 < ((c)object).t.size(); ++n4) {
                object2 = (ab)((c)object).t.elementAt(n4);
                dataOutputStream.writeByte(((ab)object2).a.c);
                dataOutputStream.writeByte(((ab)object2).b);
                dataOutputStream.writeByte(((ab)object2).c);
                dataOutputStream.writeByte(((ab)object2).d);
                dataOutputStream.writeByte(((ab)object2).e);
            }
            dataOutputStream.writeByte(((c)object).u.size());
            for (n4 = 0; n4 < ((c)object).u.size(); ++n4) {
                object2 = (g)((c)object).u.elementAt(n4);
                dataOutputStream.writeByte(((g)object2).b);
            }
            dataOutputStream.writeByte(((c)object).v.size());
            for (n4 = 0; n4 < ((c)object).v.size(); ++n4) {
                object2 = (g)((c)object).v.elementAt(n4);
                dataOutputStream.writeByte(((g)object2).b);
            }
            dataOutputStream.writeByte(((c)object).w.size());
            for (n4 = 0; n4 < ((c)object).w.size(); ++n4) {
                object2 = (s)((c)object).w.elementAt(n4);
                dataOutputStream.writeByte(((s)object2).a.b);
                dataOutputStream.writeByte(((s)object2).b);
            }
        }
        dataOutputStream.writeByte(aa.e);
        if (aa.c == null) {
            dataOutputStream.writeByte(-1);
        } else {
            dataOutputStream.writeByte(aa.c.length);
            ((OutputStream)dataOutputStream).write(aa.c);
        }
        dataOutputStream.writeByte(this.bs);
        if (this.bt == null) {
            dataOutputStream.writeByte(-1);
        } else {
            dataOutputStream.writeByte(this.bt.length);
            ((OutputStream)dataOutputStream).write(this.bt);
        }
        byte[] byArray = byteArrayOutputStream.toByteArray();
        dataOutputStream.close();
        return byArray;
    }

    private void b(byte[] object, boolean bl) {
        int n2;
        byte by;
        int n3;
        int n4;
        DataInputStream dataInputStream = new DataInputStream(new ByteArrayInputStream((byte[])object));
        object = dataInputStream;
        this.aJ = n4 = dataInputStream.readByte();
        this.a(this.aJ, true, false, bl);
        if (!bl) {
            this.Z = ((DataInputStream)object).readByte();
            this.aa = ((DataInputStream)object).readByte();
        }
        n4 = ((DataInputStream)object).readByte();
        this.V = ((DataInputStream)object).readByte();
        this.H = ((DataInputStream)object).readByte();
        if (n4 >= 3) {
            this.dh = ((DataInputStream)object).readByte();
            this.aQ = ((DataInputStream)object).readByte();
        }
        this.U = ((DataInputStream)object).readByte();
        this.aP = ((DataInputStream)object).readByte();
        this.bp = ((DataInputStream)object).readByte();
        this.ah = ((DataInputStream)object).readByte();
        for (n4 = 0; n4 < p.b.length; ++n4) {
            n3 = ((DataInputStream)object).readByte();
            if (p.b[n4] == null) continue;
            p.b[n4].c = n3;
        }
        if (!bl) {
            for (n4 = 0; n4 < this.bh.length; ++n4) {
                this.ad[this.bh[n4][2]][this.bh[n4][1]][this.bh[n4][0]] = ((DataInputStream)object).readByte();
            }
            this.bi = new Vector();
            n4 = ((DataInputStream)object).readByte();
            for (n3 = 0; n3 < n4; ++n3) {
                byte[] byArray = new byte[]{((DataInputStream)object).readByte(), ((DataInputStream)object).readByte()};
                this.bi.addElement(byArray);
            }
            this.G = ((DataInputStream)object).readByte();
            this.cs[1] = ((DataInputStream)object).readInt();
            this.cs[2] = ((DataInputStream)object).readInt();
        }
        c.b = ((DataInputStream)object).readInt();
        n4 = ((DataInputStream)object).readByte();
        for (n3 = 0; n3 < n4; n3 = (int)((byte)(n3 + 1))) {
            byte by2 = ((DataInputStream)object).readByte();
            by = ((DataInputStream)object).readByte();
            ab ab2 = ab.a(by2, by);
            ab.a(by2, by).c = ((DataInputStream)object).readByte();
            ab2.d = ((DataInputStream)object).readByte();
            ab2.e = ((DataInputStream)object).readByte();
            ab.f.addElement(ab2);
        }
        n4 = ((DataInputStream)object).readByte();
        for (n3 = 0; n3 < n4; n3 = (int)((byte)(n3 + 1))) {
            byte by3 = ((DataInputStream)object).readByte();
            by = ((DataInputStream)object).readByte();
            int n5 = ((DataInputStream)object).readByte();
            int n6 = ((DataInputStream)object).readShort();
            int n7 = ((DataInputStream)object).readByte();
            int n8 = ((DataInputStream)object).readByte();
            short s2 = ((DataInputStream)object).readShort();
            short s3 = ((DataInputStream)object).readShort();
            short s4 = ((DataInputStream)object).readShort();
            byte[] byArray = new byte[11];
            ((DataInputStream)object).read(byArray);
            byte by4 = ((DataInputStream)object).readByte();
            byte by5 = ((DataInputStream)object).readByte();
            byte by6 = ((DataInputStream)object).readByte();
            byte by7 = ((DataInputStream)object).readByte();
            byte by8 = ((DataInputStream)object).readByte();
            byte by9 = ((DataInputStream)object).readByte();
            byte by10 = ((DataInputStream)object).readByte();
            byte by11 = ((DataInputStream)object).readByte();
            byte by12 = ((DataInputStream)object).readByte();
            byte by13 = ((DataInputStream)object).readByte();
            byte by14 = ((DataInputStream)object).readByte();
            c c2 = c.a(by3, by, (byte)n7, (int)by8, (int)by9);
            c.a(by3, by, (byte)n7, (int)by8, (int)by9).p = n5;
            c2.y = n6;
            c2.i = s3;
            c2.j = s2;
            c2.k = n8;
            c2.x = s4;
            c2.d = byArray;
            c2.B = by6;
            c2.C = by7;
            c2.e = by10;
            c2.f = by11;
            c2.g = by12;
            c2.h = by13;
            c2.c = by14;
            if (by4 >= 0) {
                c2.s = ab.a(by4);
            }
            if (by5 != -1 && c2.D != null) {
                c2.D.y = by5;
            }
            by = ((DataInputStream)object).readByte();
            for (n5 = 0; n5 < by; ++n5) {
                n6 = ((DataInputStream)object).readByte();
                n7 = ((DataInputStream)object).readByte();
                ab ab3 = ab.a((byte)n6, (byte)n7);
                ab.a((byte)n6, (byte)n7).c = ((DataInputStream)object).readByte();
                ab3.d = ((DataInputStream)object).readByte();
                ab3.e = ((DataInputStream)object).readByte();
                c2.t.addElement(ab3);
            }
            n5 = ((DataInputStream)object).readByte();
            for (n6 = 0; n6 < n5; ++n6) {
                g g2 = g.b(((DataInputStream)object).readByte());
                if (g2 == null) continue;
                c2.u.addElement(g2);
            }
            n6 = ((DataInputStream)object).readByte();
            for (n7 = 0; n7 < n6; ++n7) {
                g g3 = g.b(((DataInputStream)object).readByte());
                if (g3 == null) continue;
                c2.v.addElement(g3);
            }
            n7 = ((DataInputStream)object).readByte();
            for (n8 = 0; n8 < n7; ++n8) {
                s s5 = s.a(((DataInputStream)object).readByte(), ((DataInputStream)object).readByte());
                if (s5 == null) continue;
                c2.w.addElement(s5);
            }
            c2.c();
        }
        n3 = ((DataInputStream)object).readByte();
        if (bl) {
            aa.a(-1, n3, true);
        }
        for (n2 = 0; n2 < n3; ++n2) {
            aa.d[n2] = null;
        }
        aa.e = n3;
        byte by15 = ((DataInputStream)object).readByte();
        n2 = by15;
        if (by15 > 0) {
            byte[] byArray = new byte[n2];
            ((DataInputStream)object).read(byArray);
            for (int i2 = 0; i2 < n2; ++i2) {
                aa.a(i2, byArray[i2]);
            }
        }
        this.bs = ((DataInputStream)object).readByte();
        byte by16 = ((DataInputStream)object).readByte();
        if (by16 > 0) {
            this.bt = new byte[by16];
            ((DataInputStream)object).read(this.bt);
        }
        ((FilterInputStream)object).close();
        if (bl) {
            return;
        }
        this.b(this.Z, this.aa);
        this.m = r.a(this.m);
        l.b(this.j(), 0);
    }

    public final void a(byte[] byArray, boolean bl) {
        if (byArray == null) {
            return;
        }
        j.b = null;
        i.L.a(this);
        this.aW = true;
        i.L.h();
        if (bl) {
            aa.c();
            this.b(byArray, true);
            this.a(false);
            this.I = true;
            this.J = true;
        } else {
            this.aX = true;
            boolean bl2 = this.C == 4;
            byte by = this.aJ;
            this.A();
            this.b(byArray, false);
            if (bl2 || by != this.aJ) {
                this.B();
            }
            this.H();
            this.I = true;
        }
        this.aX = false;
        this.aW = false;
        if (!bl) {
            this.D = 0;
        }
        this.b();
    }

    public final void a(int n2, boolean bl) {
        try {
            if (!bl) {
                ao = this.c(bl);
                l.a("jijia", 1, ao);
                ao = null;
            } else {
                l.a("jijia", n2 + 2, this.c(bl));
                Object object = this;
                String string = r.a((int)((r)object).bp, false, (int)((r)object).V);
                if ((((r)object).V & 0x10) != 0) {
                    string = i.b(8);
                }
                object = Calendar.getInstance();
                ((Calendar)object).setTime(new Date(System.currentTimeMillis()));
                int n3 = ((Calendar)object).get(1);
                int n4 = ((Calendar)object).get(5);
                int n5 = ((Calendar)object).get(2);
                int n6 = ((Calendar)object).get(11);
                int n7 = ((Calendar)object).get(12);
                String string2 = "" + n7;
                if (n7 < 10) {
                    string2 = "0" + n7;
                }
                r.am[n2] = string = string + "\n" + n3 + "-" + (n5 + 1) + "-" + n4 + " " + n6 + ":" + string2;
                r.an[n2] = this.ah;
                r.bW[n2] = this.ah;
                r.bX[n2] = this.V;
                j.b.b(am[n2]);
            }
            l.a("jijia", 0, r.m());
            i.L.a(this);
            this.ca = this.C;
            this.aS = 0;
            this.C = (byte)17;
            this.b();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    private final void e(Graphics graphics) {
        graphics.setClip(this.O - 88, 0, 176, 80);
        graphics.setColor(3413004);
        graphics.fillRect(this.O - 88, 0, 176, 80);
        this.cm.b(graphics, this.O, 80);
        if (this.aS > 0) {
            if (this.aS <= 4) {
                graphics.setColor(16773500);
                graphics.fillArc(this.O - 35, 70 - (this.aS << 1), 70, 70, 0, 360);
            } else {
                if ((this.aS & 1) == 0) {
                    graphics.setColor(0xFFFBCF);
                } else {
                    graphics.setColor(16747008);
                }
                graphics.fillRect(this.O - 88, 0, 176, 80);
            }
        }
        graphics.setClip(0, 0, this.M, this.N);
    }

    private void f(Graphics graphics) {
        graphics.setFont(l.f);
        this.d(graphics);
        if (this.cm != null) {
            if (!cg && (this.cj == 2 && this.ba >= 40 || this.cj != 2 && this.ba >= 6)) {
                this.e(graphics);
            } else if (!(this.ck == 2 && cg || this.cj == 2 && !cg)) {
                if (this.ck == 3 && cg || this.cj == 3 && !cg) {
                    this.e(graphics);
                } else {
                    this.e(graphics);
                }
            }
        }
        graphics.setClip(0, 0, this.M, this.N);
        int n2 = this.ba;
        if (cg && this.ck == 2 && (n2 -= 24) < 0) {
            n2 = 0;
        }
        int n3 = this.cb;
        for (int i2 = this.ce; i2 < this.ce + this.cd && i2 < this.ci.length && n3 < this.N - this.cf; n3 += this.cf, ++i2) {
            int n4 = this.cf;
            if (n3 < this.cc + this.cf) {
                n4 = n3 - this.cc;
            } else if (n3 + this.cf > this.N - this.cf) {
                n4 = this.N - this.cf - n3;
            }
            n4 = n4 < this.cf ? r.a(0, 0xFFFFFF, n4, this.cf) : 0xFFFFFF;
            if (cg) {
                n4 = r.a(0, n4, n2, 6);
            }
            graphics.setColor(n4);
            l.b(graphics, this.ci[i2], this.O, n3 + 3, 17);
        }
    }

    public final void a(c c2, String string) {
        this.cj = 5;
        this.ca = this.C;
        if (c2 != null) {
            this.cp = c2;
            this.cp.D.y = 1;
            this.cp.D.a(this.cp, this.cp.r, (byte)3, true);
            this.cp.D.w = (byte)3;
            this.cp.D.m = 1;
            this.cp.D.h = 0;
            this.cp.D.i = 0;
            this.cp.D.x = (byte)8;
            this.co = r.d(c2.a());
        }
        this.cf = l.h;
        this.cc = c2 != null ? (this.co != null ? this.co.b : 36) : 0;
        this.cd = (this.N - this.cc) / this.cf;
        this.ci = i.a(string, this.M, l.g);
        this.ce = 0;
        ch = 0;
        cg = false;
        i.L.j();
        this.c((byte)35);
    }

    private void g(Graphics graphics) {
        this.d(graphics);
        if (i.L.a != this) {
            return;
        }
        graphics.setFont(l.g);
        if (this.cp != null) {
            this.cp.D.a(graphics, this.M - 18 - 5, this.N);
            graphics.setClip(0, 0, this.M, this.N);
            if (this.co != null) {
                this.co.a(graphics, 0, this.N, 36);
            }
        }
        if (this.cj > 0) {
            return;
        }
        if (ch >= 108) {
            return;
        }
        int n2 = this.ci.length - this.ce;
        int n3 = 0;
        if (n2 < this.cd) {
            n3 = (this.cd - n2) * this.cf >> 1;
        }
        for (n2 = 0; n2 < this.cd; ++n2) {
            int n4 = 0xFFFFFF;
            if (ch < 24) {
                n4 = r.a(0, n4, ch, 24);
            }
            if (ch >= 84 && ch < 108) {
                n4 = r.a(n4, 0, ch - 84, 24);
            }
            graphics.setColor(n4);
            if (n2 + this.ce < this.ci.length) {
                graphics.drawString(this.ci[n2 + this.ce], this.O, n3, 17);
            }
            n3 += this.cf;
        }
    }

    public static o a(o o2, int n2, int n3, int n4, int n5, int n6, int n7, byte by) {
        by = (byte)6;
        n7 = 0;
        n6 = -1;
        boolean bl = false;
        n5 = 0;
        o o3 = o2;
        o o4 = null;
        o4 = o3 != null ? new o(o3) : new o(0, 0);
        o4.a = by;
        o4.m = n6;
        o4.o = (short)n7;
        o4.p = (byte)n4;
        o4.q = (byte)n5;
        o4.k = 0;
        o4.s = true;
        o3 = o4;
        o3.a(n2, n3);
        aq.addElement(o3);
        return o3;
    }

    private void D() {
        if (this.q != null && this.q.A == 0) {
            int n2;
            if (this.cr) {
                boolean bl = true;
                if (af.a((int)this.q.l, (int)this.q.m, (byte)0) == 1) {
                    bl = false;
                }
                if (bl) {
                    int n3;
                    c c2 = this.q;
                    r r2 = this;
                    if (ct != null) {
                        byte by = 0;
                        int n4 = 0;
                        byte by2 = 0;
                        by = 0;
                        for (int i2 = 0; i2 < ct.length; ++i2) {
                            by2 = ct[i2][0];
                            by = ct[i2][1];
                            n4 = ct[i2][2];
                            if (c2.l != by || c2.m != n4) continue;
                            int n5 = i2;
                            n4 = 2;
                            r r3 = r2;
                            if (!((r3.cs[n4] & 1 << n5) == 0)) break;
                            if (by2 == 2 || by2 == 4) {
                                int n6 = (ct[i2][3] & 0xFF) << 24 | (ct[i2][4] & 0xFF) << 16 | (ct[i2][5] & 0xFF) << 8 | ct[i2][6] & 0xFF;
                                c.a(n6);
                                r2.a(i.b(32), n6 + i.b(33), c2, null, 0xFFFF00, -1);
                                r2.f(2, i2);
                                n3 = 1;
                            } else {
                                if (by2 != 1 && by2 != 3) break;
                                byte by3 = ct[i2][3];
                                if (by3 < 0) {
                                    r2.a(null, i.b(7), c2, null, 0xFFFF00, -1);
                                    r2.f(2, i2);
                                    n3 = 1;
                                } else {
                                    ab ab2 = ab.a(by3);
                                    boolean bl2 = r2.a(c2, ab2);
                                    if (!bl2) break;
                                    r2.f(2, i2);
                                    n3 = 1;
                                }
                            }
                            break;
                        }
                    } else {
                        n3 = n2 = 0;
                    }
                    if (n3 != 0) {
                        for (int i3 = this.bi.size() - 1; i3 >= 0; --i3) {
                            byte[] byArray = (byte[])this.bi.elementAt(i3);
                            if (byArray[0] != this.q.l || byArray[1] != this.q.m) continue;
                            this.bi.removeElementAt(i3);
                        }
                    }
                    this.a((int)this.q.l, (int)this.q.m);
                }
            }
            boolean bl = true;
            n2 = this.m.size();
            for (int i4 = 0; i4 < n2; ++i4) {
                c c3 = (c)this.m.elementAt(i4);
                if (c3 == null || c3.d((byte)1) || c3.A != 0 || c3.C == 2) continue;
                bl = false;
                break;
            }
            if (bl) {
                this.x();
            }
        }
        this.cq = false;
        this.cr = false;
        this.q = null;
    }

    public final boolean a(int n2, int n3) {
        boolean bl = false;
        try {
            int n4;
            for (n4 = 0; n4 < this.ae; ++n4) {
                byte by;
                byte by2;
                af af2 = af.a(this.ad[n4][n3][n2]);
                if (af2 == null || af2.b == null || (by2 = af2.b[0]) == 0 || by2 == 4) continue;
                if (by2 == 2) {
                    bl = true;
                }
                if (by2 == 1) {
                    this.bi.addElement(new byte[]{(byte)n2, (byte)n3});
                }
                this.ad[n4][n3][n2] = by = af2.b[1];
            }
            for (n4 = 0; n4 < this.cU.length; ++n4) {
                this.cU[n4] = true;
            }
            return bl;
        }
        catch (Exception exception) {
            return false;
        }
    }

    public final boolean a(c c2, ab ab2) {
        if (c2 == null || ab2 == null) {
            return false;
        }
        if (ab.a(ab2)) {
            this.a(i.b(32), ab2.a.e, c2, c.c(ab2), 0xFFFF00, -1);
            return true;
        }
        this.a(null, i.a(42, i.b(38)), c2, c.c(ab2), 0xFFFF00, -1);
        return false;
    }

    private void f(int n2, int n3) {
        this.cs[2] = this.cs[2] | 1 << n3;
    }

    public final void b(int n2, int n3) {
        this.c(n2, n3);
        this.g(n2 * 24 + 12, n3 * 24 + 12);
    }

    private void g(int n2, int n3) {
        this.X = this.g(n2);
        this.Y = this.h(n3);
    }

    public final void c(int n2, int n3) {
        this.Z = n2;
        this.aa = n3;
        this.k.a(n2 * 24, n3 * 24);
        this.r = this.d(this.Z, this.aa);
    }

    private void h(int n2, int n3) {
        int n4;
        this.ar = true;
        n2 = this.g(n2);
        n3 = this.h(n3);
        n3 -= this.Y;
        if ((n2 -= this.X) != 0) {
            n4 = n2 / 2;
            if (n2 < 0) {
                if (n4 > -this.cu) {
                    n4 = -this.cu;
                } else if (n4 < -this.cv) {
                    n4 = -this.cv;
                }
            } else if (n4 < this.cu) {
                n4 = this.cu;
            } else if (n4 > this.cv) {
                n4 = this.cv;
            }
            this.X += n4;
            this.ar = false;
        }
        if (n3 != 0) {
            n4 = n3 / 2;
            if (n3 < 0) {
                if (n4 > -this.cu) {
                    n4 = -this.cu;
                } else if (n4 < -this.cv) {
                    n4 = -this.cv;
                }
            } else if (n4 < this.cu) {
                n4 = this.cu;
            } else if (n4 > this.cv) {
                n4 = this.cv;
            }
            this.Y += n4;
            this.ar = false;
        }
    }

    private int g(int n2) {
        if (this.bj > this.A) {
            if ((n2 = this.aG - n2) > 0) {
                n2 = 0;
            } else if (n2 < this.A - this.bj) {
                n2 = this.A - this.bj;
            }
        } else {
            n2 = (this.A - this.bj) / 2;
        }
        return n2;
    }

    private int h(int n2) {
        if (this.bk > this.B) {
            if ((n2 = this.aH - n2) > 0) {
                n2 = 0;
            } else if (n2 < this.B - this.bk) {
                n2 = this.B - this.bk;
            }
        } else {
            n2 = (this.B - this.bk) / 2;
        }
        return n2;
    }

    public final c d(int n2, int n3) {
        if (this.cw != null) {
            if (n2 < 0 || n2 >= this.ag) {
                return null;
            }
            if (n3 < 0 || n3 >= this.af) {
                return null;
            }
            return this.cw[n2][n3];
        }
        int n4 = this.m.size();
        for (int i2 = 0; i2 < n4; ++i2) {
            byte by;
            byte by2;
            c c2 = (c)this.m.elementAt(i2);
            if (c2.C == 1) {
                by2 = c2.n;
                by = c2.o;
            } else {
                by2 = c2.l;
                by = c2.m;
            }
            if (n2 != by2 || n3 != by || c2.d((byte)1)) continue;
            return c2;
        }
        return null;
    }

    public final c d(byte by) {
        int n2 = this.m.size();
        for (int i2 = 0; i2 < n2; ++i2) {
            c c2 = (c)this.m.elementAt(i2);
            if (c2.b() != by) continue;
            return c2;
        }
        return null;
    }

    private int b(int n2, int n3, byte by) {
        n2 = 0;
        int n4 = this.m.size();
        for (n3 = 0; n3 < n4; ++n3) {
            c c2 = (c)this.m.elementAt(n3);
            if (c2.d((byte)1) || 0 != c2.C || by != -1 && c2.A != by) continue;
            ++n2;
        }
        return n2;
    }

    public final c[] a(int n2, int n3, byte by) {
        Vector<c> vector = new Vector<c>();
        int n4 = this.m.size();
        for (int i2 = 0; i2 < n4; ++i2) {
            c c2 = (c)this.m.elementAt(i2);
            if (this.D != 20 && c2.d((byte)1) || n3 != -1 && n3 != c2.C || by != -1 && c2.A != by) continue;
            vector.addElement(c2);
        }
        Object[] objectArray = new c[vector.size()];
        vector.copyInto(objectArray);
        return objectArray;
    }

    private c[] c(int n2, int n3, byte by) {
        Vector<c> vector = new Vector<c>();
        int n4 = this.m.size();
        for (n3 = 0; n3 < n4; ++n3) {
            c c2 = (c)this.m.elementAt(n3);
            if (c2.d((byte)1) || by != -1 && this.E[c2.A] != this.E[by]) continue;
            vector.addElement(c2);
        }
        Object[] objectArray = new c[vector.size()];
        vector.copyInto(objectArray);
        return objectArray;
    }

    private void E() {
        if (this.D == 20) {
            return;
        }
        if (this.cx == 4) {
            if (this.cB != null || this.cC != null) {
                this.cx = (byte)5;
                if (this.cC != null) {
                    byte by = this.bd.m;
                    byte by2 = this.bd.n;
                    if (by2 != 99) {
                        this.o.a(this.aj, (int)this.o.l, (int)this.o.m, (int)by, (int)by2, null);
                    }
                } else {
                    if (c.a(this.o.r, 10) != 0) {
                        this.cx = (byte)8;
                    }
                    this.o.a(this.aj, (int)this.o.l, (int)this.o.m, -1, -1, null);
                }
                this.k.a(this.bZ[1]);
                if (this.cB != null) {
                    this.c(this.cB.l, this.cB.m);
                } else {
                    this.c(this.cC.l, this.cC.m);
                }
                this.K = true;
                this.J = true;
                this.aV = this.ab;
                return;
            }
            if (this.bf != null) {
                c.a(this.o, this.bf, false);
                this.bf = null;
                this.o.f();
                this.aV = this.ab;
                this.cx = (byte)6;
            } else {
                this.cx = 0;
            }
            this.o.f();
            this.o = null;
            return;
        }
        if (this.cx == 5) {
            if (this.ab - this.aV >= 500L) {
                if (this.cB != null) {
                    if (this.cB.C != 4 && c.a(this.o.r, 10) == 0) {
                        if (r.f(this.cB, this.o).size() > 1) {
                            this.a(this.cB, this, (byte)4);
                        } else {
                            this.cB.r = null;
                        }
                    }
                    this.a(this.o, this.cB);
                    this.aV = this.ab;
                    this.cx = (byte)6;
                } else if (this.cC != null) {
                    this.aC = null;
                    this.cx = (byte)7;
                    c.b(this.o, this.o.k - this.bd.e);
                    q q2 = new q();
                    new q().c = (byte)-99;
                    x x2 = new x(7);
                    new x(7).d = this.o;
                    x2.e = this.cC;
                    x2.c = this.bd;
                    q2.b = x2;
                    q.e.addElement(q2);
                    this.cC = null;
                    this.k.a(this.bZ[0]);
                }
                this.K = false;
                return;
            }
        } else if (this.cx == 8) {
            if (this.ab - this.aV >= 500L) {
                this.a(this.aj, 0);
                this.o.a(this.aj, (int)this.cB.l, (int)this.cB.m, -1, -1, this.o.r);
                this.aV = this.ab;
                this.cx = (byte)5;
                return;
            }
        } else {
            if (this.cx == 7) {
                if (q.b()) {
                    return;
                }
                this.cx = 0;
                this.D = 0;
                return;
            }
            if (this.cx == 6) {
                if (q.b()) {
                    this.aV = this.ab;
                    return;
                }
                if (this.ab - this.aV >= 300L) {
                    this.cB = null;
                    this.cx = 0;
                    this.D = 0;
                    return;
                }
            } else {
                Object object;
                if (this.cx == 2) {
                    return;
                }
                if (this.cx == 3) {
                    if (this.cy == 0) {
                        byte by = this.o.m;
                        byte by3 = this.o.l;
                        r r2 = this;
                        int n2 = by * 24 + 12;
                        r r3 = r2;
                        int n3 = by3 * 24 + 12;
                        if (r2.X == r3.g(n3) && r3.Y == r3.h(n2)) {
                            this.cy = 1;
                            this.aV = this.ab;
                            return;
                        }
                    } else if (this.cy == 1) {
                        if (this.ab - this.aV >= 100L) {
                            if (this.cz == this.o.l && this.cA == this.o.m) {
                                this.cy = 3;
                            } else {
                                this.K = true;
                                this.cy = 2;
                            }
                            this.aV = this.ab;
                            return;
                        }
                    } else if (this.cy == 2) {
                        if (this.ab - this.aV >= 200L) {
                            this.Z = this.cz;
                            this.aa = this.cA;
                            this.k.a(this.cz * 24, this.cA * 24);
                            this.cy = 3;
                            this.aV = this.ab;
                            return;
                        }
                    } else if (this.cy == 3 && this.ab - this.aV >= 200L) {
                        Vector vector = this.o.a(this.Z, this.aa, true);
                        q.a(this.o, vector, (byte)0);
                        int n4 = vector.size();
                        c.b(this.o, this.o.k - n4);
                        this.K = false;
                        this.cx = (byte)2;
                        this.cy = 0;
                        this.D = (byte)2;
                    }
                    return;
                }
                for (int i2 = this.cM.size() - 1; i2 >= 0; --i2) {
                    object = (c)this.cM.elementAt(i2);
                    if (object == null || !((c)object).d((byte)1)) continue;
                    this.cM.removeElement(object);
                }
                if (this.cM.size() == 0) {
                    this.cD = null;
                    this.cE = null;
                    this.cM = null;
                    this.cB = null;
                    this.cC = null;
                    this.cG = null;
                    this.cw = null;
                    this.as = true;
                    this.x();
                    return;
                }
                c c2 = this.cF;
                if (c2 == null) {
                    c2 = (c)this.cM.elementAt(0);
                }
                try {
                    int n5;
                    int n6;
                    int n7;
                    int n8;
                    int n9;
                    int n10;
                    Object object2;
                    int n11;
                    int n12;
                    int n13;
                    int n14;
                    c c3 = c2;
                    object = this;
                    this.o = c3;
                    ((r)object).J = true;
                    super.a(((r)object).aj, 0);
                    ((r)object).o.a(((r)object).aj);
                    ((r)object).K = false;
                    ((r)object).n = null;
                    ((r)object).n = new c[((r)object).ag][((r)object).af];
                    int n15 = ((r)object).m.size();
                    for (n14 = 0; n14 < n15; ++n14) {
                        c c4 = (c)((r)object).m.elementAt(n14);
                        if (c4.d((byte)1)) continue;
                        n13 = c4.l;
                        n12 = c4.m;
                        ((r)object).n[n13][n12] = c4;
                    }
                    ((r)object).cw = ((r)object).n;
                    ((r)object).cD = super.c(-1, -1, ((r)object).F);
                    ((r)object).cE = super.c(-1, -1, ((r)object).F == 2 ? (byte)0 : 2);
                    n15 = 0;
                    n13 = ((r)object).cE.length + ((r)object).cD.length;
                    ((r)object).cG = new int[n13][5];
                    ((r)object).cH = 0;
                    int n16 = 10000;
                    n14 = 10000;
                    n13 = 10000;
                    ((r)object).cI = -1;
                    ((r)object).cJ = -1;
                    n12 = 0;
                    for (n11 = 0; n11 < c3.u.size(); ++n11) {
                        object2 = (g)c3.u.elementAt(n11);
                        if (((g)object2).p <= 0) continue;
                        n12 = 1;
                        break;
                    }
                    for (n11 = 0; n11 < ((r)object).cD.length + ((r)object).cE.length; ++n11) {
                        object2 = null;
                        if (n11 >= ((r)object).cD.length) {
                            object2 = ((r)object).cE[n11 - ((r)object).cD.length];
                            if (object2 != null) {
                                int[] nArray = ((r)object).cG[n15];
                                nArray[2] = nArray[2] + (c.a((c)object2, (int)((c)object2).l, (int)((c)object2).m, null) << 1);
                            }
                        } else {
                            object2 = ((r)object).cD[n11];
                        }
                        if (object2 != null) {
                            ((r)object).cG[n15][0] = ((c)object2).l;
                            ((r)object).cG[n15][1] = ((c)object2).m;
                            if (((r)object).E[((c)object2).A] == ((r)object).E[((r)object).F]) {
                                c[] cArray = super.a((c)object2, 1, 3, (byte)0, null);
                                for (n10 = 0; n10 < cArray.length; ++n10) {
                                    if (cArray[n10].C == 4) continue;
                                    int[] nArray = ((r)object).cG[n15];
                                    nArray[2] = nArray[2] + c.a(cArray[n10], (int)cArray[n10].l, (int)cArray[n10].m, (c)object2);
                                }
                            }
                            if (((r)object).cG[n15][2] > 0) {
                                int[] nArray = ((r)object).cG[n15];
                                nArray[4] = nArray[4] + c.a((c)object2, (int)((c)object2).l, (int)((c)object2).m, null);
                                int[] nArray2 = ((r)object).cG[n15];
                                nArray2[4] = nArray2[4] + ((c)object2).J;
                                if (((r)object).cG[n15][2] > ((r)object).cH) {
                                    ((r)object).cH = ((r)object).cG[n15][2];
                                }
                                ((r)object).cG[n15][3] = Math.abs(((c)object2).l - c3.l) + Math.abs(((c)object2).m - c3.m);
                                if (((r)object).cG[n15][3] < 1) {
                                    ((r)object).cG[n15][3] = 1;
                                }
                                if (((r)object).cG[n15][3] < n13) {
                                    n13 = ((r)object).cG[n15][3];
                                }
                                if (((r)object).E[((c)object2).A] == ((r)object).E[c3.A]) {
                                    if (((r)object).cG[n15][3] < n14) {
                                        n14 = ((r)object).cG[n15][3];
                                    }
                                } else if (((r)object).cG[n15][3] < n16) {
                                    n16 = ((r)object).cG[n15][3];
                                }
                            } else {
                                ((r)object).cG[n15][2] = -6666;
                            }
                        } else {
                            ((r)object).cG[n15][2] = -6666;
                        }
                        ++n15;
                    }
                    n11 = -1;
                    int n17 = -6666;
                    int n18 = 10000;
                    for (n10 = 0; n10 < n15; ++n10) {
                        if (((r)object).cG[n10][2] <= -6666) continue;
                        if (((r)object).cG[n10][2] > 0) {
                            ((r)object).cG[n10][2] = n12 != 0 ? ((r)object).cG[n10][2] * (((r)object).cG[n10][3] - n13) / ((r)object).cG[n10][3] : ((r)object).cG[n10][2] * n13 / ((r)object).cG[n10][3];
                        }
                        int[] nArray = ((r)object).cG[n10];
                        nArray[2] = nArray[2] - ((r)object).cG[n10][4];
                        if (n12 == 0) {
                            if (((r)object).cG[n10][2] <= n17) continue;
                            n17 = ((r)object).cG[n10][2];
                            n11 = n10;
                            continue;
                        }
                        if (((r)object).cG[n10][2] >= n18) continue;
                        n18 = ((r)object).cG[n10][2];
                        n11 = n10;
                    }
                    if (n11 != -1) {
                        n10 = c.a(c3, (int)c3.l, (int)c3.m, null);
                        if (n11 < ((r)object).cD.length) {
                            ((r)object).cD[n11].J += n10;
                        } else {
                            ((r)object).cE[n11 - ((r)object).cD.length].J += n10;
                        }
                        ((r)object).cI = ((r)object).cG[n11][0];
                        ((r)object).cJ = ((r)object).cG[n11][1];
                        super.a(((r)object).bE, 0);
                        c.a(((r)object).bE, ((r)object).cI, ((r)object).cJ, 10, -1, c3.z.b, ((r)object).F, false, c3.k);
                    }
                    n10 = -10000;
                    n14 = 0;
                    n15 = 0;
                    n13 = -1;
                    ((r)object).cz = c3.l;
                    ((r)object).cA = c3.m;
                    for (n12 = 0; n12 < c3.t.size(); ++n12) {
                        ab ab2 = (ab)c3.t.elementAt(n12);
                        if (!ab2.a() || ab2.e > 0) continue;
                        c.b(c3, c3.k - 2);
                        ab2.a(0, true);
                        if (c3.k < 2) break;
                    }
                    n12 = c3.k;
                    int n19 = 0;
                    n14 = 1;
                    if (s.a(c3, 14)) {
                        n14 = 0;
                    }
                    n11 = 1;
                    if (s.a(c3, 15)) {
                        n11 = 0;
                    }
                    n17 = 0;
                    if (s.a(c3, 6)) {
                        n17 = 1;
                    }
                    if (n14 != 0) {
                        for (n18 = 0; n18 < c3.u.size(); ++n18) {
                            g g2 = (g)c3.u.elementAt(n18);
                            if (c3.k < g2.e || g2.p <= 0 || n19 >= true) continue;
                            ++n19;
                            int n20 = ((r)object).aj.length;
                            for (n14 = 0; n14 < n20; ++n14) {
                                int n21 = ((r)object).aj[n14].length;
                                for (n9 = 0; n9 < n21; ++n9) {
                                    c c5;
                                    if (((r)object).aj[n14][n9] <= 0 || (c5 = ((r)object).d(n9, n14)) != null && c5 != c3 || c3.c == 2 && c5 != c3) continue;
                                    n8 = Math.abs(n9 - c3.l) + Math.abs(n14 - c3.m);
                                    c.b(c3, n12 - n8);
                                    if (c3.k < g2.e) continue;
                                    n7 = g2.m;
                                    byte by = g2.n;
                                    ((r)object).z = by == 99 ? ((r)object).cD : c3.a(null, n9, n14, n7, (int)by, (byte)2);
                                    if (((r)object).z == null) continue;
                                    for (n6 = 0; n6 < ((r)object).z.length; ++n6) {
                                        if (((r)object).z[n6] == c3 || ((r)object).z[n6].i == ((r)object).z[n6].j || (n5 = super.a(c3, null, n9, n14, null, ((r)object).z[n6])) <= n10) continue;
                                        ((r)object).cB = null;
                                        ((r)object).cC = ((r)object).z[n6];
                                        ((r)object).bd = g2;
                                        n10 = n5;
                                        ((r)object).cz = n9;
                                        ((r)object).cA = n14;
                                    }
                                }
                            }
                        }
                    }
                    c3.k = (byte)n12;
                    while (n15 < c3.t.size() && n15 < 4) {
                        ab ab3 = (ab)c3.t.elementAt(n15);
                        int n22 = n15++;
                        ab ab4 = ab3;
                        ab ab5 = null;
                        if (c.a(c3, ab3, (byte)0)) {
                            ab5 = ab3;
                        }
                        if (!c.a(c3, ab3, (byte)3)) {
                            ab4 = null;
                        }
                        if (n11 == 0) {
                            ab4 = null;
                        }
                        if (ab3.a() && ab3.e <= 0) {
                            ab4 = null;
                        }
                        int n23 = ((r)object).aj.length;
                        for (n14 = 0; n14 < n23; ++n14) {
                            n7 = ((r)object).aj[n14].length;
                            for (n8 = 0; n8 < n7; ++n8) {
                                int n24;
                                byte by;
                                c c6;
                                if (((r)object).aj[n14][n8] <= 0 || (c6 = ((r)object).d(n8, n14)) != null && c6 != c3 || c3.c == 2 && c6 != c3) continue;
                                n6 = Math.abs(n8 - c3.l) + Math.abs(n14 - c3.m);
                                c.b(c3, n12 - n6);
                                n5 = 1;
                                if (n17 != 0) {
                                    if (c6 != c3) {
                                        n5 = 0;
                                    }
                                } else if (c.a(ab4, 9) == 1 && !s.a(c3, 5) && c6 != c3) {
                                    n5 = 0;
                                }
                                if (ab4 != null && c3.k >= ab4.a.h && n5 != 0) {
                                    c3.r = ab4;
                                    c[] cArray = c3.a(ab4, n8, n14, c.a(ab4, 4), c.a(ab4, 5), (byte)0);
                                    for (int i3 = 0; i3 < cArray.length; ++i3) {
                                        n9 = super.a(c3, ab4, n8, n14, cArray[i3], null);
                                        if (n9 <= n10) continue;
                                        ((r)object).cC = null;
                                        ((r)object).cB = cArray[i3];
                                        n10 = n9;
                                        n13 = n22;
                                        ((r)object).cz = n8;
                                        ((r)object).cA = n14;
                                    }
                                }
                                if (ab5 != null && c3.k >= ab5.a.h && (by = c.b(ab5, 2)) > 0 && c3.i != c3.j && (n24 = super.a(c3, ab5, n8, n14, null, null)) > n10) {
                                    ((r)object).cB = null;
                                    ((r)object).cC = null;
                                    ((r)object).bf = ab5;
                                    n10 = n24;
                                    ((r)object).cz = n8;
                                    ((r)object).cA = n14;
                                }
                                if ((n19 = super.a(c3, ab4, n8, n14, null, null)) <= n10) continue;
                                ((r)object).cB = null;
                                ((r)object).cC = null;
                                n10 = n19;
                                ((r)object).cz = n8;
                                ((r)object).cA = n14;
                            }
                        }
                    }
                    c3.k = (byte)n12;
                    if (c3.c == 1) {
                        if (((r)object).cB == null && ((r)object).cC == null) {
                            ((r)object).cz = c3.l;
                            ((r)object).cA = c3.m;
                        } else {
                            c3.c = 0;
                        }
                    }
                    if (n13 != -1) {
                        ab ab6 = (ab)c3.t.elementAt(n13);
                        c3.a(ab6);
                    }
                    ((r)object).cF = null;
                    c c7 = ((r)object).d(((r)object).cz, ((r)object).cA);
                    if (c7 != null && c7 != c3) {
                        ((r)object).cF = c7;
                        ((r)object).cx = 0;
                    } else {
                        int n25 = Math.abs(c3.l - ((r)object).Z);
                        int n26 = Math.abs(c3.m - ((r)object).aa);
                        if (n25 >= 6 || n26 >= 6) {
                            ((r)object).b((int)c3.l, c3.m);
                        } else {
                            ((r)object).c(c3.l, c3.m);
                        }
                        ((r)object).p = c3;
                        ((r)object).cx = (byte)3;
                    }
                }
                catch (Exception exception) {}
                if (this.cF == null) {
                    this.cM.removeElement(c2);
                }
            }
        }
    }

    private int a(c c2, ab ab2, int n2, int n3, c c3, c c4) {
        int n4;
        int n5;
        int n6 = 0;
        if (this.cI != -1) {
            if (this.bE[n3][n2] > 0) {
                n6 = 0 + (100 + 10 * this.bE[n3][n2]);
            } else {
                n5 = Math.abs(this.cI - c2.l) + Math.abs(this.cJ - c2.m);
                n4 = Math.abs(this.cI - n2) + Math.abs(this.cJ - n3);
                if (c2.d[2] > 0) {
                    n6 = 0 + 100 * (n5 - n4) / c2.d[2];
                }
                if (af.a(c2.z.b, n2, n3) <= 1) {
                    n6 += 20;
                }
            }
        }
        if (c3 != null) {
            if (c3.C == 4) {
                n6 -= 250;
            } else {
                c[] cArray;
                n5 = 0;
                for (n4 = 0; n4 < c3.t.size(); ++n4) {
                    cArray = (c[])c3.t.elementAt(n4);
                    if (!c.a(c3, (ab)cArray, (byte)3)) continue;
                    c3.r = cArray;
                    if (!c3.a((ab)cArray, c2, n2, n3)) continue;
                    n5 = 1;
                    break;
                }
                if (n5 == 0) {
                    n6 += c.a(c2, n2, n3, c3) << 1;
                } else {
                    n4 = c.a(c2, n2, n3, c3) - c.a(c3, n2, n3, c2);
                    if (n4 < 0) {
                        n4 = 0;
                    }
                    n6 += (n4 += c.a(c2, n2, n3, c3));
                }
                if (ab2 != null) {
                    n6 += c.a(ab2, 0) * c.a(ab2, 1) * c.a(ab2, 2) / 100;
                }
                if (c.a(ab2, 10) != 0) {
                    this.s = c2;
                    n4 = 4;
                    if (s.a(this.s, 0)) {
                        n4 = 2;
                    }
                    cArray = this.a(c3, -1, -1, (byte)n4, ab2);
                    for (int i2 = 0; i2 < cArray.length; ++i2) {
                        if (this.E[cArray[i2].A] != this.E[c2.A]) {
                            n6 += 300;
                            continue;
                        }
                        n6 -= 1000;
                    }
                }
            }
        }
        if (c4 != null) {
            if (c4.q.b == 5) {
                n6 += 600;
            }
            n6 += 200 + (c4.j - c4.i) * 5;
        }
        if (ab2 != null && (n5 = c.b(ab2, 2) * 10) > 0) {
            n4 = c2.j - c2.i;
            if (n4 >= n5) {
                n6 += 5000;
            }
            n6 += n4 + 40;
        }
        n6 += af.c(n2, n3) << 5;
        n6 += af.b(n2, n3) << 1;
        if (c2.i < c2.j && af.d(n2, n3) > 0) {
            n6 += c2.j - c2.i;
        }
        if (this.bE[n3][n2] > 0) {
            n5 = this.bE[n3][n2];
            n4 = 10 - (c2.d[2] + 1) / 2;
            if (n5 > n4) {
                n5 = n4;
            }
            n6 += 50 + n5 * 100 / n4;
        } else if (this.cI != -1) {
            n5 = Math.abs(this.cI - c2.l) + Math.abs(this.cJ - c2.m);
            n4 = Math.abs(this.cI - n2) + Math.abs(this.cJ - n3);
            if (c2.d[2] > 0) {
                n6 += 50 * (n5 - n4) / c2.d[2];
            }
        }
        if (c2.d[2] > 0) {
            n6 += 20 * (Math.abs(n2 - c2.l) + Math.abs(n3 - c2.m)) / c2.d[2];
        }
        return n6;
    }

    private void F() {
        c[] cArray;
        if (this.F == 0) {
            this.cK = (byte)this.Z;
            this.cL = (byte)this.aa;
        }
        this.F = (byte)((this.F + 1) % this.aK);
        if (this.F == 0) {
            this.G = (byte)(this.G + 1);
            this.dh = (byte)(this.dh + 1);
        }
        if (this.aR[this.F] == 2) {
            this.F();
            return;
        }
        for (int i2 = this.m.size() - 1; i2 >= 0; --i2) {
            cArray = (c[])this.m.elementAt(i2);
            ((c[])this.m.elementAt(i2)).C = 0;
            cArray.J = 0;
            cArray.f((byte)7);
            if (this.F != 0) continue;
            cArray.f((byte)4);
            cArray.f((byte)6);
        }
        if (this.aR[this.F] == 1) {
            c c2 = this.d((byte)0);
            if (c2 != null && !c2.d((byte)1)) {
                this.cK = c2.l;
                this.cL = c2.m;
            }
            this.c(this.cK, this.cL);
        }
        if (this.aR[this.F] == 0) {
            r r2 = this;
            cArray = r2.a(-1, 0, r2.F);
            r2.cM = new Vector(cArray.length);
            for (int i3 = 0; i3 < cArray.length; ++i3) {
                int n2;
                for (n2 = 0; n2 < i3; ++n2) {
                    c c3 = (c)r2.cM.elementAt(n2);
                    int n3 = af.b(c3.z.b);
                    int n4 = af.b(cArray[i3].z.b);
                    if (c3.q.b == 5) {
                        n3 = 100;
                    }
                    if (cArray[i3].q.b == 5) {
                        n4 = 100;
                    }
                    if (n4 >= n3 && (n4 != n3 || cArray[i3].j - cArray[i3].i >= c3.j - c3.i)) continue;
                    r2.cM.insertElementAt(cArray[i3], n2);
                    break;
                }
                if (n2 != i3) continue;
                r2.cM.addElement(cArray[i3]);
            }
            r2.cy = 0;
            r2.cx = 0;
        }
        if (this.b(-1, 0, this.F) <= 0) {
            this.F();
        }
    }

    private void G() {
        for (int i2 = 0; i2 < this.m.size(); ++i2) {
            int n2;
            int n3;
            c c2 = (c)this.m.elementAt(i2);
            if (c2.d((byte)1) || c2.i <= 0) continue;
            if (this.E[this.F] == this.E[c2.A]) {
                for (n3 = c2.w.size() - 1; n3 >= 0; --n3) {
                    s s2 = (s)c2.w.elementAt(n3);
                    s2.b = (byte)(s2.b - 1);
                    if (s2.b > 0) continue;
                    c2.w.removeElement(s2);
                }
                c.b(c2, c2.k + c.b(c2, (byte)10));
            }
            n3 = af.d(c2.l, c2.m);
            if ((n3 = c2.j * n3 / 100) == 0) continue;
            if (this.E[this.F] == this.E[c2.A]) {
                if (n3 <= 0) continue;
                if (c2.i + n3 > c2.j) {
                    n3 = c2.j - c2.i;
                }
                c2.i = (short)(c2.i + n3);
                if (n3 == 0) continue;
                int n4 = c2.D.h + 12;
                n2 = c2.D.i - 6;
                x.a(false, c2, (byte)n3, c2.i, null, true, n4, n2, 0, -4);
                continue;
            }
            if (n3 >= 0 || c2.i <= 1) continue;
            if (c2.i + n3 <= 1) {
                n3 = 1 - c2.i;
            }
            c2.i = (short)(c2.i + n3);
            int n5 = c2.D.h + 12;
            n2 = c2.D.i - 6;
            x.a(false, c2, (byte)n3, c2.i, null, true, n5, n2, 0, -4);
        }
    }

    public static Vector a(Vector vector) {
        int n2 = vector.size();
        Vector<c> vector2 = new Vector<c>();
        for (int i2 = 0; i2 < n2; ++i2) {
            int n3;
            c c2 = (c)vector.elementAt(i2);
            for (n3 = 0; n3 < vector2.size(); ++n3) {
                c c3 = (c)vector2.elementAt(n3);
                if (c2.D.i < c3.D.i) {
                    vector2.insertElementAt(c2, n3);
                    break;
                }
                if (c2.D.i != c3.D.i || c2.D.h >= c3.D.h) continue;
                vector2.insertElementAt(c2, n3);
                break;
            }
            if (n3 != vector2.size()) continue;
            vector2.addElement(c2);
        }
        return vector2;
    }

    public final void b(int n2, boolean bl) {
        if (this.at) {
            return;
        }
        this.at = true;
        this.cN = false;
        this.cO = this.ab;
        this.cP = n2;
    }

    public final void e(int n2, int n3) {
        this.au = true;
        this.cR = 0;
        this.cQ = n2;
    }

    public final boolean a(z z2, int n2, int n3) {
        if (z2 == null) {
            return false;
        }
        n2 = z2.h + n2 + 12 - 18;
        int n4 = z2.i + n3 + 24 - 36;
        n3 = this.A;
        int n5 = this.B;
        return z.a(n2, n4, 36, 36, 0, 0, n3, n5);
    }

    public final a a(String string, String string2, int n2, int n3) {
        int n4 = 1;
        n4 = 15;
        n4 = 0;
        n4 = -1;
        i i2 = this;
        a a2 = new a(10, 0, 15);
        int n5 = i2.M;
        a2.a(string, string2, n5, -1);
        a2.a(i2.O, n2 / 2, 3);
        a2.b = i2;
        a2.x = n3;
        a2.i = 0x395959;
        a2.h = 0x395959;
        a2.K = false;
        i2 = a2;
        r.a((a)i2, true);
        return a2;
    }

    public final a a(String string, i i2, i i3, int n2) {
        a a2 = new a(10, 12, 15);
        a2.a(null, string, i4.M, -1);
        a2.a(i4.O, i4.P, 3);
        a2.x = 1200;
        a2.g = 0xFFFF00;
        a2.h = 0x395959;
        a2.i = 0x395959;
        a2.K = false;
        a2.d = i3;
        a2.a(i2);
        i.L.a(a2);
        i i4 = a2;
        r.a((a)i4, true);
        return a2;
    }

    public final void b(String string, String string2) {
        i i2 = i2.a(string, string2, i2.B, 1200);
        v0.g = 0xFFFF00;
        i.L.a(i2);
    }

    public final void a(String object, String object2, c c2, v v2, int n2, int n3) {
        i i2 = i2.a((String)object, (String)object2, i2.B, 1200);
        v0.c = v2;
        if (n2 != -1) {
            ((a)i2).g = n2;
        }
        object = new q();
        new q().c = (byte)-99;
        object2 = new x(2);
        new x(2).k = c2;
        ((x)object2).l = i2;
        ((q)object).b = object2;
        q.e.addElement(object);
    }

    private static void a(a a2, boolean bl) {
        if (a2 == null) {
            return;
        }
        if (a2.q > 20) {
            a2.m = a2.o + (a2.q >> 1) - 3;
            a2.l = a2.n + (a2.p >> 1) - 3;
            a2.s = a2.q;
            a2.r = a2.p;
            a2.q = 6;
            a2.p = 6;
            a2.G = 10;
            a2.F = bl;
            a2.j = 0;
        }
    }

    public static void a(a a2) {
        r.a(a2, true);
    }

    public final a a(String string, byte by, int n2) {
        if (string.trim().equals("")) {
            return null;
        }
        a a2 = new a(7, 0, 15);
        int n3 = (l.j << 1) + (a.J << 1) + 4;
        if (n3 < aF) {
            n3 = aF;
        }
        a2.a(string, i2.M, n3, by, n2 == 0);
        a2.a(0, i2.N - n3, 0);
        if (n2 == 1) {
            a2.i = 11157567;
            a2.h = 0x400600;
        } else if (n2 == 0) {
            a2.i = 6061751;
            a2.h = 1848415;
        } else {
            a2.i = 11703934;
            a2.h = 7231814;
            a2.g = 0xCCFFCC;
        }
        i i2 = a2;
        r.a((a)i2, true);
        i.L.a(a2);
        return a2;
    }

    public final a a(String string, c object) {
        byte by = -1;
        int n2 = -1;
        if (object != null) {
            by = ((c)object).a();
            int n3 = n2 = ((c)object).A == 2 ? 1 : 0;
        }
        if (object != null && by == -1) {
            object = i.a(((c)object).q.e + "\uff1a\n", ((c)object).A == 2 ? 0xFF3300 : 0xCCFFCC);
            string = (String)object + string;
        }
        object = this.a(string, by, n2);
        return object;
    }

    private void H() {
        int n2;
        this.dc = -this.X / 24;
        this.dd = -this.Y / 24;
        this.df = 0;
        this.de = 0;
        this.da = this.A;
        this.db = this.B;
        this.cW = (this.A + 23) / 24 + 1;
        this.cX = (this.B + 23) / 24 + 1;
        this.cY = this.cW * 24;
        this.cZ = this.cX * 24;
        if (this.cS == null || this.cY != this.cS.getWidth() || this.cZ != this.cS.getHeight()) {
            this.cU = new boolean[this.cW];
            this.cV = new boolean[this.cX];
            this.I();
            this.cS = Image.createImage((int)this.cY, (int)this.cZ);
            this.cT = this.cS.getGraphics();
            this.cT.setColor(0);
            this.cT.fillRect(0, 0, this.cY, this.cZ);
        }
        for (n2 = this.cW - 1; n2 >= 0; --n2) {
            this.b(n2 + this.dc, this.dd, n2, 0);
        }
        for (n2 = this.cX - 1; n2 >= 0; --n2) {
            this.cV[n2] = false;
        }
    }

    private void I() {
        this.cS = null;
        this.cT = null;
        System.gc();
    }

    private final void b(int n2, int n3, int n4, int n5) {
        this.cU[n4] = false;
        this.cT.setClip(n4 * 24, 0, 24, this.cZ);
        for (int i2 = this.cX - 1; i2 >= 0; --i2) {
            int n6 = n2 >= 0 && n2 < this.ag && n3 >= 0 && n3 < this.af ? this.a(0, n2, n3) : -1;
            if (n6 != -1) {
                this.bg[n6].a(this.cT, n4 * 24, n5 * 24);
                if (this.ae > 1) {
                    n6 = this.a(1, n2, n3);
                }
                if (n6 != -1) {
                    this.bg[n6].a(this.cT, n4 * 24, n5 * 24);
                }
            }
            ++n3;
            if (++n5 < this.cX) continue;
            n5 = 0;
        }
    }

    private void h(Graphics graphics) {
        int n2;
        int n3;
        int n4;
        int n5 = this.Y;
        int n6 = this.X;
        r r2 = this;
        int n7 = -n5 - r2.dd * 24;
        for (n4 = -n6 - r2.dc * 24; n4 < 0; n4 += 24) {
            --r2.dc;
            --r2.df;
            if (r2.df < 0) {
                r2.df = r2.cW - 1;
            }
            r2.cU[r2.df] = true;
        }
        while (n4 >= 24) {
            ++r2.dc;
            ++r2.df;
            if (r2.df >= r2.cW) {
                r2.df = 0;
                r2.cU[r2.cW - 1] = true;
            } else {
                r2.cU[r2.df - 1] = true;
            }
            n4 -= 24;
        }
        int n8 = 0;
        int n9 = r2.df;
        while (n8 < r2.cW) {
            if (n9 >= r2.cW) {
                n9 -= r2.cW;
            }
            if (r2.cU[n9]) {
                r2.b(r2.dc + n8, r2.dd, n9, r2.de);
            }
            ++n8;
            ++n9;
        }
        while (n7 < 0) {
            --r2.dd;
            --r2.de;
            if (r2.de < 0) {
                r2.de = r2.cX - 1;
            }
            r2.cV[r2.de] = true;
            n7 += 24;
        }
        while (n7 >= 24) {
            ++r2.dd;
            ++r2.de;
            if (r2.de >= r2.cX) {
                r2.de = 0;
                r2.cV[r2.cX - 1] = true;
            } else {
                r2.cV[r2.de - 1] = true;
            }
            n7 -= 24;
        }
        n8 = 0;
        n9 = r2.de;
        while (n8 < r2.cX) {
            if (n9 >= r2.cX) {
                n9 -= r2.cX;
            }
            if (r2.cV[n9]) {
                n6 = n9;
                n3 = r2.df;
                n2 = r2.dd + n8;
                n7 = r2.dc;
                r r3 = r2;
                r3.cV[n6] = false;
                n5 = n7;
                n4 = n3;
                n7 = n5;
                n3 = n4;
                r3.cT.setClip(0, n6 * 24, r3.cY, 24);
                for (n4 = r3.cW - 1; n4 >= 0; --n4) {
                    n5 = -1;
                    if (n7 >= 0 && n7 < r3.ag && n2 >= 0 && n2 < r3.af) {
                        n5 = r3.a(0, n7, n2);
                    }
                    if (n5 != -1) {
                        r3.bg[n5].a(r3.cT, n3 * 24, n6 * 24);
                        if (r3.ae > 1) {
                            n5 = r3.a(1, n7, n2);
                        }
                        if (n5 != -1) {
                            r3.bg[n5].a(r3.cT, n3 * 24, n6 * 24);
                        }
                    }
                    ++n7;
                    if (++n3 < r3.cW) continue;
                    n3 = 0;
                }
            }
            ++n8;
            ++n9;
        }
        int n10 = -this.X % 24;
        n6 = -this.Y % 24;
        n5 = this.df * 24;
        n4 = this.de * 24;
        if (this.da > this.bj) {
            n5 = 0;
        }
        if (this.db > this.bk) {
            n4 = 0;
        }
        graphics.setClip(0, 0, this.da, this.db);
        graphics.drawImage(this.cS, -(n5 += n10), -(n4 += n6), 0);
        graphics.drawImage(this.cS, -n5, this.cZ - n4, 0);
        graphics.drawImage(this.cS, this.cY - n5, -n4, 0);
        graphics.drawImage(this.cS, this.cY - n5, this.cZ - n4, 0);
        Graphics graphics2 = graphics;
        r r4 = this;
        if (r4.K) {
            n5 = -r4.X / 24;
            if (n5 < 0) {
                n5 = 0;
            }
            if ((n4 = (r4.A - r4.X - 1) / 24) >= r4.ag) {
                n4 = r4.ag - 1;
            }
            if ((n7 = -r4.Y / 24) < 0) {
                n7 = 0;
            }
            if ((n8 = (r4.B - r4.Y - 1) / 24) >= r4.af) {
                n8 = r4.af - 1;
            }
            n9 = r4.X < 0 ? r4.X % 24 : r4.X;
            int n11 = r4.Y < 0 ? r4.Y % 24 : r4.Y;
            while (n7 <= n8) {
                n2 = n9;
                for (n3 = n5; n3 <= n4; ++n3) {
                    if (r4.K && r4.aj[n7][n3] > 0) {
                        r4.ax.a(graphics2, n2, n11);
                    }
                    n2 += 24;
                }
                n11 += 24;
                ++n7;
            }
        }
        if (r4.D == 23) {
            graphics2.setColor(0xFF0000);
            graphics2.fillRect(r4.k.h + r4.X, r4.k.i + r4.Y, 24, 24);
        }
        if (q.d != null && r4.ac) {
            graphics2.setColor(1868533);
            for (n5 = q.d[0]; n5 <= q.d[2]; ++n5) {
                for (n4 = q.d[1]; n4 <= q.d[3]; ++n4) {
                    graphics2.fillRect(n5 * 24 + r4.X + 1, n4 * 24 + r4.Y + 1, 22, 22);
                }
            }
        }
    }

    public static void a(Graphics graphics, int n2, int n3, int n4, int n5) {
        graphics.setColor(2965821);
        graphics.fillRect(n2, n3, n4, n5);
        if (di == null) {
            return;
        }
        n4 = n3;
        n3 += n5;
        while (n4 < n3) {
            di.a(graphics, n2, n4);
            n4 += r.di.b;
        }
    }

    public final void b(Graphics graphics) {
        r.a(graphics, 0, 0, this.M, this.N);
    }

    public static void a(Graphics graphics, int n2, int n3, int n4, int n5, v v2) {
        if (v2 == null) {
            return;
        }
        graphics.setClip(n2, n3, n4, n5);
        int n6 = v2.a;
        int n7 = v2.b;
        int n8 = 0;
        int n9 = 0;
        while (n9 <= n5 + n3) {
            v2.a(graphics, n8, n9, 0);
            if ((n8 += n6) < n4 + n2) continue;
            n8 = 0;
            n9 += n7;
        }
    }

    private void i(Graphics graphics) {
        this.b(graphics);
        int n2 = this.M;
        if (this.aX) {
            n2 = this.aS * this.M / 100;
        }
        graphics.setColor(279556);
        graphics.fillRect(0, this.N - 6, n2 + 4, 5);
        graphics.setColor(1278995);
        graphics.fillRect(0, this.N - 6 + 1, n2 + 4, 3);
        graphics.setColor(14213848);
        graphics.fillRect(0, this.N - 6 + 2, n2 + 4, 1);
        if (this.aX) {
            l.a(graphics, this.aS + ".", this.O, this.N - 6, 0, 33);
        }
    }

    public final void n() {
        if (this.dm == null) {
            this.dm = v.a("msgbar6");
        }
        if (this.dn == null) {
            this.dn = new v[6];
            for (int i2 = 0; i2 < 6; ++i2) {
                this.dn[i2] = v.a("msgbar" + i2);
            }
        }
    }

    public final void o() {
        this.dm = null;
        this.dn = null;
        System.gc();
    }

    public final int b(Graphics graphics, int n2, int n3, int n4) {
        int n5;
        if (this.dn == null) {
            return 0;
        }
        n2 = l.j;
        int n6 = (n4 & 4) == 0 ? 1 : 0;
        boolean bl = (n4 & 8) == 0;
        boolean bl2 = (n4 & 1) == 0;
        n4 = (n4 & 2) == 0 ? 1 : 0;
        int n7 = n3;
        if (n6 != 0 || bl) {
            n7 += 10;
        }
        r.a(graphics, 0, n7, this.M, n2, this.dm);
        graphics.setClip(0, 0, this.M, this.N);
        if (n6 != 0 || bl) {
            n7 = 0;
            if (n6 != 0) {
                this.dn[0].a(graphics, 0, n3);
                n7 = 0 + this.dn[0].a;
            }
            n6 = this.M - n7;
            if (bl) {
                n6 -= this.dn[0].a;
            }
            n5 = n6 / this.dn[5].a;
            if (n6 % this.dn[5].a != 0) {
                ++n5;
            }
            graphics.setClip(n7, 0, n6, this.N);
            n6 = n7;
            for (n7 = 0; n7 < n5; ++n7) {
                this.dn[5].a(graphics, n6, n3);
                n6 += this.dn[5].a;
            }
            graphics.setClip(0, 0, this.M, this.N);
            if (bl) {
                this.dn[2].a(graphics, this.M - this.dn[0].a, n3);
            }
            n2 += 10;
        }
        n3 += n2;
        if (bl2 || n4 != 0) {
            n7 = 0;
            if (bl2) {
                this.dn[1].a(graphics, 0, n3);
                n7 = 0 + this.dn[1].a;
            }
            n6 = this.M - n7;
            if (n4 != 0) {
                n6 -= this.dn[1].a;
            }
            n5 = n6 / this.dn[4].a;
            if (n6 % this.dn[4].a != 0) {
                ++n5;
            }
            graphics.setClip(n7, 0, n6, this.N);
            n6 = n7;
            for (n7 = 0; n7 < n5; ++n7) {
                this.dn[4].a(graphics, n6, n3);
                n6 += this.dn[4].a;
            }
            graphics.setClip(0, 0, this.M, this.N);
            if (n4 != 0) {
                this.dn[3].a(graphics, this.M - this.dn[1].a, n3);
            }
            n2 += 10;
        }
        return n2;
    }

    static {
        bw = new String[]{"1248124821", "18241824"};
        ao = null;
        ap = new Vector();
        aq = new Vector();
    }
}


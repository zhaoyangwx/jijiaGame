/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Canvas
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
import javax.microedition.lcdui.Canvas;
import javax.microedition.lcdui.Graphics;
import javax.microedition.lcdui.Image;

/*
 * Illegal identifiers - consider using --renameillegalidents true
 */
public final class s
extends j {
    private w aD;
    public w a;
    public p b;
    public w c;
    public w d;
    private w aE;
    private w aF;
    public p e;
    public p f;
    public p g;
    public p h;
    public p i;
    public p j;
    private w aG;
    public p k;
    private p aH;
    public p l;
    public Vector m = new Vector();
    public c[][] n;
    public c o;
    public c p;
    public c q;
    public c r;
    private c aI;
    public c s;
    public c t;
    public c u;
    public c v;
    public c w;
    private c aJ;
    private p aK;
    public boolean x = false;
    public int y;
    public c[] z;
    private static byte aL = (byte)38;
    public int A;
    public int B;
    private int aM;
    private int aN;
    public byte C;
    public byte D;
    private byte aO;
    public byte E = (byte)-1;
    public byte[] F = new byte[]{0, 0, 1};
    private byte aP = (byte)3;
    public byte G;
    public byte H;
    public byte I;
    public boolean J;
    public boolean K;
    private boolean aQ;
    public boolean R;
    public boolean S;
    public boolean T;
    private boolean aR;
    public boolean U;
    private int aS;
    private int aT;
    public byte V;
    private byte aU;
    public byte W;
    public byte X;
    public static boolean Y;
    private byte[] aV = new byte[]{1, 0, 0};
    public int Z;
    public int aa;
    public int ab;
    public int ac;
    private int aW;
    public long ad;
    private long aX;
    private long aY;
    private long aZ;
    public boolean ae;
    private boolean ba;
    private boolean bb;
    private int bc;
    private boolean bd;
    private int be;
    private boolean bf;
    private byte bg;
    private g bh;
    private ad bi;
    private ad bj;
    private w[] bk;
    private byte[][] bl;
    private Vector bm;
    public byte[][][] af;
    public byte ag;
    public int ah;
    public int ai;
    private int bn;
    private int bo;
    private byte bp;
    private byte bq;
    private boolean[] br;
    private w bs;
    private byte bt;
    public byte aj;
    private byte bu;
    public byte ak = (byte)-1;
    private byte bv = (byte)-1;
    private byte bw = (byte)-1;
    private byte[] bx;
    private int by;
    private boolean bz = true;
    private static String[] bA;
    private StringBuffer bB = new StringBuffer();
    private int bC = 0;
    private z bD;
    private boolean bE;
    private boolean bF;
    private static byte[][] bG;
    private String bH;
    public byte[][] al;
    private byte[][] bI;
    private a bJ;
    private a bK;
    private a bL;
    private byte bM;
    private a bN;
    private a bO;
    private a bP;
    private byte bQ;
    private a bR;
    private a bS;
    public a am;
    public a an;
    public a ao;
    private a bT;
    private a bU;
    private a bV;
    private a bW;
    private a bX;
    private String[] bY;
    private String[] bZ;
    private String[] ca;
    public static String[] ap;
    public static byte[] aq;
    private static byte[] cb;
    private static byte[] cc;
    public static byte[] ar;
    private boolean cd;
    private byte[][] ce;
    private byte cf;
    private int cg;
    private int ch;
    private int ci;
    private int cj;
    private static boolean ck;
    private static short cl;
    private String[] cm;
    private int cn;
    private w co;
    private c cp;
    public static Vector as;
    public static Vector at;
    private boolean cq;
    private boolean cr;
    private int[] cs;
    private static byte[][] ct;
    private int cu;
    private int cv;
    public boolean au;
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
    public boolean av;
    private Vector cM;
    public boolean aw;
    private boolean cN;
    private long cO;
    private long cP;
    public boolean ax;
    private int cQ;
    private int cR;
    public a ay;
    public a az;
    public a aA;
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
    public static String aB;
    public static String aC;
    private byte dh;
    private a di;
    private static w dj;
    private w dk;
    private w dl;
    private byte dm;
    private w dn;
    private w[] do;

    public s() {
        String[] stringArray = new String[]{j.b(10), j.b(11)};
        this.bY = new String[]{"\u7ee7\u7eed\u6e38\u620f", j.b(48), j.b(47), j.b(13), j.b(90), j.b(20), j.b(17), j.b(49)};
        this.bZ = new String[]{"\u7ee7\u7eed\u6e38\u620f", j.b(48), j.b(47), j.b(94), j.b(90), j.b(20), j.b(17), j.b(49)};
        this.ca = new String[]{j.b(23), j.b(98), j.b(101), j.b(24), j.b(25), j.b(26)};
        this.cd = false;
        this.ce = new byte[][]{{0, 1}, {2, 3}, {0, 1}, {2}};
        this.cs = new int[3];
        this.cu = 1;
        this.cv = 12;
        this.av = false;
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
        String[] stringArray2 = new String[]{j.b(69), j.b(70)};
        this.A = this.M;
        this.B = this.N;
        this.aM = this.A >> 1;
        this.aN = this.B >> 1;
        if (this.B >= 260) {
            aL = (byte)45;
        }
        this.C = (byte)3;
    }

    public final void c(int n2) {
        try {
            this.J = false;
            this.ak = (byte)-1;
            this.E = (byte)n2;
            this.ba = true;
            this.bb = true;
            j.L.h();
            this.s();
            s s2 = this;
            if (s2.D == 20) {
                s2.bw = ab.e;
                s2.bx = ab.c;
            }
            this.z();
            this.a(this.E, false, true, false);
            this.A();
            this.H();
            this.ba = false;
            this.bb = false;
            this.aW = 0;
            this.a((byte)39, (byte)0);
            this.m();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    private int o() {
        if (this.aj < 5) {
            return 0;
        }
        return 1;
    }

    public final void a(byte by) {
        if (this.D != 20) {
            this.aj = by;
            return;
        }
        int n2 = this.o();
        this.aj = by;
        if (this.o() != n2) {
            this.bs = null;
            System.gc();
            this.bs = w.a("world" + this.o());
            if (this.bs != null) {
                this.bn = this.bs.a;
                this.bo = this.bs.b;
            }
        }
    }

    private void p() {
        this.bs = null;
        this.n();
        System.gc();
    }

    public final void b(byte by) {
        this.J = false;
        this.bv = by;
    }

    private void q() {
        int n2;
        if (this.D != 20) {
            return;
        }
        for (n2 = 0; n2 < this.bw; ++n2) {
            ab.d[n2] = null;
        }
        ab.e = this.bw;
        if (this.bx != null) {
            for (n2 = 0; n2 < this.bx.length; ++n2) {
                ab.a(n2, this.bx[n2]);
            }
        }
    }

    public final void d() {
        if (this.D != 20) {
            return;
        }
        this.k.a(q.a((int)this.aj, (byte)0), q.a((int)this.aj, (byte)1));
    }

    private void a(boolean bl) {
        this.aG = null;
        as = new Vector();
        this.p = null;
        this.r = null;
        this.aJ = null;
        this.G = 0;
        this.B = this.N - aL - 20 - m.j;
        this.aN = this.B >> 1;
        this.C = (byte)11;
        this.D = (byte)20;
        this.by = 0;
        this.I();
        o.a();
        this.bk = null;
        System.gc();
        if (this.bs == null) {
            this.bs = w.a("world" + this.o());
        }
        System.gc();
        this.m();
        this.bn = this.M;
        this.bo = this.N;
        if (this.bs != null) {
            this.bn = this.bs.a;
            this.bo = this.bs.b;
        }
        this.g(q.a((int)this.aj, (byte)0), q.a((int)this.aj, (byte)1));
        this.d();
        if (q.a(this.E)) {
            this.J = true;
            this.K = true;
        }
        if (bl) {
            ab.a(-1, this.bw, true);
        }
        this.ak = (byte)-1;
        this.bu = this.aj;
        this.b();
        j.L.j();
    }

    private void r() {
        if (j.L.d(4) || j.L.d(1)) {
            this.bu = (byte)q.a(-1, (int)this.bu);
            this.k.a(q.a((int)this.bu, (byte)0), q.a((int)this.bu, (byte)1));
            this.by = 0;
            this.bz = true;
            return;
        }
        if (j.L.d(8) || j.L.d(2)) {
            this.bu = (byte)q.a(1, (int)this.bu);
            this.k.a(q.a((int)this.bu, (byte)0), q.a((int)this.bu, (byte)1));
            this.by = 0;
            this.bz = true;
            return;
        }
        if (j.L.d(2048)) {
            this.bT = this.a(null, j.a(44, new String[]{j.b(49), ""}), null, this, this.N);
            return;
        }
        if (j.L.d(16)) {
            switch (this.bu) {
                case 0: {
                    new x(0, q.b(this.bu), this);
                    break;
                }
                case 1: {
                    new x(1, q.b(this.bu), this);
                    break;
                }
                case 2: {
                    if (this.V <= 0) break;
                    int n2 = this.V;
                    if (n2 >= 6) {
                        n2 = 6;
                    }
                    String[] stringArray = new String[n2];
                    for (int i2 = 0; i2 < stringArray.length; ++i2) {
                        stringArray[i2] = "\u6f14\u4e60 " + (i2 + 1);
                    }
                    k k2 = new k(4, q.b(this.bu), stringArray);
                    k2.b(j.b(3), j.b(4));
                    k2.a(this);
                    j.L.a(k2);
                    break;
                }
                case 3: {
                    Object object = new String[]{j.b(65), j.b(15)};
                    object = new k(3, q.b(this.bu), (String[])object);
                    ((k)object).b(j.b(3), j.b(4));
                    ((k)object).a(this);
                    j.L.a((j)object);
                    break;
                }
                case 4: {
                    boolean bl;
                    boolean bl2 = false;
                    if ((this.X & 0x10) == 0 && (this.V == 4 || this.V == 9)) {
                        bl2 = true;
                    }
                    if (!bl2 || (bl = s.f(1))) break;
                    return;
                }
            }
            v0.ak = this.bu;
            this.aj = this.bu;
        }
    }

    private void c(Graphics graphics) {
        graphics.setFont(m.f);
        graphics.setClip(0, 0, this.M, this.N);
        this.b(graphics);
        int n2 = 20 + m.j;
        int n3 = 1;
        if (j.L.a != null && j.L.a instanceof a && ((a)j.L.a).u == 7) {
            n3 = 0;
        }
        if (n3 != 0) {
            a.a(graphics, 0, this.N - aL, this.A, aL, 0, 0, 0, 0, 5, true);
            if (this.o() == 0) {
                graphics.setClip((int)a.I, this.N - aL + a.J, this.M - (a.I << 1), m.j);
                graphics.setColor(0xFFFFFF);
                n3 = m.f.stringWidth(q.a[this.bu]) - (this.M - (a.I << 1) - 6);
                if (n3 > 0) {
                    this.by = this.bz ? (this.by -= 2) : (this.by += 2);
                    if (this.by > 0 || this.by < -n3) {
                        this.bz = !this.bz;
                    }
                }
                graphics.drawString(q.a[this.bu], a.I + this.by, this.N - aL + a.J, 20);
            }
        }
        graphics.setClip(0, n2, this.M, this.B);
        if (this.bs != null) {
            this.bs.a(graphics, this.Z, this.aa + n2);
        }
        if (this.o() == 1) {
            block4: for (n3 = 0; n3 < q.b.length; ++n3) {
                if (q.b[n3] == null) continue;
                int n4 = q.a(n3, (byte)0);
                int n5 = q.a(n3, (byte)1);
                if (n4 == -1 && n5 == -1 || n3 < 5) continue;
                if (n3 == this.aj) {
                    w w2 = this.bs;
                    int n6 = n5;
                    int n7 = n4;
                    int n8 = n5 + this.aa + n2;
                    int n9 = n4 + this.Z;
                    Graphics graphics2 = graphics;
                    s s2 = this;
                    graphics2.setColor(65280);
                    n7 = n9 - n7;
                    int n10 = s2.M;
                    n6 = n8 - n6;
                    int n11 = s2.N;
                    if (w2 != null) {
                        n10 = w2.a;
                        n11 = w2.b;
                    }
                    graphics2.drawLine(n7, n8, n7 + n10, n8);
                    graphics2.drawLine(n9, n6, n9, n6 + n11);
                }
                switch (q.b[n3].c) {
                    case 1: {
                        if (this.ae) {
                            graphics.setColor(16733184);
                        } else {
                            graphics.setColor(0xB32222);
                        }
                        graphics.fillArc(n4 + this.Z - 5, n5 + this.aa + n2 - 5, 10, 10, 0, 360);
                        continue block4;
                    }
                    case 2: {
                        graphics.setColor(6442810);
                        graphics.fillArc(n4 + this.Z - 5, n5 + this.aa + n2 - 5, 10, 10, 0, 360);
                    }
                }
            }
        }
        graphics.setClip(0, 0, this.M, this.N);
        this.b(graphics, 0, 0, 10);
        graphics.setFont(m.f);
        graphics.setColor(0xFFFFFF);
        n3 = 10 + (m.j - m.i) / 2;
        if (this.o() == 0) {
            graphics.drawString(q.b(this.bu), this.M - 5, n3, 24);
        } else {
            graphics.drawString(q.b(this.aj), this.O, n3, 17);
        }
        graphics.setClip(0, 0, this.M, this.N);
        if (this.o() == 0) {
            if (this.ae) {
                graphics.setColor(0xFFFAAB);
            } else {
                graphics.setColor(16733184);
            }
            graphics.drawRect(this.k.h + this.Z, this.k.i + this.aa + n2, 66, 27);
        }
    }

    public final void a(int n2) {
        boolean bl = false;
        this.bB.append(n2);
        String string = this.bB.toString();
        for (int i2 = 0; i2 < bA.length; ++i2) {
            if (string.equals(bA[i2])) {
                c c2;
                int n3;
                if (i2 == 0) {
                    if (this.C != 11 || this.G != 0 || this.D != 0) continue;
                    this.b(j.b(64), j.b(8));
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
            if (!bA[i2].startsWith(string)) continue;
            bl = true;
        }
        if (!bl) {
            this.bB = new StringBuffer();
        }
    }

    public final void e() {
        this.ad += 50L;
        if (this.ad - this.aY >= 300L) {
            this.ae = !this.ae;
            this.aY = this.ad;
        }
    }

    public final void c() {
        int n2;
        block182: {
            block186: {
                block184: {
                    block185: {
                        block183: {
                            Object object;
                            ((s)object).e();
                            if (((s)object).C == 39) {
                                ++((s)object).aW;
                                int n3 = 40;
                                if (((s)object).bH == null) {
                                    n3 = 4;
                                }
                                if (((s)object).aW >= n3) {
                                    ((s)object).n();
                                    ((s)object).aW = 0;
                                    ((s)object).b(0, 0);
                                    ((s)object).c((byte)11);
                                    ((s)object).J = false;
                                    ((s)object).K = false;
                                    ((s)object).m = s.a(((s)object).m);
                                }
                                return;
                            }
                            if (((s)object).C == 38) {
                                s s2 = object;
                                try {
                                    int n4;
                                    s2.h(0);
                                    m.g();
                                    for (int i2 = 0; i2 < 5; ++i2) {
                                        m.a(false, i2);
                                        s2.h(i2 + 2);
                                    }
                                    s2.h(18);
                                    s2.h(28);
                                    o.a = s2;
                                    a.a = s2;
                                    c.a = s2;
                                    r.a = s2;
                                    ag.a = s2;
                                    z.a = s2;
                                    k.a = s2;
                                    s2.h(30);
                                    d.a = s2;
                                    v.a = s2;
                                    af.a = s2;
                                    f.a = s2;
                                    n.a = s2;
                                    ac.a = s2;
                                    g.a = s2;
                                    ae.a = s2;
                                    x.a = s2;
                                    b.a = s2;
                                    s2.h(32);
                                    m.a("/fe");
                                    s2.h(34);
                                    m.c();
                                    s2.h(36);
                                    w[] wArray = new w[11];
                                    for (int i3 = 0; i3 < wArray.length; ++i3) {
                                        wArray[i3] = w.a("item" + i3);
                                    }
                                    s2.h(38);
                                    s2.e = new p(wArray);
                                    s2.f = new p("skill");
                                    s2.h(40);
                                    s2.k = new p("cursor");
                                    s2.k.a(s2.ce[0]);
                                    s2.aH = new p(s2.k);
                                    s2.aH.a(s2.ce[3]);
                                    w[] wArray2 = w.a("miss");
                                    s2.l = new p(new w[]{wArray2});
                                    s2.h(42);
                                    s2.g = new p("buttons");
                                    s2.h(44);
                                    s2.i = new p("arrow");
                                    s2.m();
                                    s2.h(46);
                                    s2.h = new p("side_arrow");
                                    wArray2 = new w[9];
                                    for (int i4 = 0; i4 < wArray2.length; ++i4) {
                                        if (i4 != 0 && i4 != 1 && i4 != 3 && i4 != 8) continue;
                                        wArray2[i4] = w.a("menu_0" + i4);
                                    }
                                    wArray2[2] = new w(wArray2[0], 1);
                                    wArray2[5] = new w(wArray2[0], 2);
                                    wArray2[7] = new w(wArray2[0], 8);
                                    wArray2[6] = new w(wArray2[1], 2);
                                    wArray2[4] = new w(wArray2[3], 1);
                                    s2.j = new p(wArray2);
                                    s2.h(48);
                                    s2.a = w.a("equip");
                                    s2.c = w.a("hp");
                                    s2.d = w.a("ap");
                                    s2.aF = w.a("flicon");
                                    s2.h(49);
                                    s2.aD = w.a("alpha");
                                    s2.h(50);
                                    w[] wArray3 = new w[4];
                                    for (n4 = 0; n4 < wArray3.length; ++n4) {
                                        wArray3[n4] = w.a("corner_0" + n4);
                                        if (n4 <= 0) continue;
                                        wArray3[1] = new w(wArray3[0], 1);
                                        wArray3[2] = new w(wArray3[0], 2);
                                        wArray3[3] = new w(wArray3[0], 8);
                                        break;
                                    }
                                    s2.b = new p(wArray3);
                                    o.c = m.e("all.fr");
                                    s2.h(60);
                                    m.c((byte)1);
                                    new aa(String.valueOf(99), 0);
                                    new aa(String.valueOf(100), 0);
                                    new aa(String.valueOf(101), 0);
                                    new aa(String.valueOf(102), 0);
                                    s2.h(68);
                                    ap = new String[2];
                                    aq = new byte[2];
                                    for (n4 = 0; n4 < 2; ++n4) {
                                        s.aq[n4] = -1;
                                        s.ap[n4] = "";
                                    }
                                    cc = new byte[2];
                                    cb = new byte[2];
                                    try {
                                        s.a(m.a("jijia", 0));
                                    }
                                    catch (Exception exception) {}
                                    s.e(9);
                                    s2.h(92);
                                    j.L.j();
                                    s2.h(100);
                                    s2.c((byte)4);
                                    return;
                                }
                                catch (Exception exception) {
                                    return;
                                }
                            }
                            if (((s)object).C == 35) {
                                s s3 = object;
                                if (ck) {
                                    s3.c(s3.cf);
                                    s3.cp = null;
                                    s3.co = null;
                                    s3.cm = null;
                                    return;
                                }
                                boolean bl = false;
                                if (s3.cp != null) {
                                    s3.cp.D.c();
                                    if (s3.cp.D.m != -1) {
                                        bl = true;
                                    }
                                }
                                if (!bl) {
                                    if (s3.cn > 0) {
                                        --s3.cn;
                                    }
                                    if ((cl = (short)(cl + 1)) == 118) {
                                        cl = 0;
                                        s3.ci += s3.ch;
                                        if (s3.ci >= s3.cm.length) {
                                            ck = true;
                                        }
                                    }
                                }
                                return;
                            }
                            if (((s)object).C == 8) {
                                return;
                            }
                            if (((s)object).C == 17) {
                                s s4 = object;
                                if (s4.aW == 100) {
                                    s4.C = s4.cf;
                                    if (s4.D == 20) {
                                        j.L.a(k.b);
                                    } else {
                                        j.L.a(s4);
                                    }
                                    s4.aW = 0;
                                    if (s4.cd) {
                                        s4.di = s4.a(null, "\u8bf7\u6309\u786e\u5b9a\u952e\u5173\u95ed\u6e38\u620f\uff01", s4.B, -1);
                                        s4.di.a((byte)0, true);
                                        s4.di.a((byte)1, false);
                                        j.L.a(s4.di);
                                    }
                                    return;
                                }
                                s4.aW += 10;
                                if (s4.aW >= 100) {
                                    s4.aW = 100;
                                }
                                return;
                            }
                            if (((s)object).C == 4) {
                                s s5 = object;
                                switch (s5.bC) {
                                    case 0: {
                                        ++s5.bC;
                                        return;
                                    }
                                    case 1: 
                                    case 2: {
                                        s5.ba = true;
                                        j.L.j();
                                        ++s5.bC;
                                        return;
                                    }
                                    case 3: {
                                        s5.u();
                                        s5.ba = false;
                                        ++s5.bC;
                                        return;
                                    }
                                    case 4: {
                                        if (!j.L.i()) break;
                                        s5.aG = null;
                                        System.gc();
                                        new d();
                                    }
                                }
                                return;
                            }
                            if (j.L.a != object) {
                                return;
                            }
                            if (((s)object).aw && ((s)object).ad - ((s)object).cO >= ((s)object).cP) {
                                ((s)object).aw = false;
                            }
                            if (((s)object).ax) {
                                --((s)object).cQ;
                                if (((s)object).cQ <= 0) {
                                    ((s)object).ax = false;
                                }
                            }
                            if (((s)object).bd) {
                                ++((s)object).be;
                                if (((s)object).be > 6) {
                                    if (((s)object).D == 10 || ((s)object).D == 14) {
                                        ((s)object).bc = 1;
                                    } else if (((s)object).D == 11) {
                                        ((s)object).t();
                                    }
                                    ((s)object).bd = false;
                                }
                                return;
                            }
                            if (((s)object).K && ((s)object).ad - ((s)object).aX >= 200L) {
                                ((s)object).k.b();
                                ((s)object).aX = ((s)object).ad;
                            }
                            if (((s)object).bv != -1) {
                                ((s)object).c((int)((s)object).bv);
                                ((s)object).bv = (byte)-1;
                                return;
                            }
                            if (((s)object).aR) {
                                ab.c();
                                ((s)object).bc = 1;
                                ((s)object).X = (byte)(((s)object).X | 0x10);
                                ((s)object).f((byte)14);
                                ((s)object).aR = false;
                            }
                            if (((s)object).S) {
                                ab.c();
                                ((s)object).bc = 0;
                                ((s)object).f((byte)10);
                                ((s)object).S = false;
                                return;
                            }
                            if (((s)object).T) {
                                ab.c();
                                ((s)object).bd = true;
                                ((s)object).be = 0;
                                ((s)object).f((byte)11);
                                ((s)object).T = false;
                                return;
                            }
                            if (r.b() && !ab.b) {
                                r.a();
                            } else {
                                ab.b();
                            }
                            ((s)object).ak = (byte)-1;
                            ((s)object).av = false;
                            ((s)object).D();
                            if (((s)object).x) {
                                int n5;
                                if (c.a(((s)object).s.r, 10) != 0) {
                                    byte by = 4;
                                    if (t.a(((s)object).s, 0)) {
                                        by = 2;
                                    }
                                    ((s)object).z = ((s)object).a(((s)object).w, -1, -1, by, ((s)object).s.r);
                                    int n6 = -1;
                                    int n7 = ((s)object).z.length;
                                    for (n5 = 0; n5 < n7; ++n5) {
                                        if (((s)object).z[n5] != ((s)object).w) continue;
                                        n6 = n5;
                                        break;
                                    }
                                    if (n6 > 0) {
                                        c c2 = ((s)object).z[0];
                                        ((s)object).z[0] = ((s)object).w;
                                        ((s)object).z[n6] = c2;
                                    }
                                    ((s)object).bE = true;
                                    n7 = ((s)object).z.length;
                                    for (n5 = 0; n5 < n7; ++n5) {
                                        ((s)object).z[n5].r = null;
                                        ((s)object).e(((s)object).s, ((s)object).z[n5]);
                                    }
                                    for (n5 = 0; n5 < ((s)object).z.length; ++n5) {
                                        if (((s)object).z[n5].i > 0) continue;
                                        ((s)object).bF = true;
                                    }
                                    ((s)object).s.r.a(1, false);
                                    c.b(((s)object).s, ((s)object).s.k - ((s)object).s.r.a.h);
                                    ((s)object).x();
                                } else {
                                    c c3 = ((s)object).s;
                                    c c4 = ((s)object).w;
                                    ((s)object).d(((s)object).s, ((s)object).w);
                                    if (t.a(c3, 2) && ((s)object).s.i > 0 && ((s)object).w.i > 0) {
                                        for (n5 = 0; n5 < c3.t.size(); ++n5) {
                                            ad ad2 = (ad)c3.t.elementAt(n5);
                                            if (!c.a(c3, ad2, (byte)3) || ad2 == c3.r) continue;
                                            c3.r = ad2;
                                            ((s)object).d(c3, c4);
                                            break;
                                        }
                                    }
                                }
                                object = new r();
                                new r().c = (byte)-99;
                                z z2 = new z(6);
                                new z(6).t = ((s)object).s;
                                z2.n = ((s)object).w;
                                ((r)object).b = z2;
                                r.e.addElement(object);
                                ((s)object).k.a(((s)object).ce[0]);
                                ((s)object).x = false;
                            } else if (((s)object).aK != null) {
                                if (((s)object).au) {
                                    ((s)object).p = null;
                                    if (!((s)object).aK.r) {
                                        ((s)object).aA = ((s)object).a((byte)0, ((s)object).d(((s)object).o), ((s)object).ca, ((s)object).o.D, (j)object);
                                        ((s)object).aK = null;
                                    }
                                }
                            } else if (((s)object).D == 8) {
                                if (((s)object).bg == 0) {
                                    if (r.e.size() == 0 && ((s)object).J) {
                                        n n8;
                                        ((s)object).F();
                                        Object var2_24 = null;
                                        if (((s)object).G == 2) {
                                            n8 = new n(30, j.b(51));
                                            j.L.a(n8);
                                        } else if (((s)object).G == 0) {
                                            n8 = new n(30, j.b(50));
                                            j.L.a(n8);
                                        }
                                        ((s)object).bg = 1;
                                    }
                                } else if (((s)object).bg == 1) {
                                    ((s)object).G();
                                    ((s)object).bg = (byte)2;
                                } else if (((s)object).bg == 2 && as.size() <= 0) {
                                    ((s)object).D = 0;
                                    if (((s)object).aV[((s)object).G] == 1) {
                                        ((s)object).b();
                                    }
                                    ((s)object).bg = 0;
                                }
                            } else if (((s)object).D == 10 || ((s)object).D == 14) {
                                object = object;
                                if (((s)object).bc == 0) {
                                    ((s)object).bd = true;
                                    ((s)object).be = 0;
                                } else if (((s)object).bc == 1) {
                                    ((s)object).s();
                                    ++((s)object).bc;
                                } else if (((s)object).bc == 2) {
                                    ++((s)object).bc;
                                } else {
                                    ((s)object).U = false;
                                    ((s)object).ba = true;
                                    j.L.h();
                                    super.a(true);
                                    super.q();
                                    ((s)object).ba = false;
                                }
                            } else if (!((s)object).S) {
                                if (((s)object).D == 2) {
                                    if (((s)object).o.C != 1 && ((s)object).au) {
                                        c c5 = ((s)object).o;
                                        object = object;
                                        ((s)object).p = null;
                                        super.a(((s)object).al, 0);
                                        ((s)object).R = false;
                                        if (((s)object).aV[((s)object).G] == 1) {
                                            ((s)object).cu = 1;
                                            ((s)object).K = true;
                                            ((s)object).k.a(((s)object).ce[0]);
                                            ((s)object).D = (byte)3;
                                            ((s)object).aA = super.a((byte)0, super.d(c5), ((s)object).ca, c5.D, (j)object);
                                            ((s)object).b();
                                        } else if (((s)object).aV[((s)object).G] == 0) {
                                            ((s)object).cx = (byte)4;
                                            ((s)object).D = 0;
                                        }
                                    }
                                } else if (((s)object).aV[((s)object).G] == 0) {
                                    try {
                                        ((s)object).E();
                                    }
                                    catch (Exception exception) {}
                                } else if (((s)object).y()) {
                                    if (((s)object).D != 0 && j.L.n && j.L.f(1024)) {
                                        j.L.c(16);
                                        j.L.g(1024);
                                    }
                                    if (((s)object).D == 20) {
                                        ((s)object).r();
                                    } else if (((s)object).D == 22) {
                                        if (j.L.d(16)) {
                                            ((s)object).a(((s)object).o, ((s)object).z[((s)object).y]);
                                            ((s)object).R = false;
                                            ((s)object).aA = null;
                                            ((s)object).j();
                                        }
                                    } else if (((s)object).D == 6 || ((s)object).D == 7 || ((s)object).D == 9) {
                                        if (j.L.d(4) || j.L.d(1)) {
                                            --((s)object).y;
                                            if (((s)object).y < 0) {
                                                ((s)object).y = ((s)object).z.length - 1;
                                            }
                                            ((s)object).aQ = true;
                                        } else if (j.L.d(8) || j.L.d(2)) {
                                            ++((s)object).y;
                                            if (((s)object).y >= ((s)object).z.length) {
                                                ((s)object).y = 0;
                                            }
                                            ((s)object).aQ = true;
                                        }
                                        ((s)object).c(((s)object).z[((s)object).y].l, ((s)object).z[((s)object).y].m);
                                        if (((s)object).aQ) {
                                            ((s)object).r = ((s)object).d(((s)object).ab, ((s)object).ac);
                                        }
                                        if (j.L.d(16)) {
                                            if (((s)object).D == 7 || ((s)object).D == 9) {
                                                if (((s)object).D == 7 && ((s)object).bh != null) {
                                                    c.b(((s)object).o, ((s)object).o.k - ((s)object).bh.e);
                                                    object = new r();
                                                    new r().c = (byte)-99;
                                                    z z3 = new z(7);
                                                    new z(7).d = ((s)object).o;
                                                    z3.e = ((s)object).z[((s)object).y];
                                                    z3.c = ((s)object).bh;
                                                    ((r)object).b = z3;
                                                    r.e.addElement(object);
                                                }
                                                ((s)object).D = 0;
                                                ((s)object).b();
                                                ((s)object).k.a(((s)object).ce[0]);
                                                ((s)object).aA = null;
                                                ((s)object).j();
                                            } else if (((s)object).z[((s)object).y].C == 4) {
                                                ((s)object).a(((s)object).o, ((s)object).z[((s)object).y]);
                                                ((s)object).R = false;
                                                ((s)object).aA = null;
                                                ((s)object).j();
                                            } else if (c.a(((s)object).o.r, 10) != 0) {
                                                ((s)object).D = (byte)22;
                                                super.a(((s)object).al, 0);
                                                ((s)object).o.a(((s)object).al, (int)((s)object).z[((s)object).y].l, (int)((s)object).z[((s)object).y].m, -1, -1, ((s)object).o.r);
                                            } else {
                                                s.c(((s)object).z[((s)object).y], ((s)object).o);
                                                new ae(((s)object).o, ((s)object).z[((s)object).y], (j)object);
                                            }
                                        }
                                        ((s)object).aQ = false;
                                    } else {
                                        if (((s)object).k.h % 24 == 0 && ((s)object).k.i % 24 == 0) {
                                            if (j.L.d(4) || j.L.e(4)) {
                                                if (((s)object).ab > 0) {
                                                    --((s)object).ab;
                                                }
                                                ((s)object).aQ = true;
                                            } else if (j.L.d(8) || j.L.e(8)) {
                                                if (((s)object).ab < ((s)object).ai - 1) {
                                                    ++((s)object).ab;
                                                }
                                                ((s)object).aQ = true;
                                            }
                                            if (j.L.d(1) || j.L.e(1)) {
                                                if (((s)object).ac > 0) {
                                                    --((s)object).ac;
                                                }
                                                ((s)object).aQ = true;
                                            } else if (j.L.d(2) || j.L.e(2)) {
                                                if (((s)object).ac < ((s)object).ah - 1) {
                                                    ++((s)object).ac;
                                                }
                                                ((s)object).aQ = true;
                                            }
                                            if (((s)object).aQ && ((s)object).D != 1) {
                                                ((s)object).r = ((s)object).d(((s)object).ab, ((s)object).ac);
                                            }
                                            ((s)object).aQ = false;
                                        }
                                        if ((((s)object).D == 0 || ((s)object).D == 1) && j.L.d(524288)) {
                                            object = ((s)object).d(((s)object).ab, ((s)object).ac);
                                            if (object != null) {
                                                new ac((c)object, s.d(-1), (j)object);
                                            }
                                            j.L.g(524288);
                                        }
                                        if (((s)object).D == 0 && j.L.d(32) && ((s)object).au) {
                                            ((s)object).C();
                                        }
                                        if (((s)object).D == 23) {
                                            if (j.L.d(16)) {
                                                ((s)object).bi.b = (byte)(((s)object).bi.b - 1);
                                                if (((s)object).bi.b <= 0) {
                                                    ((s)object).o.a(((s)object).bi, false, false);
                                                }
                                                ((s)object).b(400, false);
                                                z.a(((s)object).ab, ((s)object).ac, 0, 1, -c.b(((s)object).bi, 2) * 10);
                                                ((s)object).o.f();
                                                ((s)object).i();
                                                ((s)object).D = 0;
                                                ((s)object).b();
                                                ((s)object).aA = null;
                                                ((s)object).j();
                                                j.L.j();
                                            }
                                        } else if (((s)object).D == 1) {
                                            if (j.L.d(16) && ((s)object).o != null) {
                                                object = ((s)object).d(((s)object).ab, ((s)object).ac);
                                                if (((s)object).aV[((s)object).o.A] != 1) {
                                                    j.L.c(2048);
                                                } else if (((s)object).al[((s)object).ac][((s)object).ab] > 0 && (object == null || object == ((s)object).o)) {
                                                    ((s)object).aS = ((s)object).o.l;
                                                    ((s)object).aT = ((s)object).o.m;
                                                    Vector vector = ((s)object).o.a(((s)object).ab, ((s)object).ac, true);
                                                    r.a(((s)object).o, vector, (byte)0);
                                                    ((s)object).o.K = true;
                                                    if (((s)object).o.n == ((s)object).aS && ((s)object).o.o == ((s)object).aT) {
                                                        ((s)object).o.K = false;
                                                    }
                                                    int n9 = vector.size();
                                                    c.b(((s)object).o, ((s)object).o.k - n9);
                                                    ((s)object).K = false;
                                                    ((s)object).R = false;
                                                    ((s)object).aA = null;
                                                    ((s)object).j();
                                                    super.f((byte)2);
                                                }
                                                j.L.g(16);
                                            }
                                        } else if (((s)object).D == 0) {
                                            if (j.L.d(262144)) {
                                                c c6;
                                                int n10;
                                                int n11;
                                                object = new Vector();
                                                for (n11 = 0; n11 < ((s)object).m.size(); ++n11) {
                                                    c c7 = (c)((s)object).m.elementAt(n11);
                                                    if (c7 == null || c7.C != 0 || c7.d((byte)1) || c7.A != 0) continue;
                                                    ((Vector)object).addElement(c7);
                                                }
                                                n11 = 0;
                                                int n12 = ((Vector)object).size();
                                                for (n10 = 0; n10 < n12; ++n10) {
                                                    c6 = (c)((Vector)object).elementAt(n10);
                                                    if (((s)object).r == null || ((s)object).r.A != 0 || c6.q.c != ((s)object).r.q.c) continue;
                                                    n11 = n10;
                                                    break;
                                                }
                                                for (n10 = 0; n10 < n12; ++n10) {
                                                    ++n11;
                                                    c6 = (c)((Vector)object).elementAt(n11 %= n12);
                                                    if (c6 == null) continue;
                                                    ((s)object).b((int)c6.l, c6.m);
                                                    break;
                                                }
                                            } else if (j.L.d(16)) {
                                                ((s)object).o = ((s)object).d(((s)object).ab, ((s)object).ac);
                                                if (((s)object).o != null) {
                                                    if (((s)object).o.C == 0) {
                                                        super.b(((s)object).o);
                                                    }
                                                    j.L.j();
                                                } else {
                                                    j.L.j();
                                                    j.L.c(1024);
                                                }
                                            } else if (j.L.n && j.L.d(1024)) {
                                                ((s)object).o = null;
                                                ((s)object).aA = super.a((j)object, s.e(9) ? ((s)object).bZ : ((s)object).bY, null);
                                                j.L.j();
                                            }
                                        }
                                    }
                                }
                            }
                            if (((s)object).D != 20) {
                                int n13 = ((s)object).m.size();
                                for (int i5 = 0; i5 < n13; ++i5) {
                                    ((c)((s)object).m.elementAt(i5)).d();
                                }
                            }
                            int n14 = ((s)object).ab * 24;
                            int n15 = ((s)object).ac * 24;
                            int n16 = ((s)object).k.h;
                            int n17 = ((s)object).k.i;
                            if (n14 > n16) {
                                n16 += 12;
                            } else if (n14 < n16) {
                                n16 -= 12;
                            }
                            if (n15 > n17) {
                                n17 += 12;
                            } else if (n15 < n17) {
                                n17 -= 12;
                            }
                            if (((s)object).D != 20) {
                                ((s)object).k.a(n16, n17);
                            }
                            s s6 = object;
                            if (s6.p == null) {
                                s6.h(s6.k.h + 12, s6.k.i + 12);
                            } else {
                                s6.h(s6.p.D.h + 12, s6.p.D.i + 12);
                            }
                            if (!j.L.o || !j.L.f(2048)) break block182;
                            if (((s)object).D != 1) break block183;
                            ((s)object).D = 0;
                            ((s)object).a(((s)object).al, 0);
                            ((s)object).k.a(((s)object).ce[0]);
                            if (((s)object).o.A == 0) {
                                ((s)object).c(((s)object).o.l, ((s)object).o.m);
                            } else {
                                ((s)object).r = null;
                            }
                            ((s)object).o = null;
                            break block184;
                        }
                        if (((s)object).D != 22) break block185;
                        ((s)object).D = (byte)6;
                        ((s)object).a(((s)object).al, 0);
                        ((s)object).o.a(((s)object).al, (int)((s)object).o.l, (int)((s)object).o.m, -1, -1, null);
                        break block186;
                    }
                    if (((s)object).D != 6 && ((s)object).D != 7 && ((s)object).D != 23 && ((s)object).D != 9) break block186;
                    ((s)object).D = ((s)object).aO;
                    super.a(((s)object).al, 0);
                    ((s)object).k.a(((s)object).ce[0]);
                    ((s)object).c(((s)object).o.l, ((s)object).o.m);
                    if (((s)object).bJ != null && ((s)object).bL != null) {
                        j.L.a(((s)object).bJ);
                    } else {
                        j.L.a(((s)object).aA);
                    }
                }
                ((s)object).R = false;
            }
            j.L.g(2048);
            ((s)object).b();
        }
        for (n2 = as.size() - 1; n2 >= 0; --n2) {
            Object object = as.elementAt(n2);
            if (object instanceof p) {
                object = (p)object;
                ((p)object).c();
                if (((p)object).r) continue;
                as.removeElement(object);
                continue;
            }
            object = (aa)object;
            ((aa)object).c();
            if (((p)object).r) continue;
            as.removeElement(object);
        }
        int n18 = at.size();
        for (n2 = 0; n2 < n18; ++n2) {
            as.addElement(at.elementAt(n2));
        }
        at.removeAllElements();
    }

    private void s() {
        aa.f();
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

    private void t() {
        this.ba = true;
        j.L.h();
        this.p();
        this.bk = null;
        this.I();
        o.a();
        aa.f();
        this.u();
        this.C = (byte)4;
        this.b();
        this.B = this.N;
        this.aN = this.B >> 1;
        this.J = true;
        this.S = false;
        this.T = false;
        this.aR = false;
        this.ba = false;
    }

    private void u() {
        System.gc();
        if (this.aG == null) {
            this.aG = w.a("splash");
        }
    }

    public final void f() {
        if (!q.a(this.E)) {
            this.V = (byte)(this.V + 1);
        } else {
            this.aU = (byte)(this.aU | 1 << this.E - 50);
        }
        this.v();
        j.L.a(this.a(null, j.b(45), this.B, 3700));
        this.S = true;
    }

    public final void g() {
        this.aR = true;
        this.v();
    }

    public final void h() {
        c c2;
        int n2;
        int n3 = 1;
        if (this.E == 6 && (this.d((byte)8).i <= 0 || this.d((byte)14).i <= 0)) {
            n3 = 1;
        } else {
            for (n2 = 0; n2 < this.m.size(); ++n2) {
                c2 = (c)this.m.elementAt(n2);
                if (c2 == null || c2.A != 0 || c2.i <= 0 || c2.d((byte)1)) continue;
                n3 = 0;
                break;
            }
        }
        if (n3 != 0) {
            j.L.a(this);
            boolean bl = s.f(2);
            n2 = bl ? 1 : 0;
            if (bl) {
                this.cw = null;
                for (n3 = 0; n3 < this.m.size(); ++n3) {
                    Object object = (c)this.m.elementAt(n3);
                    if (object == null || ((c)object).A == 2 || ((c)object).i == ((c)object).j || (c2 = this.d(((c)object).l, ((c)object).m)) != null && c2 != object) continue;
                    ((c)object).i = ((c)object).j;
                    ((c)object).C = 0;
                    ((c)object).F = null;
                    ((c)object).f((byte)1);
                    object = aa.a(((c)object).D.h, ((c)object).D.i, (byte)16);
                    at.addElement(object);
                }
                this.b("[\u7531yc\u6fc0\u6d3b\u5206\u4eab]", "\u5df1\u65b9\u961f\u4f0d\u5168\u4f53\u590d\u6d3b\u5e76\u4e14HP\u52a0\u5230\u6700\u5927\uff01");
                if (this.G != 0) {
                    this.F();
                }
                if (this.G == 0) {
                    this.H = (byte)(this.H - 1);
                    this.dh = (byte)(this.dh - 1);
                }
                this.p = null;
                this.J = true;
                this.K = true;
                return;
            }
        }
        this.v();
        j.L.a(this.a(null, j.b(46), this.B, 2000));
        this.T = true;
    }

    private void v() {
        this.G = 0;
        this.J = false;
        this.K = false;
    }

    private void a(byte by, int n2, int n3, byte by2, byte by3) {
        this.a(this.al, 0);
        this.aO = this.D;
        this.D = by2;
        this.aQ = true;
        this.z = by == 2 || by == 3 || by3 == 1 ? this.a(this.o, n2, n3, by, null) : this.o.a((int)this.o.l, (int)this.o.m, by);
        this.y = 0;
        this.R = true;
        if (by == 2 || by == 3 || by3 == 1) {
            if (n3 != 99) {
                this.o.a(this.al, (int)this.o.l, (int)this.o.m, n2, n3, null);
            }
        } else {
            this.o.a(this.al, (int)this.o.l, (int)this.o.m, -1, -1, null);
        }
        this.k.a(this.ce[1]);
        this.c(this.z[this.y].l, this.z[this.y].m);
        j.L.a(this);
    }

    public final void i() {
        this.y = 0;
        this.o = null;
        this.z = new c[0];
        this.a(this.al, 0);
        this.R = false;
    }

    private void w() {
        this.bg = 0;
        this.f((byte)8);
    }

    public final void a(c object, c c2) {
        if (c2.C == 4) {
            object = new r();
            new r().c = (byte)-99;
            ((r)object).b = r.a(c2.l, c2.m);
            r.e.addElement(object);
            this.o.f();
            this.D = 0;
            this.b();
            this.i();
            this.k.a(this.ce[0]);
            if (this.aV[this.G] == 0) {
                this.aZ = this.ad;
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

    private final void x() {
        r r2 = new r();
        new r().c = (byte)-99;
        r2.b = this.bD;
        r.e.addElement(r2);
        this.bD = null;
    }

    public final void b(c c2, c c3) {
        s.a(c2);
        s.a(c3);
        c c4 = c3;
        c c5 = c2;
        s s2 = this;
        if (c5.i <= 0) {
            s2.aJ = c5;
        }
        if (c4.i <= 0) {
            s2.aJ = c4;
        }
        if (s2.aJ != null && s2.aJ.A == 2 && (c5 = s2.aJ == c5 ? c4 : c5) != null && s2.aJ.s != null) {
            s2.a(c5, s2.aJ.s);
            s2.aJ.s = null;
        }
        if (this.bE) {
            if (this.s.A != 2) {
                this.a(this.s, this.w, this.bF, true, false);
            }
        } else {
            boolean bl;
            boolean bl2 = true;
            if (this.aJ != null && this.aJ.A != 2) {
                bl2 = false;
            }
            if (c2.A == 2 && c3.A == 2) {
                bl2 = false;
            }
            boolean bl3 = bl = this.aJ != null && this.aJ.A == 2;
            if (bl2) {
                c c6 = c2;
                c4 = c3;
                if (c2.A == 2) {
                    c6 = c3;
                    c4 = c2;
                }
                this.a(c6, c4, bl, c.G, false);
            }
            this.aJ = null;
        }
        this.i();
        this.k.a(this.ce[0]);
        this.f((byte)0);
        if (this.G == c2.A) {
            c2.f();
        } else if (this.G == c3.A) {
            c3.f();
        }
        c2.I = true;
        c3.I = true;
        this.w = null;
        this.s = null;
        this.aJ = null;
        c.G = false;
        this.bE = false;
        this.bF = false;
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
        if (c2.p == c.a() - 1) {
            return;
        }
        int n2 = 0;
        if (j2.bE && j2.z != null && j2.z.length > 0) {
            for (int i2 = 0; i2 < j2.z.length; ++i2) {
                if (j2.z[i2] == null) continue;
                n2 += c2.a(j2.z[i2], j2.z[i2].i <= 0, bl2, bl3);
            }
        } else {
            n2 = c2.a(c3, bl, bl2, bl3);
        }
        r r2 = new r();
        p p2 = p.a("\u7ecf\u9a8c+" + n2, 0, 0, (byte)-1);
        p2.a(c2.D.h + 12, c2.D.i - 6);
        r2.c = (byte)-99;
        z z2 = new z(2);
        new z(2).k = c2;
        z2.m = p2;
        r2.b = z2;
        r.e.addElement(r2);
        int n3 = 0;
        byte by = c2.p;
        boolean bl4 = false;
        while (c2.y + n2 >= s.a(c2, (int)c2.p)) {
            ++n3;
            c2.p = (byte)(c2.p + 1);
            c2.x = (short)(c2.x + 5);
            bl3 = c2.a(true);
            if (bl3) {
                bl4 = true;
            }
            if (c2.p != c.a() - 1) continue;
            m.m = 0;
            m.g("\u606d\u559c\u4f60,\u4f60\u5df2\u8fbe\u5230\u7b49\u7ea7\u4e0a\u965020\u7ea7,\u6309'0'\u53ef\u63d0\u5347\u7b49\u7ea7\u4e0a\u9650\uff01");
            break;
        }
        c2.y = (short)(c2.y + n2);
        if (n3 > 0) {
            String string = "\u7b49\u7ea7" + (by + 1) + " -- " + "\u7b49\u7ea7" + (c2.p + 1);
            if (bl4) {
                string = string + "\n" + j.a("(\u83b7\u5f97\u65b0\u6280\u80fd)", 0xFFFF00);
            }
            a a2 = j2.a(j.b(41), string, j2.B, 1500);
            j2.a(j.b(41), string, j2.B, 1500).g = 0xFFFF00;
            r r3 = new r();
            new r().c = (byte)-99;
            z z3 = new z(2);
            new z(2).k = c2;
            z3.l = a2;
            r3.b = z3;
            r.e.addElement(r3);
            j j2 = new b(c2, s.d(-1), j2);
            r3 = new r();
            new r().c = (byte)-99;
            z3 = new z(2);
            new z(2).k = c2;
            z3.l = j2;
            r3.b = z3;
            r.e.addElement(r3);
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
            ad ad2 = (ad)c2.t.elementAt(i2);
            if (!ad2.a.a()) continue;
            int n4 = 0;
            if (ad2.b() == 9) {
                if (c2.k < ad2.a.h) continue;
                n4 = 10;
                n3 = c.a(c3, c3.r, c2);
                if (n3 > 45 + c2.i / 30) {
                    n3 = c.a(c3, c3.r, c2, false) * c.a(ad2, 2);
                    int n5 = m.a(100);
                    if (n3 > c2.i) {
                        if (n5 < 80) {
                            c2.r = ad2;
                            return;
                        }
                    } else if (n5 < 20) {
                        c2.r = ad2;
                        return;
                    }
                }
            } else {
                if (!c.a(c2, ad2, (byte)3)) continue;
                boolean bl = c2.a(ad2, c3, c3.l, c3.m);
                n3 = bl ? 1 : 0;
                if (!bl) continue;
                n4 = c.a(ad2, 2) * (c.a(ad2, 0) * c.a(ad2, 1) / 100);
            }
            if (n4 <= n2) continue;
            n2 = n4;
            c2.r = ad2;
        }
    }

    private void d(c c2, c c3) {
        int n2;
        int n3;
        int n4;
        this.bE = false;
        c2.I = true;
        c3.I = true;
        c2.H = 0;
        c3.H = 0;
        boolean bl = c3.a(c3.r, c2, c2.l, c2.m);
        boolean bl2 = false;
        if (t.a(c3, 3) && bl && !t.a(c2, 3)) {
            bl2 = true;
        } else if ((t.a(c2, 8) || t.a(c2, 9)) && bl) {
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
        if (t.a(c2, 1)) {
            n5 = 2;
        }
        if (t.a(c3, 1)) {
            n6 = 2;
        }
        for (n4 = 0; !(n4 >= n5 || c2.r.a() && c2.r.e <= 0); ++n4) {
            n3 = c.a(c2.r, 2);
            n3 += t.a(c2, c2.r, (byte)30);
            for (n2 = 0; n2 < n3; ++n2) {
                this.e(c2, c3);
                if (c3.i <= 0) break;
            }
            c2.r.a(1, false);
            c.b(c2, c2.k - c2.r.a.h);
            if (c3.r != null && c3.r.b() == 9) {
                c.b(c3, c3.k - c3.r.a.h);
            }
            this.x();
            if (c3.i > 0) continue;
            return;
        }
        if (bl && c3.I) {
            for (n4 = 0; !(n4 >= n6 || c3.r.a() && c3.r.e <= 0); ++n4) {
                n3 = c.a(c3.r, 2);
                n3 += t.a(c3, c3.r, (byte)30);
                for (n2 = 0; n2 < n3; ++n2) {
                    this.e(c3, c2);
                    if (c2.i <= 0) break;
                }
                c3.r.a(1, false);
                c.b(c3, c3.k - c3.r.a.h);
                this.x();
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
        boolean bl2 = bl = m.b(100) < c.a(c2, c2.r, c3);
        if (c.a(c2.r, 10) == 7 && c3.q.b == 5) {
            bl = false;
        }
        boolean bl3 = false;
        if (bl) {
            n2 = c.a(c2, c2.r);
            if (c2.A == 2 && n2 <= 10) {
                n2 = 0;
            }
            bl3 = m.b(100) < n2;
        }
        n2 = 0;
        if (bl) {
            if (t.a(c2, 10)) {
                c3.I = false;
            }
            if (t.a(c2, 11) && c3.q.b != 5) {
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
            if (this.bE) {
                if (c2.r.b() == 3) {
                    if (c3 != this.w) {
                        n2 /= 2;
                    }
                } else if (c2.r.b() == 4 && c3 != this.w) {
                    n2 /= 3;
                }
            } else if (t.a(c2, 8)) {
                n2 = n2 * 15 / 10;
            } else if (t.a(c2, 9)) {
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
        if (this.bD == null) {
            this.bD = new z(3);
            this.bD.v = c2.r.b();
        }
        this.bD.t = c2;
        this.bD.u = c2.r;
        this.bD.a(c3, by, -n2, (byte)0, bl3);
        if (this.bE) {
            this.bD.w = true;
        }
        return n2;
    }

    private boolean y() {
        return r.e.size() == 0 && this.J && j.L.a == this;
    }

    /*
     * WARNING - void declaration
     */
    private void a(int n2, boolean bl, boolean bl2, boolean bl3) {
        void var4_7;
        as = new Vector();
        this.K = true;
        this.bf = false;
        this.bd = false;
        this.aI = null;
        this.n = null;
        this.cs[2] = 0;
        this.cs[1] = 0;
        this.H = 1;
        this.G = 0;
        this.b(bl);
        this.cM = null;
        this.cD = null;
        this.cE = null;
        this.cB = null;
        this.cC = null;
        this.cG = null;
        this.cw = null;
        this.af = null;
        this.al = null;
        this.bI = null;
        this.aQ = true;
        this.bH = null;
        if (n2 != 99) {
            this.bt = this.aj;
            this.bH = s.a((int)this.aj, false, (int)this.X);
        }
        this.az = null;
        if (var4_7 == false) {
            this.g(n2);
            this.h(10);
            if (bl2) {
                int dataInputStream = n2;
                s s2 = this;
                try {
                    DataInputStream dataInputStream2 = new DataInputStream(m.c("p" + dataInputStream));
                    s2.a(dataInputStream2);
                    if (q.a(s2.E)) {
                        s2.B();
                    }
                    dataInputStream2.close();
                }
                catch (Exception exception) {}
            }
            this.h(20);
            ab.c();
            ab.a(n2);
            this.h(30);
        }
        this.S = false;
        this.T = false;
        this.aR = false;
        this.U = false;
    }

    private void e(byte by) {
        if (by == -1) {
            return;
        }
        this.br[by & 0xFF] = true;
    }

    private void z() {
        this.aG = null;
        this.p();
        System.gc();
        this.B = this.N - aL;
        this.aN = this.B >> 1;
        this.C = (byte)11;
        this.D = 0;
        this.h(0);
    }

    private void A() {
        int n2;
        this.bk = null;
        System.gc();
        bG = new byte[255][];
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
                s.bG[n3] = new byte[nArray[n3]];
                dataInputStream.read(bG[n3]);
            }
        }
        catch (Exception exception) {
            bG = new byte[255][];
        }
        this.h(35);
        n2 = 0;
        try {
            this.bk = new w[255];
            for (int i2 = 0; i2 < 255; ++i2) {
                int n4 = i2;
                s s2 = this;
                if (!(n4 >= s2.br.length ? false : s2.br[n4])) continue;
                this.bk[i2] = i2 < 10 ? w.a("map_0" + i2, -2, bG[i2]) : w.a("map_" + i2, -2, bG[i2]);
                if (++n2 % 10 != 0) continue;
                this.h(n2 + 40);
            }
            bG = null;
            System.gc();
            this.h(92);
            o.a(2);
            this.h(100);
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    private void b(boolean bl) {
        if (bl) {
            this.m = new Vector();
            this.n = null;
            ad.f = new Vector();
            c.b = 5000;
        }
        this.z = null;
        this.p = null;
        this.o = null;
    }

    private int a(int n2, int n3, int n4) {
        if (this.af[n2][n4][n3] == -1) {
            return -1;
        }
        return this.af[n2][n4][n3] & 0xFF;
    }

    private void g(int n2) {
        try {
            int n3;
            int n4;
            int n5;
            DataInputStream dataInputStream = new DataInputStream(m.c("m" + n2));
            this.af = null;
            this.al = null;
            this.bI = null;
            this.ag = dataInputStream.readByte();
            this.ai = dataInputStream.readByte();
            this.ah = dataInputStream.readByte();
            this.af = new byte[this.ag][this.ah][this.ai];
            this.al = new byte[this.ah][this.ai];
            this.bI = new byte[this.ah][this.ai];
            this.br = new boolean[ag.d];
            int n6 = 0;
            byte[][] byArray = new byte[40][3];
            for (n5 = 0; n5 < this.ag; ++n5) {
                for (n4 = 0; n4 < this.ah; ++n4) {
                    for (int i2 = 0; i2 < this.ai; ++i2) {
                        this.af[n5][n4][i2] = dataInputStream.readByte();
                        if (n2 == -1) continue;
                        this.e(this.af[n5][n4][i2]);
                        ag ag2 = ag.a(this.af[n5][n4][i2]);
                        if (ag2 == null || ag2.b == null || (n3 = ag2.b[0]) == 0) continue;
                        this.e(ag.a(i2, n4, (byte)1));
                        byArray[n6][0] = (byte)i2;
                        byArray[n6][1] = (byte)n4;
                        byArray[n6][2] = (byte)n5;
                        ++n6;
                    }
                }
            }
            if (n2 != -1) {
                this.bm = new Vector();
                this.bl = new byte[n6][];
                for (n5 = 0; n5 < n6; n5 = (int)((short)(n5 + 1))) {
                    this.bl[n5] = byArray[n5];
                }
                n5 = dataInputStream.read();
                if (n5 > 0) {
                    ct = new byte[n5][7];
                    block12: for (n4 = 0; n4 < n5; ++n4) {
                        boolean bl = false;
                        int n7 = 0;
                        s.ct[n4][0] = dataInputStream.readByte();
                        s.ct[n4][1] = dataInputStream.readByte();
                        s.ct[n4][2] = dataInputStream.readByte();
                        switch (ct[n4][0]) {
                            case 1: {
                                s.ct[n4][3] = dataInputStream.readByte();
                                continue block12;
                            }
                            case 4: {
                                n7 = dataInputStream.readInt();
                                bl = true;
                            }
                            case 2: {
                                n3 = dataInputStream.readInt();
                                if (bl) {
                                    n3 = m.a(n7, n3);
                                }
                                s.ct[n4][3] = (byte)(n3 >>> 24);
                                s.ct[n4][4] = (byte)(n3 >> 16);
                                s.ct[n4][5] = (byte)(n3 >> 8);
                                s.ct[n4][6] = (byte)n3;
                                continue block12;
                            }
                            case 3: {
                                n2 = m.b(100);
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
                                s.ct[n4][3] = n6;
                            }
                        }
                    }
                }
                this.bp = dataInputStream.readByte();
                this.bq = dataInputStream.readByte();
            }
            this.bn = this.ai * 24;
            this.bo = this.ah * 24;
            dataInputStream.close();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    private void B() {
        int n2;
        int n3;
        if (((s)object).bp == -1 && ((s)object).bq == -1) {
            return;
        }
        Vector<c> vector = new Vector<c>();
        for (int i2 = 0; i2 < ((s)object).m.size(); ++i2) {
            c c2 = (c)((s)object).m.elementAt(i2);
            if (c2 == null || c2.q.b != 0) continue;
            vector.addElement(c2);
        }
        Vector<int[]> vector2 = new Vector<int[]>();
        for (n3 = ((s)object).bp; n3 < ((s)object).bp + 5; ++n3) {
            n2 = ((s)object).bq;
            while (n2 < ((s)object).bq + 5) {
                vector2.addElement(new int[]{n3, n2++});
            }
        }
        for (n3 = 0; n3 < vector.size(); ++n3) {
            if (vector2.size() <= 0) {
                return;
            }
            n2 = m.a(vector2.size() - 1);
            Object object = (int[])vector2.elementAt(n2);
            c c3 = (c)vector.elementAt(n3);
            c3.a((int)object[0], (int)object[1]);
            c3.f((byte)1);
            vector2.removeElementAt(n2);
        }
    }

    private void a(DataInputStream dataInputStream) {
        byte[][] byArray = new byte[this.ah][this.ai];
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
                by9 = m.a(1);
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
                    n4 = m.b(n8);
                    n3 = 0;
                    for (by11 = 0; by11 < this.ai; by11 = (byte)(by11 + 1)) {
                        for (by10 = 0; by10 < this.ah; by10 = (byte)(by10 + 1)) {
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
                    ad ad2;
                    ad ad3 = (ad)c2.t.elementAt(n4);
                    if (ad3 == null || !ad3.a.a(1) || (ad2 = ad.a((byte)(ad3.a.c + 1), (byte)-1)) == null) continue;
                    ad2.d = ad3.d;
                    ad2.c = ad3.c;
                    c2.b(ad2);
                    c2.s = ad2;
                    continue block0;
                }
                continue;
            }
            c c3 = c.a(by2, by3, by6, n6, n7);
            c.a(by2, by3, by6, n6, n7).p = by5;
            c3.j = s2;
            c3.d = byArray2;
            for (n3 = 0; n3 < byArray3.length; ++n3) {
                ad ad4;
                ad ad5 = ad.a(byArray3[n3], (byte)-1);
                if (ad5 == null) continue;
                ad5.d = by4;
                ad5.c = by4;
                c3.b(ad5);
                if (c3.s != null || !ad5.a.a(1) || (ad4 = ad.a((byte)(byArray3[n3] + 1), (byte)-1)) == null) continue;
                ad4.d = by4;
                ad4.c = by4;
                c3.b(ad4);
                c3.s = ad4;
            }
            c3.a(by9, (byte)-1);
            if (c3.A == 2) {
                c3.s = ad.a(by);
            }
            c3.B = by7;
            c3.c = by8;
            c3.a(false);
            c.a(c3);
        }
    }

    private void a(byte[][] byArray, int n2) {
        for (n2 = 0; n2 < this.ah; ++n2) {
            for (int i2 = 0; i2 < this.ai; ++i2) {
                byArray[n2][i2] = 0;
            }
        }
    }

    private void b(c c2) {
        this.f((byte)1);
        this.aQ = true;
        this.a(this.al, 0);
        c2.a(this.al);
        this.R = true;
        this.k.a(this.ce[2]);
    }

    private final Vector c(c c2) {
        Vector<g> vector = new Vector<g>();
        if (c2 != null) {
            for (int i2 = 0; i2 < c2.u.size(); ++i2) {
                g g2 = (g)c2.u.elementAt(i2);
                if (g2.f == -1 || c2.k < g2.e || g2.n != 0 && (g2.p == 0 ? this.a(this.o, (int)g2.m, (int)g2.n, (byte)0, null).length <= 0 : this.a(this.o, (int)g2.m, (int)g2.n, (byte)2, null).length <= 0)) continue;
                boolean bl = false;
                for (int i3 = 0; i3 < c2.w.size(); ++i3) {
                    t t2 = (t)c2.w.elementAt(i3);
                    if (t2.a.n != 0 || t2.a.b != g2.b) continue;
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
        byte[] byArray = new byte[((s)object).ca.length];
        if (((s)object).a(c2, (byte)0).size() > 0 && !t.a(c2, 15)) {
            ++n2;
            byArray[0] = 0;
        }
        if (((s)object).c(c2).size() > 0 && !t.a(c2, 14)) {
            byArray[n2++] = 1;
        }
        if (c2.k >= 2 && s.e(c2).size() > 0) {
            byArray[n2++] = 2;
        }
        byArray[n2++] = 3;
        if (s.a(c2, c2.t, (byte)3).size() > 0) {
            byArray[n2++] = 4;
        }
        byArray[n2++] = 5;
        Object object = new byte[n2];
        System.arraycopy(byArray, 0, object, 0, n2);
        return object;
    }

    private static Vector a(c c2, Vector vector, byte by) {
        Vector<ad> vector2 = new Vector<ad>();
        for (int i2 = 0; i2 < vector.size(); ++i2) {
            ad ad2 = (ad)vector.elementAt(i2);
            if (!c.a(c2, ad2, (byte)0)) continue;
            vector2.addElement(ad2);
        }
        return vector2;
    }

    private static Vector e(c c2) {
        Vector<ad> vector = new Vector<ad>();
        if (c2 != null) {
            for (int i2 = 0; i2 < c2.t.size(); ++i2) {
                ad ad2 = (ad)c2.t.elementAt(i2);
                if (!ad2.a() || ad2.e >= c.a(ad2, 6)) continue;
                vector.addElement(ad2);
            }
        }
        return vector;
    }

    private static Vector f(c c2, c c3) {
        Vector<Object> vector = new Vector<Object>();
        if (c2 != null && c3 != null) {
            for (int i2 = 0; i2 < c2.t.size(); ++i2) {
                ad ad2 = (ad)c2.t.elementAt(i2);
                if (!(ad2.b() == 9 ? c2.k >= ad2.a.h : c.a(c2, ad2, (byte)3) && c2.a(ad2, c3, c3.l, c3.m))) continue;
                vector.addElement(ad2);
            }
        }
        vector.addElement(new String("------"));
        return vector;
    }

    private Vector a(c c2, byte by) {
        Vector vector = new Vector();
        for (by = 0; by < c2.t.size(); by = (byte)(by + 1)) {
            int n2;
            ad ad2 = (ad)c2.t.elementAt(by);
            if (!c.a(c2, ad2, (byte)3) || (!t.a(c2, 6) ? c.a(ad2, 9) == 1 && !t.a(c2, 5) && c2.K : c2.K)) continue;
            int n3 = c.a(ad2, 4);
            if (c2.a(ad2, (int)c2.l, (int)c2.m, n3, n2 = c.a(ad2, 5), (byte)0).length <= 0) continue;
            vector.addElement(ad2);
        }
        return vector;
    }

    private c[] a(c c2, int n2, int n3, byte by, ad ad2) {
        Vector<c> vector = new Vector<c>();
        int n4 = this.m.size();
        for (int i2 = 0; i2 < n4; ++i2) {
            c c3 = (c)this.m.elementAt(i2);
            if (c3.d((byte)1) || (by != 4 ? by == 0 && this.F[c3.A] == this.F[c2.A] || by == 2 && this.F[c3.A] != this.F[c2.A] || by == 3 && c3.A != c2.A : c3 == this.s)) continue;
            int n5 = Math.abs(c3.l - c2.l) + Math.abs(c3.m - c2.m);
            if (ad2 != null) {
                int n6 = c.a(ad2, 10);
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
                } else if (n6 != 2 ? n6 == 1 && this.s != null && !s.a((int)c3.l, (int)c3.m, c2, this.s) : this.s != null && !s.b(c3.l, c3.m, c2, this.s)) continue;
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

    private a a(byte by, byte[] byArray, String[] stringArray, aa aa2, j j2) {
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
        if (aa2.h + j3.Z > j3.O) {
            n2 = j3.M;
            n3 = 24;
            n4 = 7;
        }
        a a2 = new a(11, 12, n4);
        int n5 = 0;
        n5 = m.j + 2;
        a2.D = 14;
        a2.g = 0;
        a2.h = 1848415;
        a2.k = true;
        a2.a(stringArray2, n2, 14, -1, j3.B - 14, n3, 0, null, n5);
        j j3 = a2;
        s.a((a)j3, true);
        a2.a(j2);
        j.L.a(a2);
        return a2;
    }

    public final void j() {
        this.bJ = null;
        this.bK = null;
        this.bL = null;
    }

    private final void b(String string) {
        if (this.bK == null) {
            return;
        }
        int n2 = (m.j << 1) + (a.J << 1) + 2;
        if (n2 < aL) {
            n2 = aL;
        }
        this.bK.a(null, null, string, this.M, n2, (byte)2);
        this.bK.h = 10140277;
        this.bK.i = 10140277;
        this.bK.K = false;
        this.bK.g = 0;
        this.bK.H = true;
        this.bK.A = 1;
    }

    private void a(c c2, j j2, byte by) {
        Object object;
        if (c2 == null) {
            return;
        }
        this.bM = by;
        this.bJ = new a(15, 15, 15);
        this.bJ.z = this.N;
        this.bJ.w = false;
        by = 0;
        int n2 = 20;
        if (this.o.D.h + this.Z > this.O) {
            by = (byte)this.M;
            n2 = 24;
        }
        Vector vector = null;
        if (this.bM == 0) {
            vector = this.a(c2, (byte)0);
        } else if (this.bM == 1) {
            vector = s.a(c2, c2.t, (byte)3);
        } else if (this.bM == 2) {
            vector = this.c(c2);
        } else if (this.bM == 3) {
            vector = s.e(c2);
        } else if (this.bM == 4) {
            vector = s.f(c2, this.o);
        }
        int n3 = vector.size();
        Vector<Object> vector2 = new Vector<Object>(n3);
        Vector<w> vector3 = new Vector<w>(n3);
        new Vector();
        for (int i2 = 0; i2 < n3; ++i2) {
            if (this.bM == 4 && i2 == n3 - 1) {
                object = (String)vector.elementAt(i2);
                vector2.addElement(object);
                vector3.addElement(null);
                continue;
            }
            if (this.bM == 2) {
                object = (g)vector.elementAt(i2);
                vector2.addElement(((g)object).c);
                vector3.addElement(((g)object).a());
                continue;
            }
            object = (ad)vector.elementAt(i2);
            vector2.addElement(((ad)object).a.e);
            vector3.addElement(c.c((ad)object));
        }
        Object[] objectArray = new String[vector2.size()];
        object = new w[vector3.size()];
        vector2.copyInto(objectArray);
        vector3.copyInto((Object[])object);
        this.bL = new a(11, 12, 15);
        this.bL.g = 0;
        this.bL.h = 14801599;
        this.bL.i = 14801599;
        this.bL.K = false;
        this.bL.k = true;
        if (this.bM == 2) {
            this.bL.B = 14;
        }
        this.bL.a((String[])objectArray, (w[])object, null, false, by, 14, -1, this.B - 14, n2, 0, null, false, m.j);
        this.bL.e = vector;
        this.bK = new a(10, 0, 15);
        Object object2 = null;
        if (this.bM == 2) {
            object2 = (g)vector.elementAt(0);
            object2 = ((g)object2).b();
        } else if (this.bM == 4) {
            if (vector.size() == 1) {
                object2 = (String)vector.elementAt(0);
                object2 = "[\u53cd\u51fb\u6b66\u5668\u9009\u62e9]\n" + (String)object2;
            } else {
                object2 = (ad)vector.elementAt(0);
                object2 = "[\u53cd\u51fb\u6b66\u5668\u9009\u62e9]\n" + ((ad)object2).a(false);
            }
        } else {
            object2 = (ad)vector.elementAt(0);
            object2 = ((ad)object2).a(false);
        }
        this.b((String)object2);
        this.bJ.a(this.bL, this.bL.n, this.bL.o, 0);
        this.bJ.a(this.bK, 0, this.N, 36);
        if (this.bM != 4) {
            this.bJ.a(j2);
        }
        this.bJ.a((byte)0, true);
        this.bJ.y = true;
        j.L.a(this.bJ);
    }

    public final void a(Graphics graphics) {
        if (this.C == 39) {
            if (this.bH != null) {
                this.b(graphics);
                graphics.setFont(m.f);
                int n2 = this.P - m.j / 2 - 10;
                this.b(graphics, 0, n2, 10);
                graphics.setColor(0xFFFFFF);
                graphics.drawString(this.bH, this.O, this.P - m.i / 2, 17);
            }
            return;
        }
        if (this.C == 38) {
            int n3;
            int n4;
            Graphics graphics2 = graphics;
            s s2 = this;
            s2.b(graphics2);
            if (s2.dl != null) {
                n4 = s2.O - (s2.dl.b >> 1);
                n3 = s2.P - s2.dl.b - 2;
                graphics2.setClip(n4, n3, s2.dl.b, s2.dl.b);
                s2.dl.a(graphics2, n4 - s2.dm * s2.dl.b, n3);
                graphics2.setClip(0, 0, s2.M, s2.N);
            }
            graphics2.setColor(12445022);
            if (s2.dk != null) {
                n4 = s2.O - (s2.dk.a >> 1);
                n3 = s2.P + 2;
                s2.dk.a(graphics2, n4, n3);
                graphics2.fillRect(n4 + 1 + 1, n3 + 13 + 1, s2.aW * (s2.dk.a - 4) / 100, 5);
                return;
            }
            graphics2.fillRect(s2.O - 50, s2.P + 2, s2.aW, 5);
            return;
        }
        if (this.C == 3) {
            this.d(graphics);
            graphics.setFont(m.f);
            int n5 = 0;
            boolean bl = false;
            boolean bl2 = false;
            boolean bl3 = false;
            n5 = this.P;
            graphics.setColor(16225309);
            if (this.aW > 0) {
                graphics.drawString(this.aW + "%", this.O, n5, 33);
            }
            a.a(graphics, 2, n5 + 2, this.aW * (this.M - 6) / 100, 3);
            return;
        }
        if (this.C == 35) {
            this.e(graphics);
            return;
        }
        if (this.C == 8) {
            return;
        }
        if (this.C == 4) {
            Graphics graphics3 = graphics;
            s s3 = this;
            if (s3.bC != 0) {
                if (s3.bC < 4 || s3.ba) {
                    s3.g(graphics3);
                    return;
                }
                graphics3.setFont(m.f);
                s3.b(graphics3);
                if (s3.aG != null) {
                    if (s3.aG.b > s3.N) {
                        s3.aG.a(graphics3, s3.O, 0, 17);
                    } else {
                        s3.aG.a(graphics3, s3.O, s3.P, 3);
                    }
                }
                if (s3.ae) {
                    s.a(graphics3, j.b(21), s3.aM, s3.N - m.j - 2, 33, 0xFFFFFF, 0);
                }
                graphics3.setColor(0xFFFFFF);
                graphics3.drawString(j.b(22), s3.aM, s3.B - 2, 33);
            }
            return;
        }
        if (this.C == 17) {
            Graphics graphics4 = graphics;
            s s4 = this;
            s4.d(graphics4);
            graphics4.setFont(m.f);
            String string = j.b(12);
            if (s4.C == 17) {
                string = j.b(61);
            }
            int n6 = s4.M - 100 >> 1;
            int n7 = s4.P + 10;
            graphics4.setColor(0xFFFFFF);
            graphics4.drawString(string, s4.O, n7, 33);
            graphics4.setColor(28364);
            graphics4.fillRect(n6 - 2, n7 += 2, 104, 8);
            graphics4.setColor(15659249);
            graphics4.fillRect(n6 - 1, n7 + 1, 102, 6);
            graphics4.setColor(1848415);
            graphics4.fillRect(n6, n7 + 2, s4.aW, 4);
            return;
        }
        if (this.ba) {
            this.g(graphics);
            return;
        }
        if (this.bd) {
            if (this.be >= 6) {
                this.g(graphics);
                return;
            }
            int n8 = this.N;
            int n9 = this.M;
            boolean bl = false;
            bl = false;
            int n10 = 0;
            int n11 = 6;
            int n12 = this.be;
            boolean bl4 = false;
            Graphics graphics5 = graphics;
            s.a(graphics5, 0, n12, 6, n10, 0, 0, n9, n8, false);
            return;
        }
        if (this.U) {
            graphics.setClip(0, 0, this.M, this.N);
            this.d(graphics);
        } else if (this.D == 14 && this.bc >= 1) {
            graphics.setClip(0, 0, this.M, this.N);
            this.d(graphics);
        } else if (this.D == 10 && this.bc >= 1) {
            graphics.setClip(0, 0, this.M, this.N);
            this.d(graphics);
        } else {
            graphics.setClip(0, 0, this.A, this.B);
            if (this.bn < this.A || this.bo < this.B) {
                graphics.setColor(0);
                graphics.fillRect(0, 0, this.A, this.B);
            }
            if (this.D == 20) {
                this.c(graphics);
            } else {
                int n13;
                int n14;
                int n15;
                if (this.aw) {
                    n15 = m.d() % 10;
                    if (this.cN) {
                        n15 = 0;
                    }
                    n14 = m.d() % 4;
                    graphics.translate(n15, n14);
                    this.f(graphics);
                    graphics.translate(-n15, -n14);
                } else {
                    this.f(graphics);
                }
                for (n15 = this.bm.size() - 1; n15 >= 0; --n15) {
                    n14 = 0;
                    if (this.ae) {
                        n14 = -1;
                    }
                    byte[] byArray = (byte[])this.bm.elementAt(n15);
                    this.aF.a(graphics, byArray[0] * 24 + this.Z + 12, byArray[1] * 24 + this.aa + n14 + 12, 3);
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
                    c2.a(graphics, this.Z, this.aa);
                }
                if (n15 != 0 && this.u != null) {
                    this.u.a(graphics, this.Z, this.aa);
                    if (this.t != null) {
                        this.t.a(graphics, this.Z, this.aa);
                    }
                }
                graphics.setClip(0, 0, this.M, this.N);
                for (n16 = 0; n16 < this.ah; ++n16) {
                    if (this.ag <= 1) continue;
                    for (int i2 = 0; i2 < this.ai; ++i2) {
                        int n17;
                        n15 = this.a(1, i2, n16);
                        ag ag2 = ag.a(this.af[1][n16][i2]);
                        if (ag2 == null || ag2.c == 0 || !aa.a(n17 = i2 * 24 + this.Z, n13 = n16 * 24 + this.aa, 24, 24, 0, 0, this.A, this.B) || n15 == -1) continue;
                        this.bk[n15].a(graphics, n17, n13);
                    }
                }
                if (this.K) {
                    graphics.setClip(0, 0, this.M, this.N);
                    n13 = 3;
                    int n18 = this.aa + 12;
                    n16 = this.Z + 12;
                    Graphics graphics6 = graphics;
                    p p2 = this.k;
                    p2.a(graphics6, p2.c[p2.d], n16, n18, 3);
                }
            }
            int n19 = as.size();
            for (int i3 = 0; i3 < n19; ++i3) {
                p p3;
                Object e2 = as.elementAt(i3);
                if (e2 instanceof p) {
                    graphics.setClip(0, 0, this.M, this.N);
                    p3 = (p)e2;
                    ((p)p3).a(graphics, this.Z, this.aa + p3.l);
                    continue;
                }
                p3 = (aa)e2;
                p3.a(graphics, this.Z, this.aa);
            }
            graphics.setClip(0, 0, this.M, this.N);
            if (this.g != null) {
                this.a(graphics, this.g.f);
            } else {
                this.a(graphics, 2);
            }
        }
        if (this.y()) {
            Graphics graphics7 = graphics;
            s s5 = this;
            if (j.L.n) {
                s5.a(graphics7, 0, (int)j.L.p, s5.N);
            }
            if (j.L.o) {
                s5.a(graphics7, 1, (int)j.L.q, s5.N);
            }
        }
        if (this.ax && (this.cQ & 1) == 0) {
            graphics.setColor(this.cR);
            graphics.fillRect(0, 0, this.M, this.N);
        }
    }

    private void a(Graphics graphics, int n2) {
        if (this.D == 20) {
            return;
        }
        graphics.setFont(m.f);
        int n3 = n2;
        int n4 = this.B;
        int n5 = 0;
        n5 = 0xFFFFFF;
        int n6 = 11380621;
        int n7 = 7237464;
        if (this.r != null && this.r.A == 2) {
            n5 = 0xFF3300;
        }
        a.a(graphics, 0, n4, this.A, aL, 15, n7, n6, 0, 5, false);
        graphics.setClip(0, 0, this.M, this.N);
        if (ae.b) {
            return;
        }
        graphics.setColor(0);
        graphics.drawRect(0, n4, this.A - 1, aL - 1);
        this.b.a(graphics, 0, 0, n4 + 1, 36);
        if (this.r != null) {
            m.a(graphics, n5);
            m.b(graphics, this.r.q.e, n3, this.B + (aL >> 1) - (m.i >> 1), 0);
            if ((n3 += m.f.stringWidth(this.r.q.e) + 5) < 40) {
                n3 = 40;
            }
            n4 = 1;
            if (this.M <= 128) {
                n4 = 0;
            }
            n5 = this.B + (aL >> 1) - 7;
            this.r.a(graphics, n3, n5, 0, this.r.i, true, true, true, n4 != 0);
            this.r.b(graphics, n3, n5 += 8, 0, this.r.k, true, true, true, n4 != 0);
            return;
        }
        n3 = n2;
        n5 = this.N - (n4 += 5) - 24 >> 1;
        n4 += n5;
        for (n2 = 0; n2 < this.ag; ++n2) {
            n5 = this.a(n2, this.ab, this.ac);
            if (n5 == -1) continue;
            this.bk[n5].a(graphics, n3, n4);
        }
        graphics.setColor(0);
        graphics.drawString("\u9632", n3 += 29, (n4 += 24) - 12 - (m.i >> 1), 20);
        n3 += m.f.stringWidth("\u9632");
        n2 = ag.c(this.ab, this.ac);
        String string = String.valueOf(n2);
        if (n2 >= 0) {
            graphics.drawString("+", n3, n4 - 12 - (m.i >> 1), 20);
            n3 += m.f.stringWidth("+");
        }
        graphics.drawString(string, n3, n4 - 12 - (m.i >> 1), 20);
        graphics.drawString("\u907f", n3 += m.f.stringWidth(string) + 5, n4 - 12 - (m.i >> 1), 20);
        n3 += m.f.stringWidth("\u907f");
        n2 = ag.b(this.ab, this.ac);
        string = String.valueOf(n2);
        if (n2 >= 0) {
            graphics.drawString("+", n3, n4 - 12 - (m.i >> 1), 20);
            n3 += m.f.stringWidth("+");
        }
        graphics.drawString(string, n3, n4 - 12 - (m.i >> 1), 20);
    }

    public static w d(int n2) {
        if (n2 < 0) {
            return null;
        }
        w w2 = null;
        System.gc();
        w2 = n2 < 10 ? w.a("portraits_0" + n2) : w.a("portraits_" + n2);
        return w2;
    }

    /*
     * WARNING - void declaration
     */
    public final void a(String string, String string2, byte by, j j2) {
        byte by2;
        void var5_10;
        this.bQ = by;
        this.bN = new a(15, 15, 15);
        this.bN.z = this.N;
        this.bN.w = false;
        this.bN.v = true;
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
        this.bO = new a(14, 15, 15);
        this.bO.a(stringArray, this.A, -1);
        this.bO.f = true;
        this.bP = new a(10, 15, 15);
        this.bP.f = true;
        by2 = 3;
        if (this.bQ == 4) {
            this.bP.A = 1;
            by2 = 2;
        }
        this.bP.a(null, null, string2, this.A, this.N - this.bO.q, by2);
        int n2 = 0;
        this.bN.a(this.bO, this.aM, 0, 17);
        n2 = 0 + this.bO.q;
        this.bN.a(this.bP, this.aM, n2, 17);
        this.bN.a(j2);
        this.bN.y = true;
        j.L.a(this.bN);
    }

    public final a a(String string, String string2, j j2, j j3, int n2) {
        j j4 = ((s)j4).a(string, string2, n2, -1);
        ((a)j4).a((byte)0, true);
        ((a)j4).a(j3);
        ((a)j4).d = j2;
        j.L.a(j4);
        return j4;
    }

    public final a a(String string, String string2, j j2, j j3) {
        return this.a(null, string2, j2, j3, this.B);
    }

    public final void a(a a2, int n2, String object, byte by) {
        block143: {
            if (a2 == this.di) {
                if (by == 0) {
                    j.L.a(this);
                    j.L.a((byte)-1);
                }
                this.di = null;
                return;
            }
            if (a2 == x.b) {
                if (by == 0) {
                    if (!s.e(4)) {
                        boolean bl = s.f(4);
                        n2 = bl ? 1 : 0;
                        if (bl) {
                            this.a("\u673a\u4f53\u6d82\u88c5\u529f\u80fd\u5f00\u542f\uff01", a2, ((a)a2.b).b, 1500);
                        }
                        return;
                    }
                    this.W = (byte)x.b.t;
                    j.L.a(a2.b);
                    x.b = null;
                }
                if (by == 1) {
                    x.b = null;
                }
                return;
            }
            if (a2 == this.bS) {
                if (by == 0) {
                    if (this.bS.t == 0) {
                        new af(this.o, "\u673a\u4f53", ((x)((a)a2.b).b).d, a2, 1, null);
                    } else {
                        ad ad2 = (ad)this.bS.e.elementAt(this.bS.t - 1);
                        if (ad2 != null) {
                            new af(this.o, ad2.a.e, ((x)((a)a2.b).b).d, a2, 2, ad2);
                        }
                    }
                }
                if (by == 1) {
                    this.bS = null;
                }
                return;
            }
            if (a2 == this.bR) {
                if (by == 0) {
                    n2 = ad.b(v.d);
                    c.a(n2);
                    this.o.t.removeElement(v.d);
                    v.d();
                    if (a2.b != null && a2.b instanceof a) {
                        a a3 = (a)a2.b;
                        if (a3.b != null && a3.b instanceof v) {
                            v v2 = (v)a3.b;
                            j.L.a(v2);
                        }
                    }
                }
                this.bR = null;
                return;
            }
            if (a2 == af.b) {
                if (by == 0 && a2.d != null && a2.d instanceof af) {
                    ((af)a2.d).d();
                    j.L.a(a2.b);
                }
                af.b = null;
                return;
            }
            if (a2 == this.bL) {
                if (by == 3 || by == 2) {
                    if (this.bM == 2) {
                        g g2 = (g)this.bL.e.elementAt(this.bL.t);
                        this.b(g2.b());
                        return;
                    }
                    if (this.bM == 4) {
                        if (this.bL.t == this.bL.e.size() - 1) {
                            String string = (String)this.bL.e.elementAt(this.bL.t);
                            this.b("[\u53cd\u51fb\u6b66\u5668\u9009\u62e9]\n" + string);
                            return;
                        }
                        ad ad3 = (ad)this.bL.e.elementAt(this.bL.t);
                        this.b("[\u53cd\u51fb\u6b66\u5668\u9009\u62e9]\n" + ad3.a(false));
                        return;
                    }
                    ad ad4 = (ad)this.bL.e.elementAt(this.bL.t);
                    this.b(ad4.a(false));
                }
                return;
            }
            if (a2 == this.bJ) {
                if (by == 0 && this.bL != null) {
                    if (this.bM == 4) {
                        if (this.cB != null) {
                            this.cB.r = null;
                            if (this.bL.t < this.bL.e.size() - 1) {
                                this.cB.r = (ad)this.bL.e.elementAt(this.bL.t);
                            }
                        }
                        j.L.a(this);
                        this.j();
                        return;
                    }
                    if (this.bM == 2) {
                        this.bh = (g)this.bL.e.elementAt(this.bL.t);
                        if (this.bh.n != 0) {
                            n2 = 0;
                            if (this.bh.p != 0) {
                                n2 = 2;
                            }
                            this.a((byte)n2, (int)this.bh.m, (int)this.bh.n, (byte)7, (byte)1);
                            this.j();
                            return;
                        }
                        c.b(this.o, this.o.k - this.bh.e);
                        c.a(this.o, this.bh.b);
                        this.p = this.o;
                        p p2 = p.a(this.bh.c, 0, -2, (byte)-1);
                        p2.a(this.p.D.h + 12 - 7, this.p.D.i - 6);
                        p2.u = this.bh.a();
                        at.addElement(p2);
                        aa aa2 = aa.a(this.p.D.h, this.p.D.i, (byte)13);
                        at.addElement(aa2);
                        this.aK = p2;
                        j.L.a(this);
                        this.j();
                        return;
                    }
                    if (this.bM == 1) {
                        this.bi = (ad)this.bL.e.elementAt(this.bL.t);
                        j.L.a(this);
                        if (this.bi.a.a(2)) {
                            this.aO = this.D;
                            this.f((byte)23);
                            return;
                        }
                        c.a(this.o, this.bi, true);
                        this.o.f();
                        this.i();
                        this.D = 0;
                        this.b();
                        this.aA = null;
                        this.j();
                        return;
                    }
                    if (this.bM == 0) {
                        this.o.r = this.bi = (ad)this.bL.e.elementAt(this.bL.t);
                        this.a((byte)0, -1, -1, (byte)6, (byte)0);
                        this.j();
                        return;
                    }
                    if (this.bM == 3) {
                        c.b(this.o, this.o.k - 2);
                        this.bi = (ad)this.bL.e.elementAt(this.bL.t);
                        this.bi.a(0, true);
                        this.o.f();
                        this.i();
                        this.D = 0;
                        this.b();
                        this.aA = null;
                        this.j();
                        this.a(this.bi.a.e + "\n" + "\u88c5\u5f39\u5b8c\u6bd5", this, (j)this, 1200);
                    }
                }
                return;
            }
            if (a2 == this.aA && by == 1) {
                if (this.D == 3) {
                    n2 = Math.abs(this.o.l - this.aS) + Math.abs(this.o.m - this.aT);
                    c.b(this.o, this.o.k + n2);
                    this.o.a(this.aS, this.aT);
                    this.m = s.a(this.m);
                    this.b(this.o);
                    this.aQ = true;
                }
                return;
            }
            if (a2 == b.e) {
                if (by == 0 && a2.d != null && a2.d instanceof b) {
                    ((b)a2.d).d();
                    j.L.a(((b)a2.d).b);
                }
                b.e = null;
                return;
            }
            if (a2 == b.f) {
                if (by == 0 && a2.d != null) {
                    j.L.a(a2.d);
                    boolean bl = s.f(10);
                    n2 = bl ? 1 : 0;
                    if (bl) {
                        c c2 = ((b)a2.d).c;
                        c2.x = (short)(c2.x + 10);
                        ((b)a2.d).d += 10;
                        this.a(c2.q.e + "\u6210\u529f\u589e\u673a10\u4e2a\u6280\u80fd\u70b9\u6570", a2.d, a2.d, 1500);
                    }
                }
                b.f = null;
                return;
            }
            if (a2 == this.ay) {
                if (by == 0 && a2.d != null) {
                    j.L.a(a2.d);
                    boolean bl = s.f(6);
                    n2 = bl ? 1 : 0;
                    if (bl) {
                        by = (byte)100000;
                        c.a(100000);
                        this.a(j.b(32) + "\n" + by + j.b(33), a2.d, a2.d, 1500);
                    }
                    return;
                }
                this.ay = null;
                return;
            }
            if (a2 == this.az) {
                if (by == 0) {
                    j.L.a(this);
                }
                return;
            }
            if (a2 == this.ao) {
                if (by == 0) {
                    n2 = k.b.c;
                    this.a(n2, true);
                }
                this.ao = null;
                return;
            }
            if (a2 == this.bU) {
                if (by == 0) {
                    j.L.a(this);
                    Y = true;
                    this.cd = true;
                    this.a(-1, false);
                    this.aA = null;
                }
                this.bU = null;
                return;
            }
            if (a2 == this.bV) {
                if (by == 0) {
                    j.L.a(this);
                    Y = true;
                    this.a(-1, false);
                    this.aA = null;
                }
                this.bV = null;
                return;
            }
            if (a2 == this.bW) {
                if (by == 0) {
                    j.L.a(this);
                    byte[] byArray = ar;
                    if (ar == null) {
                        byArray = m.a("jijia", 1);
                    }
                    this.a(byArray, false);
                    this.aA = null;
                }
                this.bW = null;
                return;
            }
            if (a2 == this.bO) {
                if (by == 2 || by == 3) {
                    if (this.bQ == 1) {
                        this.bP.a(null, j.b(n2 + 53), this.A, this.bP.q);
                    }
                    this.bP.a();
                }
                return;
            }
            if (a2 == this.bN) {
                q.d = null;
                this.bN = null;
                this.bO = null;
                this.bP = null;
                return;
            }
            if (a2 == this.bX) {
                if (by == 0) {
                    j.L.a(this);
                    this.w();
                    this.aA = null;
                }
                this.bX = null;
                return;
            }
            if (a2 == this.bT) {
                if (by == 0) {
                    j.L.a(this);
                    this.t();
                    this.aA = null;
                }
                this.bT = null;
                return;
            }
            if (a2 == this.am) {
                if (by == 0) {
                    j.L.a((byte)1);
                }
                this.am = null;
                return;
            }
            if (a2 == this.an) {
                if (by == 0) {
                    j.L.a((byte)6);
                }
                this.an = null;
                return;
            }
            if (a2.u == 7) {
                j.L.a(this);
                j.L.j();
                return;
            }
            if (object != null && by == 0) break block143;
            return;
        }
        try {
            if (((String)object).equals("\u7ee7\u7eed\u6e38\u620f")) {
                j.L.c(2048);
                return;
            }
            if (((String)object).equals(j.b(47))) {
                this.bX = this.a(null, j.a(44, new String[]{object, ""}), null, (j)a2);
                return;
            }
            if (((String)object).equals(j.b(48))) {
                if (this.az != null) {
                    this.az.a((byte)0, false);
                    this.az.a((j)a2);
                    s.a(this.az, false);
                    j.L.a(this.az);
                }
                return;
            }
            if (((String)object).equals(j.b(20))) {
                this.a(j.b(20), j.b(53), (byte)1, (j)this);
            }
            if (((String)object).equals(j.b(17))) {
                String[] stringArray = m.d;
                k k2 = new k(2, (String)object, stringArray);
                k2.b(j.b(3), j.b(4));
                k2.a(this);
                j.L.a(k2);
                return;
            }
            if (((String)object).equals(j.b(13))) {
                this.bU = this.a(null, j.b(73), null, (j)a2);
                m.g("\u6309'0'\u952e\u6fc0\u6d3b\u5b58\u6863\uff0c\u6218\u6597\u4e2d\u5c31\u80fd\u968f\u65f6\u4fdd\u5b58\u8fdb\u5ea6\u4e86\uff01\uff01");
                return;
            }
            if (((String)object).equals(j.b(94))) {
                this.bV = this.a(null, j.a(44, new String[]{j.b(94), ""}), null, (j)a2);
                return;
            }
            if (((String)object).equals(j.b(14))) {
                if (this.C == 4) {
                    j.L.a(this);
                    byte[] byArray = ar;
                    if (ar == null) {
                        byArray = m.a("jijia", 1);
                    }
                    this.a(byArray, false);
                    return;
                }
                this.bW = this.a(null, j.a(44, new String[]{object, ""}), null, (j)a2);
                return;
            }
            if (((String)object).equals(j.b(49))) {
                this.bT = this.a(null, j.a(44, new String[]{object, ""}), null, (j)a2);
                return;
            }
            if (((String)object).equals(j.b(23))) {
                this.a(this.o, a2, (byte)0);
                return;
            }
            if (((String)object).equals(j.b(101))) {
                this.a(this.o, a2, (byte)3);
                return;
            }
            if (((String)object).equals(j.b(98))) {
                this.a(this.o, a2, (byte)2);
                return;
            }
            if (((String)object).equals(j.b(25))) {
                this.a(this.o, a2, (byte)1);
                return;
            }
            if (((String)object).equals(j.b(24))) {
                w w2 = null;
                if (a2.b != null && a2.b instanceof x) {
                    x x2 = (x)a2.b;
                    w2 = x2.e[x2.c];
                }
                if (w2 == null) {
                    w2 = s.d(-1);
                }
                new ac(this.o, w2, a2);
                return;
            }
            if (((String)object).equals(j.b(28))) {
                new v(this.o, ((x)a2.b).d, a2);
                return;
            }
            if (((String)object).equals(j.b(29))) {
                if (this.o != null) {
                    Vector vector = f.a(this.o, this.o.t, f.d);
                    String[] stringArray = new String[vector.size() + 1];
                    int n3 = 0;
                    for (int i2 = 0; i2 < stringArray.length; ++i2) {
                        if (i2 == 0) {
                            stringArray[i2] = "\u673a\u4f53";
                            continue;
                        }
                        object = (ad)vector.elementAt(n3++);
                        stringArray[i2] = ((ad)object).a.e;
                    }
                    this.bS = x.a(stringArray, a2, this.O, this.P);
                    this.bS.e = vector;
                }
                return;
            }
            if (((String)object).equals(j.b(39)) || ((String)object).equals(j.b(38))) {
                n2 = 0;
                if (((String)object).equals(j.b(38))) {
                    n2 = 1;
                }
                by = 0;
                if (a2 instanceof a) {
                    a a4 = a2;
                    if (a4.b != null && a4.b instanceof v) {
                        v v3 = (v)a4.b;
                        if (v3.b >= 1 && v3.b <= 2) {
                            by = f.b;
                        } else if (v3.b >= v.c) {
                            by = f.c;
                        }
                    }
                }
                new f((byte)n2, (String)(n2 == 1 ? object : j.b(37)), a2, by);
                return;
            }
            if (((String)object).equals(j.b(40))) {
                n2 = ad.b(v.d);
                this.bR = this.a(null, j.a(100, new String[]{"" + n2, v.d.a.e}), a2, a2, this.N);
                return;
            }
            if (((String)object).equals(j.b(99))) {
                if (a2 instanceof a) {
                    a a5 = a2;
                    if (a5.b != null && a5.b instanceof v) {
                        v v4 = (v)a5.b;
                        if (ad.f.size() >= 20) {
                            this.a("\u4ed3\u5e93\u5df2\u6ee1\uff01", v4, (j)a2, 1200);
                            return;
                        }
                        if (v.d != null) {
                            this.o.t.removeElement(v.d);
                            ad.f.addElement(v.d);
                            v.d();
                            j.L.a(v4);
                        }
                    }
                }
                return;
            }
            if (((String)object).equals(j.b(31))) {
                b b2 = new b(this.o, ((x)a2.b).e[((x)a2.b).c], a2);
                j.L.a(b2);
                return;
            }
            if (((String)object).equals(j.b(30))) {
                int n4;
                x.b = new a(11, 12, 3);
                new a(11, 12, 3).g = 0;
                x.b.h = 14801599;
                x.b.i = 14801599;
                x.b.K = false;
                x.b.k = true;
                w[] wArray = null;
                Object object2 = w.a("pl");
                if (object2 != null) {
                    x.b.B = ((w)object2).a / 5;
                    x.b.C = ((w)object2).b;
                    wArray = new w[5];
                    for (int i3 = 0; i3 < wArray.length; ++i3) {
                        wArray[i3] = new w((w)object2, i3, 0, x.b.B, x.b.C);
                    }
                }
                String[] stringArray = new String[]{" \u9ed8 \u8ba4", "\u7a7a\u519b\u4e4b\u84dd", "\u6d77\u519b\u4e4b\u767d", "\u6c99\u6f20\u4e4b\u72fc", "\u68ee\u6797\u8ff7\u5f69"};
                String[] stringArray2 = new String[5];
                object = "<";
                object2 = ">";
                for (n4 = 0; n4 < stringArray2.length; ++n4) {
                    stringArray2[n4] = stringArray[n4];
                    if (n4 != this.W) continue;
                    stringArray2[n4] = (String)object + stringArray2[n4] + (String)object2;
                }
                n4 = -1;
                if (this.N <= 128) {
                    n4 = this.N;
                }
                x.b.a(stringArray2, wArray, null, false, this.O, this.P, -1, n4, 3, 0, null, false, m.j);
                x.b.a((byte)0, true);
                x.b.d = a2.b;
                x.b.a((j)a2);
                j.L.a(x.b);
                return;
            }
            if (((String)object).equals(j.b(26))) {
                j.L.a(this);
                this.cr = true;
                this.o.f();
                this.i();
                this.r = this.d(this.ab, this.ac);
                this.D = 0;
                this.b();
                return;
            }
            if (((String)object).equals(j.b(74))) {
                j.L.a(this);
                boolean bl = s.f(11);
                n2 = bl ? 1 : 0;
                if (bl) {
                    this.b("[\u7531yc\u6fc0\u6d3b\u5206\u4eab]", "\u7b49\u7ea7\u4e0a\u9650\u5f00\u653e\u523030\u7ea7\uff01");
                }
                return;
            }
            if (((String)object).equals(j.b(81))) {
                j.L.a(this);
                boolean bl = s.f(12);
                n2 = bl ? 1 : 0;
                if (bl) {
                    for (by = 0; by < this.m.size(); by = (byte)(by + 1)) {
                        c c3 = (c)this.m.elementAt(by);
                        if (c3 == null || c3.A == 2) continue;
                        for (int i4 = 0; i4 < c3.t.size(); ++i4) {
                            object = (ad)c3.t.elementAt(i4);
                            ((ad)object).a(0, true);
                        }
                    }
                    this.b("[\u7531yc\u6fc0\u6d3b\u5206\u4eab]", "\u6b66\u5668\u88c5\u586b\u5f39\u6570\u65e0\u9650\uff0c\u6c38\u4e45\u6709\u6548\uff01");
                }
                return;
            }
            if (((String)object).equals(j.b(75))) {
                j.L.a(this);
                boolean bl = s.f(13);
                n2 = bl ? 1 : 0;
                if (bl) {
                    this.b("[\u7531yc\u6fc0\u6d3b\u5206\u4eab]", "\u53cc\u500d\u7ecf\u9a8c\u529f\u80fd\u542f\u52a8\uff0c\u6c38\u4e45\u6709\u6548\uff01\uff01");
                }
                return;
            }
            if (((String)object).equals(j.b(76))) {
                boolean bl = s.f(6);
                n2 = bl ? 1 : 0;
                if (bl) {
                    by = (byte)100000;
                    c.a(100000);
                    this.a(j.b(32) + "\n" + by + j.b(33), a2, a2.b, 1500);
                }
                return;
            }
            if (((String)object).equals(j.b(77))) {
                boolean bl = s.f(10);
                n2 = bl ? 1 : 0;
                if (bl) {
                    this.o.x = (short)(this.o.x + 10);
                    this.a(this.o.q.e + "\u6210\u529f\u589e\u673a10\u4e2a\u6280\u80fd\u70b9\u6570", a2, a2.b, 1500);
                }
                return;
            }
            if (((String)object).equals(j.b(79))) {
                j.L.a(this);
                boolean bl = s.f(17);
                n2 = bl ? 1 : 0;
                if (bl) {
                    for (by = 0; by < this.m.size(); by = (byte)(by + 1)) {
                        c c4 = (c)this.m.elementAt(by);
                        if (c4 == null || c4.A == 2) continue;
                        c4.k = (byte)c.b(c4, (byte)9);
                    }
                    this.b("[\u7531yc\u6fc0\u6d3b\u5206\u4eab]", "\u5df1\u65b9\u961f\u4f0d\u5168\u4f53AP\u52a0\u5230\u6700\u5927\uff01");
                }
                return;
            }
            if (((String)object).equals(j.b(78))) {
                j.L.a(this);
                boolean bl = s.f(2);
                n2 = bl ? 1 : 0;
                if (bl) {
                    for (by = 0; by < this.m.size(); by = (byte)(by + 1)) {
                        c c5 = (c)this.m.elementAt(by);
                        if (c5 == null || c5.A == 2 || c5.i == c5.j || this.d(c5.l, c5.m) != null) continue;
                        c5.i = c5.j;
                        c5.C = 0;
                        c5.f((byte)1);
                        aa aa3 = aa.a(c5.D.h, c5.D.i, (byte)16);
                        at.addElement(aa3);
                    }
                    this.b("[\u7531yc\u6fc0\u6d3b\u5206\u4eab]", "\u5df1\u65b9\u961f\u4f0d\u5168\u4f53\u590d\u6d3b\u5e76\u4e14HP\u52a0\u5230\u6700\u5927\uff01");
                }
                return;
            }
            if (((String)object).equals(j.b(80))) {
                j.L.a(this);
                if (ad.f.size() >= 20) {
                    this.b(null, j.a(42, j.b(38)));
                    return;
                }
                boolean bl = s.f(3);
                n2 = bl ? 1 : 0;
                if (bl) {
                    for (by = 0; by < this.m.size(); by = (byte)(by + 1)) {
                        c c6 = (c)this.m.elementAt(by);
                        if (c6 == null || c6.A != 2 || c6.d((byte)1)) continue;
                        if (c6.i > 1) {
                            c6.i = 1;
                        }
                        aa aa4 = aa.a(c6.D.h, c6.D.i, (byte)18);
                        at.addElement(aa4);
                    }
                }
                return;
            }
            if (((String)object).equals(j.b(95))) {
                j.L.a(this);
                boolean bl = s.f(9);
                n2 = bl ? 1 : 0;
                if (bl) {
                    this.b("[\u7531yc\u6fc0\u6d3b\u5206\u4eab]", "\u6218\u573a\u5b58\u6863\u6fc0\u6d3b\uff01");
                }
                return;
            }
            if (((String)object).equals(j.b(90))) {
                this.C();
                return;
            }
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    private void C() {
        Vector<String> vector = new Vector<String>();
        if (!s.e(11)) {
            vector.addElement(j.b(74));
        }
        if (!s.e(13)) {
            vector.addElement(j.b(75));
        }
        vector.addElement(j.b(78));
        vector.addElement(j.b(79));
        vector.addElement(j.b(80));
        if (!s.e(12)) {
            vector.addElement(j.b(81));
        }
        if (!s.e(9)) {
            vector.addElement(j.b(95));
        }
        Object[] objectArray = new String[vector.size()];
        vector.copyInto(objectArray);
        this.a(this, (String[])objectArray, null);
    }

    public final void k() {
        this.b(true);
        this.bw = 0;
        this.aj = 0;
        this.I = 0;
        this.W = 0;
        this.E = (byte)-1;
        this.V = 0;
        this.aU = 0;
        this.dh = 1;
        this.cs[0] = 0;
        this.X = 0;
        q.a();
        this.ba = true;
        j.L.h();
        this.a(true);
        this.ak = (byte)5;
        this.ba = false;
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
        if (this.D == 20 && n2 == 1 && j.L.a == this) {
            if (this.aE == null) {
                this.aE = w.a("q");
                return;
            }
            this.aE.a(graphics, n5, n4, n6);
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
            m.a(graphics, n2);
            graphics.fillRect(n6 + n11, n7, n12, n9);
        }
    }

    private void a(byte by, byte by2) {
        s s2;
        this.aW = 0;
        switch (this.C) {
            case 38: {
                s2 = this;
                this.dk = null;
                s2.dl = null;
                System.gc();
            }
        }
        switch (by) {
            case 38: {
                s2 = this;
                if (dj == null) {
                    dj = w.a("ground");
                }
                if (s2.dk == null) {
                    s2.dk = w.a("loading0");
                }
                if (s2.dl != null) break;
                s2.dl = w.a("loading1");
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
        if (j.L.a != this) {
            return;
        }
        j.L.k();
        switch (this.C) {
            case 29: 
            case 32: 
            case 36: {
                j.L.a(null, j.b(4));
                return;
            }
            case 8: {
                j.L.a(j.b(5), null);
                return;
            }
            case 37: {
                j.L.a(j.b(3), j.b(4));
                return;
            }
            case 11: {
                if (this.aV[this.G] != 1) break;
                switch (this.D) {
                    case 0: {
                        j.L.a(j.b(6), null);
                        return;
                    }
                    case 20: {
                        j.L.a(j.b(3), "\u9000\u51fa");
                        return;
                    }
                    case 1: 
                    case 6: 
                    case 7: 
                    case 9: 
                    case 22: 
                    case 23: {
                        j.L.a(j.b(3), j.b(4));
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
        graphics.setFont(m.f);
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

    private void h(int n2) {
        this.aW = n2;
        this.dm = (byte)(this.dm + 1);
        if (this.dm >= 3) {
            this.dm = 0;
        }
        j.L.h();
    }

    public static byte[] l() {
        try {
            int n2;
            ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
            DataOutputStream dataOutputStream = new DataOutputStream(byteArrayOutputStream);
            int n3 = 0;
            for (n2 = 0; n2 < m.e.length; ++n2) {
                if (!m.e[n2]) continue;
                n3 = (byte)(n3 | 1 << n2);
            }
            dataOutputStream.writeByte(n3);
            for (n2 = 0; n2 < 2; ++n2) {
                dataOutputStream.writeByte(aq[n2]);
                dataOutputStream.writeByte(cb[n2]);
                dataOutputStream.writeByte(cc[n2]);
                dataOutputStream.writeUTF(ap[n2]);
            }
            dataOutputStream.writeBoolean(Y);
            dataOutputStream.writeByte(m.m);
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
        for (n2 = 0; n2 < m.e.length; ++n2) {
            m.e[n2] = (by & 1 << n2) != 0;
        }
        for (n2 = 0; n2 < 2; ++n2) {
            s.aq[n2] = ((DataInputStream)object).readByte();
            s.cb[n2] = ((DataInputStream)object).readByte();
            s.cc[n2] = ((DataInputStream)object).readByte();
            s.ap[n2] = ((DataInputStream)object).readUTF();
        }
        Y = ((DataInputStream)object).readBoolean();
        m.m = ((DataInputStream)object).readByte();
        ((FilterInputStream)object).close();
    }

    private static String a(int n2, boolean bl, int n3) {
        String string = q.b((byte)n2);
        String string2 = "";
        return string2 + string;
    }

    private byte[] c(boolean n2) {
        Object object;
        int n3;
        ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
        DataOutputStream dataOutputStream = new DataOutputStream(byteArrayOutputStream);
        dataOutputStream.writeByte(this.E);
        if (n2 == 0) {
            dataOutputStream.writeByte(this.ab);
            dataOutputStream.writeByte(this.ac);
        }
        dataOutputStream.writeByte(3);
        dataOutputStream.writeByte(this.X);
        dataOutputStream.writeByte(this.I);
        dataOutputStream.writeByte(this.dh);
        dataOutputStream.writeByte(this.aU);
        dataOutputStream.writeByte(this.W);
        dataOutputStream.writeByte(this.V);
        dataOutputStream.writeByte(this.bt);
        dataOutputStream.writeByte(this.aj);
        for (n3 = 0; n3 < q.b.length; ++n3) {
            if (q.b[n3] == null) {
                dataOutputStream.writeByte(0);
                continue;
            }
            dataOutputStream.writeByte(q.b[n3].c);
        }
        if (n2 == 0) {
            for (n3 = 0; n3 < this.bl.length; ++n3) {
                dataOutputStream.writeByte(this.af[this.bl[n3][2]][this.bl[n3][1]][this.bl[n3][0]]);
            }
            dataOutputStream.writeByte(this.bm.size());
            for (n3 = 0; n3 < this.bm.size(); ++n3) {
                byte[] byArray = (byte[])this.bm.elementAt(n3);
                dataOutputStream.writeByte(byArray[0]);
                dataOutputStream.writeByte(byArray[1]);
            }
            dataOutputStream.writeByte(this.H);
            dataOutputStream.writeInt(this.cs[1]);
            dataOutputStream.writeInt(this.cs[2]);
        }
        dataOutputStream.writeInt(c.b);
        dataOutputStream.writeByte(ad.f.size());
        n2 = ad.f.size();
        for (n3 = 0; n3 < n2; ++n3) {
            object = (ad)ad.f.elementAt(n3);
            dataOutputStream.writeByte(((ad)object).a.c);
            dataOutputStream.writeByte(((ad)object).b);
            dataOutputStream.writeByte(((ad)object).c);
            dataOutputStream.writeByte(((ad)object).d);
            dataOutputStream.writeByte(((ad)object).e);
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
                object2 = (ad)((c)object).t.elementAt(n4);
                dataOutputStream.writeByte(((ad)object2).a.c);
                dataOutputStream.writeByte(((ad)object2).b);
                dataOutputStream.writeByte(((ad)object2).c);
                dataOutputStream.writeByte(((ad)object2).d);
                dataOutputStream.writeByte(((ad)object2).e);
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
                object2 = (t)((c)object).w.elementAt(n4);
                dataOutputStream.writeByte(((t)object2).a.b);
                dataOutputStream.writeByte(((t)object2).b);
            }
        }
        dataOutputStream.writeByte(ab.e);
        if (ab.c == null) {
            dataOutputStream.writeByte(-1);
        } else {
            dataOutputStream.writeByte(ab.c.length);
            ((OutputStream)dataOutputStream).write(ab.c);
        }
        dataOutputStream.writeByte(this.bw);
        if (this.bx == null) {
            dataOutputStream.writeByte(-1);
        } else {
            dataOutputStream.writeByte(this.bx.length);
            ((OutputStream)dataOutputStream).write(this.bx);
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
        this.E = n4 = dataInputStream.readByte();
        this.a(this.E, true, false, bl);
        if (!bl) {
            this.ab = ((DataInputStream)object).readByte();
            this.ac = ((DataInputStream)object).readByte();
        }
        n4 = ((DataInputStream)object).readByte();
        this.X = ((DataInputStream)object).readByte();
        this.I = ((DataInputStream)object).readByte();
        if (n4 >= 3) {
            this.dh = ((DataInputStream)object).readByte();
            this.aU = ((DataInputStream)object).readByte();
        }
        this.W = ((DataInputStream)object).readByte();
        this.V = ((DataInputStream)object).readByte();
        this.bt = ((DataInputStream)object).readByte();
        this.aj = ((DataInputStream)object).readByte();
        for (n4 = 0; n4 < q.b.length; ++n4) {
            n3 = ((DataInputStream)object).readByte();
            if (q.b[n4] == null) continue;
            q.b[n4].c = n3;
        }
        if (!bl) {
            for (n4 = 0; n4 < this.bl.length; ++n4) {
                this.af[this.bl[n4][2]][this.bl[n4][1]][this.bl[n4][0]] = ((DataInputStream)object).readByte();
            }
            this.bm = new Vector();
            n4 = ((DataInputStream)object).readByte();
            for (n3 = 0; n3 < n4; ++n3) {
                byte[] byArray = new byte[]{((DataInputStream)object).readByte(), ((DataInputStream)object).readByte()};
                this.bm.addElement(byArray);
            }
            this.H = ((DataInputStream)object).readByte();
            this.cs[1] = ((DataInputStream)object).readInt();
            this.cs[2] = ((DataInputStream)object).readInt();
        }
        c.b = ((DataInputStream)object).readInt();
        n4 = ((DataInputStream)object).readByte();
        for (n3 = 0; n3 < n4; n3 = (int)((byte)(n3 + 1))) {
            byte by2 = ((DataInputStream)object).readByte();
            by = ((DataInputStream)object).readByte();
            ad ad2 = ad.a(by2, by);
            ad.a(by2, by).c = ((DataInputStream)object).readByte();
            ad2.d = ((DataInputStream)object).readByte();
            ad2.e = ((DataInputStream)object).readByte();
            ad.f.addElement(ad2);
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
                c2.s = ad.a(by4);
            }
            if (by5 != -1 && c2.D != null) {
                c2.D.y = by5;
            }
            by = ((DataInputStream)object).readByte();
            for (n5 = 0; n5 < by; ++n5) {
                n6 = ((DataInputStream)object).readByte();
                n7 = ((DataInputStream)object).readByte();
                ad ad3 = ad.a((byte)n6, (byte)n7);
                ad.a((byte)n6, (byte)n7).c = ((DataInputStream)object).readByte();
                ad3.d = ((DataInputStream)object).readByte();
                ad3.e = ((DataInputStream)object).readByte();
                c2.t.addElement(ad3);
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
                t t2 = t.a(((DataInputStream)object).readByte(), ((DataInputStream)object).readByte());
                if (t2 == null) continue;
                c2.w.addElement(t2);
            }
            c2.c();
        }
        n3 = ((DataInputStream)object).readByte();
        if (bl) {
            ab.a(-1, n3, true);
        }
        for (n2 = 0; n2 < n3; ++n2) {
            ab.d[n2] = null;
        }
        ab.e = n3;
        byte by15 = ((DataInputStream)object).readByte();
        n2 = by15;
        if (by15 > 0) {
            byte[] byArray = new byte[n2];
            ((DataInputStream)object).read(byArray);
            for (int i2 = 0; i2 < n2; ++i2) {
                ab.a(i2, byArray[i2]);
            }
        }
        this.bw = ((DataInputStream)object).readByte();
        byte by16 = ((DataInputStream)object).readByte();
        if (by16 > 0) {
            this.bx = new byte[by16];
            ((DataInputStream)object).read(this.bx);
        }
        ((FilterInputStream)object).close();
        if (bl) {
            return;
        }
        this.b(this.ab, this.ac);
        this.m = s.a(this.m);
    }

    public final void a(byte[] byArray, boolean bl) {
        if (byArray == null) {
            return;
        }
        k.b = null;
        j.L.a(this);
        this.ba = true;
        j.L.h();
        if (bl) {
            ab.c();
            this.b(byArray, true);
            this.a(false);
            this.J = true;
            this.K = true;
        } else {
            this.bb = true;
            boolean bl2 = this.C == 4;
            byte by = this.E;
            this.z();
            this.b(byArray, false);
            if (bl2 || by != this.E) {
                this.A();
            }
            this.H();
            this.J = true;
        }
        this.bb = false;
        this.ba = false;
        if (!bl) {
            this.D = 0;
        }
        this.b();
    }

    public final void a(int n2, boolean bl) {
        try {
            if (!bl) {
                ar = this.c(bl);
                m.a("jijia", 1, ar);
                ar = null;
            } else {
                m.a("jijia", n2 + 2, this.c(bl));
                Object object = this;
                String string = s.a((int)((s)object).bt, false, (int)((s)object).X);
                if ((((s)object).X & 0x10) != 0) {
                    string = j.b(8);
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
                s.ap[n2] = string = string + "\n" + n3 + "-" + (n5 + 1) + "-" + n4 + " " + n6 + ":" + string2;
                s.aq[n2] = this.aj;
                s.cb[n2] = this.aj;
                s.cc[n2] = this.X;
                k.b.b(ap[n2]);
            }
            m.a("jijia", 0, s.l());
            j.L.a(this);
            this.cf = this.C;
            this.aW = 0;
            this.C = (byte)17;
            this.b();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public final void a(c c2, String string) {
        this.cn = 5;
        this.cf = this.C;
        if (c2 != null) {
            this.cp = c2;
            this.cp.D.y = 1;
            this.cp.D.a(this.cp, this.cp.r, (byte)3, true);
            this.cp.D.w = (byte)3;
            this.cp.D.m = 1;
            this.cp.D.h = 0;
            this.cp.D.i = 0;
            this.cp.D.x = (byte)8;
            this.co = s.d(-1);
        }
        this.cj = m.h;
        this.cg = c2 != null ? (this.co != null ? this.co.b : 36) : 0;
        this.ch = (this.N - this.cg) / this.cj;
        this.cm = j.a(string, this.M, m.g);
        this.ci = 0;
        cl = 0;
        ck = false;
        j.L.j();
        this.c((byte)35);
    }

    private void e(Graphics graphics) {
        this.d(graphics);
        if (j.L.a != this) {
            return;
        }
        graphics.setFont(m.g);
        if (this.cp != null) {
            this.cp.D.a(graphics, this.M - 18 - 5, this.N);
            graphics.setClip(0, 0, this.M, this.N);
            if (this.co != null) {
                this.co.a(graphics, 0, this.N, 36);
            }
        }
        if (this.cn > 0) {
            return;
        }
        if (cl >= 108) {
            return;
        }
        int n2 = this.cm.length - this.ci;
        int n3 = 0;
        if (n2 < this.ch) {
            n3 = (this.ch - n2) * this.cj >> 1;
        }
        for (n2 = 0; n2 < this.ch; ++n2) {
            int n4 = 0xFFFFFF;
            if (cl < 24) {
                n4 = s.a(0, n4, cl, 24);
            }
            if (cl >= 84 && cl < 108) {
                n4 = s.a(n4, 0, cl - 84, 24);
            }
            graphics.setColor(n4);
            if (n2 + this.ci < this.cm.length) {
                graphics.drawString(this.cm[n2 + this.ci], this.O, n3, 17);
            }
            n3 += this.cj;
        }
    }

    public static p a(p p2, int n2, int n3, int n4, int n5, int n6, int n7, byte by) {
        by = (byte)6;
        n7 = 0;
        n6 = -1;
        boolean bl = false;
        n5 = 0;
        p p3 = p2;
        p p4 = null;
        p4 = p3 != null ? new p(p3) : new p(0, 0);
        p4.a = by;
        p4.m = n6;
        p4.o = (short)n7;
        p4.p = (byte)n4;
        p4.q = (byte)n5;
        p4.k = 0;
        p4.s = true;
        p3 = p4;
        p3.a(n2, n3);
        at.addElement(p3);
        return p3;
    }

    private void D() {
        if (this.q != null && this.q.A == 0) {
            int n2;
            if (this.cr) {
                boolean bl = true;
                if (ag.a((int)this.q.l, (int)this.q.m, (byte)0) == 1) {
                    bl = false;
                }
                if (bl) {
                    int n3;
                    c c2 = this.q;
                    s s2 = this;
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
                            s s3 = s2;
                            if (!((s3.cs[n4] & 1 << n5) == 0)) break;
                            if (by2 == 2 || by2 == 4) {
                                int n6 = (ct[i2][3] & 0xFF) << 24 | (ct[i2][4] & 0xFF) << 16 | (ct[i2][5] & 0xFF) << 8 | ct[i2][6] & 0xFF;
                                c.a(n6);
                                s2.a(j.b(32), n6 + j.b(33), c2, null, 0xFFFF00, -1);
                                s2.f(2, i2);
                                n3 = 1;
                            } else {
                                if (by2 != 1 && by2 != 3) break;
                                byte by3 = ct[i2][3];
                                if (by3 < 0) {
                                    s2.a(null, j.b(7), c2, null, 0xFFFF00, -1);
                                    s2.f(2, i2);
                                    n3 = 1;
                                } else {
                                    ad ad2 = ad.a(by3);
                                    boolean bl2 = s2.a(c2, ad2);
                                    if (!bl2) break;
                                    s2.f(2, i2);
                                    n3 = 1;
                                }
                            }
                            break;
                        }
                    } else {
                        n3 = n2 = 0;
                    }
                    if (n3 != 0) {
                        for (int i3 = this.bm.size() - 1; i3 >= 0; --i3) {
                            byte[] byArray = (byte[])this.bm.elementAt(i3);
                            if (byArray[0] != this.q.l || byArray[1] != this.q.m) continue;
                            this.bm.removeElementAt(i3);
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
                this.w();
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
            for (n4 = 0; n4 < this.ag; ++n4) {
                byte by;
                byte by2;
                ag ag2 = ag.a(this.af[n4][n3][n2]);
                if (ag2 == null || ag2.b == null || (by2 = ag2.b[0]) == 0 || by2 == 4) continue;
                if (by2 == 2) {
                    bl = true;
                }
                if (by2 == 1) {
                    this.bm.addElement(new byte[]{(byte)n2, (byte)n3});
                }
                this.af[n4][n3][n2] = by = ag2.b[1];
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

    public final boolean a(c c2, ad ad2) {
        if (c2 == null || ad2 == null) {
            return false;
        }
        if (ad.a(ad2)) {
            this.a(j.b(32), ad2.a.e, c2, c.c(ad2), 0xFFFF00, -1);
            return true;
        }
        this.a(null, j.a(42, j.b(38)), c2, c.c(ad2), 0xFFFF00, -1);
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
        this.Z = this.i(n2);
        this.aa = this.j(n3);
    }

    public final void c(int n2, int n3) {
        this.ab = n2;
        this.ac = n3;
        this.k.a(n2 * 24, n3 * 24);
        this.r = this.d(this.ab, this.ac);
    }

    private void h(int n2, int n3) {
        int n4;
        this.au = true;
        n2 = this.i(n2);
        n3 = this.j(n3);
        n3 -= this.aa;
        if ((n2 -= this.Z) != 0) {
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
            this.Z += n4;
            this.au = false;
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
            this.aa += n4;
            this.au = false;
        }
    }

    private int i(int n2) {
        if (this.bn > this.A) {
            if ((n2 = this.aM - n2) > 0) {
                n2 = 0;
            } else if (n2 < this.A - this.bn) {
                n2 = this.A - this.bn;
            }
        } else {
            n2 = (this.A - this.bn) / 2;
        }
        return n2;
    }

    private int j(int n2) {
        if (this.bo > this.B) {
            if ((n2 = this.aN - n2) > 0) {
                n2 = 0;
            } else if (n2 < this.B - this.bo) {
                n2 = this.B - this.bo;
            }
        } else {
            n2 = (this.B - this.bo) / 2;
        }
        return n2;
    }

    public final c d(int n2, int n3) {
        if (this.cw != null) {
            if (n2 < 0 || n2 >= this.ai) {
                return null;
            }
            if (n3 < 0 || n3 >= this.ah) {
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
            if (c2.d((byte)1) || by != -1 && this.F[c2.A] != this.F[by]) continue;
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
                    byte by = this.bh.m;
                    byte by2 = this.bh.n;
                    if (by2 != 99) {
                        this.o.a(this.al, (int)this.o.l, (int)this.o.m, (int)by, (int)by2, null);
                    }
                } else {
                    if (c.a(this.o.r, 10) != 0) {
                        this.cx = (byte)8;
                    }
                    this.o.a(this.al, (int)this.o.l, (int)this.o.m, -1, -1, null);
                }
                this.k.a(this.ce[1]);
                if (this.cB != null) {
                    this.c(this.cB.l, this.cB.m);
                } else {
                    this.c(this.cC.l, this.cC.m);
                }
                this.R = true;
                this.K = true;
                this.aZ = this.ad;
                return;
            }
            if (this.bj != null) {
                c.a(this.o, this.bj, false);
                this.bj = null;
                this.o.f();
                this.aZ = this.ad;
                this.cx = (byte)6;
            } else {
                this.cx = 0;
            }
            this.o.f();
            this.o = null;
            return;
        }
        if (this.cx == 5) {
            if (this.ad - this.aZ >= 500L) {
                if (this.cB != null) {
                    if (this.cB.C != 4 && c.a(this.o.r, 10) == 0) {
                        if (s.f(this.cB, this.o).size() > 1) {
                            this.a(this.cB, this, (byte)4);
                        } else {
                            this.cB.r = null;
                        }
                    }
                    this.a(this.o, this.cB);
                    this.aZ = this.ad;
                    this.cx = (byte)6;
                } else if (this.cC != null) {
                    this.aI = null;
                    this.cx = (byte)7;
                    c.b(this.o, this.o.k - this.bh.e);
                    r r2 = new r();
                    new r().c = (byte)-99;
                    z z2 = new z(7);
                    new z(7).d = this.o;
                    z2.e = this.cC;
                    z2.c = this.bh;
                    r2.b = z2;
                    r.e.addElement(r2);
                    this.cC = null;
                    this.k.a(this.ce[0]);
                }
                this.R = false;
                return;
            }
        } else if (this.cx == 8) {
            if (this.ad - this.aZ >= 500L) {
                this.a(this.al, 0);
                this.o.a(this.al, (int)this.cB.l, (int)this.cB.m, -1, -1, this.o.r);
                this.aZ = this.ad;
                this.cx = (byte)5;
                return;
            }
        } else {
            if (this.cx == 7) {
                if (r.b()) {
                    return;
                }
                this.cx = 0;
                this.D = 0;
                return;
            }
            if (this.cx == 6) {
                if (r.b()) {
                    this.aZ = this.ad;
                    return;
                }
                if (this.ad - this.aZ >= 300L) {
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
                        s s2 = this;
                        int n2 = by * 24 + 12;
                        s s3 = s2;
                        int n3 = by3 * 24 + 12;
                        if (s2.Z == s3.i(n3) && s3.aa == s3.j(n2)) {
                            this.cy = 1;
                            this.aZ = this.ad;
                            return;
                        }
                    } else if (this.cy == 1) {
                        if (this.ad - this.aZ >= 100L) {
                            if (this.cz == this.o.l && this.cA == this.o.m) {
                                this.cy = 3;
                            } else {
                                this.R = true;
                                this.cy = 2;
                            }
                            this.aZ = this.ad;
                            return;
                        }
                    } else if (this.cy == 2) {
                        if (this.ad - this.aZ >= 200L) {
                            this.ab = this.cz;
                            this.ac = this.cA;
                            this.k.a(this.cz * 24, this.cA * 24);
                            this.cy = 3;
                            this.aZ = this.ad;
                            return;
                        }
                    } else if (this.cy == 3 && this.ad - this.aZ >= 200L) {
                        Vector vector = this.o.a(this.ab, this.ac, true);
                        r.a(this.o, vector, (byte)0);
                        int n4 = vector.size();
                        c.b(this.o, this.o.k - n4);
                        this.R = false;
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
                    this.av = true;
                    this.w();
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
                    ((s)object).K = true;
                    super.a(((s)object).al, 0);
                    ((s)object).o.a(((s)object).al);
                    ((s)object).R = false;
                    ((s)object).n = null;
                    ((s)object).n = new c[((s)object).ai][((s)object).ah];
                    int n15 = ((s)object).m.size();
                    for (n14 = 0; n14 < n15; ++n14) {
                        c c4 = (c)((s)object).m.elementAt(n14);
                        if (c4.d((byte)1)) continue;
                        n13 = c4.l;
                        n12 = c4.m;
                        ((s)object).n[n13][n12] = c4;
                    }
                    ((s)object).cw = ((s)object).n;
                    ((s)object).cD = super.c(-1, -1, ((s)object).G);
                    ((s)object).cE = super.c(-1, -1, ((s)object).G == 2 ? (byte)0 : 2);
                    n15 = 0;
                    n13 = ((s)object).cE.length + ((s)object).cD.length;
                    ((s)object).cG = new int[n13][5];
                    ((s)object).cH = 0;
                    int n16 = 10000;
                    n14 = 10000;
                    n13 = 10000;
                    ((s)object).cI = -1;
                    ((s)object).cJ = -1;
                    n12 = 0;
                    for (n11 = 0; n11 < c3.u.size(); ++n11) {
                        object2 = (g)c3.u.elementAt(n11);
                        if (((g)object2).p <= 0) continue;
                        n12 = 1;
                        break;
                    }
                    for (n11 = 0; n11 < ((s)object).cD.length + ((s)object).cE.length; ++n11) {
                        object2 = null;
                        if (n11 >= ((s)object).cD.length) {
                            object2 = ((s)object).cE[n11 - ((s)object).cD.length];
                            if (object2 != null) {
                                int[] nArray = ((s)object).cG[n15];
                                nArray[2] = nArray[2] + (c.a((c)object2, (int)((c)object2).l, (int)((c)object2).m, null) << 1);
                            }
                        } else {
                            object2 = ((s)object).cD[n11];
                        }
                        if (object2 != null) {
                            ((s)object).cG[n15][0] = ((c)object2).l;
                            ((s)object).cG[n15][1] = ((c)object2).m;
                            if (((s)object).F[((c)object2).A] == ((s)object).F[((s)object).G]) {
                                c[] cArray = super.a((c)object2, 1, 3, (byte)0, null);
                                for (n10 = 0; n10 < cArray.length; ++n10) {
                                    if (cArray[n10].C == 4) continue;
                                    int[] nArray = ((s)object).cG[n15];
                                    nArray[2] = nArray[2] + c.a(cArray[n10], (int)cArray[n10].l, (int)cArray[n10].m, (c)object2);
                                }
                            }
                            if (((s)object).cG[n15][2] > 0) {
                                int[] nArray = ((s)object).cG[n15];
                                nArray[4] = nArray[4] + c.a((c)object2, (int)((c)object2).l, (int)((c)object2).m, null);
                                int[] nArray2 = ((s)object).cG[n15];
                                nArray2[4] = nArray2[4] + ((c)object2).J;
                                if (((s)object).cG[n15][2] > ((s)object).cH) {
                                    ((s)object).cH = ((s)object).cG[n15][2];
                                }
                                ((s)object).cG[n15][3] = Math.abs(((c)object2).l - c3.l) + Math.abs(((c)object2).m - c3.m);
                                if (((s)object).cG[n15][3] < 1) {
                                    ((s)object).cG[n15][3] = 1;
                                }
                                if (((s)object).cG[n15][3] < n13) {
                                    n13 = ((s)object).cG[n15][3];
                                }
                                if (((s)object).F[((c)object2).A] == ((s)object).F[c3.A]) {
                                    if (((s)object).cG[n15][3] < n14) {
                                        n14 = ((s)object).cG[n15][3];
                                    }
                                } else if (((s)object).cG[n15][3] < n16) {
                                    n16 = ((s)object).cG[n15][3];
                                }
                            } else {
                                ((s)object).cG[n15][2] = -6666;
                            }
                        } else {
                            ((s)object).cG[n15][2] = -6666;
                        }
                        ++n15;
                    }
                    n11 = -1;
                    int n17 = -6666;
                    int n18 = 10000;
                    for (n10 = 0; n10 < n15; ++n10) {
                        if (((s)object).cG[n10][2] <= -6666) continue;
                        if (((s)object).cG[n10][2] > 0) {
                            ((s)object).cG[n10][2] = n12 != 0 ? ((s)object).cG[n10][2] * (((s)object).cG[n10][3] - n13) / ((s)object).cG[n10][3] : ((s)object).cG[n10][2] * n13 / ((s)object).cG[n10][3];
                        }
                        int[] nArray = ((s)object).cG[n10];
                        nArray[2] = nArray[2] - ((s)object).cG[n10][4];
                        if (n12 == 0) {
                            if (((s)object).cG[n10][2] <= n17) continue;
                            n17 = ((s)object).cG[n10][2];
                            n11 = n10;
                            continue;
                        }
                        if (((s)object).cG[n10][2] >= n18) continue;
                        n18 = ((s)object).cG[n10][2];
                        n11 = n10;
                    }
                    if (n11 != -1) {
                        n10 = c.a(c3, (int)c3.l, (int)c3.m, null);
                        if (n11 < ((s)object).cD.length) {
                            ((s)object).cD[n11].J += n10;
                        } else {
                            ((s)object).cE[n11 - ((s)object).cD.length].J += n10;
                        }
                        ((s)object).cI = ((s)object).cG[n11][0];
                        ((s)object).cJ = ((s)object).cG[n11][1];
                        super.a(((s)object).bI, 0);
                        c.a(((s)object).bI, ((s)object).cI, ((s)object).cJ, 10, -1, c3.z.b, ((s)object).G, false, c3.k);
                    }
                    n10 = -10000;
                    n14 = 0;
                    n15 = 0;
                    n13 = -1;
                    ((s)object).cz = c3.l;
                    ((s)object).cA = c3.m;
                    for (n12 = 0; n12 < c3.t.size(); ++n12) {
                        ad ad2 = (ad)c3.t.elementAt(n12);
                        if (!ad2.a() || ad2.e > 0) continue;
                        c.b(c3, c3.k - 2);
                        ad2.a(0, true);
                        if (c3.k < 2) break;
                    }
                    n12 = c3.k;
                    int n19 = 0;
                    n14 = 1;
                    if (t.a(c3, 14)) {
                        n14 = 0;
                    }
                    n11 = 1;
                    if (t.a(c3, 15)) {
                        n11 = 0;
                    }
                    n17 = 0;
                    if (t.a(c3, 6)) {
                        n17 = 1;
                    }
                    if (n14 != 0) {
                        for (n18 = 0; n18 < c3.u.size(); ++n18) {
                            g g2 = (g)c3.u.elementAt(n18);
                            if (c3.k < g2.e || g2.p <= 0 || n19 >= true) continue;
                            ++n19;
                            int n20 = ((s)object).al.length;
                            for (n14 = 0; n14 < n20; ++n14) {
                                int n21 = ((s)object).al[n14].length;
                                for (n9 = 0; n9 < n21; ++n9) {
                                    c c5;
                                    if (((s)object).al[n14][n9] <= 0 || (c5 = ((s)object).d(n9, n14)) != null && c5 != c3 || c3.c == 2 && c5 != c3) continue;
                                    n8 = Math.abs(n9 - c3.l) + Math.abs(n14 - c3.m);
                                    c.b(c3, n12 - n8);
                                    if (c3.k < g2.e) continue;
                                    n7 = g2.m;
                                    byte by = g2.n;
                                    ((s)object).z = by == 99 ? ((s)object).cD : c3.a(null, n9, n14, n7, (int)by, (byte)2);
                                    if (((s)object).z == null) continue;
                                    for (n6 = 0; n6 < ((s)object).z.length; ++n6) {
                                        if (((s)object).z[n6] == c3 || ((s)object).z[n6].i == ((s)object).z[n6].j || (n5 = super.a(c3, null, n9, n14, null, ((s)object).z[n6])) <= n10) continue;
                                        ((s)object).cB = null;
                                        ((s)object).cC = ((s)object).z[n6];
                                        ((s)object).bh = g2;
                                        n10 = n5;
                                        ((s)object).cz = n9;
                                        ((s)object).cA = n14;
                                    }
                                }
                            }
                        }
                    }
                    c3.k = (byte)n12;
                    while (n15 < c3.t.size() && n15 < 4) {
                        ad ad3 = (ad)c3.t.elementAt(n15);
                        int n22 = n15++;
                        ad ad4 = ad3;
                        ad ad5 = null;
                        if (c.a(c3, ad3, (byte)0)) {
                            ad5 = ad3;
                        }
                        if (!c.a(c3, ad3, (byte)3)) {
                            ad4 = null;
                        }
                        if (n11 == 0) {
                            ad4 = null;
                        }
                        if (ad3.a() && ad3.e <= 0) {
                            ad4 = null;
                        }
                        int n23 = ((s)object).al.length;
                        for (n14 = 0; n14 < n23; ++n14) {
                            n7 = ((s)object).al[n14].length;
                            for (n8 = 0; n8 < n7; ++n8) {
                                int n24;
                                byte by;
                                c c6;
                                if (((s)object).al[n14][n8] <= 0 || (c6 = ((s)object).d(n8, n14)) != null && c6 != c3 || c3.c == 2 && c6 != c3) continue;
                                n6 = Math.abs(n8 - c3.l) + Math.abs(n14 - c3.m);
                                c.b(c3, n12 - n6);
                                n5 = 1;
                                if (n17 != 0) {
                                    if (c6 != c3) {
                                        n5 = 0;
                                    }
                                } else if (c.a(ad4, 9) == 1 && !t.a(c3, 5) && c6 != c3) {
                                    n5 = 0;
                                }
                                if (ad4 != null && c3.k >= ad4.a.h && n5 != 0) {
                                    c3.r = ad4;
                                    c[] cArray = c3.a(ad4, n8, n14, c.a(ad4, 4), c.a(ad4, 5), (byte)0);
                                    for (int i3 = 0; i3 < cArray.length; ++i3) {
                                        n9 = super.a(c3, ad4, n8, n14, cArray[i3], null);
                                        if (n9 <= n10) continue;
                                        ((s)object).cC = null;
                                        ((s)object).cB = cArray[i3];
                                        n10 = n9;
                                        n13 = n22;
                                        ((s)object).cz = n8;
                                        ((s)object).cA = n14;
                                    }
                                }
                                if (ad5 != null && c3.k >= ad5.a.h && (by = c.b(ad5, 2)) > 0 && c3.i != c3.j && (n24 = super.a(c3, ad5, n8, n14, null, null)) > n10) {
                                    ((s)object).cB = null;
                                    ((s)object).cC = null;
                                    ((s)object).bj = ad5;
                                    n10 = n24;
                                    ((s)object).cz = n8;
                                    ((s)object).cA = n14;
                                }
                                if ((n19 = super.a(c3, ad4, n8, n14, null, null)) <= n10) continue;
                                ((s)object).cB = null;
                                ((s)object).cC = null;
                                n10 = n19;
                                ((s)object).cz = n8;
                                ((s)object).cA = n14;
                            }
                        }
                    }
                    c3.k = (byte)n12;
                    if (c3.c == 1) {
                        if (((s)object).cB == null && ((s)object).cC == null) {
                            ((s)object).cz = c3.l;
                            ((s)object).cA = c3.m;
                        } else {
                            c3.c = 0;
                        }
                    }
                    if (n13 != -1) {
                        ad ad6 = (ad)c3.t.elementAt(n13);
                        c3.a(ad6);
                    }
                    ((s)object).cF = null;
                    c c7 = ((s)object).d(((s)object).cz, ((s)object).cA);
                    if (c7 != null && c7 != c3) {
                        ((s)object).cF = c7;
                        ((s)object).cx = 0;
                    } else {
                        int n25 = Math.abs(c3.l - ((s)object).ab);
                        int n26 = Math.abs(c3.m - ((s)object).ac);
                        if (n25 >= 6 || n26 >= 6) {
                            ((s)object).b((int)c3.l, c3.m);
                        } else {
                            ((s)object).c(c3.l, c3.m);
                        }
                        ((s)object).p = c3;
                        ((s)object).cx = (byte)3;
                    }
                }
                catch (Exception exception) {}
                if (this.cF == null) {
                    this.cM.removeElement(c2);
                }
            }
        }
    }

    private int a(c c2, ad ad2, int n2, int n3, c c3, c c4) {
        int n4;
        int n5;
        int n6 = 0;
        if (this.cI != -1) {
            if (this.bI[n3][n2] > 0) {
                n6 = 0 + (100 + 10 * this.bI[n3][n2]);
            } else {
                n5 = Math.abs(this.cI - c2.l) + Math.abs(this.cJ - c2.m);
                n4 = Math.abs(this.cI - n2) + Math.abs(this.cJ - n3);
                if (c2.d[2] > 0) {
                    n6 = 0 + 100 * (n5 - n4) / c2.d[2];
                }
                if (ag.a(c2.z.b, n2, n3) <= 1) {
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
                    if (!c.a(c3, (ad)cArray, (byte)3)) continue;
                    c3.r = cArray;
                    if (!c3.a((ad)cArray, c2, n2, n3)) continue;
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
                if (ad2 != null) {
                    n6 += c.a(ad2, 0) * c.a(ad2, 1) * c.a(ad2, 2) / 100;
                }
                if (c.a(ad2, 10) != 0) {
                    this.s = c2;
                    n4 = 4;
                    if (t.a(this.s, 0)) {
                        n4 = 2;
                    }
                    cArray = this.a(c3, -1, -1, (byte)n4, ad2);
                    for (int i2 = 0; i2 < cArray.length; ++i2) {
                        if (this.F[cArray[i2].A] != this.F[c2.A]) {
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
        if (ad2 != null && (n5 = c.b(ad2, 2) * 10) > 0) {
            n4 = c2.j - c2.i;
            if (n4 >= n5) {
                n6 += 5000;
            }
            n6 += n4 + 40;
        }
        n6 += ag.c(n2, n3) << 5;
        n6 += ag.b(n2, n3) << 1;
        if (c2.i < c2.j && ag.d(n2, n3) > 0) {
            n6 += c2.j - c2.i;
        }
        if (this.bI[n3][n2] > 0) {
            n5 = this.bI[n3][n2];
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
        if (this.G == 0) {
            this.cK = (byte)this.ab;
            this.cL = (byte)this.ac;
        }
        this.G = (byte)((this.G + 1) % this.aP);
        if (this.G == 0) {
            this.H = (byte)(this.H + 1);
            this.dh = (byte)(this.dh + 1);
        }
        if (this.aV[this.G] == 2) {
            this.F();
            return;
        }
        for (int i2 = this.m.size() - 1; i2 >= 0; --i2) {
            cArray = (c[])this.m.elementAt(i2);
            ((c[])this.m.elementAt(i2)).C = 0;
            cArray.J = 0;
            cArray.f((byte)7);
            if (this.G != 0) continue;
            cArray.f((byte)4);
            cArray.f((byte)6);
        }
        if (this.aV[this.G] == 1) {
            c c2 = this.d((byte)0);
            if (c2 != null && !c2.d((byte)1)) {
                this.cK = c2.l;
                this.cL = c2.m;
            }
            this.c(this.cK, this.cL);
        }
        if (this.aV[this.G] == 0) {
            s s2 = this;
            cArray = s2.a(-1, 0, s2.G);
            s2.cM = new Vector(cArray.length);
            for (int i3 = 0; i3 < cArray.length; ++i3) {
                int n2;
                for (n2 = 0; n2 < i3; ++n2) {
                    c c3 = (c)s2.cM.elementAt(n2);
                    int n3 = ag.b(c3.z.b);
                    int n4 = ag.b(cArray[i3].z.b);
                    if (c3.q.b == 5) {
                        n3 = 100;
                    }
                    if (cArray[i3].q.b == 5) {
                        n4 = 100;
                    }
                    if (n4 >= n3 && (n4 != n3 || cArray[i3].j - cArray[i3].i >= c3.j - c3.i)) continue;
                    s2.cM.insertElementAt(cArray[i3], n2);
                    break;
                }
                if (n2 != i3) continue;
                s2.cM.addElement(cArray[i3]);
            }
            s2.cy = 0;
            s2.cx = 0;
        }
        if (this.b(-1, 0, this.G) <= 0) {
            this.F();
        }
    }

    private void G() {
        for (int i2 = 0; i2 < this.m.size(); ++i2) {
            int n2;
            int n3;
            c c2 = (c)this.m.elementAt(i2);
            if (c2.d((byte)1) || c2.i <= 0) continue;
            if (this.F[this.G] == this.F[c2.A]) {
                for (n3 = c2.w.size() - 1; n3 >= 0; --n3) {
                    t t2 = (t)c2.w.elementAt(n3);
                    t2.b = (byte)(t2.b - 1);
                    if (t2.b > 0) continue;
                    c2.w.removeElement(t2);
                }
                c.b(c2, c2.k + c.b(c2, (byte)10));
            }
            n3 = ag.d(c2.l, c2.m);
            if ((n3 = c2.j * n3 / 100) == 0) continue;
            if (this.F[this.G] == this.F[c2.A]) {
                if (n3 <= 0) continue;
                if (c2.i + n3 > c2.j) {
                    n3 = c2.j - c2.i;
                }
                c2.i = (short)(c2.i + n3);
                if (n3 == 0) continue;
                int n4 = c2.D.h + 12;
                n2 = c2.D.i - 6;
                z.a(false, c2, (byte)n3, c2.i, null, true, n4, n2, 0, -4);
                continue;
            }
            if (n3 >= 0 || c2.i <= 1) continue;
            if (c2.i + n3 <= 1) {
                n3 = 1 - c2.i;
            }
            c2.i = (short)(c2.i + n3);
            int n5 = c2.D.h + 12;
            n2 = c2.D.i - 6;
            z.a(false, c2, (byte)n3, c2.i, null, true, n5, n2, 0, -4);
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
        if (this.aw) {
            return;
        }
        this.aw = true;
        this.cN = false;
        this.cO = this.ad;
        this.cP = n2;
    }

    public final void e(int n2, int n3) {
        this.ax = true;
        this.cR = 0;
        this.cQ = n2;
    }

    public final boolean a(aa aa2, int n2, int n3) {
        if (aa2 == null) {
            return false;
        }
        n2 = aa2.h + n2 + 12 - 18;
        int n4 = aa2.i + n3 + 24 - 36;
        n3 = this.A;
        int n5 = this.B;
        return aa.a(n2, n4, 36, 36, 0, 0, n3, n5);
    }

    public final a a(String string, String string2, int n2, int n3) {
        int n4 = 1;
        n4 = 15;
        n4 = 0;
        n4 = -1;
        j j2 = this;
        a a2 = new a(10, 0, 15);
        int n5 = j2.M;
        a2.a(string, string2, n5, -1);
        a2.a(j2.O, n2 / 2, 3);
        a2.b = j2;
        a2.x = n3;
        a2.i = 0x395959;
        a2.h = 0x395959;
        a2.K = false;
        j2 = a2;
        s.a((a)j2, true);
        return a2;
    }

    public final a a(String string, j j2, j j3, int n2) {
        a a2 = new a(10, 12, 15);
        a2.a(null, string, j4.M, -1);
        a2.a(j4.O, j4.P, 3);
        a2.x = n2;
        a2.g = 0xFFFF00;
        a2.h = 0x395959;
        a2.i = 0x395959;
        a2.K = false;
        a2.d = j3;
        a2.a(j2);
        j.L.a(a2);
        j j4 = a2;
        s.a((a)j4, true);
        return a2;
    }

    public final void b(String string, String string2) {
        j j2 = j2.a(string, string2, j2.B, 1200);
        v0.g = 0xFFFF00;
        j.L.a(j2);
    }

    public final void a(String object, String object2, c c2, w w2, int n2, int n3) {
        j j2 = j2.a((String)object, (String)object2, j2.B, 1200);
        v0.c = w2;
        if (n2 != -1) {
            ((a)j2).g = n2;
        }
        object = new r();
        new r().c = (byte)-99;
        object2 = new z(2);
        new z(2).k = c2;
        ((z)object2).l = j2;
        ((r)object).b = object2;
        r.e.addElement(object);
    }

    private a a(j j2, String[] stringArray, byte[] object) {
        if (stringArray == null || stringArray.length == 0) {
            return null;
        }
        object = new a(11, 12, 3);
        new a(11, 12, 3).D = 2;
        if (((j)object2).N <= 128) {
            ((a)object).a(stringArray, ((s)object2).aM, ((j)object2).P, -1, ((j)object2).N - 14, 3, 0, null, m.j + 2);
        } else {
            ((a)object).a(stringArray, ((s)object2).aM, ((s)object2).aN, -1, ((s)object2).B - 14, 3, 0, null, m.j + 2);
        }
        ((a)object).k = true;
        ((a)object).g = 0;
        ((a)object).h = 1848415;
        ((a)object).a(j2);
        Object object2 = object;
        s.a((a)object2, true);
        j.L.a((j)object);
        return object;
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
        s.a(a2, true);
    }

    public final a a(String string, byte by, int n2) {
        if (string.trim().equals("")) {
            return null;
        }
        a a2 = new a(7, 0, 15);
        int n3 = (m.j << 1) + (a.J << 1) + 4;
        if (n3 < aL) {
            n3 = aL;
        }
        a2.a(string, j2.M, n3, by, n2 == 0);
        a2.a(0, j2.N - n3, 0);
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
        j j2 = a2;
        s.a((a)j2, true);
        j.L.a(a2);
        return a2;
    }

    public final a a(String string, c object) {
        int n2 = -1;
        if (object != null) {
            int n3 = n2 = ((c)object).A == 2 ? 1 : 0;
        }
        if (object != null) {
            object = j.a(((c)object).q.e + "\uff1a\n", ((c)object).A == 2 ? 0xFF3300 : 0xCCFFCC);
            string = (String)object + string;
        }
        object = this.a(string, (byte)-1, n2);
        return object;
    }

    private void H() {
        int n2;
        this.dc = -this.Z / 24;
        this.dd = -this.aa / 24;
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
            int n6 = n2 >= 0 && n2 < this.ai && n3 >= 0 && n3 < this.ah ? this.a(0, n2, n3) : -1;
            if (n6 != -1) {
                this.bk[n6].a(this.cT, n4 * 24, n5 * 24);
                if (this.ag > 1) {
                    n6 = this.a(1, n2, n3);
                }
                if (n6 != -1) {
                    this.bk[n6].a(this.cT, n4 * 24, n5 * 24);
                }
            }
            ++n3;
            if (++n5 < this.cX) continue;
            n5 = 0;
        }
    }

    private void f(Graphics graphics) {
        int n2;
        int n3;
        int n4;
        int n5 = this.aa;
        int n6 = this.Z;
        s s2 = this;
        int n7 = -n5 - s2.dd * 24;
        for (n4 = -n6 - s2.dc * 24; n4 < 0; n4 += 24) {
            --s2.dc;
            --s2.df;
            if (s2.df < 0) {
                s2.df = s2.cW - 1;
            }
            s2.cU[s2.df] = true;
        }
        while (n4 >= 24) {
            ++s2.dc;
            ++s2.df;
            if (s2.df >= s2.cW) {
                s2.df = 0;
                s2.cU[s2.cW - 1] = true;
            } else {
                s2.cU[s2.df - 1] = true;
            }
            n4 -= 24;
        }
        int n8 = 0;
        int n9 = s2.df;
        while (n8 < s2.cW) {
            if (n9 >= s2.cW) {
                n9 -= s2.cW;
            }
            if (s2.cU[n9]) {
                s2.b(s2.dc + n8, s2.dd, n9, s2.de);
            }
            ++n8;
            ++n9;
        }
        while (n7 < 0) {
            --s2.dd;
            --s2.de;
            if (s2.de < 0) {
                s2.de = s2.cX - 1;
            }
            s2.cV[s2.de] = true;
            n7 += 24;
        }
        while (n7 >= 24) {
            ++s2.dd;
            ++s2.de;
            if (s2.de >= s2.cX) {
                s2.de = 0;
                s2.cV[s2.cX - 1] = true;
            } else {
                s2.cV[s2.de - 1] = true;
            }
            n7 -= 24;
        }
        n8 = 0;
        n9 = s2.de;
        while (n8 < s2.cX) {
            if (n9 >= s2.cX) {
                n9 -= s2.cX;
            }
            if (s2.cV[n9]) {
                n6 = n9;
                n3 = s2.df;
                n2 = s2.dd + n8;
                n7 = s2.dc;
                s s3 = s2;
                s3.cV[n6] = false;
                n5 = n7;
                n4 = n3;
                n7 = n5;
                n3 = n4;
                s3.cT.setClip(0, n6 * 24, s3.cY, 24);
                for (n4 = s3.cW - 1; n4 >= 0; --n4) {
                    n5 = -1;
                    if (n7 >= 0 && n7 < s3.ai && n2 >= 0 && n2 < s3.ah) {
                        n5 = s3.a(0, n7, n2);
                    }
                    if (n5 != -1) {
                        s3.bk[n5].a(s3.cT, n3 * 24, n6 * 24);
                        if (s3.ag > 1) {
                            n5 = s3.a(1, n7, n2);
                        }
                        if (n5 != -1) {
                            s3.bk[n5].a(s3.cT, n3 * 24, n6 * 24);
                        }
                    }
                    ++n7;
                    if (++n3 < s3.cW) continue;
                    n3 = 0;
                }
            }
            ++n8;
            ++n9;
        }
        int n10 = -this.Z % 24;
        n6 = -this.aa % 24;
        n5 = this.df * 24;
        n4 = this.de * 24;
        if (this.da > this.bn) {
            n5 = 0;
        }
        if (this.db > this.bo) {
            n4 = 0;
        }
        graphics.setClip(0, 0, this.da, this.db);
        graphics.drawImage(this.cS, -(n5 += n10), -(n4 += n6), 0);
        graphics.drawImage(this.cS, -n5, this.cZ - n4, 0);
        graphics.drawImage(this.cS, this.cY - n5, -n4, 0);
        graphics.drawImage(this.cS, this.cY - n5, this.cZ - n4, 0);
        Graphics graphics2 = graphics;
        s s4 = this;
        if (s4.R) {
            n5 = -s4.Z / 24;
            if (n5 < 0) {
                n5 = 0;
            }
            if ((n4 = (s4.A - s4.Z - 1) / 24) >= s4.ai) {
                n4 = s4.ai - 1;
            }
            if ((n7 = -s4.aa / 24) < 0) {
                n7 = 0;
            }
            if ((n8 = (s4.B - s4.aa - 1) / 24) >= s4.ah) {
                n8 = s4.ah - 1;
            }
            n9 = s4.Z < 0 ? s4.Z % 24 : s4.Z;
            int n11 = s4.aa < 0 ? s4.aa % 24 : s4.aa;
            while (n7 <= n8) {
                n2 = n9;
                for (n3 = n5; n3 <= n4; ++n3) {
                    if (s4.R && s4.al[n7][n3] > 0) {
                        s4.aD.a(graphics2, n2, n11);
                    }
                    n2 += 24;
                }
                n11 += 24;
                ++n7;
            }
        }
        if (s4.D == 23) {
            graphics2.setColor(0xFF0000);
            graphics2.fillRect(s4.k.h + s4.Z, s4.k.i + s4.aa, 24, 24);
        }
        if (r.d != null && s4.ae) {
            graphics2.setColor(1868533);
            for (n5 = r.d[0]; n5 <= r.d[2]; ++n5) {
                for (n4 = r.d[1]; n4 <= r.d[3]; ++n4) {
                    graphics2.fillRect(n5 * 24 + s4.Z + 1, n4 * 24 + s4.aa + 1, 22, 22);
                }
            }
        }
    }

    private static final int k(int n2) {
        int n3 = 0;
        switch (n2) {
            case 1: {
                n3 = 400;
                break;
            }
            case 17: {
                n3 = 100;
                break;
            }
            default: {
                n3 = 200;
            }
        }
        return n3;
    }

    public static boolean e(int n2) {
        return h.a((n2 < 10 ? "0" : "") + n2, s.k(n2));
    }

    public static boolean f(int n2) {
        j.L.e();
        int bl = s.k(n2);
        int n3 = n2;
        String bl2 = "";
        switch (n3) {
            case 1: {
                bl2 = "\u5f00\u901a\u6240\u6709\u5173\u5361\uff0c\u6c38\u4e45\u6709\u6548\uff01";
                break;
            }
            case 13: {
                bl2 = "\u53ef\u5728\u6218\u6597\u4e2d\u83b7\u5f97\u53cc\u500d\u7ecf\u9a8c.";
                break;
            }
            case 10: {
                bl2 = "\u4e3a1\u540d\u89d2\u8272\u8d2d\u4e7010\u4e2a\u6280\u80fd\u70b9\u6570.";
                break;
            }
            case 4: {
                bl2 = "\u6c38\u4e45\u5f00\u901a\u673a\u4f53\u6d82\u88c5\u529f\u80fd.";
                break;
            }
            case 2: {
                bl2 = "\u590d\u6d3b\u6240\u6709\u6211\u65b9\u961f\u5458\uff0c\u6240\u6709\u961f\u5458HP\u52a0\u5230\u6700\u5927.";
                break;
            }
            case 17: {
                bl2 = "\u4f7f\u6240\u6709\u961f\u5458AP\u52a0\u5230\u6700\u5927.";
                break;
            }
            case 6: {
                bl2 = "\u6362\u53d6100,000\u91d1\u5e01.";
                break;
            }
            case 3: {
                bl2 = "\u8bf7\u6c42\u536b\u661f\u52a0\u519c\u70ae\u652f\u63f4\uff0c\u5bf9\u5730\u56fe\u4e0a\u6240\u6709\u654c\u4eba\u9020\u6210\u5927\u5a01\u529b\u4f24\u5bb3.";
                break;
            }
            case 9: {
                bl2 = "\u6c38\u4e45\u5f00\u901a\u6218\u573a\u4fdd\u5b58\u529f\u80fd.";
                break;
            }
            case 16: {
                bl2 = "\u6c38\u4e45\u5f00\u901a\u6f14\u4e60\u573a\u529f\u80fd\uff0c\u52a9\u4f60\u8d5a\u94b1\u5347\u7ea7.";
                break;
            }
            case 11: {
                bl2 = "\u6c38\u4e45\u4f7f\u9a7e\u9a76\u5458\u7b49\u7ea7\u4e0a\u9650\u4ece20\u53d8\u621030.";
                break;
            }
            case 12: {
                bl2 = "\u6c38\u4e45\u4f7f\u6e38\u620f\u4e2d\u6240\u6709\u6b66\u5668\u88c5\u586b\u5f39\u6570\u53d8\u6210\u65e0\u9650.";
            }
        }
        boolean bl3 = h.a(GameMIDlet.b, (Canvas)j.L, bl2, "019", (n2 < 10 ? "0" : "") + n2, "01", bl);
        try {
            m.l = false;
        }
        catch (Exception exception) {}
        if (bl3) {
            n3 = n2;
            try {
                boolean bl4 = false;
                switch (n3) {
                    case 2: 
                    case 3: 
                    case 6: 
                    case 10: 
                    case 17: {
                        bl4 = true;
                    }
                }
                if (bl4) {
                    h.b((n3 < 10 ? "0" : "") + n3, 0);
                }
            }
            catch (Exception exception) {}
        }
        j.L.f();
        j.L.a(j.L.a);
        return bl3;
    }

    public static void a(Graphics graphics, int n2, int n3, int n4, int n5) {
        graphics.setColor(2965821);
        graphics.fillRect(n2, n3, n4, n5);
        if (dj == null) {
            return;
        }
        n4 = n3;
        n3 += n5;
        while (n4 < n3) {
            dj.a(graphics, n2, n4);
            n4 += s.dj.b;
        }
    }

    public final void b(Graphics graphics) {
        s.a(graphics, 0, 0, this.M, this.N);
    }

    public static void a(Graphics graphics, int n2, int n3, int n4, int n5, w w2) {
        if (w2 == null) {
            return;
        }
        graphics.setClip(n2, n3, n4, n5);
        int n6 = w2.a;
        int n7 = w2.b;
        int n8 = 0;
        int n9 = 0;
        while (n9 <= n5 + n3) {
            w2.a(graphics, n8, n9, 0);
            if ((n8 += n6) < n4 + n2) continue;
            n8 = 0;
            n9 += n7;
        }
    }

    private void g(Graphics graphics) {
        this.b(graphics);
        int n2 = this.M;
        if (this.bb) {
            n2 = this.aW * this.M / 100;
        }
        graphics.setColor(279556);
        graphics.fillRect(0, this.N - 6, n2 + 4, 5);
        graphics.setColor(1278995);
        graphics.fillRect(0, this.N - 6 + 1, n2 + 4, 3);
        graphics.setColor(14213848);
        graphics.fillRect(0, this.N - 6 + 2, n2 + 4, 1);
        if (this.bb) {
            m.a(graphics, this.aW + ".", this.O, this.N - 6, 0, 33);
        }
    }

    public final void m() {
        if (this.dn == null) {
            this.dn = w.a("msgbar6");
        }
        if (this.do == null) {
            this.do = new w[6];
            for (int i2 = 0; i2 < 6; ++i2) {
                if (i2 == 2 || i2 == 3) continue;
                this.do[i2] = w.a("msgbar" + i2);
            }
            this.do[2] = new w(this.do[0], 1);
            this.do[3] = new w(this.do[1], 1);
        }
    }

    public final void n() {
        this.dn = null;
        this.do = null;
        System.gc();
    }

    public final int b(Graphics graphics, int n2, int n3, int n4) {
        int n5;
        if (this.do == null) {
            return 0;
        }
        n2 = m.j;
        int n6 = (n4 & 4) == 0 ? 1 : 0;
        boolean bl = (n4 & 8) == 0;
        boolean bl2 = (n4 & 1) == 0;
        n4 = (n4 & 2) == 0 ? 1 : 0;
        int n7 = n3;
        if (n6 != 0 || bl) {
            n7 += 10;
        }
        s.a(graphics, 0, n7, this.M, n2, this.dn);
        graphics.setClip(0, 0, this.M, this.N);
        if (n6 != 0 || bl) {
            n7 = 0;
            if (n6 != 0) {
                this.do[0].a(graphics, 0, n3);
                n7 = 0 + this.do[0].a;
            }
            n6 = this.M - n7;
            if (bl) {
                n6 -= this.do[0].a;
            }
            n5 = n6 / this.do[5].a;
            if (n6 % this.do[5].a != 0) {
                ++n5;
            }
            graphics.setClip(n7, 0, n6, this.N);
            n6 = n7;
            for (n7 = 0; n7 < n5; ++n7) {
                this.do[5].a(graphics, n6, n3);
                n6 += this.do[5].a;
            }
            graphics.setClip(0, 0, this.M, this.N);
            if (bl) {
                this.do[2].a(graphics, this.M - this.do[0].a, n3);
            }
            n2 += 10;
        }
        n3 += n2;
        if (bl2 || n4 != 0) {
            n7 = 0;
            if (bl2) {
                this.do[1].a(graphics, 0, n3);
                n7 = 0 + this.do[1].a;
            }
            n6 = this.M - n7;
            if (n4 != 0) {
                n6 -= this.do[1].a;
            }
            n5 = n6 / this.do[4].a;
            if (n6 % this.do[4].a != 0) {
                ++n5;
            }
            graphics.setClip(n7, 0, n6, this.N);
            n6 = n7;
            for (n7 = 0; n7 < n5; ++n7) {
                this.do[4].a(graphics, n6, n3);
                n6 += this.do[4].a;
            }
            graphics.setClip(0, 0, this.M, this.N);
            if (n4 != 0) {
                this.do[3].a(graphics, this.M - this.do[1].a, n3);
            }
            n2 += 10;
        }
        return n2;
    }

    static {
        bA = new String[]{"1248124821", "18241824"};
        ar = null;
        as = new Vector();
        at = new Vector();
        aB = "";
        aC = "";
    }
}


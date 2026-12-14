/*
 * Decompiled with CFR 0.152.
 */
import java.util.Vector;

public final class z {
    public static s a;
    private byte x = 0;
    private byte y;
    byte b;
    g c;
    c d;
    c e;
    private c[] z;
    byte f = (byte)-1;
    private boolean A = false;
    byte g;
    byte h;
    Vector i;
    private byte[] B;
    c j;
    c k;
    j l;
    p m;
    c n;
    private byte C;
    byte o;
    short p = (short)6;
    boolean q = false;
    boolean r = false;
    boolean s = true;
    c t;
    ad u;
    private Vector D;
    private Vector E;
    private Vector F;
    private Vector G;
    private Vector H;
    private Vector I;
    private long J;
    private int K;
    public byte v = (byte)-1;
    public boolean w;
    private boolean L;
    private int M = -1;
    private boolean N = false;

    public z(byte by) {
        this.f = by;
    }

    public z() {
        this(-1);
    }

    /*
     * Unable to fully structure code
     */
    public final boolean a() {
        switch (this.f) {
            case 7: {
                var1_1 = this;
                switch (var1_1.x) {
                    case 0: {
                        var1_1.d.C = 0;
                        z.a.r = null;
                        z.a.o = var1_1.d;
                        z.a.c(var1_1.e.l, var1_1.e.m);
                        var1_1.z = new c[1];
                        var1_1.z[0] = var1_1.e;
                        var1_1.J = z.a.ad;
                        var1_1.x = 1;
                        break;
                    }
                    case 1: {
                        if (!z.a.au) {
                            var1_1.J = z.a.ad;
                            break;
                        }
                        if (z.a.ad - var1_1.J < 0L) break;
                        z.a.R = false;
                        var1_1.x = (byte)2;
                        break;
                    }
                    case 2: {
                        z.a.K = false;
                        if (var1_1.c.p != 0 && var1_1.e != var1_1.d) {
                            if (var1_1.e.l != var1_1.d.l) {
                                if (var1_1.e.l < var1_1.d.l) {
                                    var1_1.d.D.y = 1;
                                    var1_1.e.D.y = 0;
                                } else {
                                    var1_1.d.D.y = 0;
                                    var1_1.e.D.y = 1;
                                }
                            }
                            var1_1.d.D.a(var1_1.d, var1_1.d.r, (byte)4, true);
                            var1_1.d.D.m = 1;
                            var1_1.d.D.x = (byte)8;
                        }
                        var1_1.x = (byte)3;
                        break;
                    }
                    case 3: {
                        var2_6 = false;
                        if (var1_1.c.p != 0 && var1_1.e != var1_1.d) {
                            var3_10 = var1_1.d.D.e();
                            if (var3_10 >= 0) {
                                if (var1_1.d.D.d() - 1 == var3_10) {
                                    var2_6 = true;
                                } else if (var1_1.d.D.m <= 0) {
                                    var2_6 = true;
                                }
                            } else if (var1_1.d.D.m <= 0) {
                                var2_6 = true;
                            }
                        } else {
                            var2_6 = true;
                        }
                        if (!var2_6) break;
                        for (var3_10 = 0; var3_10 < var1_1.z.length; ++var3_10) {
                            if (var1_1.c.p != 0) {
                                var4_14 = var1_1.c.p * 10;
                                if (var1_1.z[var3_10].i + var4_14 > var1_1.z[var3_10].j) {
                                    var4_14 = var1_1.z[var3_10].j - var1_1.z[var3_10].i;
                                }
                                var1_1.z[var3_10].i = (short)(var1_1.z[var3_10].i + var4_14);
                                var5_21 = var1_1.z[var3_10].D.h + 12;
                                var6_25 = var1_1.z[var3_10].D.i - 6;
                                z.a(false, var1_1.z[var3_10], var4_14, var1_1.z[var3_10].i, null, true, var5_21, var6_25, 0, -4);
                                continue;
                            }
                            if (var1_1.z[var3_10].q.b != 5) {
                                c.a(var1_1.z[var3_10], var1_1.c.b);
                            }
                            var4_15 = p.a(var1_1.c.c, 0, -2, (byte)-1);
                            var4_15.a(var1_1.z[var3_10].D.h + 12 - 7, var1_1.z[var3_10].D.i - 6);
                            var4_15.u = var1_1.c.a();
                            s.at.addElement(var4_15);
                            var5_22 = aa.a(var1_1.z[var3_10].D.h, var1_1.z[var3_10].D.i, (byte)13);
                            aa.a(var1_1.z[var3_10].D.h, var1_1.z[var3_10].D.i, (byte)13).m = 1;
                            s.at.addElement(var5_22);
                        }
                        var1_1.x = (byte)4;
                        break;
                    }
                    case 4: {
                        if (s.as.size() != 0) break;
                        var1_1.d.D.a(var1_1.d, var1_1.d.r, (byte)0, true);
                        var1_1.d.D.m = -1;
                        var1_1.x = (byte)5;
                        break;
                    }
                    case 5: {
                        if (var1_1.d.A == 0) {
                            z.a.a(var1_1.d, null, false, true, true);
                        }
                        var1_1.d.f();
                        z.a.i();
                        var1_1.A = true;
                    }
                }
                break;
            }
            case 0: {
                var1_2 = this;
                if (var1_2.A) break;
                if (var1_2.x == 0) {
                    var1_2.B = new byte[var1_2.i.size()];
                    for (var2_7 = 0; var2_7 < var1_2.B.length; ++var2_7) {
                        var3_11 = (byte[])var1_2.i.elementAt(var2_7);
                        var1_2.B[var2_7] = var3_11[0];
                    }
                    var1_2.i = null;
                    var1_2.j.f((byte)1);
                    if (var1_2.r) {
                        z.a.K = false;
                    }
                    if (!var1_2.s) {
                        var1_2.b();
                        break;
                    }
                    if (var1_2.o == 0) {
                        z.a.c(var1_2.j.l, var1_2.j.m);
                    }
                    var1_2.x = 1;
                    break;
                }
                if (var1_2.x == 1) {
                    if (!z.a.au) break;
                    var1_2.b();
                    break;
                }
                if (var1_2.C >= var1_2.B.length) {
                    var1_2.j.C = 0;
                    var1_2.j.D.a(var1_2.j, var1_2.j.r, (byte)0, true);
                    var1_2.C = 0;
                    if (var1_2.r) {
                        z.a.K = true;
                    }
                    if (var1_2.r || z.a.p == var1_2.j) {
                        z.a.ab = var1_2.j.l;
                        z.a.ac = var1_2.j.m;
                        z.a.k.a(var1_2.j.l * 24, var1_2.j.m * 24);
                    }
                    if (z.a.p == var1_2.j) {
                        z.a.p = null;
                    }
                    var1_2.A = true;
                } else {
                    var2_8 = var1_2.j.l;
                    var3_12 = var1_2.j.m;
                    var5_23 = var4_16 = var1_2.B[var1_2.C];
                    for (var6_26 = var1_2.C; var6_26 < var1_2.B.length; ++var6_26) {
                        if (var1_2.B[var6_26] == var4_16) continue;
                        var5_23 = var1_2.B[var6_26];
                        break;
                    }
                    switch (var4_16) {
                        case 4: {
                            var3_12 = (byte)(var3_12 - 1);
                            break;
                        }
                        case 2: {
                            var3_12 = (byte)(var3_12 + 1);
                            break;
                        }
                        case 3: {
                            var2_8 = (byte)(var2_8 - 1);
                            break;
                        }
                        case 1: {
                            var2_8 = (byte)(var2_8 + 1);
                        }
                    }
                    var6_26 = (short)(var2_8 * 24);
                    var4_16 = (short)(var3_12 * 24);
                    if (var6_26 < var1_2.j.D.h) {
                        var1_2.j.D.y = 1;
                        var1_2.j.D.h = (short)(var1_2.j.D.h - var1_2.p);
                        if (var1_2.j.D.h <= var6_26) {
                            var1_2.j.D.h = (short)var6_26;
                        }
                    } else if (var6_26 > var1_2.j.D.h) {
                        var1_2.j.D.y = 0;
                        var1_2.j.D.h = (short)(var1_2.j.D.h + var1_2.p);
                        if (var1_2.j.D.h >= var6_26) {
                            var1_2.j.D.h = (short)var6_26;
                        }
                    } else if (var4_16 < var1_2.j.D.i) {
                        if (var5_23 == 3) {
                            var1_2.j.D.y = 1;
                        } else if (var5_23 == 1) {
                            var1_2.j.D.y = 0;
                        }
                        var1_2.j.D.i = (short)(var1_2.j.D.i - var1_2.p);
                        if (var1_2.j.D.i <= var4_16) {
                            var1_2.j.D.i = var4_16;
                        }
                    } else if (var4_16 > var1_2.j.D.i) {
                        if (var5_23 == 3) {
                            var1_2.j.D.y = 1;
                        } else if (var5_23 == 1) {
                            var1_2.j.D.y = 0;
                        }
                        var1_2.j.D.i = (short)(var1_2.j.D.i + var1_2.p);
                        if (var1_2.j.D.i >= var4_16) {
                            var1_2.j.D.i = var4_16;
                        }
                    }
                    if (var1_2.j.D.h == var6_26 && var1_2.j.D.i == var4_16) {
                        var1_2.j.l = var2_8;
                        var1_2.j.m = var3_12;
                        var1_2.C = (byte)(var1_2.C + 1);
                    }
                }
                var1_2.j.D.a(var1_2.j.D.h, var1_2.j.D.i);
                if (var1_2.q) break;
                z.a.m = s.a(z.a.m);
                break;
            }
            case 1: {
                this.y = (byte)(this.y + 1);
                if (this.y < this.b) break;
                this.A = true;
                break;
            }
            case 2: {
                if (this.x == 0) {
                    if (this.k != null && z.a.D != 20) {
                        z.a.c(this.k.l, this.k.m);
                    }
                    this.x = 1;
                    break;
                }
                if (this.x == 1) {
                    if (!z.a.au) break;
                    if (this.l != null) {
                        j.L.a(this.l);
                    } else if (this.m != null) {
                        s.at.addElement(this.m);
                    }
                    this.x = (byte)2;
                    break;
                }
                if (j.L.a != z.a) break;
                if (this.l == null) {
                    this.y = (byte)(this.y + 1);
                    if (this.y < 12) break;
                    this.A = true;
                    break;
                }
                this.A = true;
                break;
            }
            case 3: {
                var1_3 = this;
                if (var1_3.A) ** GOTO lbl503
                switch (var1_3.x) {
                    case 8: {
                        if (!z.a.au) break;
                        ++var1_3.K;
                        var2_9 = false;
                        var3_13 = false;
                        if (var1_3.K == 2 * (var1_3.M + 1) + 1) {
                            var3_13 = true;
                            ++var1_3.M;
                        }
                        var5_24 = false;
                        if (!(var1_3.w || var1_3.v != 1 && var1_3.v != 2)) {
                            var5_24 = true;
                        }
                        for (var6_27 = 0; var6_27 < var1_3.D.size(); ++var6_27) {
                            if (var5_24) {
                                if (!var3_13) break;
                                if (var6_27 != var1_3.M) continue;
                            }
                            var4_17 = (c)var1_3.D.elementAt(var6_27);
                            if (var4_17.l != var1_3.t.l) {
                                var4_17.D.y = var1_3.t.D.y == 0 ? 1 : 0;
                            }
                            var7_31 = (Byte)var1_3.E.elementAt(var6_27);
                            var8_32 = (Integer)var1_3.G.elementAt(var6_27);
                            var9_34 = (Integer)var1_3.H.elementAt(var6_27);
                            var10_35 = ((Boolean)var1_3.I.elementAt(var6_27)).booleanValue();
                            var11_36 = null;
                            var12_37 = var4_17.D.h + 12;
                            var13_38 = var4_17.D.i - 6;
                            var14_39 = 0;
                            var15_40 = -4;
                            if (var1_3.w) {
                                switch (var1_3.v) {
                                    case 0: 
                                    case 4: 
                                    case 6: {
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)20);
                                        break;
                                    }
                                    case 7: {
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)15);
                                        break;
                                    }
                                    case 8: {
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)21);
                                        break;
                                    }
                                    case 1: 
                                    case 2: {
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)19);
                                        break;
                                    }
                                    case 3: {
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)20);
                                        break;
                                    }
                                    case 5: {
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)22);
                                    }
                                }
                            } else {
                                switch (var1_3.v) {
                                    case 4: {
                                        if (var6_27 != 0) break;
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)20);
                                        break;
                                    }
                                    case 7: {
                                        if (var6_27 != 0) break;
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)15);
                                        break;
                                    }
                                    case 8: {
                                        if (var6_27 != 0) break;
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)21);
                                        break;
                                    }
                                    case 1: 
                                    case 2: {
                                        var15_40 = -3;
                                        var13_38 -= 6;
                                        switch (var6_27) {
                                            case 1: {
                                                var12_37 += 12;
                                                var13_38 += 4;
                                                break;
                                            }
                                            case 2: {
                                                var12_37 -= 12;
                                                var13_38 += 4;
                                                break;
                                            }
                                            case 3: {
                                                var12_37 += 7;
                                                var13_38 += 8;
                                                break;
                                            }
                                            case 4: {
                                                var12_37 -= 7;
                                                var13_38 += 8;
                                                break;
                                            }
                                            case 5: {
                                                var12_37 += 15;
                                                var13_38 += 11;
                                                break;
                                            }
                                            case 6: {
                                                var12_37 -= 15;
                                                var13_38 += 11;
                                                break;
                                            }
                                            case 7: {
                                                var13_38 += 13;
                                            }
                                        }
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)19);
                                        break;
                                    }
                                    case 0: 
                                    case 3: 
                                    case 6: {
                                        switch (var6_27) {
                                            case 0: {
                                                var14_39 = 0;
                                                var15_40 = -3;
                                                break;
                                            }
                                            case 1: {
                                                var14_39 = 1;
                                                var15_40 = -4;
                                                break;
                                            }
                                            case 2: {
                                                var14_39 = -1;
                                                var15_40 = -4;
                                                break;
                                            }
                                            case 3: {
                                                var14_39 = 1;
                                                var15_40 = -5;
                                                break;
                                            }
                                            case 4: {
                                                var14_39 = -1;
                                                var15_40 = -5;
                                                break;
                                            }
                                            case 5: {
                                                var14_39 = 1;
                                                var15_40 = -6;
                                                break;
                                            }
                                            case 6: {
                                                var14_39 = -1;
                                                var15_40 = -6;
                                                break;
                                            }
                                            case 7: {
                                                var14_39 = 0;
                                                var15_40 = -5;
                                            }
                                        }
                                        if (var6_27 != 0) break;
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)20);
                                        break;
                                    }
                                    case 5: {
                                        var13_38 -= 4;
                                        switch (var6_27) {
                                            case 1: {
                                                var12_37 += 13;
                                                var13_38 += 3;
                                                break;
                                            }
                                            case 2: {
                                                var12_37 -= 13;
                                                var13_38 += 3;
                                                break;
                                            }
                                            case 3: {
                                                var12_37 += 9;
                                                var13_38 += 10;
                                                break;
                                            }
                                            case 4: {
                                                var12_37 -= 9;
                                                var13_38 += 10;
                                                break;
                                            }
                                            case 5: {
                                                var12_37 += 16;
                                                var13_38 += 17;
                                                break;
                                            }
                                            case 6: {
                                                var12_37 -= 16;
                                                var13_38 += 17;
                                                break;
                                            }
                                            case 7: {
                                                var13_38 += 25;
                                            }
                                        }
                                        if (var6_27 != 0) break;
                                        var11_36 = aa.a(var4_17.D.h, var4_17.D.i, (byte)22);
                                    }
                                }
                            }
                            if (var7_31 == 1) {
                                v0 = var12_37;
                                var12_37 = var15_40;
                                var10_35 = var14_39;
                                var9_34 = var13_38;
                                var8_32 = v0;
                                var8_32 = v0 - (z.a.l.f >> 1);
                                var8_33 = s.a(z.a.l, var8_32, var9_34 -= z.a.l.g, var10_35, 0, -1, 0, (byte)6);
                                s.a(z.a.l, var8_32, var9_34 -= z.a.l.g, var10_35, 0, -1, 0, (byte)6).k = (short)var12_37;
                            } else {
                                z.a((boolean)var10_35, var4_17, var8_32, var9_34, var1_3, false, var12_37, var13_38, var14_39, var15_40);
                            }
                            if (var4_17.r != null && var4_17.r.b() == 9) {
                                if (var1_3.w || !var1_3.w && var6_27 == 0) {
                                    var4_17.D.a(var4_17, var4_17.r, (byte)5, true);
                                }
                            } else if (var1_3.w || !var1_3.w && var6_27 == 0) {
                                var4_17.D.a(var4_17, var4_17.r, (byte)2, true);
                            }
                            if (var7_31 != 2) ** GOTO lbl402
                            var4_17.D.x = (byte)2;
                            ** GOTO lbl405
lbl402:
                            // 1 sources

                            if (var5_24) ** GOTO lbl406
                            if (var4_17.D.x == -1) {
                                var4_17.D.x = (byte)8;
                            }
lbl405:
                            // 4 sources

                            var2_9 = true;
lbl406:
                            // 2 sources

                            var4_17.D.m = 1;
                            var4_17.D.t = (byte)5;
                            if (var5_24) {
                                var4_17.D.t = (byte)2;
                                if (var1_3.M == var1_3.D.size() - 1) {
                                    if (var4_17.D.x != 2) {
                                        var4_17.D.a(var4_17, var4_17.r, (byte)0, true);
                                        var4_17.D.m = -1;
                                    }
                                    var2_9 = true;
                                }
                            }
                            if (var11_36 == null) continue;
                            var11_36.r = true;
                            var11_36.m = 1;
                            var11_36.s = true;
                            var4_17.E = var11_36;
                        }
                        if (!var2_9) break;
                        var1_3.x = (byte)4;
                        break;
                    }
                    case 0: {
                        z.a.u = var1_3.t;
                        z.a.t = z.a.d(var1_3.t.l, var1_3.t.m + 1);
                        var1_3.t.C = 0;
                        for (var6_28 = 0; var6_28 < var1_3.D.size(); ++var6_28) {
                            var4_18 = (c)var1_3.D.elementAt(var6_28);
                            if (z.a.F[var1_3.t.A] != z.a.F[var4_18.A]) {
                                var4_18.C = 0;
                            }
                            if (var6_28 != 0) continue;
                            z.a.v = var4_18;
                            z.a.c(var4_18.l, var4_18.m);
                        }
                        z.a.r = null;
                        var1_3.J = z.a.ad;
                        if (!z.a.a(var1_3.t.D, z.a.Z, z.a.aa)) {
                            var1_3.N = true;
                            z.a.c(var1_3.t.l, var1_3.t.m);
                            var1_3.x = (byte)9;
                            break;
                        }
                        var1_3.N = false;
                        var1_3.x = 1;
                        break;
                    }
                    case 9: {
                        if (!z.a.au) break;
                        z.a.K = false;
                        var1_3.x = 1;
                        break;
                    }
                    case 1: {
                        if (!z.a.au) break;
                        z.a.K = false;
                        var1_3.t.D.a(var1_3.t, var1_3.u, (byte)3, true);
                        var1_3.t.D.m = 1;
                        for (var6_29 = 0; var6_29 < var1_3.D.size(); ++var6_29) {
                            var4_19 = (c)var1_3.D.elementAt(var6_29);
                            if (var4_19.l == var1_3.t.l) continue;
                            var1_3.t.D.y = var4_19.l < var1_3.t.l ? 1 : 0;
                        }
                        var1_3.J = z.a.ad;
                        var1_3.x = (byte)3;
                        break;
                    }
                    case 3: {
                        var6_30 = false;
                        var4_20 = var1_3.t.D.e();
                        if (var4_20 >= 0) {
                            if (var1_3.t.D.d() - 1 == var4_20) {
                                var6_30 = true;
                            } else if (var1_3.t.D.m <= 0) {
                                var6_30 = true;
                            }
                        } else if (var1_3.t.D.m <= 0) {
                            var6_30 = true;
                        }
                        if (!var6_30) break;
                        if (var1_3.F.size() == 0) {
                            if (!var1_3.L) {
                                var1_3.L = true;
                            }
                            var1_3.x = (byte)8;
                            if (!var1_3.N || z.a.v == null) break;
                            z.a.c(z.a.v.l, z.a.v.m);
                            break;
                        }
                        var1_3.x = (byte)6;
                        break;
                    }
                    case 6: {
                        break;
                    }
                    case 4: {
                        if (var1_3.t.D.m > 0) break;
                        var1_3.J = z.a.ad;
                        var1_3.t.D.a(var1_3.t, var1_3.t.r, (byte)0, true);
                        var1_3.t.D.m = -1;
                        var1_3.x = (byte)5;
                        var1_3.J = z.a.ad;
                        break;
                    }
                    case 5: {
                        if (s.as.size() != 0 || z.a.ad - var1_3.J < 150L) break;
                        j.L.j();
                        z.a.u = null;
                        z.a.v = null;
                        z.a.t = null;
                        var1_3.A = true;
                    }
                }
lbl503:
                // 20 sources

                break;
            }
            case 4: {
                this.y = (byte)(this.y + 1);
                if (this.y < 1) break;
                var1_4 = z.a.a((int)this.g, (int)this.h);
                z.a.b(100, false);
                if (var1_4) {
                    z.a(this.g, this.h, 0, 1, -200);
                }
                var1_5 = aa.a(this.g * 24, this.h * 24, (byte)18);
                s.at.addElement(var1_5);
                this.A = true;
                break;
            }
            case 6: {
                z.a.b(this.t, this.n);
                this.A = true;
            }
        }
        return this.A;
    }

    private final void b() {
        if (this.o == 0) {
            z.a.p = this.j;
        }
        this.x = (byte)2;
        if (this.B.length > 0) {
            this.j.D.a(this.j, this.j.r, (byte)1, true);
        }
    }

    public final void a(c c2, byte by, int n2, byte by2, boolean bl) {
        if (this.D == null) {
            this.D = new Vector();
        }
        this.D.addElement(c2);
        if (by == 3) {
            by = m.b(100) < 60 ? (byte)0 : 1;
        }
        if (this.E == null) {
            this.E = new Vector();
        }
        this.E.addElement(new Byte(by));
        if (this.G == null) {
            this.G = new Vector();
        }
        if (this.H == null) {
            this.H = new Vector();
        }
        if (this.I == null) {
            this.I = new Vector();
        }
        this.G.addElement(new Integer(n2));
        this.H.addElement(new Integer(c2.i));
        this.I.addElement(new Boolean(bl));
        if (this.F == null) {
            this.F = new Vector();
        }
    }

    public static p a(boolean bl, c object, int n2, int n3, z z2, boolean bl2, int n4, int n5, int n6, int n7) {
        String.valueOf(n2);
        byte by = 0;
        if (bl) {
            by = 1;
        }
        p p2 = p.a("" + Math.abs(n2), n6, n7, by);
        p2.a(n4, n5);
        n2 = n3 - n2;
        if (z2 == null) {
            n4 = ((c)object).j;
            int n8 = n3;
            n3 = n2;
            p p3 = p2;
            p2.v = new int[3];
            p3.v[0] = n3;
            p3.v[1] = n8;
            p3.v[2] = n4;
        }
        s.at.addElement(p2);
        if (bl2) {
            object = aa.a(((c)object).D.h, ((c)object).D.i, (byte)13);
            s.at.addElement(object);
        }
        return p2;
    }

    public static void a(c c2) {
        if (c2 == null) {
            return;
        }
        if (c2.A == 0 && z.a.J && c2.q.c != 0) {
            m.g(j.b(92));
        }
        aa aa2 = aa.a(c2.D.h, c2.D.i, (byte)18);
        s.at.addElement(aa2);
        c2.F = aa2;
        if (c2.A == 0 && z.a.I < 100) {
            z.a.I = (byte)(z.a.I + 1);
        }
        if (c2.q.b == 5) {
            aa2.w = (byte)3;
        }
        ab.a((byte)51);
    }

    public static void a(int n2, int n3, int n4, int n5, int n6) {
        int n7;
        int n8;
        n4 = n2 - 1;
        if (n4 < 0) {
            n4 = 0;
        }
        if ((n5 = n3 - 1) < 0) {
            n5 = 0;
        }
        if ((n8 = n2 + 1) >= z.a.ai) {
            n8 = z.a.ai - 1;
        }
        if ((n7 = n3 + 1) >= z.a.ah) {
            n7 = z.a.ah - 1;
        }
        while (n4 <= n8) {
            for (int i2 = n5; i2 <= n7; ++i2) {
                c c2;
                int n9 = Math.abs(n4 - n2) + Math.abs(i2 - n3);
                if (n9 < 0 || n9 > 1 || (c2 = a.d(n4, i2)) == null) continue;
                int n10 = c2.D.h + 12;
                int n11 = c2.D.i - 6;
                short s2 = c2.i;
                c.a(c2, c2.i + n6);
                z.a(true, c2, c2.i - s2, c2.i, null, false, n10, n11, 0, -4);
                if (c2.C == 0) {
                    byte by = c2.D.c(12);
                    n10 = by;
                    if (by >= 0) {
                        c2.D.b(n10);
                        c2.D.x = (byte)8;
                        c2.D.m = 1;
                    }
                }
                if (c2.i > 0) continue;
                z.a(c2);
            }
            ++n4;
        }
    }
}


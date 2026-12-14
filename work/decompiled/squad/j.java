/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class j
extends i {
    public static r a;
    private i d;
    private String e;
    private String[] f;
    private String[] g;
    private String[] h;
    private String[] i;
    private String[] j;
    private int[] k;
    public static j b;
    private byte l;
    private int m;
    public int c;
    private int n;
    private int o;
    private int p;
    private int q;
    private int r;
    private int s;
    private int t;
    private boolean u;
    private String v;
    private String w;
    private byte x = (byte)10;
    private int y;
    private boolean z = true;

    private static int a(String[] stringArray) {
        int n2 = 0;
        if (stringArray != null) {
            for (int i2 = 0; i2 < stringArray.length; ++i2) {
                int n3 = l.f.stringWidth(stringArray[i2]);
                if (n3 <= n2) continue;
                n2 = n3;
            }
        }
        return n2;
    }

    public final void b(String string, String string2) {
        this.v = string;
        this.w = string2;
    }

    public final void b(String string) {
        try {
            int n2 = string.indexOf("\n");
            this.g[this.c] = string.substring(0, n2);
            this.h[this.c] = string.substring(n2 + 1);
            this.d();
            if (this.r >= this.M) {
                this.r = this.M;
            }
            this.t = (j.a.M - this.r) / 2;
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    private final void d() {
        int n2 = j.a(this.h) + 20;
        int n3 = j.a(this.g) + 20;
        this.r = Math.max(n2, n3);
        if (this.r <= 50) {
            this.r = 120;
        }
        if (this.M <= 128) {
            this.r = this.M - 2;
            this.x = (byte)2;
        }
    }

    public j(byte by, String stringArray, String[] object) {
        this.l = by;
        this.u = false;
        this.e = stringArray;
        this.f = object;
        this.o = ((String[])object).length;
        a.n();
        this.s = j.a.i.g;
        by = (byte)(j.a.N - (j.a.i.g << 1));
        if (stringArray != null) {
            int n2 = l.j + 10;
            by = (byte)(by - n2);
            this.s += n2;
        }
        this.r = j.a((String[])object) + 20;
        if (this.l == 2) {
            stringArray = new String[]{i.b(10), i.b(11)};
            this.j = stringArray;
            this.k = new int[this.o];
            for (int i2 = 0; i2 < this.o; ++i2) {
                this.k[i2] = l.e[i2] ? 0 : 1;
            }
            this.r += l.f.stringWidth(" " + stringArray[0]);
        }
        this.q = l.j + 2;
        if (this.l == 1) {
            this.q *= 3;
            this.g = new String[this.f.length];
            this.h = new String[this.f.length];
            this.i = new String[this.f.length];
            for (int i3 = 0; i3 < this.f.length; ++i3) {
                object = new StringBuffer();
                if (i3 + 1 < 10) {
                    ((StringBuffer)object).append('0');
                    ((StringBuffer)object).append(String.valueOf(i3 + 1));
                } else {
                    ((StringBuffer)object).append(String.valueOf(i3 + 1));
                }
                this.i[i3] = ((StringBuffer)object).toString();
                object = this.f[i3];
                int n3 = ((String)object).indexOf("\n");
                if (n3 != -1) {
                    this.g[i3] = ((String)object).substring(0, n3);
                    this.h[i3] = ((String)object).substring(n3 + 1);
                    continue;
                }
                if (this.h[i3] == null) {
                    this.h[i3] = i.b(7);
                }
                this.g[i3] = "";
            }
            this.d();
        }
        if (this.r >= this.M) {
            this.r = this.M;
        }
        this.t = (j.a.M - this.r) / 2;
        this.p = (this.q - l.i) / 2 - 1;
        this.n = by / (this.q + 5);
        if (this.n > this.o) {
            this.n = this.o;
            this.s += by - this.n * (this.q + 5) >> 1;
        }
        if (this.n < this.o) {
            this.u = true;
        }
    }

    public final void a(Graphics graphics) {
        int n2;
        graphics.setFont(l.f);
        a.b(graphics);
        a.b(graphics, 0, 0, 11);
        graphics.setColor(0xFFFFFF);
        graphics.drawString(this.e, 5, 10, 0);
        int n3 = this.s;
        for (n2 = this.m; n2 < this.m + this.n; ++n2) {
            if (this.l == 1) {
                graphics.setColor(4091981);
                if (n2 == this.c) {
                    graphics.setColor(15003813);
                }
                graphics.fillRect(this.t, n3, this.r, this.q);
                graphics.setColor(4544056);
                if (n2 == this.c) {
                    graphics.setColor(11914291);
                }
                graphics.fillRect(this.t, n3, this.r, l.j);
                graphics.setColor(0);
                graphics.drawLine(this.t, n3 + l.j, this.t + this.r, n3 + l.j);
                graphics.drawString(this.i[n2], this.t + 5, n3 + 2, 20);
                if (this.f[n2] != "") {
                    graphics.drawString(this.g[n2], this.t + (this.r >> 1), n3 + (l.j + 5), 17);
                    graphics.drawString(this.h[n2], this.t + (this.r >> 1), n3 + this.q - 5 - l.j, 17);
                } else {
                    graphics.drawString(this.h[n2], this.t + (this.r >> 1), n3 + (l.j + 5) + (l.j >> 1), 17);
                }
                n3 += this.q + 5;
                continue;
            }
            graphics.setColor(4544056);
            if (n2 == this.c) {
                graphics.setColor(11914291);
            }
            graphics.fillRect(this.t - this.x, n3, (int)this.x, this.q);
            graphics.fillRect(this.t + this.r, n3, (int)this.x, this.q);
            graphics.setColor(4091981);
            if (n2 == this.c) {
                graphics.setColor(15003813);
            }
            graphics.fillRect(this.t, n3, this.r, this.q);
            graphics.setColor(0);
            String string = this.f[n2];
            if (this.j != null) {
                string = string + " " + this.j[this.k[n2]];
            }
            if (n2 == this.c) {
                int n4 = l.f.stringWidth(string) - this.r - (this.x << 1);
                if (n4 > 0) {
                    this.y = this.z ? (this.y -= 2) : (this.y += 2);
                    if (this.y > 0 || this.y < -n4 - 10) {
                        this.z = !this.z;
                    }
                    graphics.drawString(string, this.t + this.y, n3 + this.p, 20);
                } else {
                    graphics.drawString(string, this.t + (this.r >> 1) + this.y, n3 + this.p, 17);
                }
            } else {
                graphics.drawString(string, this.t + (this.r >> 1), n3 + this.p, 17);
            }
            n3 += this.q + 5;
        }
        if (this.u) {
            n2 = 0;
            if (j.a.ac) {
                n2 = 2;
            }
            if (this.c > 0) {
                j.a.i.a(graphics, 1, this.O, this.s + n2, 33);
            }
            if (this.c < this.o - 1) {
                j.a.i.a(graphics, 0, this.O, this.N - n2, 33);
            }
        }
        if (i.L.a == this) {
            if (this.v != null) {
                a.a(graphics, 0, (int)i.L.o, this.N);
            }
            if (this.w != null) {
                a.a(graphics, 1, (int)i.L.p, this.N);
            }
        }
    }

    /*
     * Enabled aggressive block sorting
     * Enabled unnecessary exception pruning
     * Enabled aggressive exception aggregation
     */
    public final void c() {
        a.e();
        boolean bl = false;
        if (this.v != null && (i.L.d(1024) || i.L.d(16))) {
            bl = true;
            i.L.j();
        }
        boolean bl2 = false;
        if (this.w != null && i.L.d(2048)) {
            bl2 = true;
        }
        if (i.L.d(1)) {
            --this.c;
            if (this.c < 0) {
                this.c = this.o - 1;
                this.m = this.o - this.n;
                if (this.m < 0) {
                    this.m = 0;
                }
            } else if (this.c < this.m) {
                --this.m;
            }
            this.y = 0;
            this.z = true;
        } else if (i.L.d(2)) {
            ++this.c;
            if (this.c >= this.o) {
                this.c = 0;
                this.m = 0;
            } else if (this.c >= this.m + this.n) {
                ++this.m;
            }
            this.y = 0;
            this.z = true;
        }
        if (bl) {
            switch (this.l) {
                case 4: {
                    i.L.a(a);
                    a.c(50 + this.c);
                    return;
                }
                case 0: {
                    i.L.a(a);
                    a.c((byte)4);
                    if (this.f[this.c].equals(i.b(10))) {
                        l.e[0] = true;
                        l.b(0, 0);
                        return;
                    }
                    l.e[0] = false;
                    return;
                }
                case 3: {
                    j j2 = new j(1, this.f[this.c], r.am);
                    if (this.f[this.c].equals(i.b(65))) {
                        b = j2;
                    }
                    j2.b(i.b(3), i.b(4));
                    j2.a(this);
                    i.L.a(j2);
                    return;
                }
                case 1: {
                    if (this.e.equals(i.b(65))) {
                        if (r.an[this.c] == -1) {
                            a.a(this.c, true);
                            return;
                        }
                        j.a.al = a.a(null, i.b(67), this, this, this.N);
                        return;
                    }
                    byte[] byArray = null;
                    try {
                        byArray = l.a("jijia", this.c + 2);
                    }
                    catch (Exception exception) {}
                    if (byArray == null) return;
                    try {
                        a.a(byArray, true);
                        break;
                    }
                    catch (Exception exception) {
                        return;
                    }
                }
                case 2: {
                    this.k[this.c] = this.k[this.c] + 1 & 1;
                }
            }
            return;
        }
        if (!bl2) return;
        if (this.d != null) {
            i.L.a(this.d);
        }
        if (j.a.C == 11 && j.a.D == 0) {
            a.o();
        }
        if (this.l == 2) {
            bl = l.e[0];
            bl2 = false;
            for (int i2 = 0; i2 < this.k.length; ++i2) {
                boolean bl3 = this.k[i2] == 0;
                if (bl3 == l.e[i2]) continue;
                l.e[i2] = bl3;
                bl2 = true;
            }
            if (bl2) {
                l.a("jijia", 0, r.m());
                if (bl != l.e[0]) {
                    if (!l.e[0]) {
                        l.f();
                    } else if (j.a.C == 11) {
                        l.b(a.j(), 0);
                    } else if (j.a.C == 4) {
                        l.b(0, 0);
                    }
                }
            }
        }
        b = null;
    }

    public final void b() {
        i.L.a(this.v, this.w);
    }

    public final void a(i i2) {
        this.d = i2;
        if (i2 != null && this.w == null) {
            this.w = i.b(4);
        }
    }
}


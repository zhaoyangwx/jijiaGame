/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class k
extends j {
    public static s a;
    private j d;
    private String e;
    private String[] f;
    private String[] g;
    private String[] h;
    private String[] i;
    private String[] j;
    private int[] k;
    public static k b;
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
                int n3 = m.f.stringWidth(stringArray[i2]);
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
            this.t = (k.a.M - this.r) / 2;
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    private final void d() {
        int n2 = k.a(this.h) + 20;
        int n3 = k.a(this.g) + 20;
        this.r = Math.max(n2, n3);
        if (this.r <= 50) {
            this.r = 120;
        }
        if (this.M <= 128) {
            this.r = this.M - 2;
            this.x = (byte)2;
        }
    }

    public k(byte by, String stringArray, String[] object) {
        this.l = by;
        this.u = false;
        this.e = stringArray;
        this.f = object;
        this.o = ((String[])object).length;
        a.m();
        this.s = k.a.i.g;
        by = (byte)(k.a.N - (k.a.i.g << 1));
        if (stringArray != null) {
            int n2 = m.j + 10;
            by = (byte)(by - n2);
            this.s += n2;
        }
        this.r = k.a((String[])object) + 20;
        if (this.l == 2) {
            stringArray = new String[]{j.b(10), j.b(11)};
            this.j = stringArray;
            this.k = new int[this.o];
            for (int i2 = 0; i2 < this.o; ++i2) {
                this.k[i2] = m.e[i2] ? 0 : 1;
            }
            this.r += m.f.stringWidth(" " + stringArray[0]);
        }
        this.q = m.j + 2;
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
                    this.h[i3] = j.b(7);
                }
                this.g[i3] = "";
            }
            this.d();
        }
        if (this.r >= this.M) {
            this.r = this.M;
        }
        this.t = (k.a.M - this.r) / 2;
        this.p = (this.q - m.i) / 2 - 1;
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
        graphics.setFont(m.f);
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
                graphics.fillRect(this.t, n3, this.r, m.j);
                graphics.setColor(0);
                graphics.drawLine(this.t, n3 + m.j, this.t + this.r, n3 + m.j);
                graphics.drawString(this.i[n2], this.t + 5, n3 + 2, 20);
                if (this.f[n2] != "") {
                    graphics.drawString(this.g[n2], this.t + (this.r >> 1), n3 + (m.j + 5), 17);
                    graphics.drawString(this.h[n2], this.t + (this.r >> 1), n3 + this.q - 5 - m.j, 17);
                } else {
                    graphics.drawString(this.h[n2], this.t + (this.r >> 1), n3 + (m.j + 5) + (m.j >> 1), 17);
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
                int n4 = m.f.stringWidth(string) - this.r - (this.x << 1);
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
            if (k.a.ae) {
                n2 = 2;
            }
            if (this.c > 0) {
                k.a.i.a(graphics, 1, this.O, this.s + n2, 33);
            }
            if (this.c < this.o - 1) {
                k.a.i.a(graphics, 0, this.O, this.N - n2, 33);
            }
        }
        if (j.L.a == this) {
            if (this.v != null) {
                a.a(graphics, 0, (int)j.L.p, this.N);
            }
            if (this.w != null) {
                a.a(graphics, 1, (int)j.L.q, this.N);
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
        if (this.v != null && (j.L.d(1024) || j.L.d(16))) {
            bl = true;
            j.L.j();
        }
        int n2 = 0;
        if (this.w != null && j.L.d(2048)) {
            n2 = 1;
        }
        if (j.L.d(1)) {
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
        } else if (j.L.d(2)) {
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
                    if (!s.e(16)) {
                        bl = s.f(16);
                        if (!bl) return;
                        a.a("\u6f14\u4e60\u573a\u529f\u80fd\u5f00\u542f\uff01", this, (j)this, 1500);
                        return;
                    }
                    j.L.a(a);
                    a.c(50 + this.c);
                    return;
                }
                case 0: {
                    j.L.a(a);
                    a.c((byte)4);
                    if (this.f[this.c].equals(j.b(10))) {
                        m.e[0] = true;
                        return;
                    }
                    m.e[0] = false;
                    return;
                }
                case 3: {
                    k k2 = new k(1, this.f[this.c], s.ap);
                    if (this.f[this.c].equals(j.b(65))) {
                        b = k2;
                    }
                    k2.b(j.b(3), j.b(4));
                    k2.a(this);
                    j.L.a(k2);
                    return;
                }
                case 1: {
                    if (this.e.equals(j.b(65))) {
                        if (s.aq[this.c] == -1) {
                            a.a(this.c, true);
                            return;
                        }
                        k.a.ao = a.a(null, j.b(67), this, this, this.N);
                        return;
                    }
                    byte[] byArray = null;
                    try {
                        byArray = m.a("jijia", this.c + 2);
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
        if (n2 == 0) return;
        if (this.d != null) {
            j.L.a(this.d);
        }
        if (k.a.C == 11 && k.a.D == 0) {
            a.n();
        }
        if (this.l == 2) {
            bl = false;
            for (n2 = 0; n2 < this.k.length; ++n2) {
                boolean bl2 = this.k[n2] == 0;
                if (bl2 == m.e[n2]) continue;
                m.e[n2] = bl2;
                bl = true;
            }
            if (bl) {
                m.a("jijia", 0, s.l());
            }
        }
        b = null;
    }

    public final void b() {
        j.L.a(this.v, this.w);
    }

    public final void a(j j2) {
        this.d = j2;
        if (j2 != null && this.w == null) {
            this.w = j.b(4);
        }
    }
}


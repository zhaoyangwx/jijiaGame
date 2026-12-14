/*
 * Decompiled with CFR 0.152.
 */
import java.util.Vector;

public final class ad {
    l a;
    byte b;
    byte c;
    byte d;
    byte e;
    public static Vector f = new Vector();

    public final void a(int n2, boolean bl) {
        if (bl) {
            if (this.a.a != null) {
                this.e = this.a.a[6];
            }
            return;
        }
        if (s.e(12)) {
            return;
        }
        this.e = (byte)(this.e - n2);
        if (this.e < 0) {
            this.e = 0;
        }
    }

    public final boolean a() {
        if (this.a.a == null) {
            return false;
        }
        return this.a.a[6] >= 0;
    }

    public static boolean a(ad ad2) {
        if (f.size() >= 20 || ad2 == null) {
            return false;
        }
        f.addElement(ad2);
        return true;
    }

    public ad() {
    }

    private ad(byte by, byte by2) {
        if (by < 0) {
            return;
        }
        this.a = l.a(by);
        if (by2 == -1) {
            by2 = this.a.g;
        }
        this.a(0, true);
        this.b = by2;
    }

    public static ad a(byte by, byte by2) {
        if (by < 0) {
            return null;
        }
        return new ad(by, by2);
    }

    public static ad a(byte by) {
        return ad.a(by, (byte)-1);
    }

    public final byte b() {
        return this.a.d;
    }

    public final int c() {
        if (!this.a.a()) {
            return 0;
        }
        return (this.a.a[0] & 0xFF) + this.a.a[8] * this.c;
    }

    public final int d() {
        if (!this.a.a()) {
            return 0;
        }
        return this.a.a[1] + 5 * this.d;
    }

    public static int b(ad ad2) {
        if (ad2 == null) {
            return 1;
        }
        int n2 = ad2.a.i / 2;
        return n2;
    }

    public final String a(boolean bl) {
        String string = "";
        if (bl) {
            string = string + "\u4ef7\u683c " + j.a("" + this.a.i, 6816541) + "  " + "\u7b49\u7ea7" + j.a("" + this.a.l, 6816541) + "\n";
        }
        if (this.a.d <= 8) {
            string = string + "\u653b " + j.a(this.c() + "x" + this.a.a[2], 6816541) + "  ";
            string = string + "\u547d " + j.a("" + this.d(), 6816541) + "  ";
            string = string + "\u5c04 " + j.a(this.a.a[4] + "-" + this.a.a[5], 6816541) + "  \n";
            string = string + "AP\u6d88\u8017 " + j.a("" + this.a.h, 6816541) + "   \u91cd " + j.a("" + this.a.a[3], 6816541) + "   \u88c5\u586b ";
            string = this.a.a[6] < 0 ? string + j.a("--", 6816541) : string + j.a("" + this.e, 6816541);
        } else if (this.a.d <= 9) {
            string = string + c.a(this.a.j);
            string = this.a.k > 0 ? string + j.a("+" + this.a.k, 6816541) : string + this.a.k;
            string = string + "\n";
            string = string + "AP\u6d88\u8017 " + j.a("" + this.a.h, 6816541) + "\u91cd " + j.a("" + this.a.a[3], 6816541);
        } else {
            string = string + "\u6570\u91cf " + j.a("" + this.b, 6816541) + "  ";
            string = string + "AP\u6d88\u8017 " + j.a("" + this.a.h, 6816541);
        }
        string = string + "\n" + this.a.f;
        return string;
    }
}


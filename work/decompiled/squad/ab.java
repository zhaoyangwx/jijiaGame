/*
 * Decompiled with CFR 0.152.
 */
import java.util.Vector;

public final class ab {
    k a;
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

    public static boolean a(ab ab2) {
        if (f.size() >= 20 || ab2 == null) {
            return false;
        }
        f.addElement(ab2);
        return true;
    }

    public ab() {
    }

    private ab(byte by, byte by2) {
        if (by < 0) {
            return;
        }
        this.a = k.a(by);
        if (by2 == -1) {
            by2 = this.a.g;
        }
        this.a(0, true);
        this.b = by2;
    }

    public static ab a(byte by, byte by2) {
        if (by < 0) {
            return null;
        }
        return new ab(by, by2);
    }

    public static ab a(byte by) {
        return ab.a(by, (byte)-1);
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

    public static int b(ab ab2) {
        if (ab2 == null) {
            return 1;
        }
        int n2 = ab2.a.i / 2;
        return n2;
    }

    public final String a(boolean bl) {
        String string = "";
        if (bl) {
            string = string + "\u4ef7\u683c " + i.a("" + this.a.i, 6816541) + "  " + "\u7b49\u7ea7" + i.a("" + this.a.l, 6816541) + "\n";
        }
        if (this.a.d <= 8) {
            string = string + "\u653b " + i.a(this.c() + "x" + this.a.a[2], 6816541) + "  ";
            string = string + "\u547d " + i.a("" + this.d(), 6816541) + "  ";
            string = string + "\u5c04 " + i.a(this.a.a[4] + "-" + this.a.a[5], 6816541) + "  \n";
            string = string + "AP\u6d88\u8017 " + i.a("" + this.a.h, 6816541) + "   \u91cd " + i.a("" + this.a.a[3], 6816541) + "   \u88c5\u586b ";
            string = this.a.a[6] < 0 ? string + i.a("--", 6816541) : string + i.a("" + this.e, 6816541);
        } else if (this.a.d <= 9) {
            string = string + c.a(this.a.j);
            string = this.a.k > 0 ? string + i.a("+" + this.a.k, 6816541) : string + this.a.k;
            string = string + "\n";
            string = string + "AP\u6d88\u8017 " + i.a("" + this.a.h, 6816541) + "\u91cd " + i.a("" + this.a.a[3], 6816541);
        } else {
            string = string + "\u6570\u91cf " + i.a("" + this.b, 6816541) + "  ";
            string = string + "AP\u6d88\u8017 " + i.a("" + this.a.h, 6816541);
        }
        string = string + "\n" + this.a.f;
        return string;
    }
}


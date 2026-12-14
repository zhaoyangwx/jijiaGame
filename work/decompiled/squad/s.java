/*
 * Decompiled with CFR 0.152.
 */
public final class s {
    g a;
    byte b;

    private s(byte by, byte by2) {
        if (by < 0) {
            return;
        }
        this.a = g.b(by);
        if (by2 == -1) {
            by2 = this.a.f;
        }
        this.b = by2;
    }

    public static s a(byte by, byte by2) {
        if (by < 0) {
            return null;
        }
        return new s(by, by2);
    }

    public static boolean a(c c2, int n2) {
        if (c2 != null) {
            for (int i2 = 0; i2 < c2.w.size(); ++i2) {
                s s2 = (s)c2.w.elementAt(i2);
                if (!s2.a.a(n2)) continue;
                return true;
            }
        }
        return false;
    }

    public static int a(c c2, ab ab2, byte by) {
        int n2 = 0;
        if (c2 != null) {
            block6: for (int i2 = 0; i2 < c2.w.size(); ++i2) {
                s s2 = (s)c2.w.elementAt(i2);
                if (s2.a.a(4) && !s2.a.a(ab2)) continue;
                switch (by) {
                    case 30: {
                        n2 += s2.a.j;
                        continue block6;
                    }
                    case 31: {
                        n2 += s2.a.k;
                        continue block6;
                    }
                    case 32: {
                        n2 += s2.a.l;
                        continue block6;
                    }
                    case 2: {
                        if (s2.a.h != 2) continue block6;
                        n2 += s2.a.i;
                    }
                }
            }
        }
        return n2;
    }
}


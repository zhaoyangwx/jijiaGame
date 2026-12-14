/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;
import java.util.Vector;

public final class p {
    public static final String[] a = new String[]{"\u5206\u914d\u5c5e\u6027\u548c\u5b66\u4e60\u6280\u80fd\u3002", "\u53ef\u8d2d\u4e70\u3001\u6539\u9020\u53ca\u5347\u7ea7\u88c5\u5907\uff0c\u8fdb\u884c\u673a\u4f53\u6d82\u88c5\u7b49\u3002", "\u53ef\u63d0\u5347\u519b\u961f\u7b49\u7ea7\uff0c\u8d5a\u53d6\u91d1\u5e01\u3002", "\u4fdd\u5b58\u3001\u8bfb\u53d6\u8fdb\u5ea6", ""};
    private static short[] e = new short[]{8, 3, 8, 37, 8, 72, 8, 106, 148, 106, 120, 65, 80, 120, 146, 42, 111, 40, 190, 70, 43, 97, 130, 90, 43, 64, 43, 39, 37, 29};
    public static p[] b = new p[15];
    private String f;
    private byte g;
    byte c;
    private byte[] h;
    public static Vector d;

    public static boolean a(byte by) {
        return by >= 50 && by < 80;
    }

    public static String b(byte by) {
        p p2 = p.c(by);
        if (p2 != null) {
            return p2.f;
        }
        return "";
    }

    public static int a(int n2, byte by) {
        n2 = e[(n2 << 1) + by];
        return n2;
    }

    public static p c(byte by) {
        try {
            return b[by & 0xFF];
        }
        catch (Exception exception) {
            return null;
        }
    }

    public static int a(int n2, int n3) {
        int n4 = 0;
        int n5 = n4 = n3;
        do {
            if ((n4 += n2) < 0) {
                n4 = 4;
                continue;
            }
            if (n4 < 5) continue;
            if (n5 < 0) {
                return -1;
            }
            n4 = 0;
        } while (n4 != n3 && (b[n4] == null || p.b[n4].c == 0));
        return n4;
    }

    public static void a() {
        for (int i2 = 0; i2 < 15; ++i2) {
            if (b[i2] == null) continue;
            p.b[i2].c = 0;
        }
    }

    public static Vector d(byte by) {
        Vector<ab> vector = new Vector<ab>();
        p p2 = p.c(by);
        if (p2 == null) {
            return vector;
        }
        if (p2.h != null) {
            for (int i2 = 0; i2 < p2.h.length; ++i2) {
                ab ab2 = ab.a(p2.h[i2]);
                if (ab2 == null) continue;
                vector.addElement(ab2);
            }
        }
        return vector;
    }

    public static p a(DataInputStream dataInputStream) {
        try {
            p p2 = new p();
            new p().g = dataInputStream.readByte();
            p2.h = k.b(dataInputStream.readByte());
            p2.f = l.a(dataInputStream);
            p.b[p2.g] = p2;
            return p2;
        }
        catch (Exception exception) {
            return null;
        }
    }
}


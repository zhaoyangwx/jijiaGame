/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;
import java.util.Vector;

public final class q {
    public static final String[] a = new String[]{"\u5206\u914d\u5c5e\u6027\u548c\u5b66\u4e60\u6280\u80fd\u3002", "\u53ef\u8d2d\u4e70\u3001\u6539\u9020\u53ca\u5347\u7ea7\u88c5\u5907\uff0c\u8fdb\u884c\u673a\u4f53\u6d82\u88c5\u7b49\u3002", "\u53ef\u63d0\u5347\u519b\u961f\u7b49\u7ea7\uff0c\u8d5a\u53d6\u91d1\u5e01\u3002", "\u4fdd\u5b58\u3001\u8bfb\u53d6\u8fdb\u5ea6", ""};
    private static short[] e = new short[]{7, 3, 7, 32, 7, 63, 7, 93, 129, 93, 102, 59, 72, 106, 128, 36, 98, 35, 168, 62, 39, 85, 113, 81, 38, 56, 38, 35, 34, 25};
    public static q[] b = new q[15];
    private String f;
    private byte g;
    byte c;
    private byte[] h;
    public static Vector d;

    public static boolean a(byte by) {
        return by >= 50 && by < 80;
    }

    public static String b(byte by) {
        q q2 = q.c(by);
        if (q2 != null) {
            return q2.f;
        }
        return "";
    }

    public static int a(int n2, byte by) {
        n2 = e[(n2 << 1) + by];
        return n2;
    }

    public static q c(byte by) {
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
        } while (n4 != n3 && (b[n4] == null || q.b[n4].c == 0));
        return n4;
    }

    public static void a() {
        for (int i2 = 0; i2 < 15; ++i2) {
            if (b[i2] == null) continue;
            q.b[i2].c = 0;
        }
    }

    public static Vector d(byte by) {
        Vector<ad> vector = new Vector<ad>();
        q q2 = q.c(by);
        if (q2 == null) {
            return vector;
        }
        if (q2.h != null) {
            for (int i2 = 0; i2 < q2.h.length; ++i2) {
                ad ad2 = ad.a(q2.h[i2]);
                if (ad2 == null) continue;
                vector.addElement(ad2);
            }
        }
        return vector;
    }

    public static q a(DataInputStream dataInputStream) {
        try {
            q q2 = new q();
            new q().g = dataInputStream.readByte();
            q2.h = l.b(dataInputStream.readByte());
            q2.f = m.a(dataInputStream);
            q.b[q2.g] = q2;
            return q2;
        }
        catch (Exception exception) {
            return null;
        }
    }
}


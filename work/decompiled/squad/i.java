/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Font
 *  javax.microedition.lcdui.Graphics
 */
import java.io.DataInputStream;
import java.io.FilterInputStream;
import java.io.InputStream;
import java.util.Vector;
import javax.microedition.lcdui.Font;
import javax.microedition.lcdui.Graphics;

public class i {
    public static l L;
    public int M = L.a();
    public int N = L.b();
    public int O = this.M >> 1;
    public int P = this.N >> 1;
    public static String[] Q;

    public void a() {
    }

    public void a(int n2) {
    }

    public void c() {
    }

    public void b() {
    }

    public void a(Graphics graphics) {
    }

    public static String[] a(String string, int n2, Font font) {
        int n3;
        if (string == null || string.equals("")) {
            String[] stringArray = new String[1];
            String[] stringArray2 = stringArray;
            stringArray[0] = "";
            return stringArray2;
        }
        Vector<String> vector = new Vector<String>();
        int n4 = 0;
        int n5 = string.length();
        String string2 = null;
        do {
            n3 = n4;
            int n6 = string.indexOf(10, n3);
            block1: do {
                int n7 = n3;
                String string3 = string2;
                n3 = i.b(string, n3);
                if (n6 > -1 && n6 < n3) {
                    n3 = n6;
                }
                if (font.stringWidth(string2 = string.substring(n4, n3)) <= n2) continue;
                if (n7 == n4) {
                    for (n4 = string2.length() - 1; n4 > 0; --n4) {
                        String string4 = string2.substring(0, n4);
                        if (font.stringWidth(string4) > n2) continue;
                        n3 = n7 + n4;
                        string2 = string4;
                        break block1;
                    }
                    break;
                }
                n3 = n7;
                string2 = string3;
                break;
            } while (n3 != n6 && n3 < n5);
            vector.addElement(string2);
        } while ((n4 = ++n3) < n5);
        Object[] objectArray = new String[vector.size()];
        vector.copyInto(objectArray);
        return objectArray;
    }

    private static final int b(String string, int n2) {
        if (i.c(string.charAt(n2))) {
            return n2 + 1;
        }
        int n3 = 0;
        while ((n3 = string.indexOf(32, n2)) == 0) {
            ++n2;
        }
        n3 = n3 == -1 ? string.length() : ++n3;
        ++n2;
        while (n2 < n3) {
            if (i.c(string.charAt(n2))) {
                return n2;
            }
            ++n2;
        }
        return n3;
    }

    private static final boolean c(int n2) {
        return n2 >= 11904 && n2 < 44032 || n2 >= 63744 && n2 < 64256 || n2 >= 65280 && n2 < 65504;
    }

    public static void a(String object) {
        object = "".getClass().getResourceAsStream((String)object);
        object = new DataInputStream((InputStream)object);
        Q = new String[((DataInputStream)object).readInt()];
        int n2 = Q.length;
        for (int i2 = 0; i2 < n2; ++i2) {
            String string;
            i.Q[i2] = string = ((DataInputStream)object).readUTF();
        }
        ((FilterInputStream)object).close();
    }

    public static String b(int n2) {
        int n3 = n2;
        n2 = 0;
        n2 = n3;
        if (n3 < Q.length) {
            String string = Q[n2];
            if (n2 == 53) {
                string = i.a(string, "\u88c5\u7532\u524d\u7ebf", "\u88c5\u7532\u7279\u6218\u961f(\u62c9\u9614\u6b63\u7248)", false);
            }
            return string;
        }
        return "?: " + n2;
    }

    public static String a(int n2, String[] stringArray) {
        String string = new String(i.b(n2));
        for (int i2 = 0; i2 < stringArray.length; ++i2) {
            string = i.a(string, "%U", stringArray[i2], false);
        }
        return string;
    }

    public static String a(int n2, String string) {
        return i.a(i.b(n2), "%U", string, false);
    }

    private static String a(String string, String string2, String string3, boolean n2) {
        n2 = string.indexOf(string2);
        if (n2 != -1) {
            string = string.substring(0, n2) + string3 + string.substring(n2 + string2.length());
        }
        return string;
    }

    public static String a(String string, int n2) {
        String string2 = null;
        string2 = "/c" + n2 + "/i" + string + "/c";
        return string2;
    }

    public static int a(String string, String string2) {
        int n2 = 0;
        int n3 = 0;
        int n4 = string2.length();
        while ((n3 = string.indexOf(string2, n3)) != -1) {
            n3 += n4;
            ++n2;
        }
        return n2;
    }
}


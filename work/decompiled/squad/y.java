/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;

public final class y {
    public static y[] a = new y[200];
    private static String[] g;
    public byte b;
    public byte c;
    public byte d;
    public String e = "";
    public String f = "";

    public static y a(byte by) {
        try {
            return a[by & 0xFF];
        }
        catch (Exception exception) {
            return null;
        }
    }

    public static void a(DataInputStream dataInputStream) {
        try {
            int n2 = dataInputStream.readByte();
            g = new String[n2];
            for (int i2 = 0; i2 < n2; ++i2) {
                y.g[i2] = dataInputStream.readUTF();
            }
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static y b(DataInputStream dataInputStream) {
        try {
            y y2 = new y();
            new y().c = dataInputStream.readByte();
            byte by = dataInputStream.readByte();
            byte by2 = dataInputStream.readByte();
            y2.e = g[by];
            y2.f = g[by2];
            y2.d = dataInputStream.readByte();
            y2.b = dataInputStream.readByte();
            y.a[y2.c] = y2;
            return y2;
        }
        catch (Exception exception) {
            return null;
        }
    }
}


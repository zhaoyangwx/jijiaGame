/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;

public final class t {
    public byte a;
    public byte b;
    public String c = "";
    public byte[] d;
    private short e;
    private static t[] f = new t[100];

    public final boolean a(int n2) {
        return (this.e & 1 << n2) != 0;
    }

    public static t a(byte by) {
        t t2 = f[by];
        return t2;
    }

    public static t a(DataInputStream dataInputStream) {
        try {
            t t2 = new t();
            new t().a = dataInputStream.readByte();
            dataInputStream.readByte();
            t2.e = dataInputStream.readShort();
            t2.b = dataInputStream.readByte();
            t2.d = new byte[dataInputStream.readByte()];
            dataInputStream.read(t2.d);
            t2.c = l.a(dataInputStream);
            t.f[t2.a] = t2;
            return t2;
        }
        catch (Exception exception) {
            return null;
        }
    }
}


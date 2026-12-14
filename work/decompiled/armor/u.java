/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;

public final class u {
    public byte a;
    public byte b;
    public String c = "";
    public byte[] d;
    private short e;
    private static u[] f = new u[100];

    public final boolean a(int n2) {
        return (this.e & 1 << n2) != 0;
    }

    public static u a(byte by) {
        u u2 = f[by];
        return u2;
    }

    public static u a(DataInputStream dataInputStream) {
        try {
            u u2 = new u();
            new u().a = dataInputStream.readByte();
            dataInputStream.readByte();
            u2.e = dataInputStream.readShort();
            u2.b = dataInputStream.readByte();
            u2.d = new byte[dataInputStream.readByte()];
            dataInputStream.read(u2.d);
            u2.c = m.a(dataInputStream);
            u.f[u2.a] = u2;
            return u2;
        }
        catch (Exception exception) {
            return null;
        }
    }
}


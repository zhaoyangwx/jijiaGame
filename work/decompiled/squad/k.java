/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;
import java.util.Hashtable;

public final class k {
    public byte[] a;
    public byte[] b;
    private static k[] m = new k[120];
    public byte c;
    public byte d;
    public String e = "";
    public String f = "";
    public byte g;
    public byte h;
    public short i;
    public byte j;
    public byte k;
    public byte l;
    private byte n;
    private static Hashtable o = new Hashtable();

    public static k a(byte by) {
        k k2 = m[by];
        return k2;
    }

    public final boolean a(int n2) {
        return (this.n & 1 << n2) != 0;
    }

    public final boolean a() {
        return this.a != null;
    }

    public static k a(DataInputStream dataInputStream) {
        try {
            k k2 = new k();
            new k().c = dataInputStream.readByte();
            k2.d = dataInputStream.readByte();
            k2.e = l.a(dataInputStream);
            k2.f = l.a(dataInputStream);
            k2.g = dataInputStream.readByte();
            k2.h = dataInputStream.readByte();
            k2.l = dataInputStream.readByte();
            k2.i = dataInputStream.readShort();
            k2.j = dataInputStream.readByte();
            k2.k = dataInputStream.readByte();
            if (dataInputStream.readByte() == 0) {
                k2.a = new byte[12];
                dataInputStream.read(k2.a);
            } else {
                k2.b = new byte[6];
                dataInputStream.read(k2.b);
            }
            k2.n = dataInputStream.readByte();
            k.m[k2.c] = k2;
            return k2;
        }
        catch (Exception exception) {
            return null;
        }
    }

    public static byte[] b(byte by) {
        byte[] byArray = (byte[])o.get(new Byte(by));
        return byArray;
    }

    public static void b(DataInputStream dataInputStream) {
        try {
            byte by = dataInputStream.readByte();
            byte[] byArray = new byte[dataInputStream.readByte()];
            dataInputStream.read(byArray);
            o.put(new Byte(by), byArray);
            return;
        }
        catch (Exception exception) {
            return;
        }
    }
}


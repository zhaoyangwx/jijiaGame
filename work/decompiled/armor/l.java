/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;
import java.util.Hashtable;

public final class l {
    public byte[] a;
    public byte[] b;
    private static l[] m = new l[120];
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

    public static l a(byte by) {
        l l2 = m[by];
        return l2;
    }

    public final boolean a(int n2) {
        return (this.n & 1 << n2) != 0;
    }

    public final boolean a() {
        return this.a != null;
    }

    public static l a(DataInputStream dataInputStream) {
        try {
            l l2 = new l();
            new l().c = dataInputStream.readByte();
            l2.d = dataInputStream.readByte();
            l2.e = m.a(dataInputStream);
            l2.f = m.a(dataInputStream);
            l2.g = dataInputStream.readByte();
            l2.h = dataInputStream.readByte();
            l2.l = dataInputStream.readByte();
            l2.i = dataInputStream.readShort();
            l2.j = dataInputStream.readByte();
            l2.k = dataInputStream.readByte();
            if (dataInputStream.readByte() == 0) {
                l2.a = new byte[12];
                dataInputStream.read(l2.a);
            } else {
                l2.b = new byte[6];
                dataInputStream.read(l2.b);
            }
            l2.n = dataInputStream.readByte();
            l.m[l2.c] = l2;
            return l2;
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


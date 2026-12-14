/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;

public final class g {
    public static r a;
    public byte b;
    private byte q;
    public String c = "";
    public String d = "";
    public byte e;
    public byte f;
    public byte g;
    public byte h;
    public byte i;
    public byte j;
    public byte k;
    public byte l;
    public byte m;
    public byte n;
    public byte o;
    public byte p;
    private byte[] r;
    private int s;
    private static g[] t;

    public final boolean a(ab ab2) {
        if (ab2 == null) {
            return false;
        }
        if (this.r == null) {
            return false;
        }
        for (int i2 = 0; i2 < this.r.length; ++i2) {
            if (this.r[i2] != ab2.a.d) continue;
            return true;
        }
        return false;
    }

    public final boolean a(int n2) {
        return (this.s & 1 << n2) != 0;
    }

    public final v a() {
        if (g.a.f == null) {
            return null;
        }
        if (this.q < 0 || this.q >= g.a.f.b.length) {
            return null;
        }
        return g.a.f.b[this.q];
    }

    public static g b(int n2) {
        g g2 = t[n2];
        return g2;
    }

    public static g a(DataInputStream dataInputStream) {
        try {
            g g2 = new g();
            new g().b = dataInputStream.readByte();
            g2.q = dataInputStream.readByte();
            g2.c = l.a(dataInputStream);
            g2.d = l.a(dataInputStream);
            g2.e = dataInputStream.readByte();
            g2.g = dataInputStream.readByte();
            g2.f = dataInputStream.readByte();
            g2.h = dataInputStream.readByte();
            g2.i = dataInputStream.readByte();
            g2.j = dataInputStream.readByte();
            g2.k = dataInputStream.readByte();
            g2.l = dataInputStream.readByte();
            g2.m = dataInputStream.readByte();
            g2.n = dataInputStream.readByte();
            g2.p = dataInputStream.readByte();
            g2.o = dataInputStream.readByte();
            g2.s = dataInputStream.readInt();
            g2.r = new byte[dataInputStream.readByte()];
            dataInputStream.read(g2.r);
            g.t[g2.b] = g2;
            return g2;
        }
        catch (Exception exception) {
            return null;
        }
    }

    public final String b() {
        String string = "";
        string = string + "AP\u6d88\u8017 " + i.a("" + this.e, 6816541);
        string = string + "\n" + this.d;
        return string;
    }

    static {
        t = new g[80];
    }
}


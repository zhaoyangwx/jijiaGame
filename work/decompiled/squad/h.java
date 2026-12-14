/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;

public final class h {
    public q[] a;
    public short b;
    public boolean c = true;
    public short d = (short)-1;
    public aa e;
    public boolean f = false;

    public final void a() {
        this.f = true;
        aa.b = true;
    }

    public final void b() {
        this.f = false;
        if (!aa.b) {
            return;
        }
        aa.a();
    }

    public final void a(byte by) {
        if (by == -1 || this.a[this.b].c == by) {
            this.a[this.b].c();
        }
    }

    public final boolean c() {
        return this.b < this.d;
    }

    public final boolean d() {
        return this.b == this.a.length - 1;
    }

    public final void a(short s2) {
        this.b = s2;
        if (this.b >= this.d) {
            this.d = (short)-1;
        }
    }

    public static h a(DataInputStream dataInputStream, aa aa2) {
        try {
            h h2 = new h();
            new h().e = aa2;
            h2.a = new q[dataInputStream.readShort()];
            for (int i2 = 0; i2 < h2.a.length; ++i2) {
                h2.a[i2] = q.a(dataInputStream, h2);
            }
            return h2;
        }
        catch (Exception exception) {
            return null;
        }
    }
}


/*
 * Decompiled with CFR 0.152.
 */
import java.io.DataInputStream;

public final class i {
    public r[] a;
    public short b;
    public boolean c = true;
    public short d = (short)-1;
    public ab e;
    public boolean f = false;

    public final void a() {
        this.f = true;
        ab.b = true;
    }

    public final void b() {
        this.f = false;
        if (!ab.b) {
            return;
        }
        ab.a();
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

    public static i a(DataInputStream dataInputStream, ab ab2) {
        try {
            i i2 = new i();
            new i().e = ab2;
            i2.a = new r[dataInputStream.readShort()];
            for (int i3 = 0; i3 < i2.a.length; ++i3) {
                i2.a[i3] = r.a(dataInputStream, i2);
            }
            return i2;
        }
        catch (Exception exception) {
            return null;
        }
    }
}


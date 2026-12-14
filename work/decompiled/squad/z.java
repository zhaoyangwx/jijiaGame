/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 *  javax.microedition.lcdui.Image
 */
import java.io.DataInputStream;
import java.io.FilterInputStream;
import java.util.Enumeration;
import java.util.Hashtable;
import javax.microedition.lcdui.Graphics;
import javax.microedition.lcdui.Image;

public final class z
extends o {
    private byte A;
    public byte w;
    private byte[][] B;
    public byte x = (byte)-1;
    public byte y;
    c z;
    private byte C = 0;
    private static Hashtable D = new Hashtable();
    private static Hashtable E = new Hashtable();

    public z(String object, byte by) {
        super(0, 0);
        this.a();
        this.C = by;
        String string = object;
        object = this;
        Object object2 = (byte[][])D.get(string);
        if (object2 != null) {
            ((z)object).B = object2;
            ((o)object).e = (byte[][])E.get(string);
        } else {
            try {
                int n2;
                int n3;
                DataInputStream dataInputStream = new DataInputStream(l.c(string + ".spr"));
                object2 = dataInputStream;
                int n4 = dataInputStream.readByte() & 0xFF;
                ((z)object).B = new byte[n4][];
                for (n3 = 0; n3 < n4; ++n3) {
                    n2 = ((DataInputStream)object2).readByte();
                    ((z)object).B[n3] = new byte[0 + (n2 << 2)];
                    ((DataInputStream)object2).read(((z)object).B[n3]);
                }
                D.put(string, ((z)object).B);
                n3 = ((DataInputStream)object2).readByte();
                ((o)object).e = new byte[n3][];
                for (n2 = 0; n2 < n3; ++n2) {
                    n4 = ((DataInputStream)object2).readByte();
                    byte[] byArray = new byte[2 + n4 * 2];
                    byte[] byArray2 = byArray;
                    byArray[0] = ((DataInputStream)object2).readByte();
                    byArray2[1] = ((DataInputStream)object2).readByte();
                    for (int i2 = 2; i2 < byArray2.length; ++i2) {
                        byArray2[i2] = ((DataInputStream)object2).readByte();
                    }
                    ((o)object).e[n2] = byArray2;
                }
                E.put(string, ((o)object).e);
                ((FilterInputStream)object2).close();
            }
            catch (Exception exception) {}
        }
        this.o = 1;
    }

    public z(String object) {
        super(0, 0);
        this.a();
        Object object2 = object;
        object = this;
        try {
            int n2;
            int n3;
            object2 = new DataInputStream(l.c((String)object2 + ".spr"));
            int n4 = ((DataInputStream)object2).readByte() & 0xFF;
            ((z)object).B = new byte[n4][];
            for (n3 = 0; n3 < n4; ++n3) {
                n2 = ((DataInputStream)object2).readByte();
                ((z)object).B[n3] = new byte[0 + n2 * 6];
                ((DataInputStream)object2).read(((z)object).B[n3]);
            }
            n3 = ((DataInputStream)object2).readByte();
            ((o)object).e = new byte[n3][];
            for (n2 = 0; n2 < n3; ++n2) {
                n4 = ((DataInputStream)object2).readByte();
                byte[] byArray = new byte[2 + n4 * 2];
                byte[] byArray2 = byArray;
                byArray[0] = ((DataInputStream)object2).readByte();
                byArray2[1] = ((DataInputStream)object2).readByte();
                for (int i2 = 2; i2 < byArray2.length; ++i2) {
                    byArray2[i2] = ((DataInputStream)object2).readByte();
                }
                ((o)object).e[n2] = byArray2;
            }
            ((FilterInputStream)object2).close();
        }
        catch (Exception exception) {}
        this.o = 1;
    }

    public final void b(int n2) {
        if (n2 < 0) {
            return;
        }
        this.f = this.g;
        this.g = n2;
        int n3 = n2;
        n2 = 0;
        int n4 = n3;
        z z2 = this;
        if (z2.e != null && n4 < z2.e.length) {
            byte[] byArray = z2.e[n4];
            z2.a(byArray);
        }
        this.d = 2;
        this.w = 0;
    }

    public final void a(c c2, ab ab2, byte by, boolean bl) {
        byte by2 = this.a(ab2, by);
        if (by2 < 0) {
            return;
        }
        this.b(by2);
    }

    public static z a(int n2, int n3, byte by) {
        z z2 = new z(String.valueOf(99), 0);
        by = z2.c(by);
        z2.b(by);
        z2.m = 1;
        z2.a(n2 + 12, n3 + 24);
        z2.s = true;
        return z2;
    }

    /*
     * Exception decompiling
     */
    private byte a(ab var1_1, byte var2_3) {
        /*
         * This method has failed to decompile.  When submitting a bug report, please provide this stack trace, and (if you hold appropriate legal rights) the relevant class file.
         * 
         * org.benf.cfr.reader.util.ConfusedCFRException: Tried to end blocks [1[SWITCH], 7[CASE]], but top level block is 0[TRYBLOCK]
         *     at org.benf.cfr.reader.bytecode.analysis.opgraph.Op04StructuredStatement.processEndingBlocks(Op04StructuredStatement.java:435)
         *     at org.benf.cfr.reader.bytecode.analysis.opgraph.Op04StructuredStatement.buildNestedBlocks(Op04StructuredStatement.java:484)
         *     at org.benf.cfr.reader.bytecode.analysis.opgraph.Op03SimpleStatement.createInitialStructuredBlock(Op03SimpleStatement.java:736)
         *     at org.benf.cfr.reader.bytecode.CodeAnalyser.getAnalysisInner(CodeAnalyser.java:850)
         *     at org.benf.cfr.reader.bytecode.CodeAnalyser.getAnalysisOrWrapFail(CodeAnalyser.java:278)
         *     at org.benf.cfr.reader.bytecode.CodeAnalyser.getAnalysis(CodeAnalyser.java:201)
         *     at org.benf.cfr.reader.entities.attributes.AttributeCode.analyse(AttributeCode.java:94)
         *     at org.benf.cfr.reader.entities.Method.analyse(Method.java:531)
         *     at org.benf.cfr.reader.entities.ClassFile.analyseMid(ClassFile.java:1055)
         *     at org.benf.cfr.reader.entities.ClassFile.analyseTop(ClassFile.java:942)
         *     at org.benf.cfr.reader.Driver.doJarVersionTypes(Driver.java:257)
         *     at org.benf.cfr.reader.Driver.doJar(Driver.java:139)
         *     at org.benf.cfr.reader.CfrDriverImpl.analyse(CfrDriverImpl.java:76)
         *     at org.benf.cfr.reader.Main.main(Main.java:54)
         */
        throw new IllegalStateException("Decompilation failed");
    }

    public final byte c(int n2) {
        int n3 = this.e.length;
        for (int i2 = 0; i2 < n3; ++i2) {
            byte[] byArray = this.e[i2];
            if (byArray[0] != n2) continue;
            return (byte)i2;
        }
        return -1;
    }

    public final void b() {
        this.A = this.c[this.d++];
        this.w = this.c[this.d++];
        if (this.d >= this.c.length) {
            this.d = 2;
        }
    }

    public final int d() {
        return (this.d - 2) / 2;
    }

    public final byte e() {
        return this.c[1];
    }

    public final void c() {
        if (!this.r) {
            return;
        }
        ++this.n;
        if (this.t >= 0) {
            this.t = (byte)(this.t - 1);
        }
        this.a(this.h + this.p, this.i + this.q);
        this.l = (short)(this.l + this.k);
        if (this.m != 0 && this.n >= this.o + this.w - 1) {
            this.b();
            if (this.a == 0 && this.d == 2 && this.m > 0) {
                --this.m;
                if (this.m <= 0) {
                    if (this.x == 8) {
                        this.b(this.f);
                        this.m = -1;
                    } else if (this.x == 2) {
                        this.b(this.f);
                        this.m = -1;
                        x.a(this.z);
                    }
                    this.x = (byte)-1;
                    if (this.s) {
                        this.r = false;
                    }
                }
            }
            this.n = 0;
        }
    }

    public final void a(Graphics graphics, int n2, int n3) {
        if (!this.j || !this.r) {
            return;
        }
        n2 = this.h + n2;
        n3 = this.i + n3;
        if (this.t > 0) {
            int n4 = (this.t & 1) == 0 ? -2 : 2;
            n2 += n4;
            l.d();
            n3 += 0;
        }
        byte[] byArray = this.B[this.A];
        int n5 = byArray.length;
        int n6 = 0;
        block3: while (n6 < n5) {
            int n7 = byArray[n6++];
            int n8 = byArray[n6++];
            int n9 = byArray[n6++];
            byte by = byArray[n6++];
            n7 = (n7 & 0xFF) << 8 | n8 & 0xFF;
            n7 *= 5;
            n8 = z.a(n.c[n7++]);
            int n10 = z.a(n.c[n7++]);
            byte by2 = n.c[n7++];
            byte by3 = n.c[n7++];
            n7 = n.c[n7];
            boolean bl = false;
            if (this.y == 1 && n.b(n7)) {
                bl = true;
            }
            Image image = null;
            if (this.C > 0) {
                n7 += this.C * 400;
            }
            switch (this.y) {
                case 1: {
                    n9 = -n9 - by2;
                    if (bl) {
                        n7 += 200;
                    }
                    if ((image = n.b[n7]) == null) continue block3;
                    if (!bl) break;
                    n8 = image.getWidth() - n8 - by2;
                    break;
                }
                default: {
                    image = n.b[n7];
                    if (image == null) continue block3;
                }
            }
            n7 = n2 + n9;
            n9 = n3 + by;
            graphics.setClip(n7, n9, (int)by2, (int)by3);
            graphics.drawImage(image, n7 - n8, n9 - n10, 0);
        }
    }

    public final void b(Graphics graphics, int n2, int n3) {
        if (!((o)object).j || !((o)object).r) {
            return;
        }
        n2 = ((o)object).h + n2;
        n3 = ((o)object).i + 80;
        byte[] byArray = ((z)object).B[((z)object).A];
        Object object = byArray;
        int n4 = byArray.length;
        for (int i2 = 0; i2 < n4; i2 += 2) {
            Object object2 = object[i2++];
            Object object3 = object[i2++];
            int n5 = l.b((byte[])object, i2);
            int n6 = l.b((byte[])object, i2 += 2);
            int n7 = (object2 & 0xFF) << 8 | object3 & 0xFF;
            object2 = n7;
            object2 = n7 * 5;
            object3 = z.a(n.c[object2++]);
            int n8 = z.a(n.c[object2++]);
            int n9 = z.a(n.c[object2++]);
            int n10 = z.a(n.c[object2++]);
            object2 = n.c[object2];
            Image image = null;
            image = n.b[object2];
            if (image == null) continue;
            object2 = graphics.getClipX();
            int n11 = graphics.getClipY();
            int n12 = graphics.getClipWidth();
            int n13 = graphics.getClipHeight();
            n5 = n2 + n5;
            n6 = n3 + n6;
            graphics.clipRect(n5, n6, n9, n10);
            graphics.drawImage(image, n5 - object3, n6 - n8, 0);
            graphics.setClip((int)object2, n11, n12, n13);
        }
    }

    public static void f() {
        Enumeration enumeration = D.keys();
        while (enumeration.hasMoreElements()) {
            String string = (String)enumeration.nextElement();
            int n2 = Integer.parseInt(string);
            if (n2 < 200) continue;
            D.remove(string);
            E.remove(string);
        }
    }

    private static int a(byte by) {
        if (by < 0) {
            return by + 256;
        }
        return by;
    }

    public static boolean a(int n2, int n3, int n4, int n5, int n6, int n7, int n8, int n9) {
        if (n2 + n4 < 0) {
            return false;
        }
        if (n2 > n8 + 0) {
            return false;
        }
        if (n3 + n5 < 0) {
            return false;
        }
        return n3 <= n9 + 0;
    }
}


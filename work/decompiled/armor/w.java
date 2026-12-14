/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 *  javax.microedition.lcdui.Image
 */
import javax.microedition.lcdui.Graphics;
import javax.microedition.lcdui.Image;

public final class w {
    private Image c;
    private boolean d = false;
    private int e;
    private int f;
    public int a;
    public int b;
    private int g;
    private int h;
    private int i;

    public w(w w2, int n2, int n3, int n4, int n5) {
        this.c = w2.c;
        this.a = n4;
        this.b = n5;
        this.e = n2 * n4 + w2.e;
        this.f = n3 * n5 + w2.f;
        this.d = true;
    }

    public w(w w2, int n2) {
        this.c = w2.c;
        this.a = w2.a;
        this.b = w2.b;
        this.g = w2.g;
        this.h = w2.h;
        this.e = w2.e;
        this.f = w2.f;
        this.d = w2.d;
        this.i = 0;
        if ((n2 & 1) != 0) {
            this.i = 2;
            return;
        }
        if ((n2 & 2) != 0) {
            this.i = 1;
            return;
        }
        if ((n2 & 4) != 0) {
            this.i = 6;
            return;
        }
        if ((n2 & 8) != 0) {
            this.i = 3;
            return;
        }
        if ((n2 & 0x10) != 0) {
            this.i = 5;
        }
    }

    private w(String string) {
        if (this.c == null) {
            this.c = w.b(string);
        }
        this.a = this.c.getWidth();
        this.b = this.c.getHeight();
    }

    private w(String string, int n2, byte[] byArray) {
        if (this.c == null) {
            this.c = n2 != -2 ? w.b(string, n2) : (byArray != null ? Image.createImage((byte[])byArray, (int)0, (int)byArray.length) : w.b(string));
        }
        this.a = this.c.getWidth();
        this.b = this.c.getHeight();
    }

    public static w a(String string, int n2) {
        return w.a(string, n2, null);
    }

    public static w a(String string, int n2, byte[] byArray) {
        try {
            return new w(string, n2, byArray);
        }
        catch (Exception exception) {
            return null;
        }
    }

    public static w a(String string) {
        try {
            return new w(string);
        }
        catch (Exception exception) {
            return null;
        }
    }

    public final void a(int n2, int n3, int n4) {
        if (this.d) {
            return;
        }
        int n5 = n2 & 0xD;
        n2 &= 0x20;
        if (this.i == 2) {
            if ((n5 & 4) != 0) {
                n5 = 8;
            } else if ((n5 & 8) != 0) {
                n5 = 4;
            }
        } else if (this.i == 1) {
            if ((n2 & 0x10) != 0) {
                n2 = 32;
            } else if ((n2 & 0x20) != 0) {
                n2 = 16;
            }
        }
        n2 = n5 | n2;
        if ((n2 & 8) != 0) {
            this.g = n3 - this.g - this.a;
        } else if ((n2 & 1) != 0) {
            this.g = n3 - this.a >> 1;
        }
        if ((n2 & 0x20) != 0) {
            this.h = n4 - this.b;
            return;
        }
        if ((n2 & 2) != 0) {
            this.h = n4 - this.b >> 1;
        }
    }

    public final void a(int n2, int n3) {
        this.g += n2;
        this.h += n3;
    }

    public final void a(Graphics graphics, int n2, int n3) {
        this.a(graphics, n2, n3, 20);
    }

    public final void a(Graphics graphics, int n2, int n3, int n4) {
        if (this.c == null) {
            return;
        }
        if (this.d || this.i != 0) {
            graphics.drawRegion(this.c, this.e, this.f, this.a, this.b, this.i, n2 + this.g, n3 + this.h, n4);
            return;
        }
        graphics.drawImage(this.c, n2 + this.g, n3 + this.h, n4);
    }

    public static void a(byte[] byArray) {
        w.a(byArray, -2, true);
    }

    private static void a(byte[] byArray, int n2, boolean bl) {
        try {
            int n3;
            int n4 = 0;
            int n5 = -1;
            for (n3 = 0; n3 < byArray.length - 3; ++n3) {
                if (byArray[n3] != 80 || byArray[n3 + 1] != 76 || byArray[n3 + 2] != 84 || byArray[n3 + 3] != 69) continue;
                n4 = n3;
                break;
            }
            for (n3 = 0; n3 < 4; ++n3) {
                n5 = w.a(byArray[n4 + n3], n5);
            }
            int n6 = (byArray[n4 - 4] & 0xFF) << 24 | (byArray[n4 - 3] & 0xFF) << 16 | byArray[n4 - 2] & 0xFF00 | byArray[n4 - 1] & 0xFF;
            for (int i2 = 0; i2 < n6; i2 += 3) {
                if (!bl) {
                    n3 = byArray[n4 + 4 + i2] & 0xFF;
                    int n7 = byArray[n4 + 4 + i2 + 1] & 0xFF;
                    int n8 = byArray[n4 + 4 + i2 + 2] & 0xFF;
                    if (n2 == -1) {
                        n3 = n8 = (n3 + n7 + n8) / 3;
                        n7 = n8;
                        byArray[n4 + 4 + i2] = (byte)n3;
                        byArray[n4 + 4 + i2 + 1] = (byte)n7;
                        byArray[n4 + 4 + i2 + 2] = (byte)n8;
                    }
                }
                n5 = w.a(byArray[n4 + 4 + i2], n5);
                n5 = w.a(byArray[n4 + 4 + i2 + 1], n5);
                n5 = w.a(byArray[n4 + 4 + i2 + 2], n5);
            }
            byArray[n4 + 4 + n6] = (n5 ^= 0xFFFFFFFF) >> 24;
            byArray[n4 + 4 + n6 + 1] = (byte)(n5 >> 16);
            byArray[n4 + 4 + n6 + 2] = (byte)(n5 >> 8);
            byArray[n4 + 4 + n6 + 3] = (byte)n5;
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    private static int a(byte by, int n2) {
        by = (byte)(by & 0xFF);
        n2 ^= by;
        for (by = 0; by < 8; by = (byte)(by + 1)) {
            if ((n2 & 1) != 0) {
                n2 = n2 >>> 1 ^ 0xEDB88320;
                continue;
            }
            n2 >>>= 1;
        }
        return n2;
    }

    private static Image b(String string) {
        Object object = null;
        try {
            object = m.b(string + ".png");
            object = object == null ? (Object)Image.createImage((String)("/" + string + ".png")) : (Object)Image.createImage((byte[])object, (int)0, (int)((byte[])object).length);
        }
        catch (Exception exception) {
            return null;
        }
        return object;
    }

    private static Image b(String object, int n2) {
        Object object2 = null;
        try {
            object2 = m.b((String)object + ".png");
            if (object2 == null) {
                object2 = m.f((String)object);
            }
            object = new byte[((byte[])object2).length];
            System.arraycopy(object2, 0, object, 0, ((byte[])object2).length);
            w.a((byte[])object, n2, false);
            object2 = object;
        }
        catch (Exception exception) {
            return null;
        }
        return Image.createImage((byte[])object2, (int)0, (int)((byte[])object2).length);
    }

    static {
        short[][][] sArrayArray = new short[][][]{new short[][]{{200, 168, 112}, {216, 184, 128}, {232, 200, 144}, {240, 216, 168}, {120, 88, 64}, {128, 104, 72}, {152, 128, 80}, {176, 152, 96}, {200, 184, 120}, {232, 224, 160}}, new short[][]{{64, 136, 16}, {80, 152, 24}, {96, 168, 32}, {128, 184, 40}, {80, 64, 88}, {96, 72, 80}, {112, 80, 64}, {144, 112, 48}, {168, 128, 56}, {192, 152, 64}}, new short[][]{{96, 64, 104}, {104, 80, 96}, {120, 88, 80}, {136, 104, 64}, {64, 56, 80}, {80, 72, 80}, {104, 96, 88}, {120, 128, 96}, {152, 160, 112}, {184, 192, 144}}};
        byte[][] byArrayArray = new byte[][]{{0, 1}, {0, 2}};
    }
}


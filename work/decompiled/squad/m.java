/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class m
extends i {
    public static r a;
    private int b = 30;
    private int c = 0;
    private String d;

    public final void b() {
        i.L.a(null, null);
    }

    public m(int n2, String string) {
        this.d = string;
    }

    public final void a(Graphics graphics) {
        graphics.setFont(l.f);
        int n2 = l.f.stringWidth(this.d) + 30;
        int n3 = l.j + 4;
        if (this.d.equals(i.b(50))) {
            n3 += l.j;
        }
        int n4 = m.a.M - n2 >> 1;
        int n5 = m.a.B - n3 >> 1;
        int n6 = 0x395959;
        int n7 = 0x395959;
        if (this.d.equals(i.b(50))) {
            n6 = 4875564;
            n7 = 8233812;
        } else if (this.d.equals(i.b(51))) {
            n6 = 15433510;
            n7 = 13520642;
        }
        a.a(graphics, n4, n5, n2, n3, 15, n6, n7, 0, 5, false);
        graphics.setClip(0, 0, this.M, this.N);
        graphics.setColor(0);
        graphics.drawRect(n4, n5, n2 - 1, n3 - 1);
        m.a.b.a(graphics, 0, n4, n5 + 1 - m.a.b.g, 20);
        m.a.b.a(graphics, 3, n4 + n2 - m.a.b.f, n5 + n3 - 1, 20);
        graphics.setColor(0xFFFFFF);
        n2 = n5 + 2 + (l.j - l.i >> 1);
        graphics.drawString(this.d, this.O, n2, 17);
        if (this.d.equals(i.b(50))) {
            graphics.drawString(i.a(43, String.valueOf(m.a.G)), this.O, n2 + l.j, 17);
        }
    }

    public final void c() {
        ++this.c;
        if (this.c >= this.b) {
            i.L.a(a);
        }
    }
}


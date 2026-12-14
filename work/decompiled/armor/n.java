/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Graphics
 */
import javax.microedition.lcdui.Graphics;

public final class n
extends j {
    public static s a;
    private int b = 30;
    private int c = 0;
    private String d;

    public final void b() {
        j.L.a(null, null);
    }

    public n(int n2, String string) {
        this.d = string;
    }

    public final void a(Graphics graphics) {
        graphics.setFont(m.f);
        int n2 = m.f.stringWidth(this.d) + 30;
        int n3 = m.j + 4;
        if (this.d.equals(j.b(50))) {
            n3 += m.j;
        }
        int n4 = n.a.M - n2 >> 1;
        int n5 = n.a.B - n3 >> 1;
        int n6 = 0x395959;
        int n7 = 0x395959;
        if (this.d.equals(j.b(50))) {
            n6 = 4875564;
            n7 = 8233812;
        } else if (this.d.equals(j.b(51))) {
            n6 = 15433510;
            n7 = 13520642;
        }
        a.a(graphics, n4, n5, n2, n3, 15, n6, n7, 0, 5, false);
        graphics.setClip(0, 0, this.M, this.N);
        graphics.setColor(0);
        graphics.drawRect(n4, n5, n2 - 1, n3 - 1);
        n.a.b.a(graphics, 0, n4, n5 + 1 - n.a.b.g, 20);
        n.a.b.a(graphics, 3, n4 + n2 - n.a.b.f, n5 + n3 - 1, 20);
        graphics.setColor(0xFFFFFF);
        n2 = n5 + 2 + (m.j - m.i >> 1);
        graphics.drawString(this.d, this.O, n2, 17);
        if (this.d.equals(j.b(50))) {
            graphics.drawString(j.a(43, String.valueOf(n.a.H)), this.O, n2 + m.j, 17);
        }
    }

    public final void c() {
        ++this.c;
        if (this.c >= this.b) {
            j.L.a(a);
        }
    }
}


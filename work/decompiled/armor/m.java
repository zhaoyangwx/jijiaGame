/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  com.nokia.mid.ui.FullCanvas
 *  javax.microedition.lcdui.Command
 *  javax.microedition.lcdui.CommandListener
 *  javax.microedition.lcdui.Display
 *  javax.microedition.lcdui.Displayable
 *  javax.microedition.lcdui.Font
 *  javax.microedition.lcdui.Form
 *  javax.microedition.lcdui.Graphics
 *  javax.microedition.midlet.MIDlet
 *  javax.microedition.rms.RecordStore
 */
import com.nokia.mid.ui.FullCanvas;
import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.DataInputStream;
import java.io.FilterInputStream;
import java.io.InputStream;
import java.util.Random;
import java.util.Vector;
import javax.microedition.lcdui.Command;
import javax.microedition.lcdui.CommandListener;
import javax.microedition.lcdui.Display;
import javax.microedition.lcdui.Displayable;
import javax.microedition.lcdui.Font;
import javax.microedition.lcdui.Form;
import javax.microedition.lcdui.Graphics;
import javax.microedition.midlet.MIDlet;
import javax.microedition.rms.RecordStore;

public final class m
extends FullCanvas
implements Runnable,
CommandListener {
    private static Display r;
    public j a;
    public static int b;
    public static int c;
    public static String[] d;
    public static boolean[] e;
    public static final Font f;
    public static final Font g;
    private static int s;
    public static final int h;
    public static final int i;
    public static final int j;
    private boolean t;
    public static boolean k;
    public static boolean l;
    private static Vector u;
    private static short v;
    public static byte m;
    private static String w;
    private static byte x;
    private static Random y;
    private static p[] z;
    private static byte[][] A;
    private boolean B;
    private boolean C = false;
    private static byte[][][] D;
    private static String[][] E;
    private int F = 0;
    private int G = 0;
    private int H;
    private long I;
    private static Form J;
    public boolean n;
    public boolean o;
    public byte p = 0;
    public byte q = 0;

    public m(GameMIDlet gameMIDlet) {
        try {
            j.L = this;
            j.a("/t.bin");
            m m2 = this;
            b = m2.getWidth();
            m2 = this;
            c = m2.getHeight();
            r = Display.getDisplay((MIDlet)gameMIDlet);
            r.setCurrent((Displayable)this);
            new Thread(this).start();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public final int a() {
        return this.getWidth();
    }

    public final int b() {
        return this.getHeight();
    }

    public final void showNotify() {
        this.j();
    }

    public final void hideNotify() {
        this.j();
        if (this.a != null) {
            if (!this.C && !l) {
                this.k();
                l = true;
            }
            if (!this.B) {
                this.C = false;
            }
        }
    }

    public static void c() {
        m.z[0] = new p("lchars");
        m.z[1] = new p("chars");
    }

    public final void run() {
        try {
            this.h();
            s s2 = null;
            d = new String[]{j.b(1)};
            h.a(-6, -7, b, c, f);
            s2 = new s();
            this.a = s2;
            e.b = System.currentTimeMillis();
            e.a();
            do {
                e.b();
                this.h();
                try {
                    Thread.sleep(50L);
                }
                catch (Exception exception) {}
            } while (e.a != 2);
            this.t = true;
            s2.c((byte)38);
            while (this.t) {
                long l2 = System.currentTimeMillis();
                if (!l) {
                    this.a.c();
                }
                this.h();
                int n2 = (int)(System.currentTimeMillis() - l2);
                n2 = 65 - n2;
                if (n2 < 10) {
                    n2 = 10;
                }
                if (n2 <= 0) continue;
                try {
                    Thread.sleep(n2);
                }
                catch (Exception exception) {}
            }
            try {
                switch (x) {
                    case 4: {
                        GameMIDlet.b.platformRequest("http://www.gameislive.com/wap/home/userindex.do?gamecode=019&userName=" + s.aB + "&passWord=" + s.aC);
                        break;
                    }
                    case 5: {
                        if (w != null && !w.equals("")) {
                            GameMIDlet.b.platformRequest(w);
                        }
                        break;
                    }
                    case 6: {
                        GameMIDlet.b.platformRequest("http://3g.qq.com/forward.jsp?from=kjavagame&bid=4");
                    }
                }
            }
            catch (Exception exception) {}
            if (GameMIDlet.a != null) {
                GameMIDlet.b.destroyApp(true);
            }
            return;
        }
        catch (Exception exception) {
            Exception exception2 = exception;
            exception.printStackTrace();
            m.h("Game error: " + exception2);
            return;
        }
    }

    public final void a(byte by) {
        this.t = false;
        x = by;
    }

    public static int a(int n2) {
        return m.a(0, n2);
    }

    public static int a(int n2, int n3) {
        int n4 = y.nextInt();
        if (n4 < 0) {
            n4 = -n4;
        }
        return n4 % (n3 - n2 + 1) + n2;
    }

    public static int d() {
        return y.nextInt();
    }

    public static int a(byte[] byArray, int n2) {
        int n3 = byArray[n2];
        if (n2 + 1 < byArray.length) {
            n3 = n3 << 8 | byArray[n2 + 1] & 0xFF;
        }
        if (n2 + 2 < byArray.length) {
            n3 = n3 << 8 | byArray[n2 + 2] & 0xFF;
        }
        if (n2 + 3 < byArray.length) {
            n3 = n3 << 8 | byArray[n2 + 3] & 0xFF;
        }
        return n3;
    }

    public static int b(byte[] byArray, int n2) {
        int n3 = byArray[n2];
        if (n2 + 1 < byArray.length) {
            n3 = n3 << 8 | byArray[n2 + 1] & 0xFF;
        }
        return n3;
    }

    public static String a(DataInputStream dataInputStream) {
        return dataInputStream.readUTF();
    }

    public static int b(int n2) {
        return m.a(0, n2 - 1);
    }

    public static void a(Graphics graphics, int n2) {
        graphics.setColor(n2);
    }

    public static int a(byte by, String string) {
        return m.z[by].f * string.length();
    }

    public static int a(byte by, int n2) {
        return m.z[by].f;
    }

    public static int b(byte by) {
        return m.z[by].g;
    }

    public static void a(Graphics graphics, String string, int n2, int n3, int n4, int n5) {
        if ((n5 & 8) != 0) {
            n2 -= m.a((byte)n4, string);
        } else if ((n5 & 1) != 0) {
            n2 -= m.a((byte)n4, string) / 2;
        }
        if ((n5 & 0x20) != 0) {
            n3 -= m.b((byte)n4);
        } else if ((n5 & 2) != 0) {
            n3 -= m.b((byte)n4) / 2;
        }
        m.a(graphics, string, n2, n3, n4);
    }

    public static void a(Graphics graphics, String string, int n2, int n3, int n4) {
        int n5 = string.length();
        for (int i2 = 0; i2 < n5; ++i2) {
            char c2 = string.charAt(i2);
            if (c2 < '*' || c2 > ':') continue;
            byte by = A[n4][c2 - 42];
            if (by != -1) {
                z[n4].a(by);
                z[n4].a(graphics, n2, n3);
                n2 += m.z[n4].f;
                continue;
            }
            Object object = new byte[]{(byte)c2};
            object = new String((byte[])object);
            graphics.drawString((String)object, n2, n3, 20);
            n2 += graphics.getFont().stringWidth((String)object);
        }
    }

    public static void b(Graphics graphics, String string, int n2, int n3, int n4) {
        graphics.drawString(string, n2, n3, n4);
    }

    public final void a(j j2) {
        this.j();
        j2.a();
        this.a = j2;
        j2.b();
    }

    public final void e() {
        this.C = true;
        this.B = true;
    }

    public final void f() {
        this.C = false;
        this.B = false;
    }

    public static void a(String object) {
        try {
            int n2;
            object = "".getClass().getResourceAsStream((String)object);
            object = new DataInputStream((InputStream)object);
            int n3 = ((DataInputStream)object).readByte();
            for (n2 = 0; n2 < n3; n2 = (byte)(n2 + 1)) {
                u.a((DataInputStream)object);
            }
            n2 = ((DataInputStream)object).readByte();
            for (n3 = 0; n3 < n2; n3 = (byte)(n3 + 1)) {
                g.a((DataInputStream)object);
            }
            n3 = ((DataInputStream)object).readByte();
            for (n2 = 0; n2 < n3; n2 = (int)((byte)(n2 + 1))) {
                l.a((DataInputStream)object);
            }
            ag.d = n2 = ((DataInputStream)object).readByte() & 0xFF;
            for (n3 = 0; n3 < n2; ++n3) {
                ag.a((DataInputStream)object);
            }
            n3 = ((DataInputStream)object).readByte();
            for (n2 = 0; n2 < n3; n2 = (int)((byte)(n2 + 1))) {
                l.b((DataInputStream)object);
            }
            y.a((DataInputStream)object);
            n2 = ((DataInputStream)object).readByte() & 0xFF;
            for (n3 = 0; n3 < n2; ++n3) {
                y.b((DataInputStream)object);
            }
            byte by = ((DataInputStream)object).readByte();
            n3 = by;
            ag.e = by;
            for (n2 = 0; n2 < n3; n2 = (int)((byte)(n2 + 1))) {
                ag.b((DataInputStream)object);
            }
            n2 = ((DataInputStream)object).readByte();
            for (n3 = 0; n3 < n2; ++n3) {
                q.a((DataInputStream)object);
            }
            ((FilterInputStream)object).close();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static final void g() {
        E = new String[7][];
        D = new byte[7][][];
    }

    public static final void c(byte by) {
        try {
            m.E[by] = null;
            m.D[by] = null;
            System.gc();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static void a(boolean bl, int n2) {
        try {
            if (E[n2] == null) {
                int n3;
                m.E[n2] = null;
                Object object = null;
                object = GameMIDlet.a.getClass().getResourceAsStream("/" + n2 + ".pak");
                DataInputStream dataInputStream = new DataInputStream((InputStream)object);
                int n4 = dataInputStream.readShort();
                m.E[n2] = new String[n4];
                object = new int[n4];
                for (n3 = 0; n3 < n4; ++n3) {
                    m.E[n2][n3] = dataInputStream.readUTF();
                    object[n3] = dataInputStream.readShort();
                }
                m.D[n2] = null;
                m.D[n2] = new byte[E[n2].length][];
                for (n3 = 0; n3 < n4; ++n3) {
                    m.D[n2][n3] = new byte[object[n3]];
                    dataInputStream.readFully(D[n2][n3]);
                }
                dataInputStream.close();
            }
            return;
        }
        catch (Exception exception) {
            m.E[n2] = null;
            m.D[n2] = null;
            System.gc();
            return;
        }
    }

    public static byte[] b(String string) {
        if (E == null) {
            return null;
        }
        for (int i2 = 0; i2 < 7; ++i2) {
            if (E[i2] == null) continue;
            int n2 = E[i2].length;
            for (int i3 = 0; i3 < n2; ++i3) {
                if (!string.equals(E[i2][i3])) continue;
                return D[i2][i3];
            }
        }
        return null;
    }

    public static InputStream c(String string) {
        byte[] byArray = m.b(string);
        if (byArray == null) {
            return GameMIDlet.a.getClass().getResourceAsStream("/" + string);
        }
        return new ByteArrayInputStream(byArray);
    }

    public static DataInputStream d(String string) {
        return new DataInputStream(m.c(string));
    }

    public static byte[] e(String object) {
        try {
            int n2;
            Object object2 = m.b((String)object);
            if (object2 != null) {
                return object2;
            }
            object = new DataInputStream(GameMIDlet.a.getClass().getResourceAsStream("/" + (String)object));
            object2 = new ByteArrayOutputStream();
            byte[] byArray = new byte[4000];
            while ((n2 = ((DataInputStream)object).read(byArray)) != -1) {
                ((ByteArrayOutputStream)object2).write(byArray, 0, n2);
            }
            ((FilterInputStream)object).close();
            return ((ByteArrayOutputStream)object2).toByteArray();
        }
        catch (Exception exception) {
            return null;
        }
    }

    public static byte[] f(String string) {
        byte[] byArray = null;
        try {
            byArray = m.e(string + ".png");
            if (byArray == null) {
                return null;
            }
            int n2 = byArray.length;
            byte[] byArray2 = new byte[n2];
            System.arraycopy(byArray, 0, byArray2, 0, n2);
            byArray = byArray2;
        }
        catch (Exception exception) {
            return null;
        }
        return byArray;
    }

    public static byte[] a(String object, int n2) {
        RecordStore recordStore = null;
        try {
            recordStore = RecordStore.openRecordStore((String)((String)object + n2), (boolean)false);
            byte[] byArray = recordStore.getRecord(1);
            object = byArray;
            object = byArray;
        }
        catch (Exception exception) {
            m.a(recordStore);
            return null;
        }
        catch (Throwable throwable) {
            m.a(recordStore);
            throw throwable;
        }
        m.a(recordStore);
        return object;
    }

    private static final void a(RecordStore recordStore) {
        if (recordStore == null) {
            return;
        }
        try {
            recordStore.closeRecordStore();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static void a(String string, int n2, byte[] byArray) {
        RecordStore recordStore;
        block5: {
            if (byArray == null) {
                return;
            }
            recordStore = null;
            try {
                recordStore = RecordStore.openRecordStore((String)(string + n2), (boolean)true);
                int n3 = recordStore.getNumRecords();
                if (n3 == 0) {
                    recordStore.addRecord(byArray, 0, byArray.length);
                    break block5;
                }
                recordStore.setRecord(1, byArray, 0, byArray.length);
            }
            catch (Exception exception) {
                m.a(recordStore);
                return;
            }
            catch (Throwable throwable) {
                m.a(recordStore);
                throw throwable;
            }
        }
        m.a(recordStore);
        return;
    }

    public final void h() {
        this.repaint();
        this.serviceRepaints();
    }

    public final void paint(Graphics graphics) {
        if (h.b) {
            h.a.a(graphics);
            return;
        }
        if (k) {
            return;
        }
        if (l) {
            graphics.setColor(0);
            graphics.fillRect(0, 0, b, c);
            graphics.setColor(0xFFFFFF);
            graphics.drawString(j.b(2), b >> 1, (c >> 1) - 10, 17);
            return;
        }
        if (e.a != 2) {
            e.a(graphics);
            return;
        }
        m2.a.a(graphics);
        m m2 = graphics;
        int n2 = u.size();
        if (n2 > 0) {
            m2.setClip(0, 0, b, c);
            String string = (String)u.elementAt(0);
            int n3 = b - v;
            m2.setColor(0x395959);
            m2.fillRect(0, c - j, b, j);
            m2.setColor(0xFFFFFF);
            m2.drawString(string, n3, c - j, 20);
            v = (short)(v + 3);
            if (v >= b + f.stringWidth(string)) {
                u.removeElementAt(0);
                v = 0;
            }
        }
    }

    public static void g(String string) {
        if (m >= 6) {
            return;
        }
        m = (byte)(m + 1);
        u.addElement(string);
    }

    private int h(int n2) {
        switch (n2) {
            case -6: {
                return 1024;
            }
            case -7: {
                return 2048;
            }
            case 48: {
                return 32;
            }
            case 49: {
                return 64;
            }
            case 50: {
                return 1;
            }
            case 51: {
                return 128;
            }
            case 52: {
                return 4;
            }
            case 53: {
                return 16;
            }
            case 54: {
                return 8;
            }
            case 55: {
                return 256;
            }
            case 56: {
                return 2;
            }
            case 57: {
                return 512;
            }
            case 42: {
                return 262144;
            }
            case 35: {
                return 524288;
            }
        }
        switch (this.getGameAction(n2)) {
            case 1: {
                return 1;
            }
            case 6: {
                return 2;
            }
            case 2: {
                return 4;
            }
            case 5: {
                return 8;
            }
            case 8: {
                return 16;
            }
        }
        return 0;
    }

    public final void keyPressed(int n2) {
        if (h.b) {
            h.a.a(n2);
            return;
        }
        if (l) {
            if (n2 == 42) {
                l = false;
                if (this.a != null) {
                    this.a.a();
                    this.a.b();
                }
            }
            return;
        }
        n2 = this.h(n2);
        this.c(n2);
        if (this.a != null) {
            this.a.a(n2);
        }
    }

    public final void c(int n2) {
        this.G = n2;
        this.I = System.currentTimeMillis();
        this.F |= n2;
        this.H |= n2;
    }

    public final boolean i() {
        return this.F != 0;
    }

    public final void j() {
        this.H = 0;
        this.F = 0;
        this.G = 0;
    }

    public final boolean d(int n2) {
        boolean bl = (this.H & n2) != 0;
        this.H &= ~n2;
        return bl;
    }

    public final boolean e(int n2) {
        return this.G == n2 && System.currentTimeMillis() - this.I >= 300L;
    }

    public final boolean f(int n2) {
        return (this.F & n2) != 0;
    }

    public final void keyReleased(int n2) {
        if (h.b) {
            h.a();
            return;
        }
        this.g(this.h(n2));
    }

    public final void g(int n2) {
        if (n2 == this.G) {
            this.G = 0;
        }
        this.F &= ~n2;
    }

    public static void h(String string) {
        if (J != null) {
            return;
        }
        GameMIDlet.a.e();
        J = new Form("\u9519\u8bef");
        J.append(string);
        string = new Command("\u9000\u51fa", 7, 1);
        J.addCommand((Command)string);
        J.setCommandListener((CommandListener)GameMIDlet.a);
        r.setCurrent((Displayable)J);
    }

    private static byte i(String string) {
        if (string.equals(j.Q[3]) || string.equals(j.Q[5]) || string.equals(j.Q[69])) {
            return 1;
        }
        if (string.equals(j.Q[4])) {
            return 0;
        }
        if (string.equals(j.Q[6])) {
            return 2;
        }
        if (string.equals(j.Q[70])) {
            return 3;
        }
        return -1;
    }

    public final void k() {
        this.n = false;
        this.o = false;
    }

    public final void a(String string, String string2) {
        this.k();
        if (string != null) {
            this.n = true;
            this.p = m.i(string);
        }
        if (string2 != null) {
            this.o = true;
            this.q = m.i(string2);
        }
    }

    public final void commandAction(Command command, Displayable displayable) {
        if (h.b) {
            h.a.a(command.getLabel());
            return;
        }
        if (command == null) {
            this.c(1024);
            return;
        }
        if (command == null) {
            this.c(2048);
            return;
        }
        r.setCurrent((Displayable)this);
        j.L.f();
    }

    static {
        e = new boolean[]{true, true, true};
        g = f = Font.getFont((int)0, (int)0, (int)8);
        s = f.getHeight() + 2;
        h = s + 2;
        i = f.getHeight() + 2;
        j = i + 2;
        k = true;
        l = false;
        u = new Vector();
        v = 0;
        m = 0;
        w = "";
        y = new Random();
        z = new p[3];
        A = new byte[][]{{14, 11, -1, 12, 13, 10, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, -1}, {-1, 11, -1, 12, 13, 10, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, -1}, {-1, 11, -1, 12, -1, 10, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, -1}};
        String[] stringArray = new String[]{"title", "boss", "p", "e", "", "world", "win", "over", ""};
        byte[] byArray = new byte[]{1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1};
    }
}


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
 *  javax.microedition.media.Manager
 *  javax.microedition.media.Player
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
import javax.microedition.lcdui.Command;
import javax.microedition.lcdui.CommandListener;
import javax.microedition.lcdui.Display;
import javax.microedition.lcdui.Displayable;
import javax.microedition.lcdui.Font;
import javax.microedition.lcdui.Form;
import javax.microedition.lcdui.Graphics;
import javax.microedition.media.Manager;
import javax.microedition.media.Player;
import javax.microedition.midlet.MIDlet;
import javax.microedition.rms.RecordStore;

public final class l
extends FullCanvas
implements Runnable,
CommandListener {
    private static Display q;
    public i a;
    public static int b;
    public static int c;
    public static String[] d;
    public static boolean[] e;
    public static final Font f;
    public static final Font g;
    private static int r;
    public static final int h;
    public static final int i;
    public static final int j;
    private boolean s;
    public static boolean k;
    private static boolean t;
    public static byte l;
    private static byte u;
    private static Random v;
    private static o[] w;
    private static byte[][] x;
    private static int y;
    private static int z;
    private static int A;
    private static String[] B;
    private static byte[] C;
    private static Player D;
    private static boolean[] E;
    private static int F;
    private static int G;
    private static int H;
    private boolean I;
    private boolean J = false;
    private static byte[][][] K;
    private static String[][] L;
    private int M = 0;
    private int N = 0;
    private int O;
    private long P;
    private static Form Q;
    public boolean m;
    public boolean n;
    public byte o = 0;
    public byte p = 0;

    public l(GameMIDlet gameMIDlet) {
        try {
            i.L = this;
            i.a("/t.bin");
            l l2 = this;
            b = l2.getWidth();
            l2 = this;
            c = l2.getHeight();
            q = Display.getDisplay((MIDlet)gameMIDlet);
            q.setCurrent((Displayable)this);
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
            if (!this.J && !t) {
                this.l();
                t = true;
                if (D != null && E[0] && e[0] && H == -1) {
                    y = G;
                    z = H;
                }
                l.f();
            }
            if (!this.I) {
                this.J = false;
            }
        }
    }

    public static void c() {
        l.w[0] = new o("lchars");
        l.w[1] = new o("chars");
    }

    public final void run() {
        try {
            this.h();
            r r2 = null;
            d = new String[]{i.b(0), i.b(1)};
            r2 = new r();
            this.a = r2;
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
            this.s = true;
            r2.c((byte)38);
            while (this.s) {
                long l2 = System.currentTimeMillis();
                if (!t) {
                    if (y >= 0 && --A <= 0) {
                        l.b(y, z);
                        if (D != null && D.getState() == 400) {
                            y = -1;
                        }
                    }
                    this.a.c();
                    this.h();
                }
                int n2 = (int)(System.currentTimeMillis() - l2);
                if ((n2 = 65 - n2) < 10) {
                    n2 = 10;
                }
                if (n2 <= 0) continue;
                try {
                    Thread.sleep(n2);
                }
                catch (Exception exception) {}
            }
            l.f();
            if (GameMIDlet.a != null) {
                GameMIDlet.b.destroyApp(true);
            }
            return;
        }
        catch (Exception exception) {
            l.g("Game error: " + exception);
            return;
        }
    }

    public final void a(byte by) {
        this.s = false;
        u = by;
    }

    public static int a(int n2) {
        return l.a(0, n2);
    }

    public static int a(int n2, int n3) {
        int n4 = v.nextInt();
        if (n4 < 0) {
            n4 = -n4;
        }
        return n4 % (n3 - n2 + 1) + n2;
    }

    public static int d() {
        return v.nextInt();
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
        return l.a(0, n2 - 1);
    }

    public static void a(Graphics graphics, int n2) {
        graphics.setColor(n2);
    }

    public static int a(byte by, String string) {
        return l.w[by].f * string.length();
    }

    public static int a(byte by, int n2) {
        return l.w[by].f;
    }

    public static int b(byte by) {
        return l.w[by].g;
    }

    public static void a(Graphics graphics, String string, int n2, int n3, int n4, int n5) {
        if ((n5 & 8) != 0) {
            n2 -= l.a((byte)n4, string);
        } else if ((n5 & 1) != 0) {
            n2 -= l.a((byte)n4, string) / 2;
        }
        if ((n5 & 0x20) != 0) {
            n3 -= l.b((byte)n4);
        } else if ((n5 & 2) != 0) {
            n3 -= l.b((byte)n4) / 2;
        }
        l.a(graphics, string, n2, n3, n4);
    }

    public static void a(Graphics graphics, String string, int n2, int n3, int n4) {
        int n5 = string.length();
        for (int i2 = 0; i2 < n5; ++i2) {
            char c2 = string.charAt(i2);
            if (c2 < '*' || c2 > ':') continue;
            byte by = x[n4][c2 - 42];
            if (by != -1) {
                w[n4].a(by);
                w[n4].a(graphics, n2, n3);
                n2 += l.w[n4].f;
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

    public final void a(i i2) {
        this.j();
        i2.a();
        this.a = i2;
        i2.b();
    }

    public static void e() {
        E = new boolean[B.length];
        for (int i2 = 0; i2 < B.length; ++i2) {
            l.E[i2] = true;
        }
    }

    public static void f() {
        try {
            if (D != null) {
                D.stop();
                if (D.getState() != 0) {
                    D.close();
                }
                D = null;
                F = -1;
                G = -1;
            }
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static void b(int n2, int n3) {
        if (!e[0]) {
            return;
        }
        if (F == n2) {
            return;
        }
        if (C[n2] != 1) {
            return;
        }
        if (!E[n2]) {
            return;
        }
        try {
            if (D != null) {
                D.stop();
                D.close();
                D = null;
            }
            if (n3 == 0) {
                n3 = -1;
            }
            if (!t) {
                int n4 = n2;
                try {
                    l.E[n4] = false;
                    InputStream inputStream = l.c(B[n4] + ".mid");
                    D = Manager.createPlayer((InputStream)inputStream, (String)"audio/midi");
                    l.E[n4] = true;
                }
                catch (Exception exception) {}
                D.setLoopCount(n3);
                D.start();
                F = n2;
                G = n2;
                H = n3;
                return;
            }
            y = n2;
            z = n3;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static void a(String object) {
        try {
            int n2;
            object = "".getClass().getResourceAsStream((String)object);
            object = new DataInputStream((InputStream)object);
            int n3 = ((DataInputStream)object).readByte();
            for (n2 = 0; n2 < n3; n2 = (byte)(n2 + 1)) {
                t.a((DataInputStream)object);
            }
            n2 = ((DataInputStream)object).readByte();
            for (n3 = 0; n3 < n2; n3 = (byte)(n3 + 1)) {
                g.a((DataInputStream)object);
            }
            n3 = ((DataInputStream)object).readByte();
            for (n2 = 0; n2 < n3; n2 = (int)((byte)(n2 + 1))) {
                k.a((DataInputStream)object);
            }
            af.d = n2 = ((DataInputStream)object).readByte() & 0xFF;
            for (n3 = 0; n3 < n2; ++n3) {
                af.a((DataInputStream)object);
            }
            n3 = ((DataInputStream)object).readByte();
            for (n2 = 0; n2 < n3; n2 = (int)((byte)(n2 + 1))) {
                k.b((DataInputStream)object);
            }
            y.a((DataInputStream)object);
            n2 = ((DataInputStream)object).readByte() & 0xFF;
            for (n3 = 0; n3 < n2; ++n3) {
                y.b((DataInputStream)object);
            }
            byte by = ((DataInputStream)object).readByte();
            n3 = by;
            af.e = by;
            for (n2 = 0; n2 < n3; n2 = (int)((byte)(n2 + 1))) {
                af.b((DataInputStream)object);
            }
            n2 = ((DataInputStream)object).readByte();
            for (n3 = 0; n3 < n2; ++n3) {
                p.a((DataInputStream)object);
            }
            ((FilterInputStream)object).close();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static final void g() {
        L = new String[7][];
        K = new byte[7][][];
    }

    public static final void c(byte by) {
        try {
            l.L[by] = null;
            l.K[by] = null;
            System.gc();
            return;
        }
        catch (Exception exception) {
            return;
        }
    }

    public static void a(boolean bl, int n2) {
        try {
            if (L[n2] == null) {
                int n3;
                l.L[n2] = null;
                Object object = null;
                object = GameMIDlet.a.getClass().getResourceAsStream("/" + n2 + ".pak");
                DataInputStream dataInputStream = new DataInputStream((InputStream)object);
                int n4 = dataInputStream.readShort();
                l.L[n2] = new String[n4];
                object = new int[n4];
                for (n3 = 0; n3 < n4; ++n3) {
                    l.L[n2][n3] = dataInputStream.readUTF();
                    object[n3] = dataInputStream.readShort();
                }
                l.K[n2] = null;
                l.K[n2] = new byte[L[n2].length][];
                for (n3 = 0; n3 < n4; ++n3) {
                    l.K[n2][n3] = new byte[object[n3]];
                    dataInputStream.readFully(K[n2][n3]);
                }
                dataInputStream.close();
            }
            return;
        }
        catch (Exception exception) {
            l.L[n2] = null;
            l.K[n2] = null;
            System.gc();
            return;
        }
    }

    public static byte[] b(String string) {
        if (L == null) {
            return null;
        }
        for (int i2 = 0; i2 < 7; ++i2) {
            if (L[i2] == null) continue;
            int n2 = L[i2].length;
            for (int i3 = 0; i3 < n2; ++i3) {
                if (!string.equals(L[i2][i3])) continue;
                return K[i2][i3];
            }
        }
        return null;
    }

    public static InputStream c(String string) {
        byte[] byArray = l.b(string);
        if (byArray == null) {
            return GameMIDlet.a.getClass().getResourceAsStream("/" + string);
        }
        return new ByteArrayInputStream(byArray);
    }

    public static DataInputStream d(String string) {
        return new DataInputStream(l.c(string));
    }

    public static byte[] e(String object) {
        try {
            int n2;
            Object object2 = l.b((String)object);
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
            byArray = l.e(string + ".png");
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
            l.a(recordStore);
            return null;
        }
        catch (Throwable throwable) {
            l.a(recordStore);
            throw throwable;
        }
        l.a(recordStore);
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
                l.a(recordStore);
                return;
            }
            catch (Throwable throwable) {
                l.a(recordStore);
                throw throwable;
            }
        }
        l.a(recordStore);
        return;
    }

    public final void h() {
        this.repaint();
        this.serviceRepaints();
    }

    public final void paint(Graphics graphics) {
        if (k) {
            return;
        }
        if (t) {
            graphics.setColor(0);
            graphics.fillRect(0, 0, b, c);
            graphics.setColor(0xFFFFFF);
            graphics.drawString(i.b(2), b >> 1, (c >> 1) - 10, 17);
            return;
        }
        if (e.a != 2) {
            e.a(graphics);
            return;
        }
        this.a.a(graphics);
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
        if (t) {
            if (n2 == 42) {
                t = false;
                A = 10;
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
        this.N = n2;
        this.P = System.currentTimeMillis();
        this.M |= n2;
        this.O |= n2;
    }

    public final boolean i() {
        return this.M != 0;
    }

    public final void j() {
        this.O = 0;
        this.M = 0;
        this.N = 0;
    }

    public final boolean d(int n2) {
        boolean bl = (this.O & n2) != 0;
        this.O &= ~n2;
        return bl;
    }

    public final boolean e(int n2) {
        return this.N == n2 && System.currentTimeMillis() - this.P >= 300L;
    }

    public final boolean k() {
        return this.d(16) || this.d(1024);
    }

    public final boolean f(int n2) {
        return (this.M & n2) != 0;
    }

    public final void keyReleased(int n2) {
        this.g(this.h(n2));
    }

    public final void g(int n2) {
        if (n2 == this.N) {
            this.N = 0;
        }
        this.M &= ~n2;
    }

    public static void g(String string) {
        if (Q != null) {
            return;
        }
        l l2 = GameMIDlet.a;
        GameMIDlet.a.J = true;
        l2.I = true;
        Q = new Form("\u9519\u8bef");
        Q.append(string);
        string = new Command("\u9000\u51fa", 7, 1);
        Q.addCommand((Command)string);
        Q.setCommandListener((CommandListener)GameMIDlet.a);
        q.setCurrent((Displayable)Q);
    }

    private static byte h(String string) {
        if (string.equals(i.Q[3]) || string.equals(i.Q[5]) || string.equals(i.Q[69])) {
            return 1;
        }
        if (string.equals(i.Q[4])) {
            return 0;
        }
        if (string.equals(i.Q[6])) {
            return 2;
        }
        if (string.equals(i.Q[70])) {
            return 3;
        }
        return -1;
    }

    public final void l() {
        this.m = false;
        this.n = false;
    }

    public final void a(String string, String string2) {
        this.l();
        if (string != null) {
            this.m = true;
            this.o = l.h(string);
        }
        if (string2 != null) {
            this.n = true;
            this.p = l.h(string2);
        }
    }

    public final void commandAction(Command command, Displayable displayable) {
        if (command == null) {
            l2.c(1024);
            return;
        }
        if (command == null) {
            l2.c(2048);
            return;
        }
        q.setCurrent((Displayable)l2);
        l l2 = i.L;
        i.L.J = false;
        l2.I = false;
    }

    static {
        e = new boolean[]{true, true, true};
        g = f = Font.getDefaultFont();
        r = f.getHeight() + 2;
        h = r + 2;
        i = f.getHeight() + 2;
        j = i + 2;
        k = true;
        t = false;
        l = 0;
        v = new Random();
        w = new o[3];
        x = new byte[][]{{14, 11, -1, 12, 13, 10, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, -1}, {-1, 11, -1, 12, 13, 10, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, -1}, {-1, 11, -1, 12, -1, 10, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, -1}};
        y = -1;
        B = new String[]{"title", "boss", "p", "e", "", "world", "win", "over", ""};
        C = new byte[]{1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1};
        F = -1;
    }
}


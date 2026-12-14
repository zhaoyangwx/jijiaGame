/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.lcdui.Canvas
 *  javax.microedition.lcdui.Font
 *  javax.microedition.lcdui.Graphics
 *  javax.microedition.midlet.MIDlet
 *  javax.microedition.rms.RecordStore
 *  javax.microedition.rms.RecordStoreException
 *  javax.microedition.rms.RecordStoreNotOpenException
 */
import a.a.a.a;
import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.DataInputStream;
import java.io.DataOutputStream;
import java.util.Enumeration;
import java.util.Hashtable;
import java.util.Vector;
import javax.microedition.lcdui.Canvas;
import javax.microedition.lcdui.Font;
import javax.microedition.lcdui.Graphics;
import javax.microedition.midlet.MIDlet;
import javax.microedition.rms.RecordStore;
import javax.microedition.rms.RecordStoreException;
import javax.microedition.rms.RecordStoreNotOpenException;

public final class h
implements Runnable {
    private static Hashtable c = new Hashtable();
    public static h a = null;
    public static boolean b = false;
    private a d;
    private boolean e = false;
    private boolean f = false;
    private int g = -1;
    private int h = 0;
    private boolean i = true;
    private String j = null;
    private String k = null;
    private String[] l = null;
    private String m = null;
    private String n = null;
    private static int o;
    private static int p;
    private static int q;
    private String r = "";
    private boolean s = false;
    private String t = "";
    private String u = "";
    private int v = 200;
    private static Canvas w;
    private String x = "1";
    private String y = "0";
    private int z;
    private static int A;
    private static int B;
    private static Font C;
    private int D = 0;

    private h(MIDlet mIDlet, Canvas canvas) {
        try {
            this.d = new a(mIDlet);
        }
        catch (Exception exception) {}
        w = canvas;
    }

    private void b(int n2) {
        this.g = n2;
        switch (n2) {
            case 3: {
                this.j = "\u4ed8\u8d39\u5931\u8d25\u3002";
                this.a(null, "\u9000\u51fa");
                return;
            }
            case 2: {
                this.a("\u786e\u5b9a", null);
                return;
            }
            case 21: {
                n2 = this.h / this.v;
                this.j = "\u4f60\u6b63\u5728\u53d1\u9001\u7b2c " + (n2 + 1) + " \u6761\u77ed\u4fe1\uff0c" + this.v / 100 + "\u5143/\u6761(\u4e0d\u542b\u901a\u4fe1\u8d39)";
                this.a(null, null);
                return;
            }
            case 23: {
                this.a("\u786e\u5b9a", "\u8fd4\u56de");
            }
        }
    }

    private void a(String string, String string2) {
        this.m = string;
        this.n = string2;
    }

    public final void run() {
        try {
            while (this.i && this.i) {
                int n2;
                switch (this.g) {
                    case 21: {
                        h h2 = this;
                        n2 = 0;
                        String[] stringArray = a.a.a.a.a(h2.v / 100);
                        StringBuffer stringBuffer = new StringBuffer();
                        stringBuffer.append(stringArray[0]);
                        h2.t = stringArray[1];
                        stringBuffer.append(" 49 ");
                        stringBuffer.append(h2.r);
                        stringBuffer.append(" Z600 ");
                        stringBuffer.append(a.a.a.a.a());
                        stringBuffer.append(" ");
                        stringBuffer.append(a.a.a.a.b());
                        stringBuffer.append(" ");
                        stringBuffer.append(a.a.a.a.d());
                        stringBuffer.append(" ");
                        stringBuffer.append(a.a.a.a.c());
                        stringBuffer.append(" ");
                        stringBuffer.append(a.a.a.a.e());
                        stringBuffer.append(" ");
                        stringBuffer.append(h2.x);
                        stringBuffer.append(" ");
                        stringBuffer.append(h2.y);
                        stringBuffer.append(" Z600");
                        h2.u = stringBuffer.toString();
                        System.out.println("keyword: " + h2.u + "   shortcode: " + h2.t);
                        boolean bl = h.b(h2.t, h2.u);
                        n2 = bl ? 1 : 0;
                        if (bl) {
                            h2.h += h2.v;
                            h.b(h2.x, h2.h);
                            n2 = h2.h / h2.v;
                            int n3 = (h2.z - h2.h) / h2.v;
                            if (h2.h < h2.z) {
                                h2.j = "\u7b2c " + n2 + " \u6761\u77ed\u4fe1\u53d1\u9001\u6210\u529f\uff0c\u8fd8\u6b20 " + n3 + " \u6761\uff0c\u4fe1\u606f\u8d39 " + h2.v / 100 + " \u5143/\u6761(\u4e0d\u542b\u901a\u4fe1\u8d39)\n\n\u6309\u786e\u5b9a\u7ee7\u7eed\u3002";
                                h2.b(23);
                                break;
                            }
                            h2.j = "\u6263\u8d39\u6210\u529f\uff0c\u5df2\u6263\u8d39" + h2.h / 100 + "\u5143\u3002\n\n\u6ce8\u610f\uff1a\u8bf7\u4fdd\u5b58\u8fdb\u5ea6\u4ee5\u514d\u8d44\u6599\u4e22\u5931\u3002";
                            h2.b(2);
                            break;
                        }
                        h2.j = "\u53d1\u9001\u9519\u8bef\n\n \u662f\u5426\u91cd\u8bd5\uff1f";
                        h2.b(23);
                    }
                }
                if (this.l != null) {
                    int n4 = B - C.getHeight() - 13;
                    n2 = this.l.length * C.getHeight();
                    if (n2 > n4) {
                        if (q == 4) {
                            this.D -= 7;
                            if (this.D + n2 < n4) {
                                this.D = n4 - n2;
                            }
                        } else if (q == 3) {
                            this.D += 7;
                            if (this.D > 0) {
                                this.D = 0;
                            }
                        }
                    }
                }
                w.repaint();
                w.serviceRepaints();
                h.a(100L);
            }
        }
        catch (Exception exception) {
            Exception exception2 = exception;
            exception.printStackTrace();
        }
        this.e = true;
    }

    private static void a(long l2) {
        try {
            Thread.sleep(l2);
            return;
        }
        catch (InterruptedException interruptedException) {
            InterruptedException interruptedException2 = interruptedException;
            interruptedException.printStackTrace();
            return;
        }
    }

    public final void a(int n2) {
        if (n2 == 0) {
            return;
        }
        if (n2 == o) {
            this.a(this.m);
            return;
        }
        if (n2 == p) {
            this.a(this.n);
            return;
        }
        n2 = w.getGameAction(n2);
        switch (n2) {
            case 1: {
                q = 3;
                return;
            }
            case 6: {
                q = 4;
                return;
            }
            case 2: {
                q = 5;
                return;
            }
            case 5: {
                q = 6;
            }
        }
    }

    public static void a() {
        q = 0;
    }

    public final void a(String string) {
        block14: {
            block13: {
                if (!"\u786e\u5b9a".equals(string)) break block13;
                switch (this.g) {
                    case 5: {
                        break block14;
                    }
                    case 2: {
                        this.f = true;
                        v0.i = false;
                        break block14;
                    }
                    case 23: {
                        this.b(21);
                    }
                    default: {
                        return;
                    }
                }
            }
            if ("\u53d6\u6d88".equals(string)) {
                switch (this.g) {
                    case 3: 
                    case 5: {
                        this.f = false;
                        v1.i = false;
                    }
                }
                return;
            }
            if ("\u8fd4\u56de".equals(string)) {
                switch (this.g) {
                    case 3: 
                    case 23: {
                        this.f = false;
                        v2.i = false;
                    }
                }
                return;
            }
            "\u9000\u51fa".equals(string);
        }
    }

    private static int b(String string) {
        if ((string = c.get(string)) != null) {
            return (Integer)((Object)string);
        }
        return 0;
    }

    public static boolean a(String string, int n2) {
        if (h.b(string) >= n2) {
            return true;
        }
        return true;
    }

    private static void a(RecordStore object) {
        if (object == null) {
            return;
        }
        try {
            object.closeRecordStore();
            return;
        }
        catch (RecordStoreNotOpenException recordStoreNotOpenException) {
            object = recordStoreNotOpenException;
            recordStoreNotOpenException.printStackTrace();
            return;
        }
        catch (RecordStoreException recordStoreException) {
            object = recordStoreException;
            recordStoreException.printStackTrace();
            return;
        }
    }

    private static byte[] a(int n2, byte[] byArray, String string) {
        RecordStore recordStore = null;
        byte[] byArray2 = null;
        recordStore = RecordStore.openRecordStore((String)string, (boolean)false);
        if (byArray == null) {
            int n3 = recordStore.getRecordSize(1);
            byArray2 = new byte[n3];
            recordStore.getRecord(1, byArray2, 0);
        } else {
            recordStore.setRecord(1, byArray, 0, byArray.length);
        }
        h.a(recordStore);
        return byArray2;
    }

    private static void b() {
        ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
        DataOutputStream dataOutputStream = new DataOutputStream(byteArrayOutputStream);
        int n2 = c.size();
        Enumeration enumeration = c.keys();
        try {
            dataOutputStream.writeInt(n2);
            while (enumeration.hasMoreElements()) {
                String string = (String)enumeration.nextElement();
                int n3 = (Integer)c.get(string);
                dataOutputStream.writeUTF(string);
                dataOutputStream.writeInt(n3);
            }
            byte[] byArray = byteArrayOutputStream.toByteArray();
            h.a(1, byArray, "qqpay");
            dataOutputStream.close();
            byteArrayOutputStream.close();
            return;
        }
        catch (Exception exception) {
            Exception exception2 = exception;
            exception.printStackTrace();
            return;
        }
    }

    private static void c() {
        Object object = h.a(1, null, "qqpay");
        ByteArrayInputStream byteArrayInputStream = new ByteArrayInputStream((byte[])object);
        DataInputStream dataInputStream = new DataInputStream(byteArrayInputStream);
        int n2 = dataInputStream.readInt();
        for (int i2 = 0; i2 < n2; ++i2) {
            object = dataInputStream.readUTF();
            int n3 = dataInputStream.readInt();
            c.put(object, new Integer(n3));
        }
        dataInputStream.close();
        byteArrayInputStream.close();
    }

    public static void b(String string, int n2) {
        c.put(string, new Integer(n2));
        h.b();
    }

    public static void a(int n2, int n3, int n4, int n5, Font font) {
        o = -6;
        p = -7;
        A = n4;
        B = n5;
        C = font;
    }

    public final void a(Graphics graphics) {
        if (this.k != this.j) {
            String[] stringArray;
            int n2 = A - 15;
            Font font = C;
            Object object = this.j;
            Object object2 = this;
            if (object == null || font == null) {
                stringArray = null;
            } else {
                object2 = new StringBuffer((String)object);
                char[] cArray = ((String)object).toCharArray();
                object = cArray;
                int n3 = cArray.length;
                int n4 = 0;
                int n5 = 0;
                for (int i2 = 0; i2 < n3; ++i2) {
                    if (object[i2] == 10) {
                        n4 = 0;
                        continue;
                    }
                    if ((n4 += font.charWidth((char)object[i2])) <= n2) continue;
                    ((StringBuffer)object2).insert(i2 + n5, '\n');
                    ++n5;
                    n4 = font.charWidth((char)object[i2]);
                }
                ((StringBuffer)object2).append('\n');
                stringArray = h.a(((StringBuffer)object2).toString(), '\n');
            }
            this.l = stringArray;
            this.k = this.j;
            this.D = 0;
        }
        int n6 = C.getHeight();
        graphics.setFont(C);
        graphics.setColor(614513);
        graphics.fillRect(0, 0, A, B);
        graphics.setColor(0x4477C4);
        graphics.drawRect(1, 1, A - 3, B - 3);
        graphics.drawLine(1, B - n6 - 7, A - 2, B - n6 - 7);
        graphics.drawLine(1, B - n6 - 5, A - 2, B - n6 - 5);
        graphics.setColor(0);
        graphics.drawLine(1, B - n6 - 6, A - 2, B - n6 - 6);
        graphics.drawRect(0, 0, A - 1, B - 1);
        graphics.setColor(0xFFFFFF);
        int n7 = this.D + 6;
        graphics.setClip(5, 5, A - 10, B - n6 - 13);
        for (int i3 = 0; i3 < this.l.length; ++i3) {
            if (n7 < -n6) {
                n7 += n6;
                continue;
            }
            graphics.drawString(this.l[i3], 6, n7, 20);
            if ((n7 += n6) > B - n6 - 5) break;
        }
        graphics.setClip(0, 0, A, B);
        graphics.setColor(3862373);
        if (this.D < 0) {
            h.a(graphics, A - 7, 5, A - 10, 10, A - 4, 10);
        }
        if (this.D + this.l.length * n6 > B - n6 - 13) {
            h.a(graphics, A - 7, B - n6 - 12, A - 10, B - n6 - 17, A - 4, B - n6 - 17);
        }
        graphics.setColor(7130831);
        if (this.m != null) {
            graphics.drawString(this.m, 5, B - 3, 36);
        }
        if (this.n != null) {
            graphics.drawString(this.n, A - 5, B - 3, 40);
        }
    }

    private static void a(Graphics graphics, int n2, int n3, int n4, int n5, int n6, int n7) {
        graphics.drawLine(n2, n3, n4, n5);
        graphics.drawLine(n6, n7, n4, n5);
        graphics.drawLine(n2, n3, n6, n7);
    }

    private static String[] a(String objectArray, char c2) {
        int n2;
        if (objectArray == null || "".equals(objectArray)) {
            return null;
        }
        Vector<String> vector = new Vector<String>();
        int n3 = 0;
        int n4 = objectArray.length();
        while (n3 < n4 && (n2 = objectArray.indexOf(10, n3)) != -1) {
            if (n2 == n3) {
                vector.addElement("");
            } else {
                vector.addElement(objectArray.substring(n3, n2));
            }
            n3 = n2 + 1;
        }
        if (n3 < n4) {
            vector.addElement(objectArray.substring(n3));
        }
        objectArray = new String[vector.size()];
        vector.copyInto(objectArray);
        return objectArray;
    }

    private static boolean b(String string, String string2) {
        return true;
    }

    public static boolean a(MIDlet object, Canvas object2, String string, String string2, String string3, String string4, int n2) {
        if (h.a(string3, n2)) {
            return true;
        }
        if (a == null) {
            a = new h((MIDlet)object, (Canvas)object2);
        }
        object2 = string;
        object = a;
        a.e = false;
        ((h)object).f = false;
        ((h)object).i = true;
        ((h)object).x = string3;
        ((h)object).y = string4;
        ((h)object).h = h.b(string3);
        ((h)object).z = n2;
        ((h)object).r = string2;
        ((h)object).v = n2 % 200 != 0 ? 100 : 200;
        v0 /* !! */ .i = true;
        new Thread((Runnable)object).start();
        object = a;
        int n3 = ((h)object).h / ((h)object).v;
        int n4 = (((h)object).z - ((h)object).h) / ((h)object).v;
        ((h)object).j = ((h)object).h > 0 && ((h)object).h < ((h)object).z ? "\u60a8\u5df2\u53d1\u9001 " + n3 + " \u6761\u77ed\u4fe1\uff0c\u8fd8\u9700\u8981\u53d1\u9001" + n4 + "\u6761\u77ed\u4fe1\uff0c\u4fe1\u606f\u8d39" + ((h)object).v / 100 + "\u5143/\u6761(\u4e0d\u542b\u901a\u4fe1\u8d39)\n\u662f\u5426\u652f\u4ed8?" : "\u60a8\u9700\u8981\u652f\u4ed8\u4fe1\u606f\u8d39 " + ((h)object).z / 100 + " \u5143\uff0c\u9700\u53d1\u9001 " + n4 + " \u6761\u77ed\u4fe1\uff0c" + ((h)object).v / 100 + "\u5143/\u6761(\u4e0d\u542b\u901a\u4fe1\u8d39)\n\u662f\u5426\u652f\u4ed8?";
        super.b(23);
        h.a.j = string + "\n" + h.a.j;
        b = true;
        while (!h.a.e) {
            h.a(500L);
        }
        b = false;
        return h.a.f;
    }

    static {
        Object object = "qqpay";
        boolean bl = false;
        RecordStore recordStore = null;
        try {
            h.c();
        }
        catch (Exception exception) {
            bl = true;
        }
        if (bl) {
            try {
                recordStore = RecordStore.openRecordStore((String)object, (boolean)true);
                recordStore.addRecord(new byte[]{0}, 0, 1);
            }
            catch (Exception exception) {
                object = exception;
                exception.printStackTrace();
            }
            h.a(recordStore);
            h.b();
        }
        o = -6;
        p = -7;
        q = 0;
    }
}


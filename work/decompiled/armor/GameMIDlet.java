/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.midlet.MIDlet
 */
import javax.microedition.midlet.MIDlet;

public class GameMIDlet
extends MIDlet {
    public static m a;
    public static GameMIDlet b;

    protected void startApp() {
        if (a == null) {
            b = this;
            a = new m(this);
            return;
        }
        a.showNotify();
    }

    protected void pauseApp() {
        if (a != null) {
            a.hideNotify();
        }
    }

    protected void destroyApp(boolean bl) {
        this.notifyDestroyed();
    }
}


/*
 * Decompiled with CFR 0.152.
 * 
 * Could not load the following classes:
 *  javax.microedition.midlet.MIDlet
 */
import javax.microedition.midlet.MIDlet;

public class GameMIDlet
extends MIDlet {
    public static l a;
    public static GameMIDlet b;

    protected void startApp() {
        if (a == null) {
            b = this;
            a = new l(this);
        }
    }

    protected void pauseApp() {
    }

    protected void destroyApp(boolean bl) {
        this.notifyDestroyed();
    }
}


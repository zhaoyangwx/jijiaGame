using Jijia.Desktop;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
class Probe
{
    [DllImport("winmm.dll", CharSet=CharSet.Unicode)] static extern uint mciSendStringW(string command, StringBuilder output, int size, IntPtr callback);
    static string Query(string command) {
        var worker=typeof(LegacyMusic).GetNestedType("MidiWorker",System.Reflection.BindingFlags.NonPublic)!;
        var dispatcher=(Control?)worker.GetField("dispatcher",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!.GetValue(null);
        if(dispatcher==null) return "closed";
        return (string)dispatcher.Invoke(()=>ReadOnDeviceThread(command));
    }
    static string ReadOnDeviceThread(string command) { var text=new StringBuilder(512); return mciSendStringW(command,text,512,IntPtr.Zero)==0?text.ToString():"closed"; }
    static void Verify(string file) {
        for(int i=0;i<240;i++) { Application.DoEvents();
          if(file=="closed" ? Query("status jijiaMusic mode")=="closed" : Query("status jijiaMusic mode")=="playing" && Path.GetFileName(Query("info jijiaMusic file")).Equals(file+".mid",StringComparison.OrdinalIgnoreCase)) return;
          Thread.Sleep(25); }
        throw new Exception("Expected "+file+"; got "+Query("info jijiaMusic file")+" / "+Query("status jijiaMusic mode")); }
    static void Check(string name, Action action, string file) { var t=Stopwatch.StartNew(); action(); t.Stop(); Console.WriteLine(name+" dispatch ms="+t.Elapsed.TotalMilliseconds.ToString("F1")); Verify(file); }
    [STAThread] static void Main(string[] args) { using var menu=new LegacyMusic(args[0]);Check("menu",menu.Show,"title"); var field=new LegacyMusic(args[0]);field.Select("p");Check("battle",field.Show,"p");Check("enemy",()=>field.Select("e"),"e");Check("ally",()=>field.Select("p"),"p");Check("rapid",()=>{field.Select("e");field.Select("win");field.Select("over");},"over");Check("mute",()=>LegacyMusic.SetEnabled(false),"closed");Check("unmute",()=>LegacyMusic.SetEnabled(true),"over");Check("return",field.Dispose,"title");Check("exit",menu.Dispose,"closed");
    using var tiny=new LegacyMusic(Path.GetFullPath("work/music57-after/short"));
    Check("short loop",tiny.Show,"title");Thread.Sleep(1700);Verify("title");
    Check("short result",()=>tiny.Select("win"),"win");Thread.Sleep(1700);
    if(Query("status jijiaMusic mode")!="stopped")throw new Exception("result should play only once");
    Console.WriteLine("verified loop and single play"); }
}

using Jijia.Desktop;
using System.Runtime.InteropServices;
using System.Text;
class Probe
{
    [DllImport("winmm.dll", CharSet=CharSet.Unicode)] static extern uint mciSendStringW(string command, StringBuilder output, int count, IntPtr callback);
    static string Status(string prop) { var s=new StringBuilder(512); uint e=mciSendStringW("status jijiaMusic "+prop,s,512,IntPtr.Zero); return e==0?s.ToString():"closed"; }
    static void Expect(string name, string expected) { for(int i=0;i<60;i++) { Application.DoEvents(); if(Status("mode")==expected){ Console.WriteLine(name+" "+expected);return;} Thread.Sleep(50); } throw new Exception(name+" "+Status("mode")); }
    [STAThread] static void Main(string[] args) { using var menu=new LegacyMusic(args[0]); menu.Show(); Expect("title","playing"); menu.Select("world"); Expect("world","playing"); using(var field=new LegacyMusic(args[0])){field.Select("p");field.Show();Expect("p","playing"); field.Select("e");Expect("e","playing"); LegacyMusic.SetEnabled(false);Expect("mute","closed"); LegacyMusic.SetEnabled(true);Expect("unmute","playing");field.Select("win");Expect("win","playing");field.Select("over");Expect("over","playing");}Expect("return to menu","playing"); }
}

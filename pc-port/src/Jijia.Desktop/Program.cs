namespace Jijia.Desktop;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        bool diagnosingMenu = args.Contains("--menu-smoke");
        Application.SetUnhandledExceptionMode(diagnosingMenu ? UnhandledExceptionMode.CatchException : UnhandledExceptionMode.ThrowException);
        ApplicationConfiguration.Initialize();
        string? projectArgument = args.FirstOrDefault(a => !a.StartsWith("--", StringComparison.Ordinal));
        string project = projectArgument != null ? Path.GetFullPath(projectArgument) : FindProject();
        if (diagnosingMenu)
            Application.ThreadException += (_, error) =>
            {
                File.WriteAllText(Path.Combine(project, "outputs", "menu-smoke-error.txt"), error.Exception.ToString());
                Environment.Exit(1);
            };
        if (!Directory.Exists(Path.Combine(project, "content", "maps")))
        {
            MessageBox.Show("请先运行 scripts/import.ps1 导入原始资源。", "缺少资源"); return;
        }
        if (!args.Any(a => a.EndsWith("smoke", StringComparison.Ordinal))) LegacyMusic.Initialize(project);
        try { Application.Run(args.Contains("--tactical-smoke") || args.Contains("--battle") ? new TacticalForm(project, args.Contains("--tactical-smoke")) : args.Contains("--smoke") || args.Contains("--workbench") ? new MainForm(project, args.Contains("--smoke")) : new StartMenu(project, args.Contains("--menu-smoke"))); }
        catch (Exception ex)
        {
            Directory.CreateDirectory(Path.Combine(project, "outputs"));
            File.WriteAllText(Path.Combine(project, "outputs", "startup-error.txt"), ex.ToString());
            Environment.ExitCode = 1;
            if (!args.Any(a => a.Contains("smoke"))) MessageBox.Show(ex.Message, "工作台启动失败");
        }
        finally { LegacyMusic.Shutdown(); }
    }
    static string FindProject()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null) { if (File.Exists(Path.Combine(dir.FullName, "NuGet.Config"))) return dir.FullName; dir = dir.Parent; }
        return Environment.CurrentDirectory;
    }
}

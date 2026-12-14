using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;

Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
string project = args[0];
foreach (var version in args.Skip(1))
{
    var path = Path.Combine(project, "outputs", "app-v" + version);
    var sandbox = new AssemblyLoadContext(version, isCollectible: true);
    sandbox.Resolving += (load, name) => {
        string candidate = Path.Combine(path, name.Name + ".dll");
        return File.Exists(candidate) ? load.LoadFromAssemblyPath(candidate) : null;
    };
    var desktop = sandbox.LoadFromAssemblyPath(Path.Combine(path, "Jijia.Desktop.dll"));
    var main = desktop.GetType("Jijia.Desktop.StartMenu", true);
    var tactical = desktop.GetType("Jijia.Desktop.TacticalForm", true);
    using var menu = (Form)main.GetConstructors().Single().Invoke(new object[] { project, false });
    var constructor = tactical.GetConstructors().Single();
    var parameters = constructor.GetParameters().Select(p => p.DefaultValue).ToArray();
    parameters[0] = project;
    using var game = (Form)constructor.Invoke(parameters);
    var canvas = (Control)tactical.GetField("canvas", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(game);
    var type = canvas.GetType();
    canvas.Dock = DockStyle.None;
    canvas.Size = new(1100, 780);
    type.GetMethod("Fit").Invoke(canvas, null);
    type.GetMethod("SetScale").Invoke(canvas, new object[] { 4 });
    using var image = new Bitmap(canvas.Width, canvas.Height);
    for (int i = 0; i < 12; i++) canvas.DrawToBitmap(image, canvas.ClientRectangle);
    var middle = image.GetPixel(image.Width / 2, image.Height / 2);
    if (middle.ToArgb() == canvas.BackColor.ToArgb()) throw new InvalidOperationException("Probe did not draw the battlefield");
    var process = Process.GetCurrentProcess();
    using var menuImage = new Bitmap(menu.Width, menu.Height);
    for (int i = 0; i < 5; i++) menu.DrawToBitmap(menuImage, new Rectangle(Point.Empty, menuImage.Size));
    var menuCpu = process.TotalProcessorTime;
    var menuWatch = Stopwatch.StartNew();
    for (int i = 0; i < 30; i++) menu.DrawToBitmap(menuImage, new Rectangle(Point.Empty, menuImage.Size));
    var menuTiming = $"30 menu draws CPU {(process.TotalProcessorTime - menuCpu).TotalMilliseconds:0}ms wall {menuWatch.ElapsedMilliseconds}ms";
    var cpu = process.TotalProcessorTime;
    var watch = Stopwatch.StartNew();
    for (int i = 0; i < 100; i++) canvas.DrawToBitmap(image, canvas.ClientRectangle);
    Console.WriteLine($"{version} workbench {menu.Width}x{menu.Height}, {menuTiming}; 100 battle draws CPU {(process.TotalProcessorTime - cpu).TotalMilliseconds:0}ms wall {watch.ElapsedMilliseconds}ms");
}


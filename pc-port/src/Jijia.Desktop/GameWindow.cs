namespace Jijia.Desktop;

public class GameWindow : Form
{
    private static readonly Icon OriginalIcon = LoadIcon();

    public GameWindow() => Icon = OriginalIcon;

    private static Icon LoadIcon()
    {
        using var source = typeof(GameWindow).Assembly.GetManifestResourceStream("Jijia.Desktop.OriginalGame.ico")
            ?? throw new InvalidOperationException("缺少原版游戏图标。");
        return new Icon(source);
    }
}

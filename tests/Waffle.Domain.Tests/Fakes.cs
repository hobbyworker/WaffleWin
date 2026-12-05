namespace Waffle.Domain.Tests;

/// <summary>Three displays: 1440 × 900 on the left (negative x), the primary 1920 × 1080, 1080 × 1920 on the right, raised.</summary>
internal static class Displays
{
    public static readonly DisplayScreen Left = new(
        "left", new Rect(-1440, 180, 1440, 900), new Rect(-1440, 180, 1440, 900));

    /// <summary>The work area leaves 25 at the top, as a top taskbar would.</summary>
    public static readonly DisplayScreen Primary = new(
        "primary", new Rect(0, 0, 1920, 1080), new Rect(0, 25, 1920, 1055));

    public static readonly DisplayScreen Right = new(
        "right", new Rect(1920, -400, 1080, 1920), new Rect(1920, -400, 1080, 1920));

    public static readonly IReadOnlyList<DisplayScreen> All = [Primary, Right, Left];
}

/// <summary>One window, which the "app" may bend as it moves.</summary>
internal sealed class FakeWindows(Rect? initial) : IWindowGateway
{
    private static readonly WindowHandle Handle = new(42);

    public Rect? Frame { get; set; } = initial;

    /// <summary>How the app bends a requested frame. As asked, by default.</summary>
    public Func<Rect, Rect> Constrain { get; set; } = asked => asked;

    public TargetWindow? FrontmostWindow() => Frame is { } frame ? new TargetWindow(Handle, frame) : null;

    /// <summary>The one window is under every point it covers.</summary>
    public TargetWindow? WindowAt(Point point) =>
        Frame is { } frame && frame.Contains(point) ? new TargetWindow(Handle, frame) : null;

    public Rect? FrameOf(WindowHandle window) => window == Handle ? Frame : null;

    /// <summary>The name the window's app goes by.</summary>
    public string AppName { get; set; } = "Notes";

    public AppDescription AppOf(WindowHandle window, int iconSize) => new(AppName, new AppIcon(iconSize, iconSize, []));

    public string? AppNameOf(WindowHandle window) => window == Handle ? AppName : null;

    public Rect? SetFrame(Rect frame, WindowHandle window)
    {
        if (window != Handle || Frame is null)
        {
            return null;
        }
        Frame = Constrain(frame);
        return Frame;
    }

    public void WatchFrontWindow(Action changed)
    {
    }

    public void StopWatchingFrontWindow()
    {
    }
}

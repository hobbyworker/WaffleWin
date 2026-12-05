namespace Waffle.Domain.UseCases;

/// <summary>What became of a placement.</summary>
public abstract record PlacementOutcome
{
    private PlacementOutcome()
    {
    }

    /// <summary>The window took <paramref name="Frame"/> — apps may hold their size to a minimum or a step.</summary>
    public sealed record Placed(Rect Frame) : PlacementOutcome;

    /// <summary>There was no window to move.</summary>
    public sealed record NoWindow : PlacementOutcome;

    /// <summary>The window wouldn't move.</summary>
    public sealed record Failed : PlacementOutcome;
}

/// <summary>A placement as it went — what became of it, and what it was asked and found, which the developer log tells.</summary>
/// <param name="Grid">The grid, and <paramref name="Area"/> the area on it as the grid takes it.</param>
/// <param name="AppName">The window's app, as its file names it — null with no window, or none to read.</param>
/// <param name="WorkArea">The work area of the screen the area stands on — null when no screen was found.</param>
/// <param name="From">Where the window was — null with no window.</param>
/// <param name="To">Where it was sent — null when it wasn't. Where it ended up is the outcome's.</param>
public sealed record PlacementReport(
    PlacementOutcome Outcome, GridSize Grid, GridArea Area, string? AppName = null, Rect? WorkArea = null,
    Rect? From = null, Rect? To = null);

/// <summary>
/// The grid stands for one screen; an area picked on it sends the front window there, with Settings ▸ Margins like every
/// placement.
/// </summary>
public sealed class PlaceWindowUseCase(IWindowGateway windows, IScreenGateway screens, GridSettings settings)
{
    /// <summary>The screen the panel stands for, and the window it would move.</summary>
    public sealed record Context(DisplayScreen Screen, TargetWindow? Window);

    /// <summary>The front window and its screen — or, with no window, the screen under the pointer.</summary>
    public Context? CurrentContext()
    {
        var all = screens.Screens();
        var window = windows.FrontmostWindow();
        var screen = (window is { } front ? ScreenArrangement.ScreenContaining(front.Frame, all) : null)
            ?? ScreenArrangement.ScreenContaining(screens.PointerLocation(), all);
        return screen is null ? null : new Context(screen, window);
    }

    /// <summary>The window's app, for the panel's header — its icon <paramref name="iconSize"/> pixels square.</summary>
    public AppDescription AppOf(TargetWindow window, int iconSize) => windows.AppOf(window.Handle, iconSize);

    /// <summary>A panel kept open follows the user; read <see cref="CurrentContext"/> again for the new window.</summary>
    public void WatchFrontWindow(Action changed) => windows.WatchFrontWindow(changed);

    public void StopWatchingFrontWindow() => windows.StopWatchingFrontWindow();

    /// <summary>Where <paramref name="area"/> would put a window — for the preview while choosing.</summary>
    public Rect FrameFor(GridArea area, GridSize grid, DisplayScreen screen) => FrameFor(area, grid, screen, settings.Margins);

    /// <summary>The frame <paramref name="area"/> gives on <paramref name="screen"/>, the margins in device-independent pixels.</summary>
    public static Rect FrameFor(GridArea area, GridSize grid, DisplayScreen screen, GridMargins margins) =>
        GridGeometry.Frame(area, grid, screen.WorkArea, margins.Scaled(screen.Scale));

    /// <summary>Sends the front window — whichever it is now, not when the panel opened — to <paramref name="area"/>.</summary>
    public PlacementReport Execute(GridArea area, GridSize grid, DisplayScreen screen)
    {
        if (windows.FrontmostWindow() is not { } window)
        {
            return new PlacementReport(new PlacementOutcome.NoWindow(), grid, area, WorkArea: screen.WorkArea);
        }
        var target = FrameFor(area, grid, screen);
        var result = windows.SetFrame(target, window.Handle);
        return new PlacementReport(
            result is { } frame ? new PlacementOutcome.Placed(frame) : new PlacementOutcome.Failed(), grid, area,
            windows.AppNameOf(window.Handle), screen.WorkArea, window.Frame, target);
    }
}

/// <summary>
/// A layout shortcut sends the front window to its area; with cycling, pressing it again moves the window to the
/// next screen — same shortcut, same window, still where it was left. The margins and cycling are Settings'.
/// </summary>
public sealed class ApplyLayoutShortcutUseCase(IWindowGateway windows, IScreenGateway screens, GridSettings settings)
{
    /// <summary>How far a window may be from where it was left and still count as left there — apps round.</summary>
    public const double Tolerance = 2;

    /// <summary>The frame the window took, not the one asked for: an app that rounds its size would never match.</summary>
    private sealed record Placement(Guid ShortcutId, WindowHandle Window, string ScreenId, Rect Frame);

    private Placement? last;

    /// <summary>
    /// Sends the front window to <paramref name="shortcut"/>'s area — or, with cycling on and the same window still where
    /// this left it, to the same area on the next screen.
    /// </summary>
    public PlacementReport Execute(LayoutShortcut shortcut)
    {
        var area = shortcut.Area.ClampedTo(shortcut.Grid) ?? shortcut.Grid.Everything;
        if (windows.FrontmostWindow() is not { } window)
        {
            last = null;
            return new PlacementReport(new PlacementOutcome.NoWindow(), shortcut.Grid, area);
        }
        var appName = windows.AppNameOf(window.Handle);
        var all = screens.Screens();
        if (ScreenArrangement.ScreenContaining(window.Frame, all) is not { } screen)
        {
            return new PlacementReport(new PlacementOutcome.Failed(), shortcut.Grid, area, appName, From: window.Frame);
        }
        if (settings.CyclesScreens && last is { } previous && previous.ShortcutId == shortcut.Id
            && previous.Window == window.Handle && IsClose(window.Frame, previous.Frame)
            && ScreenArrangement.ScreenAfter(previous.ScreenId, all) is { } next)
        {
            screen = next;
        }

        var target = PlaceWindowUseCase.FrameFor(area, shortcut.Grid, screen, settings.Margins);
        PlacementReport Report(PlacementOutcome outcome) =>
            new(outcome, shortcut.Grid, area, appName, screen.WorkArea, window.Frame, target);
        if (windows.SetFrame(target, window.Handle) is not { } result)
        {
            last = null;
            return Report(new PlacementOutcome.Failed());
        }
        last = new Placement(shortcut.Id, window.Handle, screen.Id, result);
        return Report(new PlacementOutcome.Placed(result));
    }

    public static bool IsClose(Rect a, Rect b) =>
        Math.Abs(a.MinX - b.MinX) <= Tolerance && Math.Abs(a.MinY - b.MinY) <= Tolerance
        && Math.Abs(a.Width - b.Width) <= Tolerance && Math.Abs(a.Height - b.Height) <= Tolerance;
}

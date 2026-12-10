namespace Waffle.Presentation.Tests;

/// <summary>Two displays: the primary at 100 %, and a larger one on its right at 150 %.</summary>
internal static class Displays
{
    public static readonly DisplayScreen Primary = new(
        "primary", new Rect(0, 0, 1920, 1080), new Rect(0, 0, 1920, 1032));

    public static readonly DisplayScreen Second = new(
        "second", new Rect(1920, 0, 2560, 1440), new Rect(1920, 0, 2560, 1392), 1.5);
}

/// <summary>Says no, counted.</summary>
internal sealed class FakeFeedback : IFailureFeedback, IPlacementNotice
{
    public int Noes { get; private set; }

    /// <summary>Windows that went where they were asked.</summary>
    public int Placements { get; private set; }

    public void SayNo() => Noes++;

    public void Placed() => Placements++;
}

/// <summary>What hears of each window placed from outside the repository — counted, with the answer a test sets.</summary>
internal sealed class FakeNoticeSource : IPanelNoticeSource
{
    public int Placements { get; private set; }

    /// <summary>Whether a window placed brings the panel a notice.</summary>
    public bool Brings { get; set; }

    public bool Placed()
    {
        Placements++;
        return Brings;
    }

    /// <summary>Whether a notice still waiting is wanted when the panel opens.</summary>
    public bool Wanted { get; set; } = true;

    public bool StillWanted() => Wanted;
}

/// <summary>The window in front, which a test can swap as a click on another window would, and the moves asked for.</summary>
internal sealed class FakeWindows : IWindowGateway
{
    public TargetWindow? Front { get; set; }

    /// <summary>The app won't be moved.</summary>
    public bool Refuses { get; set; }

    public Action? Watcher { get; private set; }

    public List<(Rect Frame, WindowHandle Window)> Moves { get; } = [];

    public TargetWindow? FrontmostWindow() => Front;

    /// <summary>The window under every point — the one a drag would move.</summary>
    public TargetWindow? Under { get; set; }

    public TargetWindow? WindowAt(Point point) => Under;

    public Rect? FrameOf(WindowHandle window) =>
        Front is { } front && front.Handle == window ? front.Frame
        : Under is { } under && under.Handle == window ? under.Frame
        : null;

    /// <summary>"app 2 at 27": the window's handle, and the size its icon was asked for at.</summary>
    public AppDescription AppOf(WindowHandle window, int iconSize) => new($"app {window.Value} at {iconSize}", null);

    public string? AppNameOf(WindowHandle window) => $"app {window.Value}";

    public Rect? SetFrame(Rect frame, WindowHandle window)
    {
        if (Refuses)
        {
            return null;
        }
        Moves.Add((frame, window));
        return frame;
    }

    public void WatchFrontWindow(Action changed) => Watcher = changed;

    public void StopWatchingFrontWindow() => Watcher = null;

    public void BringForward(TargetWindow? window)
    {
        Front = window;
        Watcher?.Invoke();
    }
}

/// <summary>The panel as the model sees it: what it was last told to show, and what it was asked to do.</summary>
internal sealed class FakePanelView : IGridPanelView
{
    public bool IsVisible { get; private set; }

    public IGridPanelEvents Events { get; private set; } = null!;

    public GridPanelState? State { get; private set; }

    public Rect? Preview { get; private set; }

    public List<string> Calls { get; } = [];

    public void Bind(IGridPanelEvents events) => Events = events;

    public void Present(GridPanelState state)
    {
        IsVisible = true;
        State = state;
        Calls.Add("present");
    }

    public void Relocate(GridPanelState state)
    {
        State = state;
        Calls.Add("relocate");
    }

    public void Update(GridPanelState state)
    {
        State = state;
        Calls.Add("update");
    }

    public void CancelSelection() => Calls.Add("cancel");

    public void Dismiss()
    {
        IsVisible = false;
        Calls.Add("dismiss");
    }

    public void ShowPreview(Rect frame) => Preview = frame;

    public void HidePreview() => Preview = null;
}

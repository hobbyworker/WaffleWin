namespace Waffle.Domain.Repositories;

// What the use cases need from the outside world, as interfaces; the data layer implements them. Only the use cases
// call them — the presentation goes through a use case.

/// <summary>Other apps' windows: reading where they are, and moving them.</summary>
public interface IWindowGateway
{
    /// <summary>The foreground window of an app that isn't this one, if it can be read.</summary>
    TargetWindow? FrontmostWindow();

    /// <summary>Another app's window under <paramref name="point"/> — the one a drag starting there would move.</summary>
    TargetWindow? WindowAt(Point point);

    /// <summary>Where the window is now.</summary>
    Rect? FrameOf(WindowHandle window);

    /// <summary>
    /// Moves the window so that what shows of it fills <paramref name="frame"/>. Returns the frame it took — apps
    /// may hold their size to a minimum or a step — or null if it couldn't be moved at all.
    /// </summary>
    Rect? SetFrame(Rect frame, WindowHandle window);

    /// <summary>The window's app — its name, and its icon <paramref name="iconSize"/> pixels square.</summary>
    AppDescription AppOf(WindowHandle window, int iconSize);

    /// <summary>
    /// The window's app as its file names it — its description, else the file's name; never a window's title. Null when
    /// it can't be read.
    /// </summary>
    string? AppNameOf(WindowHandle window);

    /// <summary>
    /// Calls <paramref name="changed"/> whenever the front window may have become another one, until
    /// <see cref="StopWatchingFrontWindow"/>. This app's own windows don't count; one watcher at a time.
    /// </summary>
    void WatchFrontWindow(Action changed);

    void StopWatchingFrontWindow();
}

/// <summary>The displays, and the pointer among them.</summary>
public interface IScreenGateway
{
    IReadOnlyList<DisplayScreen> Screens();

    Point PointerLocation();
}

/// <summary>The system's own window snapping — what the corner palette follows rather than guesses at.</summary>
public interface ISystemTilingGateway
{
    /// <summary>
    /// Whether the system keeps <paramref name="spot"/> to itself — a window dragged there gets a feature of the system's
    /// own, so the corner palette doesn't open there. A fact of the system, not a choice: the same whatever its switches.
    /// </summary>
    bool KeepsToItself(ScreenSpot spot);

    /// <summary>Notes what is already on screen, so that a preview is one that comes up afterwards.</summary>
    void BeginWatching();

    /// <summary>Where the system's snap preview is, if one has come up since <see cref="BeginWatching"/>.</summary>
    Rect? Preview();
}

/// <summary>
/// Another app's window being moved by the mouse: told when the move begins and when it ends, whatever app the window
/// is. Moves made from the keyboard are left out — there is no drag for the corner palette to follow.
/// </summary>
public interface IWindowMoveWatcher
{
    event Action? Started;

    event Action? Ended;
}

/// <summary>The saved layouts, in the order the list shows them.</summary>
public interface ILayoutShortcutRepository
{
    /// <summary>
    /// The kept layouts; nothing kept is none. A layout that can't be read is left out, and so is all of it when the list
    /// itself can't be — <see cref="KeptList{T}.HasUnreadable"/> says so.
    /// </summary>
    KeptList<LayoutShortcut> Load();

    void Save(IReadOnlyList<LayoutShortcut> layouts);

    /// <summary>
    /// Keeps what is kept now, as it is, under a name of its own on this PC — so that a save doesn't replace what couldn't
    /// be read. Once for the same value.
    /// </summary>
    void KeepAside();
}

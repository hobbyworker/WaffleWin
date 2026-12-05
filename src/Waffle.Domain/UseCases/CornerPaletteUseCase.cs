namespace Waffle.Domain.UseCases;

/// <summary>A spot the drag is at, its screen, and whether the system's snap preview is what says so.</summary>
public readonly record struct SpotFound(ScreenSpot Spot, DisplayScreen Screen, bool BySystem);

/// <summary>
/// A window dragged to a screen corner — or the middle of the left, right or top edge — and held there can be let go
/// over one of the places that spot offers, with Settings ▸ Margins like every placement. Letting go at once is the
/// system's own snapping and none of this.
/// </summary>
public sealed class CornerPaletteUseCase(
    IWindowGateway windows, IScreenGateway screens, ISystemTilingGateway tiling, IWindowMoveWatcher moves,
    CornerPaletteSettings settings, GridSettings grid)
{
    /// <summary>How far a window may drift without counting as moved or resized — apps round.</summary>
    public const double Tolerance = 2;

    /// <summary>How far below a window's top edge its title bar can reach.</summary>
    public const double TitleBand = 52;

    /// <summary>The strip along a window's edges that resizes it rather than moving it.</summary>
    public const double EdgeBand = 4;

    /// <summary>The window under the pointer when the drag began, as it was then.</summary>
    private TargetWindow? held;

    /// <summary>Where on <see cref="held"/> the drag began.</summary>
    private Point? pressedAt;

    /// <summary>The window the drag began on, while the drag lasts.</summary>
    public TargetWindow? HeldWindow => held;

    /// <summary>Whether the system is showing its snap preview — letting go now is the system's to handle.</summary>
    public bool SystemPreviewShows => tiling.Preview() is not null;

    /// <summary>Settings ▸ Corner's switch.</summary>
    public bool IsEnabled => settings.IsEnabled;

    /// <summary>Whether a window let go over a tile shows where it will land first — Settings ▸ Grid's preview.</summary>
    public bool ShowsResizePreview => grid.ShowsResizePreview;

    /// <summary>A setting may have changed — the switch among them.</summary>
    public event Action? SettingsChanged
    {
        add => settings.Changed += value;
        remove => settings.Changed -= value;
    }

    public Point Pointer() => screens.PointerLocation();

    /// <summary>Calls <paramref name="started"/> when another app's window begins to move under the mouse, and <paramref name="ended"/> when the move ends.</summary>
    public void WatchMoves(Action started, Action ended)
    {
        moves.Started += started;
        moves.Ended += ended;
    }

    /// <summary>
    /// Whether the palette can open at <paramref name="spot"/> at all — not where the system keeps the spot for its own
    /// snapping. Settings ▸ Corner leaves such a spot out.
    /// </summary>
    public bool Offers(ScreenSpot spot) => !tiling.KeepsToItself(spot);

    /// <summary>What <paramref name="spot"/> offers, in the order it opens out.</summary>
    public IReadOnlyList<CornerPaletteItem> Places(ScreenSpot spot) => settings.Items(spot);

    /// <summary>Whether holding at <paramref name="spot"/> opens anything.</summary>
    public bool Opens(ScreenSpot spot) => CornerPalette.Opens(Places(spot), spot);

    /// <summary>A drag began at <paramref name="point"/>: remember the window under it, if there is one.</summary>
    public bool DragBegan(Point point)
    {
        held = windows.WindowAt(point);
        pressedAt = held is null ? null : point;
        if (held is not null)
        {
            tiling.BeginWatching();
        }
        return held is not null;
    }

    public void DragEnded()
    {
        held = null;
        pressedAt = null;
    }

    /// <summary>
    /// Where the drag is, as far as the palette goes. Where the system snaps, the spot whose snap preview it is
    /// showing — so the palette never comes before the system, nor anywhere the system doesn't. Where the system
    /// doesn't snap (snapping switched off), the spot the pointer is up against.
    /// </summary>
    public SpotFound? SpotAt(Point pointer)
    {
        var all = screens.Screens();
        if (tiling.Preview() is { } preview && CornerPalette.SpotForPreview(preview, all) is { } shown)
        {
            return new SpotFound(shown.Spot, shown.Screen, BySystem: true);
        }
        if (CornerPalette.SpotAt(pointer, all) is { } found && !tiling.KeepsToItself(found.Spot))
        {
            return new SpotFound(found.Spot, found.Screen, BySystem: false);
        }
        return null;
    }

    /// <summary>
    /// Whether the drag is moving the window it began on, now that the pointer rests at <paramref name="spot"/> of
    /// <paramref name="screen"/>. Mostly the window is somewhere else by then. Its size may have changed on the way —
    /// a snapped window gets its old size back as soon as it is dragged away — and a resize is told apart by the
    /// edges it leaves in place, one on each axis. A window up against the top of the work area can't go any higher,
    /// though: dragged by its title bar to a top spot, it may not have moved at all. A drag that selects text in the
    /// window or carries a file out of it leaves the window as it was.
    /// </summary>
    public bool IsMovingHeldWindow(ScreenSpot spot, DisplayScreen screen)
    {
        if (held is not { } window || windows.FrameOf(window.Handle) is not { } now)
        {
            return false;
        }
        var was = window.Frame;
        var tolerance = Tolerance * screen.Scale;
        bool Same(double a, double b) => Math.Abs(a - b) <= tolerance;
        var moved = !Same(now.MinX, was.MinX) || !Same(now.MinY, was.MinY);
        var resized = !Same(now.Width, was.Width) || !Same(now.Height, was.Height);
        if (moved)
        {
            var edgesKept = (Same(now.MinX, was.MinX) || Same(now.MaxX, was.MaxX))
                && (Same(now.MinY, was.MinY) || Same(now.MaxY, was.MaxY));
            return !(resized && edgesKept);
        }
        if (resized || !spot.IsTop() || pressedAt is not { } pressed || !Same(was.MinY, screen.WorkArea.MinY))
        {
            return false;
        }
        var edgeBand = EdgeBand * screen.Scale;
        var depth = pressed.Y - was.MinY;
        return depth > edgeBand && depth <= TitleBand * screen.Scale
            && pressed.X - was.MinX > edgeBand && was.MaxX - pressed.X > edgeBand;
    }

    /// <summary>Where <paramref name="item"/> puts a window on <paramref name="screen"/> — for the preview, and for placing.</summary>
    public Rect FrameFor(CornerPaletteItem item, DisplayScreen screen) => FrameFor(item, screen, grid.Margins);

    /// <summary>The frame <paramref name="item"/> gives on <paramref name="screen"/>, the margins in device-independent pixels.</summary>
    public static Rect FrameFor(CornerPaletteItem item, DisplayScreen screen, GridMargins margins)
    {
        var area = item.Area.ClampedTo(item.Grid) ?? item.Grid.Everything;
        return PlaceWindowUseCase.FrameFor(area, item.Grid, screen, margins);
    }

    /// <summary>Sends <paramref name="window"/> — taken from <see cref="HeldWindow"/> when the drag ended — to <paramref name="item"/>.</summary>
    public PlacementReport Place(TargetWindow window, CornerPaletteItem item, DisplayScreen screen)
    {
        var target = FrameFor(item, screen);
        var result = windows.SetFrame(target, window.Handle);
        return new PlacementReport(
            result is { } frame ? new PlacementOutcome.Placed(frame) : new PlacementOutcome.Failed(), item.Grid,
            item.Area.ClampedTo(item.Grid) ?? item.Grid.Everything, windows.AppNameOf(window.Handle), screen.WorkArea,
            window.Frame, target);
    }
}

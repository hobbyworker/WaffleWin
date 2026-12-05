using Waffle.Domain;
using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>What the palette shows: the places, and where each tile and the window holding them go, in the screen's pixels.</summary>
public sealed record CornerPaletteShown(
    IReadOnlyList<PalettePlace> Places, IReadOnlyList<Rect> Tiles, Rect WindowFrame, Rect WorkArea, double Scale);

/// <summary>The palette as the model drives it — a window that only shows, never takes the pointer or the keyboard.</summary>
public interface ICornerPaletteView
{
    void Show(CornerPaletteShown shown);

    /// <summary>Which tile the pointer is over, if any.</summary>
    void Hover(int? index);

    void Hide();

    /// <summary>Where the window will land, in the screen's pixels.</summary>
    void ShowPreview(Rect frame, double scale);

    void HidePreview();

    /// <summary>Calls <paramref name="look"/> every <see cref="CornerPaletteModel.LookInterval"/> until <see cref="StopLooking"/>.</summary>
    void StartLooking(Action look);

    void StopLooking();

    /// <summary>Runs <paramref name="action"/> once, <paramref name="delay"/> from now.</summary>
    void After(TimeSpan delay, Action action);
}

/// <summary>
/// Settings ▸ Corner at work: a window dragged to a screen corner — or the middle of the left, right or top edge — and
/// held there opens that spot's places as a palette, and the window goes to the tile it is let go over, with
/// Settings ▸ Margins like every placement. Let go at once, or against the edge, and Windows snaps it as usual: while
/// the palette is closed this does nothing at all, and the drag stays the window's own from start to finish. Turned off
/// in Settings, it lets go of whatever it was following.
/// </summary>
public sealed class CornerPaletteModel
{
    /// <summary>How long a spot has to hold before the palette opens.</summary>
    public static readonly TimeSpan HoldDelay = TimeSpan.FromMilliseconds(300);

    /// <summary>How often a drag is looked at. Windows tells when a move starts and ends, not where it is on the way.</summary>
    public static readonly TimeSpan LookInterval = TimeSpan.FromMilliseconds(30);

    /// <summary>Windows finishes the move after the button comes up; placing in the same moment can be undone by it.</summary>
    public static readonly TimeSpan PlaceDelay = TimeSpan.FromMilliseconds(60);

    /// <summary>Wandering this far from the tiles closes the palette until the next rest — in device-independent pixels.</summary>
    public const double LeaveDistance = 160;

    private readonly CornerPaletteUseCase palette;
    private readonly IPlacementNotice placements;
    private readonly ICornerPaletteView view;
    private readonly IFailureFeedback feedback;
    private readonly Func<TimeSpan> clock;
    private Phase phase = new Phase.Idle();
    private int? hovered;

    /// <summary>Where the palette's opening, closing and placing are written. Set by the composition root.</summary>
    public DeveloperLogWriter? DeveloperLog { get; set; }

    /// <param name="clock">A clock that only goes forward; the tests set it.</param>
    public CornerPaletteModel(
        CornerPaletteUseCase palette, ICornerPaletteView view, IFailureFeedback feedback, IPlacementNotice placements,
        Func<TimeSpan> clock)
    {
        this.placements = placements;
        this.palette = palette;
        this.view = view;
        this.feedback = feedback;
        this.clock = clock;
        palette.WatchMoves(MoveStarted, MoveEnded);
        palette.SettingsChanged += SettingsChanged;
    }

    private abstract record Phase
    {
        public sealed record Idle : Phase;

        /// <summary>Moving a window. <paramref name="Rest"/> is the spot a hold is being timed at, and since when.</summary>
        public sealed record Dragging(Rest? Rest) : Phase;

        public sealed record Open(OpenPalette Palette) : Phase;
    }

    private sealed record Rest(ScreenSpot Spot, TimeSpan Since);

    private sealed record OpenPalette(ScreenSpot Spot, DisplayScreen Screen, IReadOnlyList<CornerPaletteItem> Items,
                                      IReadOnlyList<Rect> Tiles, Rect WindowFrame);

    /// <summary>A window began to move under the mouse.</summary>
    public void MoveStarted()
    {
        Reset();
        if (!palette.IsEnabled || !palette.DragBegan(palette.Pointer()))
        {
            return;
        }
        phase = new Phase.Dragging(null);
        view.StartLooking(Look);
    }

    /// <summary>The move ended — the button came up. Over a tile, the window goes there once Windows lets go of it.</summary>
    public void MoveEnded()
    {
        var open = phase is Phase.Open shown ? shown.Palette : null;
        var item = open is not null && hovered is { } index && index < open.Items.Count ? open.Items[index] : null;
        // Taken now: the next press may start another move before the delay is up.
        var window = palette.HeldWindow;
        Reset(chose: item is not null && window is not null);
        if (open is null || item is null || window is not { } held)
        {
            return;
        }
        view.After(PlaceDelay, () =>
        {
            var report = palette.Place(held, item, open.Screen);
            DeveloperLog?.Invoke(() => [DeveloperLogLine.Placement(PlacementSource.Corner, report)]);
            switch (report.Outcome)
            {
                case PlacementOutcome.Placed:
                    placements.Placed();
                    break;
                case PlacementOutcome.Failed:
                    feedback.SayNo();
                    break;
            }
        });
    }

    /// <summary>One look at the drag — the view's timer, every <see cref="LookInterval"/>.</summary>
    public void Look()
    {
        switch (phase)
        {
            case Phase.Dragging { Rest: var rest }:
                LookForSpot(rest);
                break;
            case Phase.Open { Palette: var open }:
                var pointer = palette.Pointer();
                if (Distance(pointer, open.WindowFrame) > LeaveDistance * open.Screen.Scale)
                {
                    ClosePalette(open.Spot);
                    phase = new Phase.Dragging(null);
                    return;
                }
                // Gone on to another spot: this palette closes, and the new spot's opens once it holds.
                if (palette.SpotAt(pointer) is { } found && found.Spot != open.Spot)
                {
                    ClosePalette(open.Spot);
                    phase = new Phase.Dragging(new Rest(found.Spot, clock()));
                    return;
                }
                Hover(pointer, open);
                break;
        }
    }

    /// <summary>Nothing more of this drag — a new one began, or the switch went off.</summary>
    public void Reset() => Reset(chose: false);

    /// <param name="chose">A place was chosen — the placement that follows says the rest.</param>
    private void Reset(bool chose)
    {
        view.StopLooking();
        if (phase is Phase.Open { Palette: var open })
        {
            ClosePalette(open.Spot, chose);
        }
        palette.DragEnded();
        phase = new Phase.Idle();
    }

    /// <summary>Times how long the drag holds at a spot that has a palette, and opens it once that is long enough.</summary>
    private void LookForSpot(Rest? rest)
    {
        var pointer = palette.Pointer();
        if (palette.SpotAt(pointer) is not { } found || !palette.Opens(found.Spot))
        {
            if (rest is not null)
            {
                phase = new Phase.Dragging(null);
            }
            return;
        }
        if (rest is null || rest.Spot != found.Spot)
        {
            phase = new Phase.Dragging(new Rest(found.Spot, clock()));
            return;
        }
        if (clock() - rest.Since < HoldDelay)
        {
            return;
        }
        // Only a window being moved is the palette's. By the pointer alone, check — and if not yet, time it again:
        // the window may still get going.
        if (!found.BySystem && !palette.IsMovingHeldWindow(found.Spot, found.Screen))
        {
            phase = new Phase.Dragging(null);
            return;
        }
        Open(found.Spot, found.Screen, palette.Places(found.Spot), pointer);
    }

    private void Open(ScreenSpot spot, DisplayScreen screen, IReadOnlyList<CornerPaletteItem> items, Point pointer)
    {
        var tiles = CornerPaletteLayout.TileFrames(items.Count, spot, pointer, screen.WorkArea, screen.Scale);
        var frame = CornerPaletteLayout.WindowFrame(tiles, screen.Scale);
        var open = new OpenPalette(spot, screen, items, tiles, frame);
        phase = new Phase.Open(open);
        DeveloperLog?.Invoke(() => [new DeveloperLogLine.CornerOpened(spot.Shown())]);
        hovered = null;
        view.Show(new CornerPaletteShown([.. items.Select(item => new PalettePlace(item))], tiles, frame, screen.WorkArea, screen.Scale));
        Hover(pointer, open);
    }

    /// <summary>The tile under the pointer — none while Windows shows its preview: letting go there is Windows'.</summary>
    private void Hover(Point point, OpenPalette open)
    {
        var index = palette.SystemPreviewShows
            ? null
            : CornerPaletteLayout.TileAt(point, open.Tiles, open.Spot, open.Screen.Frame, open.Screen.Scale);
        if (index == hovered)
        {
            return;
        }
        hovered = index;
        view.Hover(index);
        if (index is not { } chosen || !palette.ShowsResizePreview)
        {
            view.HidePreview();
            return;
        }
        view.ShowPreview(palette.FrameFor(open.Items[chosen], open.Screen), open.Screen.Scale);
    }

    private void SettingsChanged()
    {
        if (!palette.IsEnabled)
        {
            Reset();
        }
    }

    private void ClosePalette(ScreenSpot spot, bool chose = false)
    {
        if (!chose)
        {
            DeveloperLog?.Invoke(() => [new DeveloperLogLine.CornerClosed(spot.Shown())]);
        }
        hovered = null;
        view.HidePreview();
        view.Hide();
    }

    private static double Distance(Point point, Rect rect)
    {
        var dx = Math.Max(Math.Max(rect.MinX - point.X, 0), point.X - rect.MaxX);
        var dy = Math.Max(Math.Max(rect.MinY - point.Y, 0), point.Y - rect.MaxY);
        return Math.Sqrt((dx * dx) + (dy * dy));
    }
}

namespace Waffle.Domain;

/// <summary>
/// Where on a screen's border the corner palette opens: the four corners, and the middle of the left, right and top
/// edges — the places the system snaps at. The bottom edge has none; the system snaps nothing there either.
/// </summary>
public enum ScreenSpot
{
    TopLeft,
    Top,
    TopRight,
    Left,
    Right,
    BottomLeft,
    BottomRight,
}

public static class ScreenSpots
{
    public static IReadOnlyList<ScreenSpot> All { get; } = [.. Enum.GetValues<ScreenSpot>()];

    public static bool IsCorner(this ScreenSpot spot) =>
        spot is ScreenSpot.TopLeft or ScreenSpot.TopRight or ScreenSpot.BottomLeft or ScreenSpot.BottomRight;

    /// <summary>On the top side: the top corners and the top edge.</summary>
    public static bool IsTop(this ScreenSpot spot) =>
        spot is ScreenSpot.TopLeft or ScreenSpot.Top or ScreenSpot.TopRight;

    /// <summary>On the left side: the left corners and the left edge.</summary>
    public static bool IsLeft(this ScreenSpot spot) =>
        spot is ScreenSpot.TopLeft or ScreenSpot.Left or ScreenSpot.BottomLeft;

    /// <summary>On the right side: the right corners and the right edge.</summary>
    public static bool IsRight(this ScreenSpot spot) =>
        spot is ScreenSpot.TopRight or ScreenSpot.Right or ScreenSpot.BottomRight;

    /// <summary>
    /// What the system's snapping gives a window let go at <paramref name="spot"/>, as a place with the id
    /// <paramref name="id"/>: a quarter at a corner, a half at the left or right edge, the whole work area at the top edge.
    /// </summary>
    public static CornerPaletteItem SystemTile(this ScreenSpot spot, Guid id)
    {
        switch (spot)
        {
            case ScreenSpot.Top:
                var whole = new GridSize(1, 1);
                return new CornerPaletteItem(id, whole, whole.Everything);
            case ScreenSpot.Left or ScreenSpot.Right:
                return new CornerPaletteItem(id, new GridSize(2, 1), new GridArea(spot.IsLeft() ? 0 : 1, 0, 1, 1));
            default:
                return new CornerPaletteItem(
                    id, new GridSize(2, 2), new GridArea(spot.IsLeft() ? 0 : 1, spot.IsTop() ? 0 : 1, 1, 1));
        }
    }

    /// <summary>
    /// What <paramref name="spot"/> offers until the user changes it, each on the plainest grid that draws it. A
    /// corner: its quarter (2 × 2), the half along the top or bottom edge (1 × 2), the half along its side (2 × 1),
    /// the whole work area (1 × 1). The left or right edge: its half (2 × 1) and its third (3 × 1). The top edge:
    /// the whole work area and the top half. Each has an id of its own that never changes
    /// (<see cref="DefaultId"/>), so the list reads the same every time and a place edited from it is that place.
    /// </summary>
    public static IReadOnlyList<CornerPaletteItem> DefaultItems(this ScreenSpot spot)
    {
        switch (spot)
        {
            case ScreenSpot.Left or ScreenSpot.Right:
                return [spot.SystemTile(spot.DefaultId(0)),
                        new CornerPaletteItem(spot.DefaultId(1), new GridSize(3, 1), new GridArea(spot.IsLeft() ? 0 : 2, 0, 1, 1))];
            case ScreenSpot.Top:
                return [spot.SystemTile(spot.DefaultId(0)),
                        new CornerPaletteItem(spot.DefaultId(1), new GridSize(1, 2), new GridArea(0, 0, 1, 1))];
            default:
                var whole = new GridSize(1, 1);
                return [spot.SystemTile(spot.DefaultId(0)),
                        new CornerPaletteItem(spot.DefaultId(1), new GridSize(1, 2), new GridArea(0, spot.IsTop() ? 0 : 1, 1, 1)),
                        new CornerPaletteItem(spot.DefaultId(2), new GridSize(2, 1), new GridArea(spot.IsLeft() ? 0 : 1, 0, 1, 1)),
                        new CornerPaletteItem(spot.DefaultId(3), whole, whole.Everything)];
        }
    }

    /// <summary>
    /// The places <paramref name="spot"/> keeps, read back in their order — as they were kept, an id only where one was.
    /// One kept without an id takes the id of its turn here (<see cref="KeptId"/>), or a later turn's when a place in the
    /// list has that one already: the list reads the same every time, so a place edited from it is that place, and the
    /// save keeps the id with it.
    /// </summary>
    public static IReadOnlyList<CornerPaletteItem> KeptItems(
        this ScreenSpot spot, IReadOnlyList<(Guid? Id, GridSize Grid, GridArea Area)> kept)
    {
        var taken = new HashSet<Guid>(kept.Where(place => place.Id is not null).Select(place => place.Id!.Value));
        var items = new List<CornerPaletteItem>(kept.Count);
        for (var turn = 0; turn < kept.Count; turn++)
        {
            var (id, grid, area) = kept[turn];
            if (id is not { } given)
            {
                var next = turn;
                while (taken.Contains(spot.KeptId(next)))
                {
                    next++;
                }
                given = spot.KeptId(next);
                taken.Add(given);
            }
            items.Add(new CornerPaletteItem(given, grid, area));
        }
        return items;
    }

    /// <summary>
    /// The id of <paramref name="spot"/>'s default place at <paramref name="index"/>:
    /// <c>d0000000-0000-4000-8000-00000000SSII</c> — the spot's number and the place's, the same on macOS.
    /// </summary>
    private static Guid DefaultId(this ScreenSpot spot, int index) =>
        new(0xD0000000, 0, 0x4000, 0x80, 0, 0, 0, 0, 0, spot.Number(), (byte)index);

    /// <summary>
    /// The id a place kept at <paramref name="spot"/> without one takes at <paramref name="turn"/>:
    /// <c>e0000000-0000-4000-8000-00SSTTTTTTTT</c> — the spot's number and the turn, the same on macOS.
    /// </summary>
    private static Guid KeptId(this ScreenSpot spot, int turn) =>
        new(0xE0000000, 0, 0x4000, 0x80, 0, 0, spot.Number(), (byte)(turn >> 24), (byte)(turn >> 16), (byte)(turn >> 8), (byte)turn);

    /// <summary>The spot's number in the ids of its places, the same on macOS.</summary>
    private static byte Number(this ScreenSpot spot) => spot switch
    {
        ScreenSpot.TopLeft => 0,
        ScreenSpot.Top => 1,
        ScreenSpot.TopRight => 2,
        ScreenSpot.Left => 3,
        ScreenSpot.Right => 4,
        ScreenSpot.BottomLeft => 5,
        ScreenSpot.BottomRight => 6,
        _ => throw new ArgumentOutOfRangeException(nameof(spot), spot, null),
    };
}

/// <summary>One place a spot offers: an area of a grid of its own, as a layout shortcut has.</summary>
public sealed record CornerPaletteItem(Guid Id, GridSize Grid, GridArea Area)
{
    /// <summary>Whether this covers the same part of the work area as <paramref name="other"/>, whatever the grids.</summary>
    public bool CoversSameAreaAs(CornerPaletteItem other) =>
        Area.Column * other.Grid.Columns == other.Area.Column * Grid.Columns
        && Area.ColumnSpan * other.Grid.Columns == other.Area.ColumnSpan * Grid.Columns
        && Area.Row * other.Grid.Rows == other.Area.Row * Grid.Rows
        && Area.RowSpan * other.Grid.Rows == other.Area.RowSpan * Grid.Rows;
}

/// <summary>A spot, and the screen it is on.</summary>
public readonly record struct SpotOnScreen(ScreenSpot Spot, DisplayScreen Screen);

public static class CornerPalette
{
    /// <summary>How close to a corner of the work area, along both edges, the pointer has to be.</summary>
    public const double Reach = 24;

    /// <summary>
    /// How close to the left, right or top edge the pointer has to be for that edge — up against it, so a window
    /// dragged along an edge doesn't set it off.
    /// </summary>
    public const double EdgeReach = 6;

    /// <summary>
    /// Whether holding at <paramref name="spot"/> opens anything. Not when it offers nothing, and not when all it
    /// offers is what the system's snapping gives there anyway.
    /// </summary>
    public static bool Opens(IReadOnlyList<CornerPaletteItem> items, ScreenSpot spot) =>
        !(items.Count == 0 || (items.Count == 1 && items[0].CoversSameAreaAs(spot.SystemTile(items[0].Id))));

    /// <summary>
    /// The spot the system's snap preview stands for, by the part of the work area it covers: a quarter is a corner,
    /// a side half the left or right edge, the whole the top. Only where it sits counts, not its size — the same
    /// whatever the margins or the scale.
    /// </summary>
    public static SpotOnScreen? SpotForPreview(Rect frame, IReadOnlyList<DisplayScreen> screens)
    {
        var centre = new Point(frame.MidX, frame.MidY);
        var screen = screens.FirstOrDefault(candidate => candidate.Frame.Contains(centre));
        if (screen is null)
        {
            return null;
        }
        var area = screen.WorkArea;
        var x = (centre.X - area.MinX) / Math.Max(area.Width, 1);
        var y = (centre.Y - area.MinY) / Math.Max(area.Height, 1);
        var column = x < 0.4 ? 0 : x > 0.6 ? 2 : 1;
        var row = y < 0.4 ? 0 : y > 0.6 ? 2 : 1;
        ScreenSpot? spot = (row, column) switch
        {
            (0, 0) => ScreenSpot.TopLeft,
            (0, 2) => ScreenSpot.TopRight,
            (2, 0) => ScreenSpot.BottomLeft,
            (2, 2) => ScreenSpot.BottomRight,
            (_, 0) => ScreenSpot.Left,
            (_, 2) => ScreenSpot.Right,
            (0, 1) or (1, 1) => ScreenSpot.Top,
            _ => null,
        };
        return spot is { } found ? new SpotOnScreen(found, screen) : null;
    }

    /// <summary>
    /// The spot <paramref name="point"/> is at, if any — for where the system doesn't snap, and there is no preview
    /// to follow. A corner: within <paramref name="reach"/> of a corner of the screen's work area, or past it toward
    /// the screen's edge — on the taskbar as much as just inside it. Elsewhere along the left, right or top edge:
    /// within <paramref name="edgeReach"/> of it, or past it. Every display has all of them, also where another
    /// display carries on past an edge. Both reaches are in device-independent pixels.
    /// </summary>
    public static SpotOnScreen? SpotAt(
        Point point, IReadOnlyList<DisplayScreen> screens, double reach = Reach, double edgeReach = EdgeReach)
    {
        // On a shared edge the point belongs to the display it is in. The pointer can also sit on a far edge itself
        // (MaxX, MaxY), which Contains leaves out.
        var screen = screens.FirstOrDefault(candidate => candidate.Frame.Contains(point))
            ?? screens.FirstOrDefault(candidate => candidate.Frame.Inset(-1, -1).Contains(point));
        if (screen is null)
        {
            return null;
        }
        var area = screen.WorkArea;
        var corner = reach * screen.Scale;
        var edge = edgeReach * screen.Scale;
        var left = point.X <= area.MinX + corner;
        var right = point.X >= area.MaxX - corner;
        var top = point.Y <= area.MinY + corner;
        var bottom = point.Y >= area.MaxY - corner;
        if (left != right && top != bottom)
        {
            var spot = top
                ? left ? ScreenSpot.TopLeft : ScreenSpot.TopRight
                : left ? ScreenSpot.BottomLeft : ScreenSpot.BottomRight;
            return new SpotOnScreen(spot, screen);
        }
        if (point.Y <= area.MinY + edge)
        {
            return new SpotOnScreen(ScreenSpot.Top, screen);
        }
        if (point.X <= area.MinX + edge)
        {
            return new SpotOnScreen(ScreenSpot.Left, screen);
        }
        if (point.X >= area.MaxX - edge)
        {
            return new SpotOnScreen(ScreenSpot.Right, screen);
        }
        return null;
    }
}

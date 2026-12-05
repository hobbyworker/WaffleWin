namespace Waffle.Domain;

/// <summary>A display, in the global space window positions come in.</summary>
/// <param name="Id">The display's name for as long as it stays connected.</param>
/// <param name="Frame">The whole display.</param>
/// <param name="WorkArea">The display minus the taskbar — what windows are laid out in.</param>
/// <param name="Scale">
/// How many of the space's units make one device-independent pixel on this display — 1.5 at 150 %. Margins and
/// reaches are set in device-independent pixels and multiplied by it.
/// </param>
public sealed record DisplayScreen(string Id, Rect Frame, Rect WorkArea, double Scale = 1);

public static class ScreenArrangement
{
    /// <summary>The screen showing the most of <paramref name="rect"/>; if none shows any of it, the nearest.</summary>
    public static DisplayScreen? ScreenContaining(Rect rect, IReadOnlyList<DisplayScreen> screens)
    {
        var best = screens.MaxBy(screen => Overlap(screen, rect));
        if (best is not null && Overlap(best, rect) > 0)
        {
            return best;
        }
        var centre = new Point(rect.MidX, rect.MidY);
        return screens.MinBy(screen => Distance(screen.Frame, centre));
    }

    /// <summary>The screen under <paramref name="point"/>; off every screen, the nearest.</summary>
    public static DisplayScreen? ScreenContaining(Point point, IReadOnlyList<DisplayScreen> screens) =>
        screens.FirstOrDefault(screen => screen.Frame.Contains(point))
        ?? screens.MinBy(screen => Distance(screen.Frame, point));

    /// <summary>Left to right, then top to bottom — the order "the next screen" goes in.</summary>
    public static IReadOnlyList<DisplayScreen> Ordered(IEnumerable<DisplayScreen> screens) =>
        [.. screens.OrderBy(screen => screen.Frame.MinX).ThenBy(screen => screen.Frame.MinY)];

    /// <summary>The screen after the one named <paramref name="id"/>, the first after the last.</summary>
    public static DisplayScreen? ScreenAfter(string id, IReadOnlyList<DisplayScreen> screens)
    {
        var ordered = Ordered(screens);
        for (var index = 0; index < ordered.Count; index++)
        {
            if (ordered[index].Id == id)
            {
                return ordered[(index + 1) % ordered.Count];
            }
        }
        return null;
    }

    private static double Overlap(DisplayScreen screen, Rect rect) =>
        screen.Frame.Intersection(rect) is { } overlap ? overlap.Width * overlap.Height : 0;

    private static double Distance(Rect rect, Point point)
    {
        var dx = point.X - Math.Clamp(point.X, rect.MinX, rect.MaxX);
        var dy = point.Y - Math.Clamp(point.Y, rect.MinY, rect.MaxY);
        return (dx * dx) + (dy * dy);
    }
}

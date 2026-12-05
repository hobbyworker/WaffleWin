using Waffle.Domain;

namespace Waffle.Presentation;

/// <summary>
/// Where the corner palette's tiles go: large tiles along the screen edge, one per place — from the corner at a
/// corner, centred on the pointer at the middle of an edge. The pointer never touches them — the drag belongs to the
/// window being moved — so this also says which tile it is over. Plain geometry in the screen's space and units; the
/// sizes below are device-independent pixels, multiplied by the screen's <c>scale</c>.
/// </summary>
public static class CornerPaletteLayout
{
    /// <summary>Large on purpose: the tile is chosen with a window in tow.</summary>
    public static readonly Size TileSize = new(120, 84);

    public const double Spacing = 10;

    /// <summary>Off the screen edge, so the pointer leaves the edge — and the system's snapping there — on its way to a tile.</summary>
    public const double Inset = 16;

    /// <summary>Room around the tiles inside the window, for the hover growth and the shadow.</summary>
    public const double Margin = 12;

    /// <summary>
    /// A pointer this close to the screen's edge is the system's, not the palette's: Windows snaps a window let go
    /// against the edge, and both must never place it.
    /// </summary>
    public const double EdgeGuard = 6;

    /// <summary>
    /// The tiles for <paramref name="count"/> places at <paramref name="spot"/>. At a corner they start at the corner
    /// and run along its side edge; at the left or right edge they run along it, centred on the pointer; along the top
    /// edge they run across, centred on the pointer. They shrink to fit a small work area rather than run off it.
    /// </summary>
    public static IReadOnlyList<Rect> TileFrames(int count, ScreenSpot spot, Point pointer, Rect workArea, double scale = 1)
    {
        if (count <= 0)
        {
            return [];
        }
        var spacing = Spacing * scale;
        var inset = Inset * scale;
        var tileWidth = TileSize.Width * scale;
        var tileHeight = TileSize.Height * scale;
        var gaps = spacing * (count - 1);
        if (spot == ScreenSpot.Top)
        {
            var width = Math.Max(32 * scale, Math.Min(tileWidth, Math.Floor((workArea.Width - (2 * inset) - gaps) / count)));
            var left = Centred(pointer.X, (width * count) + gaps, workArea.MinX + inset, workArea.MaxX - inset);
            return [.. Enumerable.Range(0, count)
                .Select(index => new Rect(left + (index * (width + spacing)), workArea.MinY + inset, width, tileHeight))];
        }
        var height = Math.Max(24 * scale, Math.Min(tileHeight, Math.Floor((workArea.Height - (2 * inset) - gaps) / count)));
        var x = spot.IsLeft() ? workArea.MinX + inset : workArea.MaxX - inset - tileWidth;
        Func<int, double> y;
        if (spot.IsCorner())
        {
            y = index =>
            {
                var step = index * (height + spacing);
                return spot.IsTop() ? workArea.MinY + inset + step : workArea.MaxY - inset - height - step;
            };
        }
        else
        {
            var top = Centred(pointer.Y, (height * count) + gaps, workArea.MinY + inset, workArea.MaxY - inset);
            y = index => top + (index * (height + spacing));
        }
        return [.. Enumerable.Range(0, count).Select(index => new Rect(x, y(index), tileWidth, height))];
    }

    /// <summary>
    /// The tile <paramref name="point"/> is over. Each tile reaches halfway into the gaps and out to the screen edge it
    /// stands along, so the pointer needn't be exact — except right at the edge.
    /// </summary>
    public static int? TileAt(Point point, IReadOnlyList<Rect> tiles, ScreenSpot spot, Rect screen, double scale = 1)
    {
        var guard = EdgeGuard * scale;
        if (point.X - screen.MinX <= guard || screen.MaxX - point.X <= guard
            || point.Y - screen.MinY <= guard || screen.MaxY - point.Y <= guard)
        {
            return null;
        }
        var spacing = Spacing * scale;
        var inset = Inset * scale;
        for (var index = 0; index < tiles.Count; index++)
        {
            var tile = tiles[index];
            var reach = spot == ScreenSpot.Top
                ? new Rect(tile.MinX - (spacing / 2), screen.MinY, tile.Width + spacing, tile.MaxY + inset - screen.MinY)
                : spot.IsLeft()
                    ? new Rect(screen.MinX, tile.MinY - (spacing / 2), tile.MaxX + inset - screen.MinX, tile.Height + spacing)
                    : new Rect(tile.MinX - inset, tile.MinY - (spacing / 2), screen.MaxX - tile.MinX + inset, tile.Height + spacing);
            if (reach.Contains(point))
            {
                return index;
            }
        }
        return null;
    }

    /// <summary>The window that holds <paramref name="tiles"/>, with room around them.</summary>
    public static Rect WindowFrame(IReadOnlyList<Rect> tiles, double scale = 1)
    {
        var margin = Margin * scale;
        return tiles.Aggregate((a, b) => a.Union(b)).Inset(-margin, -margin);
    }

    /// <summary>Where a run of <paramref name="length"/> starts to sit centred on <paramref name="point"/>, kept within the bounds.</summary>
    private static double Centred(double point, double length, double lower, double upper) =>
        Math.Min(Math.Max(point - (length / 2), lower), Math.Max(upper - length, lower));
}

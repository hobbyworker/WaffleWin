using Waffle.Domain;

namespace Waffle.Presentation;

/// <summary>
/// The grid as a scale model of the placement: each cell sits where <see cref="GridGeometry"/> would put a window,
/// and drawing and hit-testing share it, so you pick the cell you see.
/// </summary>
public sealed class GridPicture
{
    private readonly GridSize grid;
    private readonly Size viewSize;
    private readonly Size workArea;
    private readonly GridMargins margins;

    /// <param name="grid">The grid drawn.</param>
    /// <param name="viewSize">The size it is drawn at.</param>
    /// <param name="workArea">
    /// The work area the grid stands for, in the screen's own units. Null — no particular screen, as in the layout
    /// editor — draws the view itself, without margins.
    /// </param>
    /// <param name="margins">In the same units as <paramref name="workArea"/> — scaled to the screen.</param>
    public GridPicture(GridDimensions grid, Size viewSize, Size? workArea, PlacementMargins margins)
    {
        this.grid = grid.Size;
        this.viewSize = viewSize;
        if (workArea is { Width: > 0, Height: > 0 } area)
        {
            this.workArea = area;
            this.margins = margins.Margins;
        }
        else
        {
            this.workArea = viewSize;
            this.margins = GridMargins.None;
        }
    }

    private double ScaleX => workArea.Width > 0 ? viewSize.Width / workArea.Width : 0;
    private double ScaleY => workArea.Height > 0 ? viewSize.Height / workArea.Height : 0;

    public Rect RectOf(CellArea area)
    {
        var frame = GridGeometry.Frame(area.Area, grid, new Rect(0, 0, workArea.Width, workArea.Height), margins);
        return new Rect(frame.MinX * ScaleX, frame.MinY * ScaleY, frame.Width * ScaleX, frame.Height * ScaleY);
    }

    public Rect RectOf(CellPosition cell) => RectOf(new CellArea(cell.Column, cell.Row, 1, 1));

    /// <summary>
    /// The cell under a point of the view. A point in a gap belongs to the cell before it, and anything outside to
    /// the nearest edge cell, so a drag that leaves keeps extending.
    /// </summary>
    public CellPosition CellAt(Point point)
    {
        if (ScaleX <= 0 || ScaleY <= 0)
        {
            return new CellPosition(0, 0);
        }
        var cell = GridGeometry.CellAt(
            new Point(point.X / ScaleX, point.Y / ScaleY), grid, new Rect(0, 0, workArea.Width, workArea.Height), margins);
        return new CellPosition(cell);
    }
}

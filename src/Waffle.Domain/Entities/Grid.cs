namespace Waffle.Domain;

/// <summary>
/// Columns × rows, held to <see cref="Min"/>…<see cref="Max"/> so a bad stored value can't make a zero-width cell.
/// Row 0 is the top row.
/// </summary>
public readonly record struct GridSize
{
    /// <summary>One column is a real choice.</summary>
    public const int Min = 1;

    /// <summary>12 splits into halves, thirds, quarters and sixths.</summary>
    public const int Max = 12;

    public GridSize(int columns, int rows)
    {
        Columns = Clamp(columns);
        Rows = Clamp(rows);
    }

    public int Columns { get; }
    public int Rows { get; }

    /// <summary>The whole grid, as one area.</summary>
    public GridArea Everything => new(0, 0, Columns, Rows);

    public static int Clamp(int value) => Math.Clamp(value, Min, Max);
}

public readonly record struct GridCell(int Column, int Row);

/// <summary>A rectangle of cells: its top-left cell, and how many columns and rows it spans.</summary>
public readonly record struct GridArea
{
    public GridArea(int column, int row, int columnSpan, int rowSpan)
    {
        Column = column;
        Row = row;
        ColumnSpan = Math.Max(1, columnSpan);
        RowSpan = Math.Max(1, rowSpan);
    }

    public int Column { get; }
    public int Row { get; }
    public int ColumnSpan { get; }
    public int RowSpan { get; }

    /// <summary>The area two cells mark out, whichever way the drag between them went.</summary>
    public static GridArea Spanning(GridCell a, GridCell b) =>
        new(Math.Min(a.Column, b.Column), Math.Min(a.Row, b.Row),
            Math.Abs(a.Column - b.Column) + 1, Math.Abs(a.Row - b.Row) + 1);

    public bool Contains(GridCell cell) =>
        cell.Column >= Column && cell.Column < Column + ColumnSpan
        && cell.Row >= Row && cell.Row < Row + RowSpan;

    /// <summary>What of the area lies on <paramref name="grid"/>, or null when none of it does.</summary>
    public GridArea? ClampedTo(GridSize grid)
    {
        var left = Math.Max(Column, 0);
        var top = Math.Max(Row, 0);
        var right = Math.Min(Column + ColumnSpan, grid.Columns);
        var bottom = Math.Min(Row + RowSpan, grid.Rows);
        return right > left && bottom > top ? new GridArea(left, top, right - left, bottom - top) : null;
    }
}

/// <summary>
/// Space kept free, in device-independent pixels: <see cref="Top"/>…<see cref="Right"/> at the screen's edges, the
/// gaps between neighbours.
/// </summary>
public readonly record struct GridMargins(
    double Top, double Left, double Bottom, double Right, double HorizontalGap, double VerticalGap)
{
    public static GridMargins None => default;

    /// <summary>The same margins in a screen's own units — <paramref name="scale"/> of them to a device-independent pixel.</summary>
    public GridMargins Scaled(double scale) =>
        new(Top * scale, Left * scale, Bottom * scale, Right * scale, HorizontalGap * scale, VerticalGap * scale);
}

/// <summary>Cells → a window frame. Every placement goes through this one piece of arithmetic.</summary>
public static class GridGeometry
{
    /// <summary>
    /// The frame a window takes filling <paramref name="area"/> of <paramref name="grid"/> over
    /// <paramref name="workArea"/>, in the same space and units. An area spanning several cells swallows the gaps
    /// inside it.
    /// </summary>
    public static Rect Frame(GridArea area, GridSize grid, Rect workArea, GridMargins margins)
    {
        var usable = new Rect(
            workArea.MinX + margins.Left,
            workArea.MinY + margins.Top,
            Math.Max(0, workArea.Width - margins.Left - margins.Right),
            Math.Max(0, workArea.Height - margins.Top - margins.Bottom));

        double columns = grid.Columns, rows = grid.Rows;
        var cellWidth = Math.Max(0, (usable.Width - ((columns - 1) * margins.HorizontalGap)) / columns);
        var cellHeight = Math.Max(0, (usable.Height - ((rows - 1) * margins.VerticalGap)) / rows);

        // Where column / row i begins. Both sides of a boundary come from this one expression, so neighbours round
        // alike — tiling leaves no one-pixel seam or overlap.
        double ColumnStart(int i) => usable.MinX + (i * (cellWidth + margins.HorizontalGap));
        double RowStart(int i) => usable.MinY + (i * (cellHeight + margins.VerticalGap));

        var minX = Snap(ColumnStart(area.Column));
        var maxX = Snap(ColumnStart(area.Column + area.ColumnSpan) - margins.HorizontalGap);
        var minY = Snap(RowStart(area.Row));
        var maxY = Snap(RowStart(area.Row + area.RowSpan) - margins.VerticalGap);
        return new Rect(minX, minY, Math.Max(0, maxX - minX), Math.Max(0, maxY - minY));
    }

    /// <summary>
    /// The cell <paramref name="point"/> is in, laid out as <see cref="Frame"/> lays the cells out. A point in a gap
    /// belongs to the cell before it, and anything outside to the nearest edge cell — so a drag that leaves the grid
    /// keeps extending.
    /// </summary>
    public static GridCell CellAt(Point point, GridSize grid, Rect workArea, GridMargins margins)
    {
        double columns = grid.Columns, rows = grid.Rows;
        var usableWidth = Math.Max(0, workArea.Width - margins.Left - margins.Right);
        var usableHeight = Math.Max(0, workArea.Height - margins.Top - margins.Bottom);
        var cellWidth = Math.Max(0, (usableWidth - ((columns - 1) * margins.HorizontalGap)) / columns);
        var cellHeight = Math.Max(0, (usableHeight - ((rows - 1) * margins.VerticalGap)) / rows);
        return new GridCell(
            Index(point.X, workArea.MinX + margins.Left, cellWidth + margins.HorizontalGap, grid.Columns),
            Index(point.Y, workArea.MinY + margins.Top, cellHeight + margins.VerticalGap, grid.Rows));
    }

    /// <summary>
    /// Rounds to the nearest whole unit, ties upward. Not <see cref="Math.Round(double)"/>, which sends ties to the
    /// even neighbour and so rounds two halves of one boundary apart.
    /// </summary>
    public static double Snap(double value) => Math.Floor(value + 0.5);

    private static int Index(double value, double start, double step, int count) =>
        step > 0 ? Math.Clamp((int)Math.Floor((value - start) / step), 0, count - 1) : 0;
}

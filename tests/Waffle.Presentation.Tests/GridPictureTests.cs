namespace Waffle.Presentation.Tests;

/// <summary>패널의 격자는 배치의 축소판이다 — 칸은 창이 놓일 자리에, 여백과 간격은 같은 비율로 줄어든다.</summary>
public class GridPictureTests
{
    private static readonly GridDimensions Grid = new(6, 4);

    /// <summary>가로가 긴 4K 작업 영역과, 그것을 360 너비로 그린 패널의 격자.</summary>
    private static readonly Size WorkArea = new(3008, 1662);

    private static readonly Size View = new(360, 199);

    private static void Close(double expected, double actual) => Assert.True(Math.Abs(expected - actual) < 0.01, $"{actual} ≠ {expected}");

    [Fact]
    public void WithoutMarginsTheCellsMeetEdgeToEdge()
    {
        var picture = new GridPicture(Grid, View, WorkArea, PlacementMargins.None);
        var first = picture.RectOf(new CellPosition(0, 0));
        var last = picture.RectOf(new CellPosition(5, 3));
        Assert.Equal(0, first.X);
        Assert.Equal(0, first.Y);
        Close(View.Width, last.MaxX);
        Close(View.Height, last.MaxY);
        for (var column = 0; column < 5; column++)
        {
            Close(picture.RectOf(new CellPosition(column + 1, 0)).MinX, picture.RectOf(new CellPosition(column, 0)).MaxX);
        }
    }

    [Fact]
    public void MarginsShowAtTheScreensScale()
    {
        var picture = new GridPicture(Grid, View, WorkArea, Margins(40, 20));
        var scale = View.Width / WorkArea.Width;
        var first = picture.RectOf(new CellPosition(0, 0));
        var second = picture.RectOf(new CellPosition(1, 0));
        Close(40 * scale, first.MinX);
        Assert.True(Math.Abs(second.MinX - first.MaxX - (20 * scale)) < scale);   // edges snap to whole screen units
    }

    [Fact]
    public void AnAreaIsOnePieceAndIsTheWindowsFrameScaledDown()
    {
        var margins = new GridMargins(8, 8, 8, 8, 8, 8);
        var picture = new GridPicture(Grid, View, WorkArea, new PlacementMargins(margins));
        var area = new CellArea(0, 0, 3, 4);
        var frame = GridGeometry.Frame(new GridArea(0, 0, 3, 4), new GridSize(6, 4), new Rect(0, 0, WorkArea.Width, WorkArea.Height), margins);
        var rect = picture.RectOf(area);
        Close(frame.MinX * View.Width / WorkArea.Width, rect.MinX);
        Close(frame.Width * View.Width / WorkArea.Width, rect.Width);
        Close(frame.Height * View.Height / WorkArea.Height, rect.Height);
    }

    [Fact]
    public void WhatYouSeeIsWhatYouPick()
    {
        var picture = new GridPicture(Grid, View, WorkArea, Margins(60, 30));
        for (var row = 0; row < 4; row++)
        {
            for (var column = 0; column < 6; column++)
            {
                var cell = new CellPosition(column, row);
                var rect = picture.RectOf(cell);
                Assert.Equal(cell, picture.CellAt(new Point(rect.MidX, rect.MidY)));
            }
        }
        // In the edge margin, or past the view: the nearest edge cell.
        Assert.Equal(new CellPosition(0, 0), picture.CellAt(new Point(1, 1)));
        Assert.Equal(new CellPosition(5, 3), picture.CellAt(new Point(999, 999)));
        // In a gap: the cell before it.
        var left = picture.RectOf(new CellPosition(2, 1));
        Assert.Equal(new CellPosition(2, 1), picture.CellAt(new Point(left.MaxX + 0.5, left.MidY)));
    }

    [Fact]
    public void AGridForNoParticularScreenIgnoresMargins()
    {
        var picture = new GridPicture(Grid, new Size(360, 240), workArea: null, Margins(40, 20));
        Assert.Equal(new Rect(0, 0, 60, 60), picture.RectOf(new CellPosition(0, 0)));
    }

    private static PlacementMargins Margins(double edges, double gaps) =>
        new(new GridMargins(edges, edges, edges, edges, gaps, gaps));
}

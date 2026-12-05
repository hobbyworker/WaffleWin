namespace Waffle.Presentation.Tests;

/// <summary>모서리 팔레트의 타일 — 어디에 놓이고, 포인터가 어느 타일 위에 있는지.</summary>
public class CornerPaletteLayoutTests
{
    /// <summary>1920 × 1080 화면, 위에 25 만큼의 작업 표시줄.</summary>
    private static readonly Rect Screen = new(0, 0, 1920, 1080);

    private static readonly Rect Work = new(0, 25, 1920, 1055);

    private static bool Ascending(IReadOnlyList<Rect> tiles, Func<Rect, Rect, bool> before) =>
        tiles.Zip(tiles.Skip(1)).All(pair => before(pair.First, pair.Second));

    [Fact]
    public void TilesRunFromTheCornerAlongItsSideEdge()
    {
        var top = CornerPaletteLayout.TileFrames(4, ScreenSpot.TopLeft, default, Work);
        Assert.Equal(Work.MinX + CornerPaletteLayout.Inset, top[0].MinX);
        Assert.Equal(Work.MinY + CornerPaletteLayout.Inset, top[0].MinY);
        Assert.True(Ascending(top, (a, b) => a.MaxY < b.MinY));

        var bottom = CornerPaletteLayout.TileFrames(4, ScreenSpot.BottomRight, default, Work);
        Assert.Equal(Work.MaxX - CornerPaletteLayout.Inset, bottom[0].MaxX);
        Assert.Equal(Work.MaxY - CornerPaletteLayout.Inset, bottom[0].MaxY);
        Assert.True(Ascending(bottom, (a, b) => a.MinY > b.MaxY));
    }

    [Fact]
    public void TilesShrinkToFitAShortWorkArea()
    {
        var shortArea = new Rect(0, 25, 1280, 500);
        var tiles = CornerPaletteLayout.TileFrames(9, ScreenSpot.TopLeft, default, shortArea);
        Assert.Equal(9, tiles.Count);
        Assert.True(tiles[^1].MaxY <= shortArea.MaxY);
    }

    /// <summary>타일 사이 · 타일과 화면 가장자리 사이도 그 타일이다. 가장자리 바로 위는 시스템의 몫이다.</summary>
    [Fact]
    public void TheTileUnderThePointerIsForgivingExceptAtTheEdge()
    {
        var tiles = CornerPaletteLayout.TileFrames(4, ScreenSpot.TopLeft, default, Work);
        int? Tile(double x, double y) => CornerPaletteLayout.TileAt(new Point(x, y), tiles, ScreenSpot.TopLeft, Screen);
        Assert.Equal(1, Tile(tiles[1].MidX, tiles[1].MidY));
        Assert.Equal(2, Tile(8, tiles[2].MidY));                                                          // 타일 왼쪽의 빈 곳
        Assert.Equal(0, Tile(tiles[0].MidX, tiles[0].MaxY + (CornerPaletteLayout.Spacing / 2) - 1));
        Assert.Null(Tile(1, tiles[2].MidY));                                                              // 화면 가장자리
        Assert.Null(Tile(10, 10));                                                                        // 모서리 그 자체
        Assert.Null(Tile(tiles[0].MaxX + CornerPaletteLayout.Inset + 5, tiles[0].MidY));
    }

    /// <summary>왼쪽 · 오른쪽 가장자리에서는 포인터 높이를 가운데로 세로로, 위에서는 포인터를 가운데로 가로로 펼쳐진다. 작업 영역 밖으로 나가지 않는다.</summary>
    [Fact]
    public void AtAnEdgeTheTilesCentreOnThePointer()
    {
        var inset = CornerPaletteLayout.Inset;
        var left = CornerPaletteLayout.TileFrames(3, ScreenSpot.Left, new Point(1, 540), Work);
        Assert.All(left, tile => Assert.Equal(Work.MinX + inset, tile.MinX));
        Assert.True(Math.Abs(((left[0].MinY + left[^1].MaxY) / 2) - 540) < 1);
        var nearTop = CornerPaletteLayout.TileFrames(3, ScreenSpot.Right, new Point(1919, 40), Work);
        Assert.All(nearTop, tile => Assert.Equal(Work.MaxX - inset, tile.MaxX));
        Assert.Equal(Work.MinY + inset, nearTop[0].MinY);                                                  // 위로 밀려 나가지 않는다

        var top = CornerPaletteLayout.TileFrames(2, ScreenSpot.Top, new Point(960, 0), Work);
        Assert.All(top, tile => Assert.Equal(Work.MinY + inset, tile.MinY));
        Assert.True(Math.Abs(((top[0].MinX + top[^1].MaxX) / 2) - 960) < 1);
        Assert.True(Ascending(top, (a, b) => a.MaxX < b.MinX));
        var nearRight = CornerPaletteLayout.TileFrames(2, ScreenSpot.Top, new Point(1900, 0), Work);
        Assert.Equal(Work.MaxX - inset, nearRight[^1].MaxX);
    }

    /// <summary>위 가장자리의 타일은 화면 위끝까지와 사이 틈의 절반까지 제 것이다. 가장자리 바로 위는 시스템의 몫이다.</summary>
    [Fact]
    public void ATopTileReachesUpToTheScreenEdge()
    {
        var tiles = CornerPaletteLayout.TileFrames(2, ScreenSpot.Top, new Point(960, 0), Work);
        int? Tile(double x, double y) => CornerPaletteLayout.TileAt(new Point(x, y), tiles, ScreenSpot.Top, Screen);
        Assert.Equal(0, Tile(tiles[0].MidX, tiles[0].MidY));
        Assert.Equal(1, Tile(tiles[1].MidX, 10));                                                         // 타일 위의 빈 곳
        Assert.Equal(0, Tile(tiles[0].MaxX + (CornerPaletteLayout.Spacing / 2) - 1, tiles[0].MidY));
        Assert.Null(Tile(tiles[1].MidX, 1));                                                              // 화면 가장자리
        Assert.Null(Tile(tiles[1].MaxX + 40, tiles[1].MidY));
    }

    /// <summary>타일의 크기 · 간격 · 들여쓰기는 장치 독립 픽셀이다 — 150 % 화면에서는 1.5 배 픽셀이다.</summary>
    [Fact]
    public void TheTilesGrowWithTheScreensScale()
    {
        var work = new Rect(0, 0, 2880, 1620);
        var tiles = CornerPaletteLayout.TileFrames(2, ScreenSpot.TopLeft, default, work, scale: 1.5);
        Assert.Equal(new Rect(24, 24, 180, 126), tiles[0]);
        Assert.Equal(tiles[0].MaxY + 15, tiles[1].MinY);
        Assert.Equal(new Rect(6, 6, 216, 303), CornerPaletteLayout.WindowFrame(tiles, scale: 1.5));
    }
}

namespace Waffle.Domain.Tests;

/// <summary>칸 → 창 프레임. 모든 배치(패널, 미리 보기, 배치 단축키, 모서리)가 이 계산 하나를 지나간다.</summary>
public class GridGeometryTests
{
    /// <summary>1920 × 1080 화면, 위에 25 만큼의 작업 표시줄.</summary>
    private static readonly Rect Work = new(0, 25, 1920, 1055);

    private static GridArea Cell(int column, int row) => new(column, row, 1, 1);

    [Fact]
    public void HalvesSplitTheScreenExactly()
    {
        var grid = new GridSize(2, 1);
        Assert.Equal(new Rect(0, 25, 960, 1055), GridGeometry.Frame(Cell(0, 0), grid, Work, GridMargins.None));
        Assert.Equal(new Rect(960, 25, 960, 1055), GridGeometry.Frame(Cell(1, 0), grid, Work, GridMargins.None));
    }

    /// <summary>1000 을 셋으로 나누면 333.33… — 경계를 제각각 반올림하면 1 픽셀 이음매나 겹침이 생긴다.</summary>
    [Fact]
    public void ThirdsTileWithoutASeam()
    {
        var screen = new Rect(0, 0, 1000, 600);
        var grid = new GridSize(3, 1);
        var frames = Enumerable.Range(0, 3).Select(i => GridGeometry.Frame(Cell(i, 0), grid, screen, GridMargins.None)).ToArray();
        Assert.Equal(0, frames[0].MinX);
        Assert.Equal(frames[0].MaxX, frames[1].MinX);
        Assert.Equal(frames[1].MaxX, frames[2].MinX);
        Assert.Equal(1000, frames[2].MaxX);
        Assert.All(frames, frame => Assert.Equal(Math.Round(frame.Width), frame.Width));
    }

    [Fact]
    public void MarginsKeepEdgesAndGapsExact()
    {
        var screen = new Rect(0, 0, 1000, 500);
        var margins = new GridMargins(10, 10, 10, 10, 10, 10);
        var grid = new GridSize(2, 2);
        var topLeft = GridGeometry.Frame(Cell(0, 0), grid, screen, margins);
        var topRight = GridGeometry.Frame(Cell(1, 0), grid, screen, margins);
        var bottomLeft = GridGeometry.Frame(Cell(0, 1), grid, screen, margins);
        Assert.Equal(new Rect(10, 10, 485, 235), topLeft);
        Assert.Equal(10, topRight.MinX - topLeft.MaxX);
        Assert.Equal(10, bottomLeft.MinY - topLeft.MaxY);
        Assert.Equal(990, topRight.MaxX);
        Assert.Equal(490, bottomLeft.MaxY);
    }

    /// <summary>여러 칸에 걸친 영역은 그 안의 간격까지 삼킨다 — 전체 영역은 여백을 뺀 화면 전부다.</summary>
    [Fact]
    public void EverythingFillsTheUsableArea()
    {
        var margins = new GridMargins(8, 12, 16, 20, 6, 6);
        var grid = new GridSize(6, 4);
        Assert.Equal(new Rect(12, 33, 1920 - 12 - 20, 1055 - 8 - 16), GridGeometry.Frame(grid.Everything, grid, Work, margins));
    }

    /// <summary>주 화면 왼쪽의 화면은 x 가 음수다 — 반올림이 부호에 따라 달라지면 거기서만 이음매가 생긴다.</summary>
    [Fact]
    public void AScreenLeftOfThePrimaryTilesTheSame()
    {
        var grid = new GridSize(3, 2);
        var primary = new Rect(0, 0, 1000, 700);
        var leftOfIt = primary.Offset(-1440, 0);
        for (var column = 0; column < 3; column++)
        {
            var a = GridGeometry.Frame(Cell(column, 1), grid, primary, GridMargins.None);
            var b = GridGeometry.Frame(Cell(column, 1), grid, leftOfIt, GridMargins.None);
            Assert.Equal(a.Offset(-1440, 0), b);
        }
    }

    /// <summary>점이 든 칸은 창을 놓는 계산과 같은 배치로 찾는다 — 틈은 앞 칸, 밖은 가까운 끝 칸, 작업 영역의 원점에서부터.</summary>
    [Fact]
    public void APointBelongsToTheCellItIsInAndAGapToTheCellBefore()
    {
        var grid = new GridSize(3, 2);
        var margins = new GridMargins(20, 20, 20, 20, 10, 10);
        for (var row = 0; row < 2; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                var frame = GridGeometry.Frame(Cell(column, row), grid, Work, margins);
                Assert.Equal(new GridCell(column, row), GridGeometry.CellAt(new Point(frame.MidX, frame.MidY), grid, Work, margins));
            }
        }
        var first = GridGeometry.Frame(Cell(0, 0), grid, Work, margins);
        Assert.Equal(new GridCell(0, 0), GridGeometry.CellAt(new Point(first.MaxX + 3, first.MidY), grid, Work, margins));
        Assert.Equal(new GridCell(0, 0), GridGeometry.CellAt(new Point(-500, -500), grid, Work, margins));
        Assert.Equal(new GridCell(2, 1), GridGeometry.CellAt(new Point(5000, 5000), grid, Work, margins));
    }

    /// <summary>여백은 장치 독립 픽셀로 정하고, 화면마다 그 배율로 늘린다 — 150 % 화면에서 10 은 15 픽셀이다.</summary>
    [Fact]
    public void MarginsAreScaledToTheScreen()
    {
        var margins = new GridMargins(10, 10, 10, 10, 10, 10).Scaled(1.5);
        Assert.Equal(new GridMargins(15, 15, 15, 15, 15, 15), margins);
        var screen = new DisplayScreen("hi-dpi", new Rect(0, 0, 3000, 2000), new Rect(0, 0, 3000, 1920), Scale: 1.5);
        var left = UseCases.PlaceWindowUseCase.FrameFor(Cell(0, 0), new GridSize(2, 1), screen, new GridMargins(10, 10, 10, 10, 10, 10));
        Assert.Equal(new Rect(15, 15, 1478, 1890), left);
    }
}

public class GridAreaTests
{
    [Fact]
    public void SpanningIgnoresDragDirection()
    {
        GridCell a = new(4, 3), b = new(1, 0);
        Assert.Equal(new GridArea(1, 0, 4, 4), GridArea.Spanning(a, b));
        Assert.Equal(GridArea.Spanning(a, b), GridArea.Spanning(b, a));
        Assert.Equal(new GridArea(4, 3, 1, 1), GridArea.Spanning(a, a));
    }

    [Fact]
    public void ContainsIsHalfOpen()
    {
        var area = new GridArea(1, 1, 2, 1);
        Assert.True(area.Contains(new GridCell(1, 1)));
        Assert.True(area.Contains(new GridCell(2, 1)));
        Assert.False(area.Contains(new GridCell(3, 1)));
        Assert.False(area.Contains(new GridCell(1, 2)));
    }

    [Fact]
    public void ClampingToASmallerGridKeepsWhatFits()
    {
        var area = new GridArea(4, 2, 4, 4);
        Assert.Equal(new GridArea(4, 2, 2, 2), area.ClampedTo(new GridSize(6, 4)));
        Assert.Null(area.ClampedTo(new GridSize(3, 3)));
    }

    [Fact]
    public void GridSizeIsClamped() =>
        Assert.Equal(new GridSize(1, GridSize.Max), new GridSize(0, 99));

    /// <summary>한계는 12 — 2 · 3 · 4 · 6 으로 나뉘어 절반 · 3분의 1 · 4분의 1 · 6분의 1 이 다 나온다.</summary>
    [Fact]
    public void TheLimitIsTwelveAndSplitsEvenly()
    {
        Assert.Equal(1, GridSize.Min);
        Assert.Equal(12, GridSize.Max);
        Assert.All(new[] { 2, 3, 4, 6 }, divisor => Assert.Equal(0, GridSize.Max % divisor));
        Assert.Equal(new GridSize(12, 12), new GridSize(20, 16));
    }
}

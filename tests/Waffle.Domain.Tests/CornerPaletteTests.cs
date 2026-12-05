using Waffle.Domain.UseCases;

namespace Waffle.Domain.Tests;

/// <summary>모서리 팔레트 — 어느 자리(네 모서리와 위 · 왼쪽 · 오른쪽)에서 열리는지, 무엇을 펼치는지, 창을 어디로 보내는지.</summary>
public class CornerPaletteTests
{
    private static readonly DisplayScreen Primary = Displays.Primary;   // 1920 × 1080, 작업 영역 y 25…1080
    private static readonly IReadOnlyList<DisplayScreen> All = Displays.All;
    private static readonly GridSize TwoByTwo = new(2, 2);

    private static GridArea Area(int column, int row, int columnSpan, int rowSpan) => new(column, row, columnSpan, rowSpan);

    private static ScreenSpot? Spot(double x, double y, IReadOnlyList<DisplayScreen>? screens = null) =>
        CornerPalette.SpotAt(new Point(x, y), screens ?? All)?.Spot;

    // 자리

    /// <summary>처음 값은 그 영역을 가장 단순하게 그리는 격자 위에 있다 — 4분의 1(2 × 2) · 위나 아래 절반(1 × 2) · 옆 절반(2 × 1) · 화면 전체(1 × 1).</summary>
    [Fact]
    public void EachCornerStartsWithItsQuarterThenItsHalvesThenTheWholeArea()
    {
        GridSize[] grids = [TwoByTwo, new(1, 2), new(2, 1), new(1, 1)];
        foreach (var corner in ScreenSpots.All.Where(spot => spot.IsCorner()))
        {
            Assert.Equal(grids, corner.DefaultItems().Select(item => item.Grid));
        }
        Assert.Equal([Area(0, 0, 1, 1), Area(0, 0, 1, 1), Area(0, 0, 1, 1), Area(0, 0, 1, 1)],
                     ScreenSpot.TopLeft.DefaultItems().Select(item => item.Area));
        Assert.Equal([Area(1, 1, 1, 1), Area(0, 1, 1, 1), Area(1, 0, 1, 1), Area(0, 0, 1, 1)],
                     ScreenSpot.BottomRight.DefaultItems().Select(item => item.Area));
    }

    /// <summary>없음 · 그 모서리의 4분의 1 하나는 시스템이 이미 하는 일이라 열지 않는다 — 어떤 격자로 그렸든.</summary>
    [Fact]
    public void ACornerOpensOnlyWhenItOffersMoreThanTheSystemDoesThere()
    {
        var quarter = new CornerPaletteItem(Guid.NewGuid(), TwoByTwo, Area(0, 0, 1, 1));
        var sameOnSixBySix = new CornerPaletteItem(Guid.NewGuid(), new GridSize(6, 6), Area(0, 0, 3, 3));
        var otherCorner = new CornerPaletteItem(Guid.NewGuid(), TwoByTwo, Area(1, 0, 1, 1));
        Assert.False(CornerPalette.Opens([], ScreenSpot.TopLeft));
        Assert.False(CornerPalette.Opens([quarter], ScreenSpot.TopLeft));
        Assert.False(CornerPalette.Opens([sameOnSixBySix], ScreenSpot.TopLeft));
        Assert.True(CornerPalette.Opens([otherCorner], ScreenSpot.TopLeft));
        Assert.True(CornerPalette.Opens([quarter, otherCorner], ScreenSpot.TopLeft));
        Assert.True(CornerPalette.Opens([quarter], ScreenSpot.TopRight));
        Assert.All(ScreenSpots.All, spot => Assert.True(CornerPalette.Opens(spot.DefaultItems(), spot)));
    }

    /// <summary>왼쪽 · 오른쪽은 2열의 1칸(절반)과 3열의 1칸(3분의 1), 위는 화면 전체와 2행 중 위 1칸.</summary>
    [Fact]
    public void TheEdgesStartWithTheirHalvesAndThirdsAndTheTopWithTheWholeAreaAndItsTopHalf()
    {
        Assert.Equal([new GridSize(2, 1), new GridSize(3, 1)], ScreenSpot.Left.DefaultItems().Select(item => item.Grid));
        Assert.Equal([Area(0, 0, 1, 1), Area(0, 0, 1, 1)], ScreenSpot.Left.DefaultItems().Select(item => item.Area));
        Assert.Equal([Area(1, 0, 1, 1), Area(2, 0, 1, 1)], ScreenSpot.Right.DefaultItems().Select(item => item.Area));
        Assert.Equal([new GridSize(1, 1), new GridSize(1, 2)], ScreenSpot.Top.DefaultItems().Select(item => item.Grid));
        Assert.Equal([Area(0, 0, 1, 1), Area(0, 0, 1, 1)], ScreenSpot.Top.DefaultItems().Select(item => item.Area));
    }

    /// <summary>가장자리도 시스템이 거기서 주는 것 — 옆 절반 · 화면 전체 — 하나뿐이면 열지 않는다.</summary>
    [Fact]
    public void AnEdgeOpensOnlyWhenItOffersMoreThanTheSystemDoesThere()
    {
        var leftHalf = new CornerPaletteItem(Guid.NewGuid(), new GridSize(6, 1), Area(0, 0, 3, 1));
        var leftThird = new CornerPaletteItem(Guid.NewGuid(), new GridSize(6, 1), Area(0, 0, 2, 1));
        var whole = new CornerPaletteItem(Guid.NewGuid(), new GridSize(4, 4), Area(0, 0, 4, 4));
        Assert.False(CornerPalette.Opens([leftHalf], ScreenSpot.Left));
        Assert.True(CornerPalette.Opens([leftHalf], ScreenSpot.Right));
        Assert.True(CornerPalette.Opens([leftThird], ScreenSpot.Left));
        Assert.False(CornerPalette.Opens([whole], ScreenSpot.Top));
        Assert.True(CornerPalette.Opens([whole], ScreenSpot.TopLeft));
    }

    // 모서리

    [Fact]
    public void ACornerIsWhereThePointerStopsAgainstTwoEdges()
    {
        Assert.Equal(ScreenSpot.TopLeft, Spot(0, 0));
        Assert.Equal(ScreenSpot.TopLeft, Spot(20, 10));
        Assert.Equal(ScreenSpot.BottomRight, Spot(3000, 1520));   // 맨 오른쪽 · 맨 아래 가장자리 위에 앉은 포인터도
        Assert.Equal(ScreenSpot.Top, Spot(100, 0));                // 모서리가 아니면 위 가장자리
        Assert.Null(Spot(960, 540));
    }

    /// <summary>작업 영역의 모서리에서부터 잰다 — 위의 작업 표시줄 바로 아래도 위쪽 모서리다.</summary>
    [Fact]
    public void ATopCornerReachesJustBelowTheBarAtTheTop()
    {
        // 주 화면: 작업 표시줄 y 0…25, 작업 영역 y 25…1080
        IReadOnlyList<DisplayScreen> primary = [Primary];
        Assert.Equal(ScreenSpot.TopLeft, Spot(5, 10, primary));       // 작업 표시줄 위
        Assert.Equal(ScreenSpot.TopLeft, Spot(5, 40, primary));       // 작업 표시줄 바로 아래
        Assert.Equal(ScreenSpot.TopRight, Spot(1915, 45, primary));
        Assert.Equal(ScreenSpot.Left, Spot(5, 60, primary));          // 모서리에서 24 넘게 — 왼쪽 가장자리
        Assert.Null(Spot(12, 60, primary));                           // 가장자리에서도 떨어지면 아무것도
    }

    /// <summary>위 · 왼쪽 · 오른쪽 가장자리는 모서리가 아닌 곳에서 가장자리에 붙어 있을 때(6) — 그 바깥의 작업 표시줄 위도. 아래 가장자리는 없다.</summary>
    [Fact]
    public void TheLeftRightAndTopEdgesCountWhenThePointerIsAgainstThem()
    {
        IReadOnlyList<DisplayScreen> primary = [Primary];
        Assert.Equal(ScreenSpot.Top, Spot(960, 0, primary));       // 작업 표시줄 위
        Assert.Equal(ScreenSpot.Top, Spot(960, 30, primary));      // 작업 영역 위 가장자리에서 5
        Assert.Null(Spot(960, 40, primary));
        Assert.Equal(ScreenSpot.Left, Spot(2, 540, primary));
        Assert.Null(Spot(12, 540, primary));                       // 가장자리에서 떨어져 있다
        Assert.Equal(ScreenSpot.Right, Spot(1918, 540, primary));
        Assert.Null(Spot(960, 1079, primary));                     // 아래 가장자리
        Assert.Equal(ScreenSpot.TopLeft, Spot(2, 40, primary));    // 모서리가 먼저다
        Assert.Equal(ScreenSpot.Left, Spot(2, 60, primary));       // 모서리에서 내려오면 왼쪽 가장자리
    }

    /// <summary>옆이나 위아래로 다른 화면이 이어져도 화면마다 네 모서리가 다 있다.</summary>
    [Fact]
    public void EveryDisplayHasAllFourCorners()
    {
        // 주 화면의 왼쪽 아래: 왼쪽 화면(y 180…1080)이 이어지지만 모서리다.
        var bottomLeft = CornerPalette.SpotAt(new Point(0, 1079), All);
        Assert.Equal(ScreenSpot.BottomLeft, bottomLeft?.Spot);
        Assert.Equal("primary", bottomLeft?.Screen.Id);
        // 주 화면의 오른쪽 위: 오른쪽 화면(y -400…1520)이 이어지지만 모서리다.
        var topRight = CornerPalette.SpotAt(new Point(1919, 0), All);
        Assert.Equal(ScreenSpot.TopRight, topRight?.Spot);
        Assert.Equal("primary", topRight?.Screen.Id);
        // 경계 위의 점은 그 점이 들어 있는 화면의 것이다 — 오른쪽 화면의 왼쪽 위.
        var corner = CornerPalette.SpotAt(new Point(1920, -400), All);
        Assert.Equal(ScreenSpot.TopLeft, corner?.Spot);
        Assert.Equal("right", corner?.Screen.Id);
        // 오른쪽 화면의 왼쪽 아래 — 주 화면 쪽으로 이어지는 높이지만 모서리다.
        Assert.Equal(ScreenSpot.BottomLeft, Spot(1925, 1515));
    }

    /// <summary>판정 거리는 장치 독립 픽셀이다 — 200 % 화면에서 모서리는 48 픽셀, 가장자리는 12 픽셀까지다.</summary>
    [Fact]
    public void TheReachesGrowWithTheDisplaysScale()
    {
        IReadOnlyList<DisplayScreen> hiDpi = [new("hi-dpi", new Rect(0, 0, 3840, 2160), new Rect(0, 0, 3840, 2100), Scale: 2)];
        Assert.Equal(ScreenSpot.TopLeft, Spot(40, 40, hiDpi));
        Assert.Equal(ScreenSpot.Left, Spot(10, 1000, hiDpi));
        Assert.Null(Spot(14, 1000, hiDpi));
    }

    // 시스템의 스냅을 따른다

    /// <summary>시스템의 미리 보기는 맞출 자리보다 조금 바깥으로 그려질 수 있다 — 어느 쪽에 있는지만 본다.</summary>
    private static Rect Preview(Rect tile) => tile.Inset(-15, -15);

    private static FakeTiling Tiling(params ScreenSpot[] untiled) => new() { Untiled = [.. untiled] };

    private static (CornerPaletteUseCase UseCase, FakeWindows Windows) MakeUseCase(
        Rect window, FakeTiling? tiling = null, FakeSettings? store = null, FakeMoves? moves = null)
    {
        var windows = new FakeWindows(window);
        store ??= new FakeSettings();
        var useCase = new CornerPaletteUseCase(
            windows, new FakeScreens(Primary), tiling ?? Tiling(), moves ?? new FakeMoves(),
            new CornerPaletteSettings(store, new FakeCornerPlaces(store), Guid.NewGuid), new GridSettings(store));
        return (useCase, windows);
    }

    /// <summary>미리 보기가 작업 영역의 어느 쪽을 덮는지로 자리를 안다: 4분의 1 은 모서리, 옆 절반은 왼쪽 · 오른쪽, 전체는 위.</summary>
    [Fact]
    public void TheSystemsPreviewTellsTheSpotByWhereItSits()
    {
        static ScreenSpot? Of(Rect tile) => CornerPalette.SpotForPreview(Preview(tile), [Primary])?.Spot;
        Assert.Equal(ScreenSpot.Left, Of(new Rect(0, 25, 960, 1055)));
        Assert.Equal(ScreenSpot.Right, Of(new Rect(960, 25, 960, 1055)));
        Assert.Equal(ScreenSpot.TopLeft, Of(new Rect(0, 25, 960, 527)));
        Assert.Equal(ScreenSpot.BottomRight, Of(new Rect(960, 552, 960, 528)));
        Assert.Equal(ScreenSpot.Top, Of(new Rect(0, 25, 1920, 1055)));
        Assert.Equal(ScreenSpot.Top, Of(new Rect(10, 35, 1900, 1035)));   // 여백이 있어도
        Assert.Null(Of(new Rect(0, 552, 1920, 528)));                     // 아래 절반은 자리가 없다
    }

    /// <summary>시스템이 스냅하는 곳에서는 미리 보기가 뜨기 전에는 아무것도 열지 않는다. 미리 보기가 뜨면 그 자리다.</summary>
    [Fact]
    public void WhereTheSystemTilesTheSpotIsItsPreview()
    {
        var tiling = Tiling();
        var (useCase, _) = MakeUseCase(new Rect(300, 300, 800, 600), tiling);
        Assert.True(useCase.DragBegan(new Point(400, 310)));
        Assert.Equal(1, tiling.Watched);                          // 끌기가 시작될 때 지금 화면을 적어 둔다
        Assert.Null(useCase.SpotAt(new Point(2, 2)));             // 모서리지만 시스템이 아직이다
        Assert.False(useCase.SystemPreviewShows);
        tiling.PreviewFrame = Preview(new Rect(0, 25, 960, 1055));
        var found = useCase.SpotAt(new Point(2, 540));
        Assert.Equal(ScreenSpot.Left, found?.Spot);
        Assert.True(found?.BySystem);
        Assert.True(useCase.SystemPreviewShows);
    }

    /// <summary>시스템이 스냅하지 않는 곳 — 스냅을 꺼 둔 경우 — 에서는 포인터가 붙은 자리를 쓴다.</summary>
    [Fact]
    public void WhereTheSystemDoesNotTileThePointerDecides()
    {
        var tiling = Tiling(ScreenSpot.Top);   // 위로 끌어 채우기만 꺼 둔 경우
        var (useCase, _) = MakeUseCase(new Rect(300, 300, 800, 600), tiling);
        Assert.Equal(ScreenSpot.Top, useCase.SpotAt(new Point(960, 0))?.Spot);
        Assert.False(useCase.SpotAt(new Point(960, 0))?.BySystem);
        Assert.Null(useCase.SpotAt(new Point(2, 2)));             // 모서리는 시스템을 기다린다
        tiling.Untiled = [.. ScreenSpots.All];                    // 스냅을 모두 꺼 둔 경우
        Assert.Equal(ScreenSpot.TopLeft, useCase.SpotAt(new Point(2, 2))?.Spot);
    }

    [Fact]
    public void OnlyADragThatMovesTheWindowCounts()
    {
        var (useCase, windows) = MakeUseCase(new Rect(300, 300, 800, 600));
        Assert.False(useCase.DragBegan(new Point(10, 10)));       // 창 밖에서 시작한 끌기
        Assert.True(useCase.DragBegan(new Point(400, 310)));
        Assert.False(useCase.IsMovingHeldWindow(ScreenSpot.BottomRight, Primary));   // 아직 그대로
        windows.Frame = new Rect(301, 300, 800, 600);
        Assert.False(useCase.IsMovingHeldWindow(ScreenSpot.BottomRight, Primary));   // 반올림 정도는 움직임이 아니다
        windows.Frame = new Rect(10, 30, 800, 600);
        Assert.True(useCase.IsMovingHeldWindow(ScreenSpot.BottomRight, Primary));
        // 크기 조절은 옮기기가 아니다 — 끄는 쪽의 맞은편 가장자리가 제자리에 남는다
        windows.Frame = new Rect(300, 300, 640, 600);    // 오른쪽 가장자리
        Assert.False(useCase.IsMovingHeldWindow(ScreenSpot.BottomRight, Primary));
        windows.Frame = new Rect(100, 120, 1000, 780);   // 왼쪽 위 모서리
        Assert.False(useCase.IsMovingHeldWindow(ScreenSpot.BottomRight, Primary));
        windows.Frame = new Rect(500, 300, 600, 600);    // 왼쪽 가장자리
        Assert.False(useCase.IsMovingHeldWindow(ScreenSpot.BottomRight, Primary));
        useCase.DragEnded();
        Assert.Null(useCase.HeldWindow);
    }

    /// <summary>작업 영역의 위끝에 붙은 창은 더 올라가지 못한다. 제목 표시줄을 잡고 위쪽 모서리로 올리면 창이 그대로여도 옮기는 중이다.</summary>
    [Fact]
    public void AWindowAgainstTheTopDraggedIntoATopCornerCountsAsMoving()
    {
        var (useCase, _) = MakeUseCase(new Rect(0, 25, 470, 480));   // 작업 영역(y 25)의 위끝에 붙은 창
        Assert.True(useCase.DragBegan(new Point(200, 40)));             // 제목 표시줄
        Assert.True(useCase.IsMovingHeldWindow(ScreenSpot.TopLeft, Primary));
        Assert.True(useCase.IsMovingHeldWindow(ScreenSpot.TopRight, Primary));
        Assert.False(useCase.IsMovingHeldWindow(ScreenSpot.BottomLeft, Primary));   // 아래로는 막히지 않는다
    }

    /// <summary>그 밖에는 창이 그대로면 옮기기가 아니다 — 본문에서 시작한 끌기, 가장자리를 잡은 크기 조절, 위끝에 붙지 않은 창.</summary>
    [Fact]
    public void AWindowThatStaysPutOtherwiseIsNotMoving()
    {
        var (useCase, _) = MakeUseCase(new Rect(0, 25, 470, 480));
        Assert.True(useCase.DragBegan(new Point(200, 300)));            // 본문 — 글자 고르기
        Assert.False(useCase.IsMovingHeldWindow(ScreenSpot.TopLeft, Primary));
        Assert.True(useCase.DragBegan(new Point(200, 27)));             // 위 가장자리 — 크기 조절
        Assert.False(useCase.IsMovingHeldWindow(ScreenSpot.TopLeft, Primary));
        Assert.True(useCase.DragBegan(new Point(2, 40)));               // 왼쪽 가장자리
        Assert.False(useCase.IsMovingHeldWindow(ScreenSpot.TopLeft, Primary));
        var (lower, _) = MakeUseCase(new Rect(0, 100, 470, 480));
        Assert.True(lower.DragBegan(new Point(200, 115)));              // 위끝에서 떨어진 창
        Assert.False(lower.IsMovingHeldWindow(ScreenSpot.TopLeft, Primary));
    }

    /// <summary>스냅된 창은 끌기 시작하자마자 원래 크기로 돌아간다. 크기가 바뀌었어도 창이 통째로 다른 곳에 가 있으면 옮기기다.</summary>
    [Fact]
    public void ATiledWindowGivenItsSizeBackStillCountsAsMoving()
    {
        var (useCase, windows) = MakeUseCase(new Rect(0, 25, 960, 1055));   // 왼쪽 절반에 스냅된 창
        Assert.True(useCase.DragBegan(new Point(480, 40)));
        windows.Frame = new Rect(1400, 25, 800, 600);    // 원래 크기로 오른쪽 위 모서리까지
        Assert.True(useCase.IsMovingHeldWindow(ScreenSpot.TopRight, Primary));
        windows.Frame = new Rect(-300, 25, 800, 600);    // 왼쪽 위 모서리, 화면 밖으로 걸친 채
        Assert.True(useCase.IsMovingHeldWindow(ScreenSpot.TopLeft, Primary));
    }

    /// <summary>자리는 그 자리의 격자와 여백으로 계산한다.</summary>
    [Fact]
    public void APlaceGoesToItsAreaWithTheMargins()
    {
        var (useCase, windows) = MakeUseCase(new Rect(300, 300, 800, 600));
        useCase.DragBegan(new Point(400, 310));
        var window = Assert.IsType<TargetWindow>(useCase.HeldWindow);
        var bottomRight = new CornerPaletteItem(Guid.NewGuid(), TwoByTwo, Area(1, 1, 1, 1));
        Assert.Equal(new PlacementOutcome.Placed(new Rect(960, 553, 960, 527)),
                     useCase.Place(window, bottomRight, Primary).Outcome);
        Assert.Equal(new Rect(960, 553, 960, 527), windows.Frame);

        var margins = new GridMargins(10, 10, 10, 10, 0, 0);
        var leftThird = new CornerPaletteItem(Guid.NewGuid(), new GridSize(3, 1), Area(0, 0, 1, 1));
        Assert.Equal(new Rect(10, 35, 633, 1035), CornerPaletteUseCase.FrameFor(leftThird, Primary, margins));
    }

    /// <summary>놓을 자리는 설정 ▸ 여백을 따른다 — 켜면 미리 보기도 놓는 자리도 그만큼 안으로.</summary>
    [Fact]
    public void APlaceKeepsTheMarginsSwitchedOnInSettings()
    {
        var store = new FakeSettings();
        var (useCase, windows) = MakeUseCase(new Rect(300, 300, 800, 600), store: store);
        useCase.DragBegan(new Point(400, 310));
        var window = Assert.IsType<TargetWindow>(useCase.HeldWindow);
        store.SetBool(Setting.EdgeMarginsEnabled, true);
        var leftThird = new CornerPaletteItem(Guid.NewGuid(), new GridSize(3, 1), Area(0, 0, 1, 1));
        Assert.Equal(new Rect(10, 35, 633, 1035), useCase.FrameFor(leftThird, Primary));
        useCase.Place(window, leftThird, Primary);
        Assert.Equal(new Rect(10, 35, 633, 1035), windows.Frame);
    }

    /// <summary>자리마다 펼칠 것은 설정 ▸ 모서리에서 온다 — 처음에는 그 자리의 기본 목록, 고르면 고른 것.</summary>
    [Fact]
    public void WhatASpotOffersComesFromSettings()
    {
        var store = new FakeSettings();
        var places = new FakeCornerPlaces(store);
        var useCase = new CornerPaletteUseCase(
            new FakeWindows(null), new FakeScreens(Primary), Tiling(), new FakeMoves(),
            new CornerPaletteSettings(store, places, Guid.NewGuid), new GridSettings(store));
        Assert.Equal(ScreenSpot.TopLeft.DefaultItems().Count, useCase.Places(ScreenSpot.TopLeft).Count);
        Assert.True(useCase.Opens(ScreenSpot.TopLeft));
        places.Save([ScreenSpot.TopLeft.SystemTile(Guid.NewGuid())], ScreenSpot.TopLeft);
        Assert.False(useCase.Opens(ScreenSpot.TopLeft));   // 시스템이 주는 것뿐
        store.SetBool(Setting.CornerPaletteEnabled, false);
        Assert.False(useCase.IsEnabled);
    }

    /// <summary>시스템이 제 스냅에 쓰는 자리는 설정 ▸ 모서리에 나오지 않는다 — Windows 에서는 위 가장자리.</summary>
    [Fact]
    public void ASpotTheSystemKeepsIsNotOffered()
    {
        var (useCase, _) = MakeUseCase(new Rect(300, 300, 800, 600), Tiling([.. ScreenSpots.All.Where(spot => spot != ScreenSpot.Top)]));
        Assert.False(useCase.Offers(ScreenSpot.Top));
        Assert.All(ScreenSpots.All.Where(spot => spot != ScreenSpot.Top), spot => Assert.True(useCase.Offers(spot)));
    }

    /// <summary>창 끌기의 시작 · 끝은 유스케이스를 지나 알려진다.</summary>
    [Fact]
    public void TheDragComesThroughTheUseCase()
    {
        var moves = new FakeMoves();
        var (useCase, _) = MakeUseCase(new Rect(300, 300, 800, 600), moves: moves);
        var told = new List<string>();
        useCase.WatchMoves(() => told.Add("started"), () => told.Add("ended"));
        moves.Start();
        moves.End();
        Assert.Equal(["started", "ended"], told);
    }
}

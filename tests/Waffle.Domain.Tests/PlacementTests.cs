using Waffle.Domain.UseCases;

namespace Waffle.Domain.Tests;

/// <summary>창을 옮기는 두 유스케이스를 가짜 게이트웨이 위에서 — 창도 화면도 없이 — 돌린다. 여백과 순환은 설정에서 온다: 처음 그대로면 여백도 순환도 없다.</summary>
public class PlacementTests
{
    private readonly FakeScreens screens = new(Displays.Left, Displays.Primary, Displays.Right);
    private readonly FakeSettings store = new();

    /// <summary>Settings as they start: no margins, no cycling.</summary>
    private GridSettings Settings => new(store);

    private GridSettings Cycling()
    {
        store.SetBool(Setting.CyclesScreens, true);
        return Settings;
    }

    private static LayoutShortcut Layout() =>
        new(Guid.NewGuid(), "Left half", new GridSize(2, 1), new GridArea(0, 0, 1, 1), IsEnabled: true, IsGlobal: true);

    private static PlacementOutcome Placed(double x, double y, double width, double height) =>
        new PlacementOutcome.Placed(new Rect(x, y, width, height));

    // 배치 단축키

    [Fact]
    public void AShortcutPlacesTheWindowOnTheScreenItIsOn()
    {
        var windows = new FakeWindows(new Rect(2000, 0, 500, 500));   // on the right display
        var useCase = new ApplyLayoutShortcutUseCase(windows, screens, Cycling());
        Assert.Equal(Placed(1920, -400, 540, 1920), useCase.Execute(Layout()).Outcome);
    }

    [Fact]
    public void PressingAgainCyclesThroughTheScreens()
    {
        var windows = new FakeWindows(new Rect(100, 100, 500, 500));
        var useCase = new ApplyLayoutShortcutUseCase(windows, screens, Cycling());
        var shortcut = Layout();
        var landed = new List<double>();
        for (var i = 0; i < 4; i++)
        {
            if (useCase.Execute(shortcut).Outcome is PlacementOutcome.Placed placed)
            {
                landed.Add(placed.Frame.MinX);
            }
        }
        // primary → right → left (wraps) → primary
        Assert.Equal([0, 1920, -1440, 0], landed);
    }

    [Fact]
    public void WithoutCyclingTheWindowStaysOnItsScreen()
    {
        var windows = new FakeWindows(new Rect(100, 100, 500, 500));
        var useCase = new ApplyLayoutShortcutUseCase(windows, screens, Settings);
        var shortcut = Layout();
        useCase.Execute(shortcut);
        Assert.Equal(Placed(0, 25, 960, 1055), useCase.Execute(shortcut).Outcome);
    }

    /// <summary>사이에 창을 손으로 옮겼으면 새로 시작한 것이다 — 순환하지 않고 지금 화면에 놓는다.</summary>
    [Fact]
    public void MovingTheWindowInBetweenStartsOver()
    {
        var windows = new FakeWindows(new Rect(100, 100, 500, 500));
        var useCase = new ApplyLayoutShortcutUseCase(windows, screens, Cycling());
        var shortcut = Layout();
        useCase.Execute(shortcut);
        windows.Frame = new Rect(300, 300, 400, 400);
        Assert.Equal(Placed(0, 25, 960, 1055), useCase.Execute(shortcut).Outcome);
    }

    [Fact]
    public void ADifferentShortcutDoesNotCycle()
    {
        var windows = new FakeWindows(new Rect(100, 100, 500, 500));
        var useCase = new ApplyLayoutShortcutUseCase(windows, screens, Cycling());
        useCase.Execute(Layout());
        Assert.Equal(Placed(0, 25, 960, 1055), useCase.Execute(Layout()).Outcome);
    }

    /// <summary>크기를 반올림하는 앱에서도 순환한다 — 요청한 프레임이 아니라 창이 받아들인 프레임과 비교한다.</summary>
    [Fact]
    public void CyclingWorksForAppsThatRoundTheirSize()
    {
        var windows = new FakeWindows(new Rect(100, 100, 500, 500))
        {
            Constrain = frame => frame with { Width = frame.Width - 7, Height = frame.Height - 11 },
        };
        var useCase = new ApplyLayoutShortcutUseCase(windows, screens, Cycling());
        var shortcut = Layout();
        useCase.Execute(shortcut);
        var second = Assert.IsType<PlacementOutcome.Placed>(useCase.Execute(shortcut).Outcome);
        Assert.Equal(1920, second.Frame.MinX);
    }

    [Fact]
    public void NoWindowIsReported()
    {
        var useCase = new ApplyLayoutShortcutUseCase(new FakeWindows(null), screens, Cycling());
        Assert.IsType<PlacementOutcome.NoWindow>(useCase.Execute(Layout()).Outcome);
    }

    /// <summary>모든 배치는 설정 ▸ 여백을 지킨다 — 켠 부분만, 0…200 안에서.</summary>
    [Fact]
    public void AShortcutKeepsTheMarginsThatAreSwitchedOn()
    {
        store.SetBool(Setting.EdgeMarginsEnabled, true);
        store.SetInt(Setting.GapHorizontal, 40);   // 사이 여백은 꺼져 있다
        var windows = new FakeWindows(new Rect(100, 100, 500, 500));
        var useCase = new ApplyLayoutShortcutUseCase(windows, screens, Settings);
        Assert.Equal(Placed(10, 35, 950, 1035), useCase.Execute(Layout()).Outcome);
    }

    // 패널

    [Fact]
    public void ThePanelStandsForTheWindowsScreenElseThePointers()
    {
        var withWindow = new PlaceWindowUseCase(new FakeWindows(new Rect(-1000, 300, 400, 300)), screens, Settings);
        Assert.Equal("left", withWindow.CurrentContext()?.Screen.Id);

        screens.Pointer = new Point(2400, 0);
        var withoutWindow = new PlaceWindowUseCase(new FakeWindows(null), screens, Settings);
        Assert.Equal("right", withoutWindow.CurrentContext()?.Screen.Id);
        Assert.Null(withoutWindow.CurrentContext()?.Window);
    }

    /// <summary>패널 머리에는 창의 앱이 나온다 — 앱이 주는 이름, 그리고 패널이 그리는 크기의 아이콘.</summary>
    [Fact]
    public void ThePanelKnowsTheWindowsAppAndAsksForItsIconAtTheSizeItIsShown()
    {
        var windows = new FakeWindows(new Rect(100, 100, 400, 300)) { AppName = "Mail" };
        var useCase = new PlaceWindowUseCase(windows, screens, Settings);
        var app = useCase.AppOf(useCase.CurrentContext()!.Window!.Value, 27);
        Assert.Equal("Mail", app.Name);
        Assert.Equal(27, app.Icon?.Width);
    }

    [Fact]
    public void ThePanelPlacesTheFrontWindowOnItsScreen()
    {
        var windows = new FakeWindows(new Rect(100, 100, 500, 500));
        var useCase = new PlaceWindowUseCase(windows, screens, Settings);
        var outcome = useCase.Execute(new GridArea(1, 0, 1, 1), new GridSize(2, 1), Displays.Primary).Outcome;
        Assert.Equal(Placed(960, 25, 960, 1055), outcome);
        Assert.Equal(new Rect(960, 25, 960, 1055), windows.Frame);
    }

    /// <summary>
    /// 놓기는 개발자 로그가 말할 것을 함께 돌려준다 — 창의 앱, 격자와 (격자가 받는 대로의) 칸, 화면의 작업 영역, 창이 있던 곳 · 보낸 곳 ·
    /// 간 곳. 창이 없으면 격자와 칸뿐이다.
    /// </summary>
    [Fact]
    public void APlacementTellsWhereTheWindowWasAndWhereItWasSent()
    {
        var windows = new FakeWindows(new Rect(100, 100, 500, 500)) { Constrain = asked => asked with { Width = 900 } };
        var panel = new PlaceWindowUseCase(windows, screens, Settings);
        var right = new GridArea(1, 0, 1, 1);
        var grid = new GridSize(2, 1);
        Assert.Equal(
            new PlacementReport(Placed(960, 25, 900, 1055), grid, right, "Notes", Displays.Primary.WorkArea,
                                new Rect(100, 100, 500, 500), new Rect(960, 25, 960, 1055)),
            panel.Execute(right, grid, Displays.Primary));

        var shortcuts = new ApplyLayoutShortcutUseCase(windows, screens, Settings);
        var wide = new LayoutShortcut(Guid.NewGuid(), "Wide", grid, new GridArea(1, 0, 3, 1), true, true);
        Assert.Equal(right, shortcuts.Execute(wide).Area);
        windows.Frame = null;
        Assert.Equal(new PlacementReport(new PlacementOutcome.NoWindow(), grid, right), shortcuts.Execute(wide));
        Assert.Equal(new PlacementReport(new PlacementOutcome.NoWindow(), grid, right, WorkArea: Displays.Primary.WorkArea),
                     panel.Execute(right, grid, Displays.Primary));
    }

    /// <summary>미리 보기도 놓을 자리도 같은 여백으로 — 설정이 바뀌면 다음 계산부터 따른다.</summary>
    [Fact]
    public void ThePanelsPreviewAndPlacementKeepTheSameMargins()
    {
        var windows = new FakeWindows(new Rect(100, 100, 500, 500));
        var useCase = new PlaceWindowUseCase(windows, screens, Settings);
        var area = new GridArea(1, 0, 1, 1);
        var grid = new GridSize(2, 1);
        store.SetBool(Setting.GapsEnabled, true);
        store.SetInt(Setting.GapHorizontal, 20);
        var preview = useCase.FrameFor(area, grid, Displays.Primary);
        Assert.Equal(new Rect(970, 25, 950, 1055), preview);
        Assert.Equal(new PlacementOutcome.Placed(preview), useCase.Execute(area, grid, Displays.Primary).Outcome);
    }

    /// <summary>여백은 장치 독립 픽셀이다 — 150 % 화면에서는 1.5 배로 놓인다.</summary>
    [Fact]
    public void ThePanelsMarginsAreScaledToItsScreen()
    {
        store.SetBool(Setting.EdgeMarginsEnabled, true);
        var scaled = Displays.Primary with { Scale = 1.5 };
        var useCase = new PlaceWindowUseCase(new FakeWindows(new Rect(100, 100, 500, 500)), screens, Settings);
        Assert.Equal(new Rect(15, 40, 945, 1025), useCase.FrameFor(new GridArea(0, 0, 1, 1), new GridSize(2, 1), scaled));
    }
}

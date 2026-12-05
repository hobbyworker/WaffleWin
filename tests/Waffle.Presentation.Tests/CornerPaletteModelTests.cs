namespace Waffle.Presentation.Tests;

/// <summary>
/// 모서리 팔레트 — 창을 끌어 모서리에서 잠깐 멈추면 자리가 펼쳐지고, 타일 위에서 놓으면 그 자리로 간다. 바로 놓거나 가장자리에
/// 붙여 놓으면 Windows의 맞춤에 맡긴다.
/// </summary>
public class CornerPaletteModelTests
{
    private static readonly WindowHandle Handle = new(7);

    private readonly FakeSettings store = new();
    private readonly FakeWindows windows = new();
    private readonly FakeScreens screens = new(Displays.Primary);
    private readonly FakePaletteView view = new();
    private readonly FakeMoves moves = new();
    private readonly FakeFeedback feedback = new();
    private readonly CornerPaletteModel model;
    private TimeSpan now;

    public CornerPaletteModelTests()
    {
        // Snapping off everywhere: the pointer decides, as on Windows away from the top edge.
        var tiling = new FakeTiling { Untiled = [.. ScreenSpots.All] };
        var palette = new CornerPaletteUseCase(
            windows, screens, tiling, moves, new CornerPaletteSettings(store, new FakeCornerPlaces(store), Guid.NewGuid), new GridSettings(store));
        model = new CornerPaletteModel(palette, view, feedback, feedback, () => now);
    }

    /// <summary>A window grabbed by its title bar, the pointer on it.</summary>
    private void Grab()
    {
        var window = new TargetWindow(Handle, new Rect(400, 300, 800, 600));
        windows.Under = window;
        windows.Front = window;
        screens.Pointer = new Point(600, 310);
        moves.Start();
    }

    /// <summary>The window follows the pointer into the top-left corner and rests there.</summary>
    private void RestInTopLeftCorner()
    {
        screens.Pointer = new Point(2, 2);
        windows.Front = new TargetWindow(Handle, new Rect(-190, -6, 800, 600));
        model.Look();
        now += CornerPaletteModel.HoldDelay;
        model.Look();
    }

    [Fact]
    public void HoldingAtACornerOpensItsPlaces()
    {
        Grab();
        Assert.True(view.Looking);
        RestInTopLeftCorner();
        Assert.NotNull(view.Shown);
        Assert.Equal(ScreenSpot.TopLeft.DefaultItems().Count, view.Shown.Places.Count);
    }

    [Fact]
    public void NotBeforeTheHoldIsLongEnough()
    {
        Grab();
        screens.Pointer = new Point(2, 2);
        windows.Front = new TargetWindow(Handle, new Rect(-190, -6, 800, 600));
        model.Look();
        now += CornerPaletteModel.HoldDelay / 2;
        model.Look();
        Assert.Null(view.Shown);
    }

    [Fact]
    public void LettingGoOverATileSendsTheWindowThere()
    {
        Grab();
        RestInTopLeftCorner();
        var tile = view.Shown!.Tiles[0];
        screens.Pointer = new Point(tile.MidX, tile.MidY);
        model.Look();
        Assert.Equal(0, view.Hovered);
        Assert.NotNull(view.Preview);

        moves.End();
        Assert.Null(view.Shown);
        view.RunPending();
        var (frame, window) = Assert.Single(windows.Moves);
        Assert.Equal(Handle, window);
        // The top-left corner's first place is its quarter.
        Assert.Equal(new Rect(0, 0, 960, 516), frame);
        Assert.Equal(0, feedback.Noes);
        Assert.Equal(1, feedback.Placements);
    }

    [Fact]
    public void LettingGoAgainstTheEdgeIsLeftToWindows()
    {
        Grab();
        RestInTopLeftCorner();
        screens.Pointer = new Point(1, 1);
        model.Look();
        moves.End();
        view.RunPending();
        Assert.Empty(windows.Moves);
    }

    [Fact]
    public void ADragThatMovesNoWindowOpensNothing()
    {
        Grab();
        // Selecting text in the window: the window stays where it was.
        screens.Pointer = new Point(2, 2);
        model.Look();
        now += CornerPaletteModel.HoldDelay;
        model.Look();
        Assert.Null(view.Shown);
    }

    [Fact]
    public void SwitchedOffItDoesNothing()
    {
        store.SetBool(Setting.CornerPaletteEnabled, false);
        Grab();
        Assert.False(view.Looking);
    }

    /// <summary>끄는 순간 따라가던 끌기를 놓는다 — 열린 팔레트도 닫는다.</summary>
    [Fact]
    public void SwitchingItOffMidDragLetsGo()
    {
        Grab();
        RestInTopLeftCorner();
        Assert.NotNull(view.Shown);
        store.SetBool(Setting.CornerPaletteEnabled, false);
        Assert.Null(view.Shown);
        Assert.False(view.Looking);
        moves.End();
        view.RunPending();
        Assert.Empty(windows.Moves);
    }

    /// <summary>미리 보기는 설정 ▸ 격자의 미리 보기를 따른다.</summary>
    [Fact]
    public void NoPreviewWhenItIsSwitchedOff()
    {
        store.SetBool(Setting.ShowsResizePreview, false);
        Grab();
        RestInTopLeftCorner();
        var tile = view.Shown!.Tiles[0];
        screens.Pointer = new Point(tile.MidX, tile.MidY);
        model.Look();
        Assert.Equal(0, view.Hovered);
        Assert.Null(view.Preview);
    }

    private sealed class FakePaletteView : ICornerPaletteView
    {
        private readonly List<Action> pending = [];

        public CornerPaletteShown? Shown { get; private set; }

        public int? Hovered { get; private set; }

        public Rect? Preview { get; private set; }

        public bool Looking { get; private set; }

        public void Show(CornerPaletteShown shown) => Shown = shown;

        public void Hover(int? index) => Hovered = index;

        public void Hide() => Shown = null;

        public void ShowPreview(Rect frame, double scale) => Preview = frame;

        public void HidePreview() => Preview = null;

        public void StartLooking(Action look) => Looking = true;

        public void StopLooking() => Looking = false;

        public void After(TimeSpan delay, Action action) => pending.Add(action);

        public void RunPending()
        {
            foreach (var action in pending.ToList())
            {
                action();
            }
            pending.Clear();
        }
    }
}

namespace Waffle.Presentation.Tests;

/// <summary>패널이 하는 일 — 앞 창의 화면에 열고, 고른 자리로 창을 보내고, 열어 두면 앞 창을 따라간다. 맥판의 패널과 같은 동작이다.</summary>
public class GridPanelModelTests
{
    /// <summary>On the primary display, and on the second.</summary>
    private static readonly TargetWindow Editor = new(new WindowHandle(1), new Rect(100, 100, 800, 600));
    private static readonly TargetWindow Browser = new(new WindowHandle(2), new Rect(2000, 100, 800, 600));
    private static readonly TargetWindow Mail = new(new WindowHandle(3), new Rect(2600, 300, 800, 600));

    /// <summary>The header's icon, in device-independent pixels — 18 on the primary display, 27 on the second.</summary>
    private const double IconSide = 18;

    private const int Escape = 0x1B;

    private readonly FakeSettings store = new();
    private readonly FakeWindows windows = new();
    private readonly FakePanelView view = new();
    private readonly FakeFeedback feedback = new();
    private readonly GridSettings settings;
    private readonly LayoutShortcuts layouts;
    private readonly GridPanelModel model;
    private DateTimeOffset now = DateTimeOffset.UnixEpoch;

    public GridPanelModelTests()
        : this(Displays.Primary, Displays.Second)
    {
    }

    private GridPanelModelTests(params DisplayScreen[] screens)
    {
        var fakeScreens = new FakeScreens(screens);
        settings = new GridSettings(store);
        layouts = new LayoutShortcuts(new FakeLayouts(store), new FakeShortcutKeys(store), new FakeHotkeys(), settings, Guid.NewGuid);
        var runner = new LayoutRunner(new ApplyLayoutShortcutUseCase(windows, fakeScreens, settings), feedback, feedback);
        model = new GridPanelModel(
            new PlaceWindowUseCase(windows, fakeScreens, settings), settings, layouts, runner, view, feedback, feedback, IconSide, () => now);
    }

    private GridPanelState State => view.State!;

    private void Open(TargetWindow? front = null)
    {
        windows.Front = front ?? Editor;
        model.Show();
    }

    [Fact]
    public void OpensOverTheFrontWindowsScreenWithItsApp()
    {
        Open(Browser);
        Assert.True(view.IsVisible);
        Assert.Equal(Displays.Second.WorkArea, State.WorkArea);
        Assert.Equal(1.5, State.Scale);
        Assert.Equal(new GridDimensions(6, 6), State.Grid);
        Assert.Equal("app 2 at 27", State.Target.Name);
    }

    [Fact]
    public void WithNoWindowItOpensOverThePointersScreenAndSaysSo()
    {
        windows.Front = null;
        model.Show();
        Assert.True(view.IsVisible);
        Assert.Equal(Displays.Primary.WorkArea, State.WorkArea);
        Assert.Null(State.Target.Name);
    }

    [Fact]
    public void WithNoScreenAtAllItSaysNoAndStaysShut()
    {
        var bare = new GridPanelModelTests([]);
        bare.Open();
        Assert.False(bare.view.IsVisible);
        Assert.Equal(1, bare.feedback.Noes);
    }

    [Fact]
    public void MarginsAreDrawnAtTheScreensScale()
    {
        store.SetBool(Setting.EdgeMarginsEnabled, true);
        Open(Browser);
        Assert.Equal(15, State.Margins.Top);
    }

    [Fact]
    public void ACommitSendsTheFrontWindowThereAndAKeptPanelStays()
    {
        Open();
        view.Events.Commit(new CellArea(0, 0, 3, 6));
        var move = Assert.Single(windows.Moves);
        Assert.Equal(new Rect(0, 0, 960, 1032), move.Frame);
        Assert.Equal(Editor.Handle, move.Window);
        Assert.True(view.IsVisible);
        Assert.Equal(0, feedback.Noes);
        Assert.Equal(1, feedback.Placements);
    }

    /// <summary>놓은 것은 개발자 로그에 — 어디서, 무엇을.</summary>
    [Fact]
    public void APlacementIsWrittenToTheDeveloperLog()
    {
        var written = new List<DeveloperLogLine>();
        model.DeveloperLog = lines => written.AddRange(lines());
        Open();
        view.Events.Commit(new CellArea(0, 0, 3, 6));
        var placed = Assert.IsType<DeveloperLogLine.Placed>(Assert.Single(written));
        Assert.Equal(PlacementSource.GridPanel, placed.Source);
        Assert.Equal("0,0 960×1032", placed.Facts.Took);
        Assert.Equal($"app {Editor.Handle.Value}", placed.Facts.App);
    }

    [Fact]
    public void APanelNotKeptOpenGoesAwayAfterACommit()
    {
        store.SetBool(Setting.KeepsPanelOpen, false);
        Open();
        view.Events.Commit(new CellArea(3, 0, 3, 6));
        Assert.False(view.IsVisible);
        Assert.Null(windows.Watcher);
    }

    [Fact]
    public void AWindowThatWontMoveSaysNo()
    {
        windows.Refuses = true;
        Open();
        view.Events.Commit(new CellArea(0, 0, 1, 1));
        Assert.Equal(1, feedback.Noes);
        Assert.Equal(0, feedback.Placements);
    }

    [Fact]
    public void ThePreviewShowsWhereTheWindowWillLand()
    {
        Open();
        view.Events.SelectionChanged(new CellArea(3, 0, 3, 6));
        Assert.Equal(new Rect(960, 0, 960, 1032), view.Preview);
        view.Events.SelectionChanged(null);
        Assert.Null(view.Preview);
    }

    [Fact]
    public void NoPreviewWhenItIsSwitchedOffEvenMidDrag()
    {
        Open();
        view.Events.SelectionChanged(new CellArea(0, 0, 1, 1));
        Assert.NotNull(view.Preview);
        store.SetBool(Setting.ShowsResizePreview, false);
        Assert.Null(view.Preview);
        view.Events.SelectionChanged(new CellArea(0, 0, 2, 2));
        Assert.Null(view.Preview);
    }

    [Fact]
    public void EscMidDragDropsTheAreaAndOtherwiseCloses()
    {
        Open();
        view.Events.SelectionChanged(new CellArea(0, 0, 2, 2));
        Assert.True(view.Events.KeyDown(ModifierKeys.None, Escape));
        Assert.Contains("cancel", view.Calls);
        Assert.Null(view.Preview);
        Assert.True(view.IsVisible);

        Assert.True(view.Events.KeyDown(ModifierKeys.None, Escape));
        Assert.False(view.IsVisible);
    }

    /// <summary>패널에 포커스가 있을 때만 쓰는 배치 단축키는 패널이 받는다 — 전역 배치나 꺼진 배치, 쓸 수 없는 조합은 아니다.</summary>
    [Fact]
    public void APanelOnlyShortcutPlacesTheFrontWindowFromThePanel()
    {
        var ctrlOne = new Hotkey(HotkeyModifiers.Control, '1');
        layouts.Save(new LayoutShortcut(Guid.NewGuid(), "Right half", new GridSize(2, 1), new GridArea(1, 0, 1, 1), true, false), ctrlOne);
        Open();
        Assert.False(view.Events.KeyDown(ModifierKeys.None, '1'));
        Assert.False(view.Events.KeyDown(ModifierKeys.Control, '2'));
        Assert.True(view.Events.KeyDown(ModifierKeys.Control, '1'));
        Assert.Equal(new Rect(960, 0, 960, 1032), Assert.Single(windows.Moves).Frame);
        Assert.Equal(1, feedback.Placements);
        Assert.True(view.IsVisible);
    }

    [Fact]
    public void NotMidDrag()
    {
        layouts.Save(
            new LayoutShortcut(Guid.NewGuid(), "Left", new GridSize(2, 1), new GridArea(0, 0, 1, 1), true, false),
            new Hotkey(HotkeyModifiers.Control, '1'));
        Open();
        view.Events.SelectionChanged(new CellArea(0, 0, 1, 1));
        Assert.False(view.Events.KeyDown(ModifierKeys.Control, '1'));
        Assert.Empty(windows.Moves);
    }

    [Fact]
    public void LosingTheKeyboardClosesAPanelNotKeptOpen()
    {
        store.SetBool(Setting.KeepsPanelOpen, false);
        Open();
        view.Events.Deactivated();
        Assert.False(view.IsVisible);
    }

    [Fact]
    public void ATrayClickThatFirstTookTheKeyboardMeantClose()
    {
        store.SetBool(Setting.KeepsPanelOpen, false);
        Open();
        view.Events.Deactivated();
        now += TimeSpan.FromMilliseconds(100);
        model.Toggle();
        Assert.False(view.IsVisible);

        now += TimeSpan.FromMilliseconds(400);
        model.Toggle();
        Assert.True(view.IsVisible);
    }

    [Fact]
    public void AKeptPanelStaysWhenTheKeyboardGoesElsewhere()
    {
        Open();
        view.Events.Deactivated();
        Assert.True(view.IsVisible);
        model.Toggle();
        Assert.False(view.IsVisible);
    }

    /// <summary>트레이 메뉴의 "열기"는 열기만 한다 — 열린 패널은 그대로다.</summary>
    [Fact]
    public void OpeningOnlyOpens()
    {
        Open();
        view.Calls.Clear();
        model.Open();
        Assert.True(view.IsVisible);
        Assert.Empty(view.Calls);
    }

    [Fact]
    public void AGridChangedInThePanelIsTheNextPanelsGrid()
    {
        Open();
        view.Events.GridChanged(new GridDimensions(4, 3));
        Assert.Equal(new GridDimensions(4, 3), State.Grid);
        model.Dismiss();
        Open();
        Assert.Equal(new GridDimensions(4, 3), State.Grid);
    }

    [Fact]
    public void AFixedDefaultGridIsWhatThePanelOpensWith()
    {
        settings.LastGrid = new GridSize(4, 3);
        store.SetInt(Setting.Columns, 8);
        store.SetInt(Setting.Rows, 2);
        store.SetBool(Setting.StartsWithDefaultGrid, true);
        Open();
        Assert.Equal(new GridDimensions(8, 2), State.Grid);
        Assert.True(State.GridIsFixed);
    }

    [Fact]
    public void AKeptPanelFollowsTheFrontWindowToItsScreen()
    {
        Open(Editor);
        windows.BringForward(Browser);
        Assert.Equal("relocate", view.Calls[^1]);
        Assert.Equal(Displays.Second.WorkArea, State.WorkArea);
        Assert.Equal("app 2 at 27", State.Target.Name);

        windows.BringForward(Mail);
        Assert.Equal("update", view.Calls[^1]);
        Assert.Equal("app 3 at 27", State.Target.Name);
    }

    [Fact]
    public void ItNeverMovesMidDrag()
    {
        Open(Editor);
        view.Events.SelectionChanged(new CellArea(0, 0, 1, 1));
        var calls = view.Calls.Count;
        windows.BringForward(Browser);
        Assert.Equal(calls, view.Calls.Count);
        Assert.Equal(Displays.Primary.WorkArea, State.WorkArea);
    }

    [Fact]
    public void KeepingItOpenStartsAndStopsFollowing()
    {
        Open();
        Assert.NotNull(windows.Watcher);
        view.Events.SetKeepsPanelOpen(false);
        Assert.False(settings.KeepsPanelOpen);
        Assert.Null(windows.Watcher);
        Assert.False(State.KeepsPanelOpen);
        view.Events.SetKeepsPanelOpen(true);
        Assert.NotNull(windows.Watcher);
    }

    [Fact]
    public void ASettingChangedWhileOpenShowsAtOnce()
    {
        Open();
        view.Calls.Clear();
        store.SetDouble(Setting.GridOpacity, 0.5);
        Assert.Equal("update", Assert.Single(view.Calls));
        Assert.Equal(0.5, State.GridOpacity);
    }

    [Fact]
    public void ASettingChangedWhileShutWaits()
    {
        Open();
        model.Dismiss();
        view.Calls.Clear();
        store.SetDouble(Setting.GridOpacity, 0.5);
        Assert.Empty(view.Calls);
    }

    [Fact]
    public void TheFoldIsRemembered()
    {
        Open();
        view.Events.ToggleGridControls();
        Assert.True(settings.ShowsGridControls);
        Assert.True(State.ShowsGridControls);
    }

    [Fact]
    public void TheGearAsksForSettingsAndAPanelNotKeptOpenGoes()
    {
        var asked = 0;
        model.SettingsRequested += () => asked++;
        store.SetBool(Setting.KeepsPanelOpen, false);
        Open();
        view.Events.OpenSettings();
        Assert.Equal(1, asked);
        Assert.False(view.IsVisible);
    }
}

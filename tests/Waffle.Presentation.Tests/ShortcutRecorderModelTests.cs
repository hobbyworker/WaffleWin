namespace Waffle.Presentation.Tests;

/// <summary>
/// 단축키 녹화 칸 — 누르면 녹화하고, Esc 는 그대로 두고, Backspace · Delete 는 비운다. 쓸 수 없는 조합은 소리로, 남이 가진
/// 조합은 이유와 함께 거절한다. 녹화하는 동안은 앱의 단축키가 비켜 선다.
/// </summary>
public class ShortcutRecorderModelTests
{
    private const int Escape = 0x1B;
    private const int Backspace = 0x08;
    private const int ControlKey = 0x11;

    private readonly FakeSettings store = new();
    private readonly FakeHotkeys hotkeys = new();
    private readonly FakeFeedback feedback = new();
    private readonly LayoutShortcuts layouts;
    private readonly LayoutShortcutsViewModel shortcuts;
    private DateTimeOffset now = DateTimeOffset.UnixEpoch;

    public ShortcutRecorderModelTests()
    {
        layouts = new LayoutShortcuts(new FakeLayouts(store), new FakeShortcutKeys(store), hotkeys, new GridSettings(store), Guid.NewGuid);
        var global = new GlobalHotkeys(hotkeys, layouts);
        global.Install(() => { }, _ => { });
        shortcuts = new LayoutShortcutsViewModel(layouts, global, feedback, () => now);
    }

    private ShortcutRecorderModel Recording(ShortcutRecorderModel recorder)
    {
        now += TimeSpan.FromSeconds(1);
        recorder.Click();
        return recorder;
    }

    [Fact]
    public void ACombinationRecordedForThePanelIsThePanelsAtOnce()
    {
        var recorder = Recording(shortcuts.PanelRecorder());
        Assert.True(recorder.IsRecording);
        Assert.True(recorder.KeyDown(ModifierKeys.Control | ModifierKeys.Alt, 'G'));
        Assert.False(recorder.IsRecording);
        Assert.Equal(new ShortcutKeys(ModifierKeys.Control | ModifierKeys.Alt, 'G'), recorder.Value);
        Assert.Equal(new Hotkey(HotkeyModifiers.Control | HotkeyModifiers.Alt, 'G'), layouts.PanelKeys);
        Assert.True(hotkeys.Watched.ContainsKey(new ShortcutSlot.GridPanel()));
    }

    /// <summary>녹화하는 동안은 앱의 단축키가 모두 풀려 있다.</summary>
    [Fact]
    public void TheAppsHotkeysStandAsideWhileItRecords()
    {
        layouts.PanelKeys = new Hotkey(HotkeyModifiers.Control, 'G');
        var recorder = Recording(shortcuts.PanelRecorder());
        Assert.Empty(hotkeys.Watched);
        recorder.StopRecording();
        Assert.Single(hotkeys.Watched);
    }

    [Fact]
    public void EscStopsWithoutAChangeAndBackspaceClears()
    {
        layouts.PanelKeys = new Hotkey(HotkeyModifiers.Control, 'G');
        var recorder = Recording(shortcuts.PanelRecorder());
        Assert.False(recorder.CanClear);   // nothing to clear while it records
        Assert.True(recorder.KeyDown(ModifierKeys.None, Escape));
        Assert.False(recorder.IsRecording);
        Assert.NotNull(layouts.PanelKeys);
        Assert.True(recorder.CanClear);

        Recording(recorder);
        Assert.True(recorder.KeyDown(ModifierKeys.None, Backspace));
        Assert.Null(recorder.Value);
        Assert.Null(layouts.PanelKeys);
        Assert.False(recorder.CanClear);
    }

    /// <summary>방금 멈췄다면 다시 시작하지 않는다 — Enter 가 내려가며 버튼을 누르는 경우.</summary>
    [Fact]
    public void ItDoesntStartAgainRightAfterItStopped()
    {
        var recorder = Recording(shortcuts.PanelRecorder());
        recorder.StopRecording();
        recorder.Click();
        Assert.False(recorder.IsRecording);
        now += ShortcutRecorderModel.Settle + TimeSpan.FromMilliseconds(1);
        recorder.Click();
        Assert.True(recorder.IsRecording);
    }

    [Fact]
    public void AModifierOnItsWayDownWaitsAndAKeyThatCantBeOneSaysNo()
    {
        var recorder = Recording(shortcuts.PanelRecorder());
        Assert.True(recorder.KeyDown(ModifierKeys.Control, ControlKey));
        Assert.True(recorder.IsRecording);
        Assert.True(recorder.KeyDown(ModifierKeys.Shift, 'A'));
        Assert.Equal(1, feedback.Noes);
        Assert.True(recorder.IsRecording);
        Assert.Null(recorder.Value);
    }

    /// <summary>다른 배치가 가진 조합은 그 이름과 함께, Windows 나 다른 앱이 가진 것은 그렇다고 거절한다.</summary>
    [Fact]
    public void ACombinationSomeoneElseHasIsRefusedWithTheReason()
    {
        var top = new LayoutShortcut(Guid.NewGuid(), "Top", new GridSize(1, 2), new GridArea(0, 0, 1, 1), true, true);
        layouts.Save(top, new Hotkey(HotkeyModifiers.Control, '1'));
        var recorder = Recording(shortcuts.PanelRecorder());
        recorder.KeyDown(ModifierKeys.Control, '1');
        Assert.Equal(new ShortcutProblem.Layout("Top"), recorder.Problem);
        Assert.False(recorder.IsRecording);
        Assert.Equal(1, feedback.Noes);
        Assert.Null(layouts.PanelKeys);

        hotkeys.TakenElsewhere.Add(new Hotkey(HotkeyModifiers.Windows, 'L'));
        Recording(recorder);
        Assert.Null(recorder.Problem);
        recorder.KeyDown(ModifierKeys.Windows, 'L');
        Assert.Equal(new ShortcutProblem.OtherApp(), recorder.Problem);
    }

    /// <summary>편집기의 칸은 저장할 때까지 들고만 있다 — 취소하면 배치의 키는 그대로다.</summary>
    [Fact]
    public void AnEditorsFieldKeepsWhatItRecordsUntilSave()
    {
        var editor = shortcuts.Editor(null);
        var recorder = Recording(editor.Recorder);
        recorder.KeyDown(ModifierKeys.Control | ModifierKeys.Alt, 0x25);
        Assert.Equal(new ShortcutKeys(ModifierKeys.Control | ModifierKeys.Alt, 0x25), recorder.Value);
        Assert.Empty(layouts.All);

        editor.Name = "Left";
        editor.Area.Choose(new CellArea(0, 0, 1, 1));
        Assert.True(editor.Save());
        var saved = Assert.Single(layouts.All);
        Assert.Equal(new Hotkey(HotkeyModifiers.Control | HotkeyModifiers.Alt, 0x25), layouts.Keys(saved.Id));

        var again = shortcuts.Editor(saved.Id);
        Recording(again.Recorder).KeyDown(ModifierKeys.Control, 'K');
        again.Close();
        Assert.False(again.Recorder.IsRecording);
        Assert.Equal(new Hotkey(HotkeyModifiers.Control | HotkeyModifiers.Alt, 0x25), layouts.Keys(saved.Id));
    }

    /// <summary>새 배치의 편집기 — 이름과 영역이 있어야 저장되고, 격자를 바꾸면 그린 영역은 사라진다. 켬 · 전역으로 시작한다.</summary>
    [Fact]
    public void ANewLayoutsEditorWaitsForANameAndAnArea()
    {
        var editor = shortcuts.Editor(null);
        Assert.True(editor.IsNew && editor.IsEnabled && editor.IsGlobal);
        Assert.Equal(new GridDimensions(6, 6), editor.Area.Grid);
        Assert.Null(editor.Area.Area);
        Assert.False(editor.CanSave);
        editor.Name = "   ";
        editor.Area.Choose(new CellArea(0, 0, 2, 2));
        Assert.False(editor.CanSave);
        editor.Name = "  Top left ";
        Assert.True(editor.CanSave);
        editor.Area.SetGrid(new GridDimensions(3, 2));
        Assert.Null(editor.Area.Area);
        Assert.False(editor.CanSave);
        Assert.False(editor.Save());
        Assert.Empty(layouts.All);
        editor.Area.Choose(new CellArea(0, 0, 1, 1));
        editor.IsGlobal = false;
        Assert.True(editor.Save());
        var saved = Assert.Single(layouts.All);
        Assert.Equal(("Top left", new GridSize(3, 2), false), (saved.Name, saved.Grid, saved.IsGlobal));
    }

    /// <summary>저장한 배치를 고치면 그 자리에 — 이름 · 격자 · 영역 · 스위치를 그대로 들고 시작한다.</summary>
    [Fact]
    public void ASavedLayoutsEditorStartsFromIt()
    {
        var top = new LayoutShortcut(Guid.NewGuid(), "Top", new GridSize(1, 2), new GridArea(0, 0, 1, 1), false, true);
        layouts.Save(top, null);
        var editor = shortcuts.Editor(top.Id);
        Assert.False(editor.IsNew);
        Assert.Equal(("Top", new GridDimensions(1, 2), new CellArea(0, 0, 1, 1), false), (editor.Name, editor.Area.Grid, editor.Area.Area, editor.IsEnabled));
        editor.Name = "Upper";
        Assert.True(editor.Save());
        Assert.Equal("Upper", Assert.Single(layouts.All).Name);
    }

    [Fact]
    public void TheCrossClears()
    {
        layouts.PanelKeys = new Hotkey(HotkeyModifiers.Control, 'G');
        var recorder = shortcuts.PanelRecorder();
        recorder.Clear();
        Assert.Null(recorder.Value);
        Assert.Null(layouts.PanelKeys);
    }

    [Fact]
    public void KeysGoToTheFieldOnlyWhileItRecords()
    {
        var recorder = shortcuts.PanelRecorder();
        Assert.False(recorder.KeyDown(ModifierKeys.Control, 'G'));
        Assert.Null(recorder.Value);
    }
}

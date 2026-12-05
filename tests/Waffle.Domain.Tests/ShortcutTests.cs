using Waffle.Domain.UseCases;

namespace Waffle.Domain.Tests;

/// <summary>단축키가 될 수 있는 조합 — Ctrl · Alt · Win 과 함께, 기능 키는 홀로도. Esc 는 빠져나가는 길이다.</summary>
public class HotkeyTests
{
    private static Hotkey Keys(HotkeyModifiers modifiers, int key) => new(modifiers, key);

    [Theory]
    [InlineData(HotkeyModifiers.Control, 0x41, true)]                          // Ctrl+A
    [InlineData(HotkeyModifiers.Alt, 0x25, true)]                              // Alt+Left
    [InlineData(HotkeyModifiers.Windows | HotkeyModifiers.Alt, 0x4B, true)]    // Win+Alt+K
    [InlineData(HotkeyModifiers.None, 0x74, true)]                             // F5
    [InlineData(HotkeyModifiers.Shift, 0x74, true)]                            // Shift+F5
    [InlineData(HotkeyModifiers.None, 0x41, false)]                            // A
    [InlineData(HotkeyModifiers.Shift, 0x41, false)]                           // Shift+A
    [InlineData(HotkeyModifiers.Control, Hotkey.Escape, false)]
    [InlineData(HotkeyModifiers.Control, 0x11, false)]
    public void AShortcutNeedsCtrlAltOrWinUnlessItIsAFunctionKey(HotkeyModifiers modifiers, int key, bool usable) =>
        Assert.Equal(usable, Keys(modifiers, key).IsUsable);

    [Fact]
    public void AModifierOnItsOwnNeverEndsACombination()
    {
        Assert.False(Hotkey.CanEnd(0x10));
        Assert.False(Hotkey.CanEnd(0xA2));
        Assert.False(Hotkey.CanEnd(0x5B));
        Assert.True(Hotkey.CanEnd('K'));
    }

    /// <summary>키보드가 제 키로 보내지 않는 코드 — 마우스 단추 · 게임패드 · 예약된 코드 — 와 IME 의 키는 조합을 끝내지 않는다.</summary>
    [Theory]
    [InlineData(0x01)]   // the left mouse button
    [InlineData(0x16)]   // IME on
    [InlineData(0xE5)]   // the IME at work
    [InlineData(0xC3)]   // a game pad's A
    [InlineData(0x3A)]   // unassigned
    [InlineData(0xE7)]   // a character sent as a key
    public void CodesNoKeyboardSendsAsAKeyNeverEndACombination(int code) => Assert.False(Hotkey.CanEnd(code));

    [Theory]
    [InlineData(0xAF)]   // Volume Up
    [InlineData(0xE2)]   // the key beside the left Shift on an ISO keyboard
    [InlineData(0xC1)]   // ABNT C1, a Brazilian keyboard's
    public void KeysBeyondTheUsualOnesCanEndOne(int code) => Assert.True(Hotkey.CanEnd(code));
}

/// <summary>배치 목록과 그 단축키 — 키는 배치와 따로, 배치의 id 자리에 둔다. 지우면 키도 지워진다.</summary>
public class LayoutShortcutsTests
{
    private static readonly GridSize Grid = new(6, 4);
    private static readonly Hotkey CtrlAltLeft = new(HotkeyModifiers.Control | HotkeyModifiers.Alt, 0x25);
    private static readonly Hotkey CtrlOne = new(HotkeyModifiers.Control, '1');

    private readonly FakeSettings store = new();
    private readonly FakeLayouts repository = new();
    private readonly FakeShortcutKeys keys = new();
    private readonly FakeHotkeys hotkeys = new();

    private LayoutShortcuts Layouts(Func<Guid>? newId = null) =>
        new(repository, keys, hotkeys, new GridSettings(store), newId ?? Guid.NewGuid);

    private static LayoutShortcut Layout(string name, bool enabled = true, bool global = true) =>
        new(Guid.NewGuid(), name, Grid, new GridArea(0, 0, 3, 4), enabled, global);

    [Fact]
    public void ALayoutIsSavedWithItsKeysAndDeletedWithThem()
    {
        var layouts = Layouts();
        var left = Layout("Left");
        layouts.Save(left, CtrlAltLeft);
        Assert.Equal([left], repository.Saved);
        Assert.Equal(CtrlAltLeft, layouts.Keys(left.Id));

        layouts.Delete(left.Id);
        Assert.Empty(repository.Saved);
        Assert.Null(keys.Keys(new ShortcutSlot.Layout(left.Id)));
    }

    /// <summary>패널의 단축키는 녹화한 대로 그 자리의 것이 된다 — 비우면 트레이에서만 연다.</summary>
    [Fact]
    public void ThePanelsKeysAreKeptAsRecorded()
    {
        var layouts = Layouts();
        Assert.Null(layouts.PanelKeys);
        layouts.PanelKeys = CtrlAltLeft;
        Assert.Equal(CtrlAltLeft, keys.Keys(new ShortcutSlot.GridPanel()));
        Assert.Equal(CtrlAltLeft, layouts.PanelKeys);
        layouts.PanelKeys = null;
        Assert.Null(keys.Keys(new ShortcutSlot.GridPanel()));
    }

    /// <summary>목록의 스위치로 끄고 켜면 저장된다.</summary>
    [Fact]
    public void TheSwitchTurnsALayoutOffAndBackOnAndSavesIt()
    {
        var layouts = Layouts();
        var left = Layout("Left");
        layouts.Save(left, null);
        layouts.SetEnabled(false, left.Id);
        Assert.False(repository.Saved.Single().IsEnabled);
        layouts.SetEnabled(true, left.Id);
        Assert.True(repository.Saved.Single().IsEnabled);
    }

    [Fact]
    public void SavingAgainReplacesItInItsPlace()
    {
        var layouts = Layouts();
        var first = Layout("First");
        var second = Layout("Second");
        layouts.Save(first, null);
        layouts.Save(second, null);
        layouts.Save(first with { Name = "Renamed" }, null);
        Assert.Equal(["Renamed", "Second"], layouts.All.Select(layout => layout.Name));
    }

    /// <summary>저장한 배치의 격자에서 다음 새 배치가 시작한다.</summary>
    [Fact]
    public void ANewLayoutStartsOnTheGridOfTheOneSavedLast()
    {
        var given = Guid.NewGuid();
        var layouts = Layouts(() => given);
        Assert.Equal(new GridSize(6, 6), layouts.NewLayoutGrid);
        Assert.Equal(new GridSize(6, 6), layouts.NewLayout().Grid);
        var added = Layout("Wide") with { Grid = new GridSize(12, 2) };
        layouts.Save(added, null);
        Assert.Equal(new GridSize(12, 2), layouts.NewLayoutGrid);
        var next = layouts.NewLayout();
        Assert.Equal((added.Grid, added.Grid.Everything), (next.Grid, next.Area));
        // Its id is the one the composition root's source gives.
        Assert.True(next.Name.Length == 0 && next.IsEnabled && next.IsGlobal && next.Id == given);
        Assert.Null(layouts.Layout(next.Id));
    }

    [Theory]
    [InlineData("  Left half  ", "Left half")]
    [InlineData("   ", null)]
    [InlineData("", null)]
    public void ALayoutsNameIsWhatWasTypedWithoutTheSpaceAroundIt(string typed, string? name) =>
        Assert.Equal(name, LayoutShortcuts.Name(typed));

    [Fact]
    public void ThePanelRunsOnlyEnabledPanelOnlyLayouts()
    {
        var layouts = Layouts();
        var global = Layout("Global");
        var off = Layout("Off", enabled: false, global: false);
        var panelOnly = Layout("Panel", global: false);
        layouts.Save(global, CtrlOne);
        Assert.Null(layouts.PanelLayout(CtrlOne));
        layouts.Save(off, CtrlOne);
        Assert.Null(layouts.PanelLayout(CtrlOne));
        layouts.Save(panelOnly, CtrlOne);
        Assert.Equal(panelOnly, layouts.PanelLayout(CtrlOne));
    }

    /// <summary>이미 쓰는 이가 있으면 누구인지 — 다른 배치, 패널의 단축키, 아니면 Windows 나 다른 앱. 자기 것은 겹침이 아니다.</summary>
    [Fact]
    public void WhoHasAShortcutAlready()
    {
        var layouts = Layouts();
        var top = Layout("Top");
        layouts.Save(top, CtrlAltLeft);
        Assert.Equal(new ShortcutConflict.Layout("Top"), layouts.ConflictFor(CtrlAltLeft, new ShortcutSlot.GridPanel()));
        Assert.Null(layouts.ConflictFor(CtrlAltLeft, new ShortcutSlot.Layout(top.Id)));

        layouts.Save(top, null);
        layouts.PanelKeys = CtrlAltLeft;
        Assert.Equal(new ShortcutConflict.GridPanel(), layouts.ConflictFor(CtrlAltLeft, new ShortcutSlot.Layout(top.Id)));
        Assert.Null(layouts.ConflictFor(CtrlAltLeft, new ShortcutSlot.GridPanel()));

        hotkeys.TakenElsewhere.Add(CtrlOne);
        Assert.Equal(new ShortcutConflict.OtherApp(), layouts.ConflictFor(CtrlOne, new ShortcutSlot.Layout(top.Id)));
    }

    [Fact]
    public void TheOrderIsKept()
    {
        var layouts = Layouts();
        var a = Layout("A");
        var b = Layout("B");
        var c = Layout("C");
        layouts.Save(a, null);
        layouts.Save(b, null);
        layouts.Save(c, null);
        layouts.Reorder([c.Id, a.Id, b.Id]);
        Assert.Equal(["C", "A", "B"], repository.Saved.Select(layout => layout.Name));
    }

    /// <summary>읽지 못하는 것을 남긴 목록은 읽을 수 있는 것만 보이고, 처음 다시 쓰기 전에 남긴 목록을 옆에 둔다 — 한 번, 그렇다고 알리며(개발자 로그). 다 읽히는 목록은 옆에 두지 않는다.</summary>
    [Fact]
    public void WhatCantBeReadIsKeptAsideBeforeTheListIsWrittenOver()
    {
        var left = Layout("Left");
        repository.Saved = [left];
        repository.Unreadable = true;
        var layouts = Layouts();
        var keptAside = 0;
        layouts.KeptAside += () => keptAside++;
        Assert.Equal([left], layouts.All);
        layouts.SetEnabled(false, left.Id);
        layouts.Save(Layout("Right"), null);
        Assert.Equal([ListStep.KeepAside, ListStep.Save, ListStep.Save], repository.Steps);
        Assert.Equal(1, keptAside);

        var readable = new FakeLayouts { Saved = [left] };
        new LayoutShortcuts(readable, keys, hotkeys, new GridSettings(store), Guid.NewGuid).Delete(left.Id);
        Assert.Equal([ListStep.Save], readable.Steps);
    }

    [Fact]
    public void EveryChangeIsAnnounced()
    {
        var layouts = Layouts();
        var changes = 0;
        layouts.Changed += () => changes++;
        var layout = Layout("A");
        layouts.Save(layout, null);
        layouts.SetEnabled(false, layout.Id);
        layouts.SetEnabled(false, layout.Id);
        layouts.PanelKeys = CtrlOne;
        layouts.Delete(layout.Id);
        Assert.Equal(4, changes);
    }
}

/// <summary>어디서나 되는 단축키 — 패널의 것과 켜진 전역 배치의 것. 녹화하는 동안은 비켜 선다.</summary>
public class GlobalHotkeysTests
{
    private static readonly Hotkey CtrlG = new(HotkeyModifiers.Control, 'G');
    private static readonly Hotkey CtrlOne = new(HotkeyModifiers.Control, '1');
    private static readonly Hotkey CtrlTwo = new(HotkeyModifiers.Control, '2');

    private readonly FakeHotkeys hotkeys = new();
    private readonly LayoutShortcuts layouts;
    private readonly GlobalHotkeys global;
    private readonly List<string> ran = [];

    public GlobalHotkeysTests()
    {
        layouts = new LayoutShortcuts(
            new FakeLayouts(), new FakeShortcutKeys(), hotkeys, new GridSettings(new FakeSettings()), Guid.NewGuid);
        global = new GlobalHotkeys(hotkeys, layouts);
    }

    private void Install() => global.Install(() => ran.Add("panel"), layout => ran.Add(layout.Name));

    private static LayoutShortcut Layout(string name, bool enabled = true, bool isGlobal = true) =>
        new(Guid.NewGuid(), name, new GridSize(2, 1), new GridArea(0, 0, 1, 1), enabled, isGlobal);

    [Fact]
    public void ThePanelsShortcutAndEveryEnabledGlobalLayoutsWorkAnywhere()
    {
        var left = Layout("Left");
        var off = Layout("Off", enabled: false);
        var panelOnly = Layout("Panel only", isGlobal: false);
        layouts.PanelKeys = CtrlG;
        layouts.Save(left, CtrlOne);
        layouts.Save(off, CtrlTwo);
        layouts.Save(panelOnly, new Hotkey(HotkeyModifiers.Control, '3'));
        Install();
        Assert.Equal(2, hotkeys.Watched.Count);
        Assert.True(hotkeys.Press(new ShortcutSlot.GridPanel()));
        Assert.True(hotkeys.Press(new ShortcutSlot.Layout(left.Id)));
        Assert.Equal(["panel", "Left"], ran);
    }

    /// <summary>배치를 고치면 따라간다 — 저장하면 걸리고, 끄면 풀린다.</summary>
    [Fact]
    public void TheRegisteredHotkeysFollowTheLayouts()
    {
        Install();
        var left = Layout("Left");
        layouts.Save(left, CtrlOne);
        Assert.True(hotkeys.Watched.ContainsKey(new ShortcutSlot.Layout(left.Id)));
        layouts.SetEnabled(false, left.Id);
        Assert.False(hotkeys.Watched.ContainsKey(new ShortcutSlot.Layout(left.Id)));
    }

    /// <summary>
    /// 한 조합은 한 가지만 한다 — 패널의 것이 먼저, 그다음은 목록에서 위에 있는 켜진 전역 배치. 녹화 칸이 거절하기 전에 겹쳐 둔 것, 손으로
    /// 고친 설정 파일의 것도 그렇다.
    /// </summary>
    [Fact]
    public void ACombinationKeptTwiceRunsOnlyTheFirst()
    {
        var first = Layout("First");
        var second = Layout("Second");
        var third = Layout("Third");
        layouts.PanelKeys = CtrlG;
        layouts.Save(first, CtrlOne);
        layouts.Save(second, CtrlOne);
        layouts.Save(third, CtrlG);
        Install();
        Assert.True(hotkeys.Press(new ShortcutSlot.GridPanel()));
        Assert.True(hotkeys.Press(new ShortcutSlot.Layout(first.Id)));
        Assert.False(hotkeys.Press(new ShortcutSlot.Layout(second.Id)));
        Assert.False(hotkeys.Press(new ShortcutSlot.Layout(third.Id)));
        Assert.Equal(["panel", "First"], ran);
    }

    /// <summary>단축키는 눌렀을 때의 배치를 실행한다 — 이름을 바꾸면 바꾼 이름으로.</summary>
    [Fact]
    public void AHotkeyRunsItsLayoutAsItIsWhenPressed()
    {
        Install();
        var left = Layout("Left");
        layouts.Save(left, CtrlOne);
        layouts.Save(left with { Name = "Left half" }, CtrlOne);
        hotkeys.Press(new ShortcutSlot.Layout(left.Id));
        Assert.Equal(["Left half"], ran);
    }

    /// <summary>녹화하는 동안은 아무것도 걸려 있지 않아, 그 조합이 녹화된다.</summary>
    [Fact]
    public void TheyStandAsideWhileACombinationIsRecorded()
    {
        layouts.PanelKeys = CtrlG;
        Install();
        global.Pause(true);
        Assert.Empty(hotkeys.Watched);
        Assert.True(hotkeys.IsAvailable(CtrlG));
        global.Pause(false);
        Assert.Single(hotkeys.Watched);
    }

    /// <summary>다른 앱이 가진 조합은 걸리지 않을 뿐, 나머지는 그대로 걸린다. 걸리지 않은 것은 알린다(개발자 로그) — 조합과, 배치면 그 배치.</summary>
    [Fact]
    public void AShortcutTakenElsewhereIsSkippedAndTheRestStillWork()
    {
        hotkeys.TakenElsewhere.Add(CtrlG);
        hotkeys.TakenElsewhere.Add(CtrlTwo);
        layouts.PanelKeys = CtrlG;
        var left = Layout("Left");
        var right = Layout("Right");
        layouts.Save(left, CtrlOne);
        layouts.Save(right, CtrlTwo);
        var refused = new List<(Hotkey, string?)>();
        global.Refused += (keys, layout) => refused.Add((keys, layout?.Name));
        Install();
        Assert.False(hotkeys.Press(new ShortcutSlot.GridPanel()));
        Assert.True(hotkeys.Press(new ShortcutSlot.Layout(left.Id)));
        Assert.Equal([(CtrlG, null), (CtrlTwo, "Right")], refused);
    }
}

/// <summary>남긴 배치를 다시 읽을 때 — 빠진 스위치는 새 배치처럼 켜짐 · 전역, 빠진 이름은 없음. 그 뜻은 Domain 이 정한다.</summary>
public class KeptLayoutTests
{
    [Fact]
    public void AKeptLayoutMissingASwitchIsOnAndGlobal()
    {
        var id = Guid.NewGuid();
        var grid = new GridSize(4, 2);
        var area = new GridArea(1, 0, 2, 2);
        Assert.Equal(new LayoutShortcut(id, "", grid, area, true, true), LayoutShortcut.Kept(id, null, grid, area, null, null));
        Assert.Equal(new LayoutShortcut(id, "왼쪽", grid, area, false, false), LayoutShortcut.Kept(id, "왼쪽", grid, area, false, false));
    }

    /// <summary>
    /// 남긴 자리에 id 가 없으면 그 모서리와 차례의 id 를 받는다 — 같은 목록은 읽을 때마다 같은 정체다. 목록의 다른 자리가 이미 가진 id 는
    /// 건너뛴다. id 가 있는 자리는 그대로다.
    /// </summary>
    [Fact]
    public void AKeptPlaceWithoutAnIdTakesItsTurnsId()
    {
        var id = Guid.NewGuid();
        var grid = new GridSize(2, 2);
        (Guid?, GridSize, GridArea)[] kept = [(null, grid, grid.Everything), (id, grid, grid.Everything)];
        var items = ScreenSpot.Left.KeptItems(kept);
        Assert.Equal([new Guid("e0000000-0000-4000-8000-000300000000"), id], items.Select(item => item.Id));
        Assert.Equal(items, ScreenSpot.Left.KeptItems(kept));
        Assert.Equal(new Guid("e0000000-0000-4000-8000-000400000000"), ScreenSpot.Right.KeptItems(kept)[0].Id);

        var taken = new Guid("e0000000-0000-4000-8000-000300000001");
        var crowded = ScreenSpot.Left.KeptItems([(taken, grid, grid.Everything), (null, grid, grid.Everything), (null, grid, grid.Everything)]);
        Assert.Equal(
            [taken, new Guid("e0000000-0000-4000-8000-000300000002"), new Guid("e0000000-0000-4000-8000-000300000003")],
            crowded.Select(item => item.Id));
    }
}

using System.Globalization;

namespace Waffle.Presentation.Tests;

/// <summary>설정 창이 보이는 값 — 여기서 바꾸면 설정에 쓰이고, 다른 곳(패널의 스위치)에서 바뀌면 여기에도 바로 보인다.</summary>
public class GridSettingsViewModelTests
{
    private readonly FakeSettings store = new();
    private readonly GridSettingsViewModel model;
    private readonly List<string?> changed = [];

    public GridSettingsViewModelTests()
    {
        model = new GridSettingsViewModel(new GridSettings(store));
        model.PropertyChanged += (_, args) => changed.Add(args.PropertyName);
    }

    [Fact]
    public void WhatIsSetHereIsWrittenToTheSettings()
    {
        model.Columns = 8;
        model.KeepsPanelOpen = false;
        model.GridOpacity = 0.5;
        model.SetMargin(MarginSide.BetweenRows, 30);
        Assert.Equal(8, store.GetInt(Setting.Columns));
        Assert.Equal(6, store.GetInt(Setting.Rows));
        Assert.False(store.GetBool(Setting.KeepsPanelOpen));
        Assert.Equal(0.5, store.GetDouble(Setting.GridOpacity));
        Assert.Equal(30, store.GetInt(Setting.GapVertical));
        Assert.Equal(30, model.Margin(MarginSide.BetweenRows));
    }

    /// <summary>패널의 "열어 두기"가 바뀌면 설정 창의 스위치도 바로 바뀐다.</summary>
    [Fact]
    public void AChangeMadeElsewhereShowsHereAndSaysWhatMoved()
    {
        store.SetBool(Setting.KeepsPanelOpen, false);
        Assert.False(model.KeepsPanelOpen);
        Assert.Equal([nameof(GridSettingsViewModel.KeepsPanelOpen)], changed);
        store.SetInt(Setting.MarginTop, 40);
        Assert.Equal(40, model.Margin(MarginSide.Top));
        Assert.Equal(nameof(GridSettingsViewModel.Margin), changed[^1]);
    }

    [Fact]
    public void ValuesOutsideTheirRangeShowAsTheSettingsHoldThem()
    {
        model.GridOpacity = 0.05;
        Assert.Equal(GridSettingsViewModel.MinOpacity, model.GridOpacity);
        model.SetMargin(MarginSide.Left, 900);
        Assert.Equal(GridSettingsViewModel.MaxMargin, model.Margin(MarginSide.Left));
    }
}

/// <summary>설정 ▸ 모서리 — 자리가 바뀌었을 때만 알리고, Windows 가 쓰는 자리는 내놓지 않는다.</summary>
public class CornerPaletteSettingsViewModelTests
{
    private readonly FakeSettings store = new();
    private readonly FakeTiling tiling = new() { Untiled = [.. ScreenSpots.All.Where(spot => spot != ScreenSpot.Top)] };
    private readonly CornerPaletteSettingsViewModel model;
    private int placesChanged;

    public CornerPaletteSettingsViewModelTests()
    {
        var settings = new CornerPaletteSettings(store, new FakeCornerPlaces(store), Guid.NewGuid);
        var palette = new CornerPaletteUseCase(
            new FakeWindows(), new FakeScreens(Displays.Primary), tiling, new FakeMoves(), settings, new GridSettings(store));
        model = new CornerPaletteSettingsViewModel(settings, palette);
        model.PlacesChanged += () => placesChanged++;
    }

    [Fact]
    public void TheTopEdgeIsWindowsOwn()
    {
        Assert.False(model.Offers(PaletteSpot.Top));
        Assert.True(model.Offers(PaletteSpot.TopLeft));
        Assert.True(model.Offers(PaletteSpot.Right));
    }

    /// <summary>다른 설정이 바뀐 것은 자리가 바뀐 것이 아니다 — 처음 목록도 읽을 때마다 같은 자리다.</summary>
    [Fact]
    public void OnlyAChangeToThePlacesIsAnnouncedAsOne()
    {
        store.SetBool(Setting.KeepsPanelOpen, false);
        model.IsEnabled = false;
        Assert.Equal(0, placesChanged);
        var places = model.Places(PaletteSpot.Left);
        model.Reorder(PaletteSpot.Left, [.. places.Reverse().Select(place => place.Id)]);
        Assert.Equal(1, placesChanged);
        Assert.Equal(places.Reverse(), model.Places(PaletteSpot.Left));
        model.RestoreDefaults(PaletteSpot.Left);
        Assert.Equal(2, placesChanged);
        Assert.Equal(places, model.Places(PaletteSpot.Left));
    }

    /// <summary>처음 목록의 자리를 고치는 사이 다른 설정이 쓰여도, 저장은 그 자리를 바꾼다 — 새 자리로 붙지 않는다.</summary>
    [Fact]
    public void ADefaultPlaceEditedAfterAnotherSettingChangedIsChangedWhereItIs()
    {
        var first = model.Places(PaletteSpot.TopLeft);
        var editor = model.EditPlace(PaletteSpot.TopLeft, first[0].Id)!;
        store.SetInt(Setting.Columns, 3);
        editor.Area.SetGrid(new GridDimensions(4, 4));
        editor.Area.Choose(new CellArea(0, 0, 2, 2));
        model.Save(editor.Result()!, PaletteSpot.TopLeft);
        var places = model.Places(PaletteSpot.TopLeft);
        Assert.Equal(first.Count, places.Count);
        Assert.Equal((first[0].Id, new GridDimensions(4, 4)), (places[0].Id, places[0].Grid));
        Assert.Equal(first.Skip(1), places.Skip(1));
    }

    /// <summary>자리는 열다섯까지 더한다 — 꽉 차면 더하는 칸이 없고, 고친 자리는 제자리에서 바뀐다.</summary>
    [Fact]
    public void APlaceIsAddedWhileThereIsRoomAndChangedWhereItIs()
    {
        var editor = model.NewPlace(PaletteSpot.Right)!;
        Assert.True(editor.IsNew);
        editor.Area.Choose(new CellArea(1, 0, 2, 1));
        var added = editor.Result()!;
        Assert.Null(model.EditPlace(PaletteSpot.Right, added.Id));
        model.Save(added, PaletteSpot.Right);
        Assert.Equal(added, model.Places(PaletteSpot.Right)[^1]);
        Assert.False(model.EditPlace(PaletteSpot.Right, added.Id)!.IsNew);

        while (model.CanAddPlace(PaletteSpot.Right))
        {
            var more = model.NewPlace(PaletteSpot.Right)!;
            more.Area.Choose(new CellArea(0, 0, 1, 1));
            model.Save(more.Result()!, PaletteSpot.Right);
        }
        Assert.Equal(CornerPaletteSettingsViewModel.MaxPlaces, model.Places(PaletteSpot.Right).Count);
        Assert.Null(model.NewPlace(PaletteSpot.Right));
        model.Save(added with { Id = Guid.NewGuid() }, PaletteSpot.Right);
        Assert.Equal(CornerPaletteSettingsViewModel.MaxPlaces, model.Places(PaletteSpot.Right).Count);
        model.Save(added with { Area = new CellArea(0, 0, 3, 1) }, PaletteSpot.Right);
        Assert.Equal(new CellArea(0, 0, 3, 1), model.Places(PaletteSpot.Right).Single(place => place.Id == added.Id).Area);
    }

    /// <summary>지우기와 차례 — 새 차례가 빠뜨린 자리는 지워지지 않고 뒤에 남는다.</summary>
    [Fact]
    public void DeletingAndReorderingChangeTheSpotsList()
    {
        var places = model.Places(PaletteSpot.BottomLeft);
        model.Delete(places[1].Id, PaletteSpot.BottomLeft);
        Assert.Equal([places[0], places[2], places[3]], model.Places(PaletteSpot.BottomLeft));
        model.Reorder(PaletteSpot.BottomLeft, [places[3].Id, Guid.NewGuid()]);
        Assert.Equal([places[3], places[0], places[2]], model.Places(PaletteSpot.BottomLeft));
    }

    [Fact]
    public void WhetherASpotOpensAndWhereANewPlaceStarts()
    {
        void Empty(PaletteSpot spot)
        {
            foreach (var place in model.Places(spot))
            {
                model.Delete(place.Id, spot);
            }
        }
        var quarter = new PalettePlace(Guid.NewGuid(), new GridDimensions(2, 2), new CellArea(0, 0, 1, 1));
        Assert.True(model.Opens(PaletteSpot.TopLeft));
        Empty(PaletteSpot.TopLeft);
        Assert.False(model.Opens(PaletteSpot.TopLeft));
        Assert.Equal(new GridDimensions(2, 2), model.NewPlace(PaletteSpot.TopLeft)!.Area.Grid);
        // Only what Windows gives there anyway: nothing opens.
        model.Save(quarter, PaletteSpot.TopLeft);
        Assert.False(model.Opens(PaletteSpot.TopLeft));
        Empty(PaletteSpot.TopRight);
        model.Save(quarter, PaletteSpot.TopRight);
        Assert.True(model.Opens(PaletteSpot.TopRight));
        Assert.Equal(new GridDimensions(3, 1), model.NewPlace(PaletteSpot.Right)!.Area.Grid);
    }
}

/// <summary>모서리 자리의 편집기 — 영역이 있어야 저장되고, 격자를 바꾸면 그린 영역은 사라지며, 새 자리는 제 id 를 갖는다.</summary>
public class PlaceEditorTests
{
    [Fact]
    public void ANewPlaceWaitsForAnAreaAndGetsItsOwnId()
    {
        var start = new PalettePlace(Guid.NewGuid(), new GridDimensions(2, 2), new CellArea(0, 0, 2, 2));
        var editor = new PlaceEditor(start, isNew: true);
        Assert.True(editor.IsNew);
        Assert.False(editor.CanSave);
        Assert.Null(editor.Result());
        editor.Area.Choose(new CellArea(0, 0, 1, 1));
        Assert.True(editor.CanSave);
        editor.Area.SetGrid(new GridDimensions(3, 1));
        Assert.Null(editor.Area.Area);
        editor.Area.Choose(new CellArea(2, 0, 1, 1));
        var first = editor.Result()!;
        Assert.Equal((new GridDimensions(3, 1), new CellArea(2, 0, 1, 1)), (first.Grid, first.Area));
        Assert.Equal(start.Id, first.Id);
    }

    [Fact]
    public void AnEditedPlaceKeepsItsId()
    {
        var place = new PalettePlace(Guid.NewGuid(), new GridDimensions(2, 2), new CellArea(0, 0, 1, 1));
        var editor = new PlaceEditor(place, isNew: false);
        Assert.False(editor.IsNew);
        Assert.Equal((place.Grid, place.Area), (editor.Area.Grid, editor.Area.Area));
        editor.Area.SetGrid(place.Grid);
        Assert.Equal(place.Area, editor.Area.Area);
        editor.Area.Choose(new CellArea(1, 1, 1, 1));
        Assert.Equal(place with { Area = new CellArea(1, 1, 1, 1) }, editor.Result());
    }
}

/// <summary>설정 ▸ UI — 앱이 말하는 언어의 목록, 언어를 바꾸면 다시 실행을 권하고, 밝기를 바꾸면 모든 창이 따른다.</summary>
public class InterfaceSettingsViewModelTests
{
    private readonly FakeSettings store = new();
    private readonly FakeAppSystem system = new();

    [Fact]
    public void TheLanguagesAreTheOnesTheAppSpeaks() =>
        Assert.Equal(InterfaceSettings.Languages, InterfaceSettingsViewModel.Languages);

    [Fact]
    public void ChangingTheLanguageAsksToRelaunch()
    {
        var model = new InterfaceSettingsViewModel(new InterfaceSettings(store, system));
        Assert.False(model.AsksToRelaunch);
        model.Appearance = AppearanceMode.Dark;
        Assert.False(model.AsksToRelaunch);
        model.Language = "ko";
        Assert.True(model.AsksToRelaunch);
        Assert.True(InterfaceSettingsViewModel.ReadsRightToLeft("ar"));
        Assert.False(InterfaceSettingsViewModel.ReadsRightToLeft("ko"));
    }

    [Fact]
    public void AppearanceAndLanguageGoToTheSettingsAndComeBack()
    {
        var model = new InterfaceSettingsViewModel(new InterfaceSettings(store, system));
        var changed = new List<string?>();
        model.PropertyChanged += (_, args) => changed.Add(args.PropertyName);
        model.Appearance = AppearanceMode.Dark;
        Assert.Equal(Appearance.Dark, store.GetAppearance());
        model.Language = "ja";
        Assert.Equal("ja", store.GetLanguage());
        store.SetAppearance(Appearance.System);
        Assert.Equal(AppearanceMode.System, model.Appearance);
        Assert.Equal(["Appearance", "Language", "AsksToRelaunch", "Appearance"], changed);
        Assert.True(model.Relaunch());
        Assert.Equal(1, system.Relaunches);
    }

    /// <summary>새 사본이 뜨지 못한 언어 바꾸기는 그렇다고 말하고(창이 알린다), 그 까닭을 개발자 로그에 남긴다.</summary>
    [Fact]
    public void ARelaunchThatCouldntStartSaysSo()
    {
        var model = new InterfaceSettingsViewModel(new InterfaceSettings(store, system));
        var written = new List<DeveloperLogLine>();
        model.DeveloperLog = lines => written.AddRange(lines());
        system.Fails = new RelaunchFailure("Win32", 2);
        Assert.False(model.Relaunch());
        Assert.Equal(
            [new DeveloperLogLine.Relaunching(RelaunchReason.Language), new DeveloperLogLine.RelaunchFailed("Win32", 2)], written);
    }
}

/// <summary>설정 ▸ 일반 — 로그인 시 실행은 Windows 의 대답대로, 내보낸 파일 이름에는 시각이, 가져오기는 그 결과를.</summary>
public class GeneralSettingsViewModelTests
{
    private readonly FakeStartup startup = new();
    private readonly FakeArchive archive = new();
    private readonly FakeFiles files = new();
    private readonly FakeAppSystem system = new();
    private readonly FakeSettings store = new();

    private GeneralSettingsViewModel Make(bool withLogin = true, Func<TimeSpan, CancellationToken, Task>? wait = null) => new(
        withLogin ? new LaunchAtLogin(startup) : null,
        new SettingsTransfer(archive, files, system, new LayoutShortcuts(
            new FakeLayouts(store), new FakeShortcutKeys(store), new FakeHotkeys(), new GridSettings(store), Guid.NewGuid)),
        "Waffle",
        () => new DateTime(2026, 1, 2, 3, 4, 5), wait ?? ((_, _) => Task.CompletedTask));

    /// <summary>전부 초기화는 다섯을 다 세도록 누르고 있어야 한다 — 그 전에 떼면 아무것도 하지 않는다.</summary>
    [Fact]
    public async Task AResetNeedsTheWholeHold()
    {
        var waits = new List<TimeSpan>();
        var confirmed = 0;
        var seen = new List<int?>();
        var hold = Make(wait: (delay, _) =>
        {
            waits.Add(delay);
            return Task.CompletedTask;
        }).ResetHold(() => confirmed++);
        hold.Changed += () => seen.Add(hold.Remaining);
        await hold.HoldAsync(CancellationToken.None);
        Assert.Equal(1, confirmed);
        Assert.Equal(Enumerable.Repeat(TimeSpan.FromSeconds(1), 5), waits);
        Assert.Equal([5, 4, 3, 2, 1, null], seen);

        using var press = new CancellationTokenSource();
        var count = 0;
        var cut = Make(wait: (_, _) =>
        {
            if (++count == 3)
            {
                press.Cancel();
            }
            return Task.CompletedTask;
        }).ResetHold(() => confirmed++);
        await cut.HoldAsync(press.Token);
        Assert.Equal(1, confirmed);
        Assert.Null(cut.Remaining);
    }

    [Fact]
    public async Task StartingAtSignInIsWhatWindowsSays()
    {
        var model = Make();
        Assert.True(model.HasLaunchAtLogin);
        Assert.True(await model.SetLaunchesAtLoginAsync(true));
        startup.Refuses = true;
        Assert.True(await model.SetLaunchesAtLoginAsync(false));
        Assert.True(model.LaunchesAtLogin);
        Assert.False(Make(withLogin: false).HasLaunchAtLogin);
    }

    [Fact]
    public void AnExportIsNamedForTheAppAndTheMoment() =>
        Assert.Equal("Waffle-settings-20260102-030405", Make().ExportFileName());

    /// <summary>파일 이름의 날짜는 사용자의 달력이 아니라 늘 그레고리력 — 태국 · 사우디 · 이란 형식에서도.</summary>
    [Fact]
    public void AnExportsDateIsGregorianWhateverTheCalendar()
    {
        var before = CultureInfo.CurrentCulture;
        try
        {
            foreach (var name in new[] { "th-TH", "ar-SA", "fa-IR" })
            {
                CultureInfo.CurrentCulture = new CultureInfo(name);
                Assert.Equal("Waffle-settings-20260102-030405", Make().ExportFileName());
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }

    [Fact]
    public async Task ASaveThatFailsSaysWhy()
    {
        files.WriteFails = FileWriteFailure.OutOfSpace;
        Assert.Equal(SaveFailure.OutOfSpace, await Make().ExportAsync("a.json"));
        files.WriteFails = null;
        Assert.Null(await Make().ExportAsync("a.json"));
        Assert.Equal("json", Make().FileExtension);
    }

    [Fact]
    public async Task AnImportSaysHowItWent()
    {
        files.Files["a.json"] = "{}";
        archive.Outcome = ImportOutcome.NewerFormat;
        Assert.Equal(SettingsImport.NewerFormat, await Make().ImportAsync("a.json"));
        archive.Outcome = ImportOutcome.Imported;
        Assert.Equal(SettingsImport.Imported, await Make().ImportAsync("a.json"));
        Assert.Equal(1, system.Relaunches);
    }

    /// <summary>설정 파일을 쓰지 못한 가져오기 · 초기화는 그렇다고 말하고 다시 실행하지 않는다.</summary>
    [Fact]
    public async Task AnImportOrAResetThatCouldntBeSavedSaysSo()
    {
        files.Files["a.json"] = "{}";
        archive.Outcome = ImportOutcome.CouldNotSave;
        Assert.Equal(SettingsImport.CouldNotSave, await Make().ImportAsync("a.json"));
        archive.ResetWorks = false;
        Assert.Equal(SettingsResetResult.CouldNotSave, Make().ResetAll());
        Assert.Equal(0, system.Relaunches);
        archive.ResetWorks = true;
        Assert.Equal(SettingsResetResult.Reset, Make().ResetAll());
        Assert.Equal(1, system.Relaunches);
    }

    /// <summary>
    /// 새 사본이 뜨지 못한 가져오기 · 초기화는 그렇다고 말한다(창이 알린다). 가져오기는 가져온 것과 다시 실행하려던 것, 뜨지 못한 까닭을
    /// 개발자 로그에 남긴다.
    /// </summary>
    [Fact]
    public async Task AnImportOrAResetTheRelaunchDidntFollowSaysSo()
    {
        files.Files["a.json"] = "{}";
        system.Fails = new RelaunchFailure("IO", 32);
        var model = Make();
        var written = new List<DeveloperLogLine>();
        model.DeveloperLog = lines => written.AddRange(lines());
        Assert.Equal(SettingsImport.NotRelaunched, await model.ImportAsync("a.json"));
        Assert.Equal(
            [new DeveloperLogLine.SettingsImported(SettingsImport.Imported),
             new DeveloperLogLine.Relaunching(RelaunchReason.ImportedSettings), new DeveloperLogLine.RelaunchFailed("IO", 32)],
            written);
        Assert.Equal(SettingsResetResult.NotRelaunched, Make().ResetAll());
    }
}

/// <summary>
/// 트레이 메뉴 — 패널 · 저장소 밖 기능의 자리 · 설정 · 끝내기. 그 기능이 아이콘에 표시를 하는 동안은 아이콘의 이름이 그것을 말한다.
/// </summary>
public class TrayMenuModelTests
{
    [Fact]
    public void ThePanelThenAPlaceForAFeatureFromOutsideThenSettingsAndQuit()
    {
        Assert.Equal(
            [
                new TrayLine(TrayCommand.OpenPanel), null, new TrayLine(TrayCommand.Extra), new TrayLine(TrayCommand.Settings), null,
                new TrayLine(TrayCommand.Quit),
            ],
            new TrayMenuModel().Lines());
    }

    [Fact]
    public void TheIconsNameSaysWhatTheFeatureMarks()
    {
        var model = new TrayMenuModel();
        Assert.Equal(TrayTooltip.Name, model.Tooltip(marked: false));
        Assert.Equal(TrayTooltip.Marked, model.Tooltip(marked: true));
    }
}

/// <summary>앱이 뜰 때 — 처음이거나 손으로 실행했으면 설정 창을 열어 여기 있다고 알리고, 로그인할 때 Windows 가 띄웠으면 트레이로만.</summary>
public class LaunchTests
{
    [Fact]
    public void SettingsOpenUnlessWindowsStartedItAtSignIn()
    {
        Assert.True(Launch.OpensSettings(firstLaunch: false, startedAtLogin: false));
        Assert.False(Launch.OpensSettings(firstLaunch: false, startedAtLogin: true));
        Assert.True(Launch.OpensSettings(firstLaunch: true, startedAtLogin: true));
    }

    /// <summary>실행할 때 언어를 달라고 했으면 그것이, 아니면 설정 ▸ UI 의 언어가, 둘 다 없으면 시스템의 것.</summary>
    [Fact]
    public void TheLanguageAskedForAtTheStartWinsOverTheChosenOne()
    {
        Assert.Equal("ja", Launch.Language("ja", "ko", "de-DE"));
        Assert.Equal("ko", Launch.Language("", "ko", "de-DE"));
        Assert.Equal("ko", Launch.Language(null, "ko", "de-DE"));
        Assert.Equal("de", Launch.Language(null, null, "de-DE"));
        Assert.Equal("de", Launch.Language(null, " ", "de-DE"));
    }

    /// <summary>
    /// Windows 의 언어 태그를 앱의 언어로 — 중국어는 문자나 지역으로, 포르투갈어는 포르투갈과 그 표준을 따르는 나라(앙골라 · 모잠비크 …)면
    /// 포르투갈의 것으로, 그 밖(지역 없음 포함)은 브라질의 것으로 — macOS 가 고르는 것과 같다 —, 스페인어는 중남미 · 미국이면 중남미의 것으로,
    /// 그 밖은 언어로. 앱이 말하지 않는 언어는 영어다. 앱의 언어 목록은 하나다(InterfaceSettings.Languages).
    /// </summary>
    [Theory]
    [InlineData("ko-KR", "ko")]
    [InlineData("ja", "ja")]
    [InlineData("zh-CN", "zh-Hans")]
    [InlineData("zh-Hans-SG", "zh-Hans")]
    [InlineData("zh-TW", "zh-Hant")]
    [InlineData("zh-HK", "zh-Hant")]
    [InlineData("zh_Hant", "zh-Hant")]
    [InlineData("pt-PT", "pt-PT")]
    [InlineData("pt_PT", "pt-PT")]
    [InlineData("pt-AO", "pt-PT")]
    [InlineData("pt-MZ", "pt-PT")]
    [InlineData("pt-BR", "pt-BR")]
    [InlineData("pt", "pt-BR")]
    [InlineData("pt-US", "pt-BR")]
    [InlineData("es-ES", "es")]
    [InlineData("es-MX", "es-419")]
    [InlineData("es-US", "es-419")]
    [InlineData("es-419", "es-419")]
    [InlineData("ar-SA", "ar")]
    [InlineData("EN-gb", "en")]
    [InlineData("fi-FI", "en")]
    [InlineData("", "en")]
    public void ASystemLanguageIsTheAppsNearestOne(string tag, string expected) => Assert.Equal(expected, Launch.Match(tag));

    [Fact]
    public void EveryLanguageTheAppSpeaksIsItsOwnMatch() =>
        Assert.All(InterfaceSettings.Languages, language => Assert.Equal(language, Launch.Match(language)));
}

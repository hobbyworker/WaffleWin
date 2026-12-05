using System.Globalization;
using Waffle.Domain;
using Waffle.Domain.UseCases;
using Waffle.PortFakes;

namespace Waffle.Presentation.Tests;

/// <summary>
/// 개발자 로그 — 한 번에 한 묶음, 받은 시계의 시각과 id, 화면이 짓는 글, 사용자의 언어로 찾기, 남긴 사본까지 비우는 지우기. 그리고
/// 개발자 모드를 켠 동안만, 최근 줄만, 끄면 지운다. 맥판의 같은 시험과 같은 규칙이다.
/// </summary>
public class DeveloperLogTests
{
    private static readonly TimeZoneInfo Seoul = TimeZoneInfo.CreateCustomTimeZone("Seoul", TimeSpan.FromHours(9), "Seoul", "Seoul");

    private static DeveloperLog MakeLog(FakeDeveloperLogStore? store = null, bool developerMode = true,
                                        FakeSettings? settings = null, int capacity = 10_000, DateTimeOffset? now = null,
                                        TimeZoneInfo? timeZone = null)
    {
        settings ??= new FakeSettings();
        if (developerMode)
        {
            settings.SetBool(Setting.DeveloperMode, true);
        }
        var next = 0;
        return new DeveloperLog(
            new DeveloperLogBook(store ?? new FakeDeveloperLogStore(), settings, capacity), () => now ?? DateTimeOffset.MinValue,
            timeZone ?? TimeZoneInfo.Utc, () => new Guid(++next, 0, 0, new byte[8]), CultureInfo.GetCultureInfo("en-US"),
            line => $"worded {line.GetType().Name}");
    }

    private static DeveloperLogEntry Entry(string message) => new(DateTimeOffset.MinValue, message);

    /// <summary>개발자 모드가 꺼져 있으면 아무것도 남지 않는다 — 켠 동안 남은 로그는 시작할 때 지우고, 줄은 버린다.</summary>
    [Fact]
    public void NothingIsKeptWithDeveloperModeOff()
    {
        var store = new FakeDeveloperLogStore([Entry("left")]);
        var log = MakeLog(store, developerMode: false);
        Assert.False(log.IsRecording);
        Assert.Empty(log.Rows);
        Assert.Empty(store.Stored);

        log.Append(["dropped"]);
        log.Append(() => [new DeveloperLogLine.SettingsReset()]);
        Assert.Empty(log.Rows);
        Assert.Empty(store.Stored);
    }

    /// <summary>끄면 그 선택을 두고, 창의 줄도 남긴 줄도 지운다.</summary>
    [Fact]
    public void TurningDeveloperModeOffDeletesTheLog()
    {
        var store = new FakeDeveloperLogStore();
        var settings = new FakeSettings();
        var log = MakeLog(store, settings: settings);
        log.Append(["a"]);

        log.IsRecording = false;
        Assert.False(settings.GetBool(Setting.DeveloperMode));
        Assert.Empty(log.Rows);
        Assert.Empty(store.Stored);

        log.IsRecording = true;
        log.Append(["b"]);
        Assert.True(settings.GetBool(Setting.DeveloperMode));
        Assert.Equal(["b"], log.Rows.Select(row => row.Message));
    }

    /// <summary>최근 줄만 — 창에도 남긴 것에도.</summary>
    [Fact]
    public void OnlyTheLatestLinesAreKept()
    {
        var store = new FakeDeveloperLogStore();
        var log = MakeLog(store, capacity: 3);
        log.Append(["1", "2"]);
        log.Append(["3", "4", "5"]);
        Assert.Equal(["3", "4", "5"], log.Rows.Select(row => row.Message));
        Assert.Equal(["3", "4", "5"], store.Stored.Select(entry => entry.Message));
        Assert.Equal(3, store.LastLimit);
    }

    /// <summary>줄은 개발자 모드를 켠 동안에만 만든다.</summary>
    [Fact]
    public void LinesAreMadeOnlyWhileDeveloperModeIsOn()
    {
        var log = MakeLog(developerMode: false);
        var made = 0;
        log.Append(() => { made++; return [new DeveloperLogLine.SettingsReset()]; });
        Assert.Equal(0, made);
        log.IsRecording = true;
        log.Append(() => { made++; return [new DeveloperLogLine.SettingsReset()]; });
        Assert.Equal(1, made);
        Assert.Equal(["worded SettingsReset"], log.Rows.Select(row => row.Message));
    }

    [Fact]
    public void AppendsInBatchesAndClears()
    {
        var store = new FakeDeveloperLogStore([Entry("old")]);
        var time = DateTimeOffset.FromUnixTimeSeconds(42);
        var log = MakeLog(store, now: time);
        var changes = 0;
        log.RowsChanged += () => changes++;
        Assert.Equal(["old"], log.Rows.Select(row => row.Message));

        log.Append(["a", "b"]);
        Assert.Equal(["old", "a", "b"], log.Rows.Select(row => row.Message));
        Assert.Equal([DateTimeOffset.MinValue, time, time], store.Stored.Select(entry => entry.Timestamp));
        Assert.Equal([1, 2, 3], log.Rows.Select(row => BitConverter.ToInt32(row.Id.ToByteArray(), 0)));

        log.Clear();
        Assert.Empty(log.Rows);
        Assert.Empty(store.Stored);
        Assert.Equal(2, changes);
    }

    [Fact]
    public void TheSearchMatchesCaseAsideInTheUsersLanguage()
    {
        var log = MakeLog();
        log.Append(["Placed: Ä", "Corner: b", "other"]);
        Assert.Equal(["Placed: Ä", "Corner: b", "other"], log.RowsMatching("").Select(row => row.Message));
        Assert.Equal(["Placed: Ä"], log.RowsMatching("PLACED").Select(row => row.Message));
        Assert.Equal(["Placed: Ä"], log.RowsMatching("ä").Select(row => row.Message));
        Assert.Empty(log.RowsMatching("nothing"));
    }

    /// <summary>저장한 사본은 창이 보이는 줄 그대로다 — 사본의 꼴은 저장소의 것. 이름은 앱 · log · 그때, 창의 시각은 사용자의 시간대로.</summary>
    [Fact]
    public void ASavedCopyIsTheRowsShown()
    {
        var store = new FakeDeveloperLogStore();
        var log = MakeLog(store, now: DateTimeOffset.FromUnixTimeSeconds(1_764_032_400), timeZone: Seoul);
        log.Append(["격자 line", "other"]);

        Assert.Null(log.Export(log.RowsMatching("격자"), "C:\\exports\\log.txt"));
        var (entries, path) = Assert.Single(store.Copies);
        Assert.Equal("C:\\exports\\log.txt", path);
        Assert.Equal([new DeveloperLogEntry(DateTimeOffset.FromUnixTimeSeconds(1_764_032_400), "격자 line")], entries);
        Assert.Equal("Waffle-log-20251125-100000", log.SuggestedCopyName("Waffle"));
        Assert.Equal("10:00:00  격자 line", log.Shown(log.Rows[0]));

        store.CopyFailure = FileWriteFailure.NoPermission;
        Assert.Equal(SaveFailure.NoPermission, log.Export(log.Rows, "C:\\exports\\log.txt"));
        store.CopyFailure = FileWriteFailure.OutOfSpace;
        Assert.Equal(SaveFailure.OutOfSpace, log.Export(log.Rows, "C:\\exports\\log.txt"));
    }

    /// <summary>
    /// 도메인이 스스로 알리는 것이 로그의 줄이 된다 — 읽지 못한 배치 목록 · 모서리 자리를 옆에 둔 것, Windows 가 거절한 조합(배치는 격자와
    /// 칸으로). 루트는 잇기만 한다.
    /// </summary>
    [Fact]
    public void WhatTheDomainTellsOfByItselfIsLogged()
    {
        var settings = new FakeSettings();
        settings.SetBool(Setting.DeveloperMode, true);
        var next = 0;
        var log = new DeveloperLog(
            new DeveloperLogBook(new FakeDeveloperLogStore(), settings, 100), () => DateTimeOffset.MinValue, TimeZoneInfo.Utc,
            () => new Guid(++next, 0, 0, new byte[8]), CultureInfo.GetCultureInfo("en-US"),
            line => line switch
            {
                DeveloperLogLine.KeptAside kept => $"aside {kept.List}",
                DeveloperLogLine.HotkeyRefused refused => $"refused {refused.Grid ?? "panel"} {refused.Area}".TrimEnd(),
                _ => "",
            });
        var hotkeys = new FakeHotkeys();
        var repository = new FakeLayouts { Unreadable = true };
        var layouts = new LayoutShortcuts(repository, new FakeShortcutKeys(), hotkeys, new GridSettings(settings), Guid.NewGuid);
        var places = new FakeCornerPlaces(settings);
        var corner = new CornerPaletteSettings(settings, places, Guid.NewGuid);
        var global = new GlobalHotkeys(hotkeys, layouts);
        KeptAsideLog.Watch(layouts, corner, log.Append);
        RefusedHotkeysLog.Watch(global, log.Append);

        var left = new LayoutShortcut(Guid.NewGuid(), "Left", new GridSize(2, 1), new GridArea(0, 0, 1, 1), true, true);
        layouts.Save(left, null);
        places.Unreadable.Add(ScreenSpot.Left);
        corner.RestoreDefaultItems(ScreenSpot.Left);
        var ctrlG = new Hotkey(HotkeyModifiers.Control, 'G');
        hotkeys.TakenElsewhere.Add(ctrlG);
        layouts.PanelKeys = ctrlG;
        global.Install(() => { }, _ => { });

        Assert.Equal(
            ["aside Layouts { }", $"aside CornerPlaces {{ Spot = {PaletteSpot.Left} }}", "refused panel"],
            log.Rows.Select(row => row.Message));
    }

    /// <summary>
    /// 놓기의 숫자는 어느 언어든 같은 글자로 — 사각형은 <c>x,y 너비×높이</c>, 격자는 <c>열×행</c>, 칸은 0 부터 센 <c>열,행 열 수×행 수</c>,
    /// 소수는 한 자리까지. 창이 없으면 숫자가 없다.
    /// </summary>
    [Fact]
    public void APlacementsNumbersAreWrittenTheSameInEveryLanguage()
    {
        var report = new PlacementReport(
            new PlacementOutcome.Placed(new Rect(960, 25, 900.5, 1055)), new GridSize(2, 1), new GridArea(1, 0, 1, 1), "Notes",
            new Rect(0, 25, 1920, 1055), new Rect(-100, 100, 500, 500), new Rect(960, 25, 960, 1055));
        var placed = Assert.IsType<DeveloperLogLine.Placed>(DeveloperLogLine.Placement(PlacementSource.GridPanel, report));
        Assert.Equal(new PlacementFacts("Notes", "2×1", "1,0 1×1", "0,25 1920×1055", "-100,100 500×500", "960,25 960×1055",
                                        "960,25 900.5×1055"), placed.Facts);

        var failed = new PlacementReport(new PlacementOutcome.Failed(), report.Grid, report.Area, From: report.From);
        Assert.Equal(new DeveloperLogLine.NotPlaced(PlacementSource.Corner, new PlacementFacts(
                         null, "2×1", "1,0 1×1", null, "-100,100 500×500", null, null)),
                     DeveloperLogLine.Placement(PlacementSource.Corner, failed));
        Assert.Equal(new DeveloperLogLine.NoWindow(PlacementSource.LayoutShortcut),
                     DeveloperLogLine.Placement(
                         PlacementSource.LayoutShortcut, new PlacementReport(new PlacementOutcome.NoWindow(), report.Grid, report.Area)));
    }

    /// <summary>시작의 종류 — 다시 실행이 띄운 사본이 먼저이고, 그다음 로그인 때 시작, 아니면 손으로.</summary>
    [Fact]
    public void ALaunchIsToldByWhoStartedIt()
    {
        Assert.Equal(LaunchKind.Relaunched, LaunchKinds.Of(relaunched: true, atSignIn: true));
        Assert.Equal(LaunchKind.Relaunched, LaunchKinds.Of(relaunched: true, atSignIn: false));
        Assert.Equal(LaunchKind.AtLogin, LaunchKinds.Of(relaunched: false, atSignIn: true));
        Assert.Equal(LaunchKind.Normal, LaunchKinds.Of(relaunched: false, atSignIn: false));
    }

    /// <summary>시작의 줄 — 어떻게 시작했는지와 버전, 그리고 설정 파일을 그냥 읽지 못했으면 그 사정이 이어서.</summary>
    [Fact]
    public void TheLaunchTellsHowTheSettingsWereRead()
    {
        IReadOnlyList<DeveloperLogLine> Lines(SettingsFileRead read, string? aside = null)
        {
            var settings = new FakeSettings { HowRead = read, MovedAsideAs = aside };
            var written = new List<DeveloperLogLine>();
            settings.SetBool(Setting.DeveloperMode, true);
            var log = new DeveloperLog(
                new DeveloperLogBook(new FakeDeveloperLogStore(), settings), () => DateTimeOffset.MinValue, TimeZoneInfo.Utc,
                Guid.NewGuid, CultureInfo.GetCultureInfo("en-US"), line =>
                {
                    written.Add(line);
                    return "";
                });
            log.Started(LaunchKind.AtLogin, "1.0.0");
            return written;
        }
        var started = new DeveloperLogLine.Started(LaunchKind.AtLogin, "1.0.0");
        Assert.Equal([started], Lines(SettingsFileRead.Read));
        Assert.Equal([started, new DeveloperLogLine.SettingsFileMovedAside("settings.unreadable.json")],
                     Lines(SettingsFileRead.MovedAside, "settings.unreadable.json"));
        Assert.Equal([started, new DeveloperLogLine.SettingsFileNotMovedAside()], Lines(SettingsFileRead.NotMovedAside));
        Assert.Equal([started, new DeveloperLogLine.SettingsFileNotOpened()], Lines(SettingsFileRead.NotOpened));
    }

    /// <summary>설정을 쓰지 못하면 — 어느 쓰기든 — 로그가 그 줄을 남긴다.</summary>
    [Fact]
    public void ASettingsWriteThatFailedIsTold()
    {
        var settings = new FakeSettings();
        var store = new FakeDeveloperLogStore();
        var log = MakeLog(store, settings: settings);
        settings.FailAWrite();
        Assert.Equal(["worded SettingsFileNotWritten"], log.Rows.Select(row => row.Message));
        Assert.Single(store.Stored);
    }
}

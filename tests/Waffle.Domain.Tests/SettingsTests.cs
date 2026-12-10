using Waffle.Domain.UseCases;

namespace Waffle.Domain.Tests;

/// <summary>설정은 하나에 값 하나다 — 없으면 맥판과 같은 기본값, 범위를 벗어난 값은 범위 안으로.</summary>
public class GridSettingsTests
{
    private readonly FakeSettings store = new();

    private GridSettings Settings => new(store);

    [Fact]
    public void NothingStoredReadsAsTheDefaults()
    {
        var settings = Settings;
        Assert.Equal(new GridSize(6, 6), settings.DefaultGrid);
        Assert.Equal(new GridSize(6, 6), settings.PanelGrid);
        Assert.False(settings.StartsWithDefaultGrid);
        Assert.Equal(GridMargins.None, settings.Margins);
        Assert.True(settings.KeepsPanelOpen);
        Assert.True(settings.ShowsResizePreview);
        Assert.False(settings.ShowsGridControls);
        Assert.Equal(0.8, settings.GridOpacity);
        Assert.Equal(1.0, settings.BackgroundOpacity);
        Assert.False(settings.CyclesScreens);
    }

    [Fact]
    public void ThePanelOpensWithTheLastGridUnlessTheDefaultIsFixed()
    {
        store.SetInt(Setting.Columns, 8);
        store.SetInt(Setting.Rows, 2);
        var settings = Settings;
        Assert.Equal(new GridSize(8, 2), settings.PanelGrid);

        settings.LastGrid = new GridSize(4, 3);
        Assert.Equal(new GridSize(4, 3), settings.PanelGrid);

        store.SetBool(Setting.StartsWithDefaultGrid, true);
        Assert.Equal(new GridSize(8, 2), settings.PanelGrid);
    }

    [Fact]
    public void AStoredGridOutsideOneToTwelveIsHeldToIt()
    {
        store.SetInt(Setting.Columns, 0);
        store.SetInt(Setting.Rows, 40);
        Assert.Equal(new GridSize(1, 12), Settings.DefaultGrid);
    }

    [Fact]
    public void EdgesAndGapsSwitchOnApartWithTenAsTheDefault()
    {
        store.SetBool(Setting.EdgeMarginsEnabled, true);
        store.SetInt(Setting.MarginLeft, 30);
        Assert.Equal(new GridMargins(10, 30, 10, 10, 0, 0), Settings.Margins);

        store.SetBool(Setting.EdgeMarginsEnabled, false);
        store.SetBool(Setting.GapsEnabled, true);
        store.SetInt(Setting.GapVertical, 4);
        Assert.Equal(new GridMargins(0, 0, 0, 0, 10, 4), Settings.Margins);
    }

    [Fact]
    public void AMarginIsHeldToZeroToTwoHundred()
    {
        store.SetBool(Setting.EdgeMarginsEnabled, true);
        store.SetInt(Setting.MarginTop, -5);
        store.SetInt(Setting.MarginBottom, 900);
        var margins = Settings.Margins;
        Assert.Equal(0, margins.Top);
        Assert.Equal(GridSettings.MaxMargin, margins.Bottom);
    }

    /// <summary>여백 하나는 켜져 있든 없든 정한 값 그대로 읽힌다 — 쓸 때도 0…200 으로.</summary>
    [Fact]
    public void AMarginReadsAsSetWhetherOrNotItsPartIsOn()
    {
        var settings = Settings;
        Assert.Equal(GridSettings.Defaults.Margin, settings.GapHorizontal);
        settings.GapHorizontal = 30;
        Assert.Equal(30, settings.GapHorizontal);
        Assert.Equal(0, settings.Margins.HorizontalGap);
        settings.MarginRight = 999;
        Assert.Equal(GridSettings.MaxMargin, store.GetInt(Setting.MarginRight));
    }

    [Fact]
    public void OpacityIsHeldToThirtyToAHundredPercent()
    {
        store.SetDouble(Setting.GridOpacity, 0.1);
        store.SetDouble(Setting.BackgroundOpacity, 3);
        Assert.Equal(GridSettings.MinOpacity, Settings.GridOpacity);
        Assert.Equal(GridSettings.MaxOpacity, Settings.BackgroundOpacity);
        Settings.GridOpacity = 0.05;
        Assert.Equal(GridSettings.MinOpacity, store.GetDouble(Setting.GridOpacity));
    }

    [Fact]
    public void ANewLayoutStartsOnTheDefaultGridUntilOneIsSaved()
    {
        store.SetInt(Setting.Columns, 3);
        var settings = Settings;
        Assert.Equal(new GridSize(3, 6), settings.LastLayoutGrid);
        settings.LastLayoutGrid = new GridSize(12, 1);
        Assert.Equal(new GridSize(12, 1), settings.LastLayoutGrid);
    }

    /// <summary>설정이 바뀌면 — 어디서 바뀌었든 — 알린다.</summary>
    [Fact]
    public void AChangeIsAnnounced()
    {
        var settings = Settings;
        var changes = 0;
        settings.Changed += () => changes++;
        settings.KeepsPanelOpen = false;
        store.Announce();
        Assert.Equal(2, changes);
    }
}

/// <summary>모서리마다 펼칠 자리 — 읽을 수 없으면 처음 목록, 많아야 열다섯, 처음으로 되돌리기.</summary>
public class CornerPaletteSettingsTests
{
    private readonly FakeSettings store = new();
    private readonly FakeCornerPlaces places;

    public CornerPaletteSettingsTests() => places = new FakeCornerPlaces(store);

    private CornerPaletteSettings Settings => new(store, places, Guid.NewGuid);

    /// <summary>아무것도 두지 않았으면 켜져 있고, 두지 않았거나 남긴 것을 하나도 읽지 못하는 자리는 처음 목록을 편다 — 빈 목록이 아니다.</summary>
    [Fact]
    public void NothingStoredIsTheSpotsDefaults()
    {
        Assert.True(Settings.IsEnabled);
        Assert.Equal(ScreenSpot.TopLeft.DefaultItems().Count, Settings.Items(ScreenSpot.TopLeft).Count);
        places.Unreadable.Add(ScreenSpot.Left);
        Assert.Equal(ScreenSpot.Left.DefaultItems(), Settings.Items(ScreenSpot.Left));
    }

    /// <summary>
    /// 읽지 못하는 것을 남긴 자리는 읽을 수 있는 것을 편다. 그 자리를 고치거나 처음 목록으로 돌리기 전에 남긴 목록을 옆에 둔다 — 덮기 전에
    /// 한 번. 다 읽히는 자리는 옆에 두지 않는다.
    /// </summary>
    [Fact]
    public void WhatCantBeReadIsKeptAsideBeforeASpotIsWrittenOver()
    {
        var settings = Settings;
        var keptAside = new List<ScreenSpot>();
        settings.KeptAside += keptAside.Add;
        var readable = new CornerPaletteItem(Guid.NewGuid(), new GridSize(3, 1), new GridArea(0, 0, 1, 1));
        places.Save([readable], ScreenSpot.Left);
        places.Unreadable.UnionWith([ScreenSpot.Left, ScreenSpot.Right]);
        places.Steps.Clear();
        Assert.Equal([readable], settings.Items(ScreenSpot.Left));
        settings.SetItems([readable, settings.NewItem([readable])], ScreenSpot.Left);
        settings.SetItems([readable], ScreenSpot.Left);
        Assert.Equal([ListStep.KeepAside, ListStep.Save, ListStep.Save], places.Steps[ScreenSpot.Left]);
        settings.RestoreDefaultItems(ScreenSpot.Right);
        Assert.Equal([ListStep.KeepAside, ListStep.Remove], places.Steps[ScreenSpot.Right]);
        Assert.Equal([ScreenSpot.Left, ScreenSpot.Right], keptAside);
        settings.SetItems([], ScreenSpot.Top);
        settings.RestoreDefaultItems(ScreenSpot.Top);
        Assert.Equal([ListStep.Save, ListStep.Remove], places.Steps[ScreenSpot.Top]);
    }

    /// <summary>처음 목록의 정체는 읽을 때마다 같다 — 그 사이 다른 설정이 바뀌어도. 처음 목록에서 고친 자리는 그 자리다.</summary>
    [Fact]
    public void TheDefaultsKeepTheirIdsFromOneReadToTheNext()
    {
        var settings = Settings;
        var first = settings.Items(ScreenSpot.TopLeft);
        store.SetInt(Setting.Columns, 3);
        Assert.Equal(first, settings.Items(ScreenSpot.TopLeft));
        Assert.Equal(first, Settings.Items(ScreenSpot.TopLeft));
    }

    /// <summary>처음 목록의 자리마다 제 정체가 있다 — 한 자리 안에서도, 자리끼리도 겹치지 않는다.</summary>
    [Fact]
    public void EveryDefaultPlaceHasAnIdOfItsOwn()
    {
        var ids = ScreenSpots.All.SelectMany(spot => spot.DefaultItems()).Select(item => item.Id).ToList();
        Assert.Equal(ids.Count, ids.Distinct().Count());
        Assert.Equal(new Guid("d0000000-0000-4000-8000-000000000001"), ScreenSpot.TopLeft.DefaultItems()[1].Id);
        Assert.Equal(new Guid("d0000000-0000-4000-8000-000000000603"), ScreenSpot.BottomRight.DefaultItems()[3].Id);
    }

    [Fact]
    public void TheSwitchIsKept()
    {
        var settings = Settings;
        settings.IsEnabled = false;
        Assert.False(store.GetBool(Setting.CornerPaletteEnabled));
        Assert.False(settings.IsEnabled);
    }

    [Fact]
    public void ASpotsPlacesComeBackAsTheyWereSaved()
    {
        var saved = new List<CornerPaletteItem>
        {
            new(Guid.NewGuid(), new GridSize(3, 1), new GridArea(0, 0, 1, 1)),
            new(Guid.NewGuid(), new GridSize(4, 4), new GridArea(1, 1, 2, 2)),
        };
        Settings.SetItems(saved, ScreenSpot.Right);
        Assert.Equal(saved, Settings.Items(ScreenSpot.Right));
    }

    [Fact]
    public void ASpotHoldsFifteenPlacesAtMost()
    {
        var many = Enumerable.Range(0, 20).Select(_ => new CornerPaletteItem(Guid.NewGuid(), new GridSize(2, 2), new GridArea(0, 0, 1, 1))).ToList();
        Settings.SetItems(many, ScreenSpot.Top);
        Assert.Equal(CornerPaletteSettings.MaxPlaces, places.Items(ScreenSpot.Top)?.Elements.Count);
        Assert.Equal(CornerPaletteSettings.MaxPlaces, Settings.Items(ScreenSpot.Top).Count);
    }

    [Fact]
    public void AnEmptyListIsKeptAndResetBringsTheDefaultsBack()
    {
        Settings.SetItems([], ScreenSpot.BottomLeft);
        Assert.Empty(Settings.Items(ScreenSpot.BottomLeft));
        Settings.RestoreDefaultItems(ScreenSpot.BottomLeft);
        Assert.Equal(ScreenSpot.BottomLeft.DefaultItems().Count, Settings.Items(ScreenSpot.BottomLeft).Count);
    }

    [Fact]
    public void ANewPlaceStartsOnTheLastPlacesGrid()
    {
        var given = Guid.NewGuid();
        var settings = new CornerPaletteSettings(store, places, () => given);
        var first = settings.NewItem([]);
        Assert.Equal((new GridSize(2, 2), new GridSize(2, 2).Everything, given), (first.Grid, first.Area, first.Id));
        var next = settings.NewItem(ScreenSpot.Left.DefaultItems());
        Assert.Equal((new GridSize(3, 1), new GridSize(3, 1).Everything), (next.Grid, next.Area));
    }
}

/// <summary>화면의 언어와 밝기 — 앱이 쓰지 않는 언어는 시스템을 따르고, 언어를 바꾸면 다시 실행한다.</summary>
public class InterfaceSettingsTests
{
    private readonly FakeSettings store = new();
    private readonly FakeAppSystem system = new();

    private InterfaceSettings Settings => new(store, system);

    [Fact]
    public void ALanguageTheAppDoesntSpeakFollowsTheSystem()
    {
        var settings = Settings;
        Assert.Null(settings.Language);
        settings.Language = "ko";
        Assert.Equal("ko", settings.Language);
        store.SetLanguage("xx");
        Assert.Null(settings.Language);
        settings.Language = null;
        Assert.Null(store.GetLanguage());
    }

    [Fact]
    public void EnglishComesFirstAndEveryLanguageOnce()
    {
        Assert.Equal("en", InterfaceSettings.Languages[0]);
        Assert.Equal(22, InterfaceSettings.Languages.Count);
        Assert.Equal(InterfaceSettings.Languages.Count, InterfaceSettings.Languages.Distinct().Count());
    }

    /// <summary>오른쪽에서 왼쪽은 언어의 이름이 아니라 그 글이 쓰이는 방향으로.</summary>
    [Fact]
    public void TheLayoutDirectionFollowsTheLanguagesDirectionNotItsName()
    {
        foreach (var language in new[] { "ar", "he", "fa", "ur" })
        {
            Assert.True(InterfaceSettings.ReadsRightToLeft(language), language);
        }
        foreach (var language in new[] { "en", "ko", "ja", null, "", "xx-not-a-language" })
        {
            Assert.False(InterfaceSettings.ReadsRightToLeft(language), language ?? "null");
        }
    }

    [Fact]
    public void TheSystemsAppearanceUntilOneIsChosen()
    {
        var settings = Settings;
        Assert.Equal(Appearance.System, settings.Appearance);
        settings.Appearance = Appearance.Dark;
        Assert.Equal(Appearance.Dark, settings.Appearance);
        settings.Appearance = Appearance.System;
        Assert.Null(store.GetAppearance());
    }

    [Fact]
    public void RelaunchingIsTheSystems()
    {
        Settings.Relaunch();
        Assert.Equal(1, system.Relaunches);
    }
}

/// <summary>로그인 시 실행은 Windows 가 정한다 — 거절하면 그대로다.</summary>
public class LaunchAtLoginTests
{
    [Fact]
    public async Task TheSystemHasTheLastWord()
    {
        var startup = new FakeStartup();
        var launch = new LaunchAtLogin(startup);
        Assert.True(await launch.SetAsync(true));
        Assert.True(launch.IsOn);
        startup.Refuses = true;
        Assert.True(await launch.SetAsync(false));
        Assert.True(launch.IsOn);
    }
}

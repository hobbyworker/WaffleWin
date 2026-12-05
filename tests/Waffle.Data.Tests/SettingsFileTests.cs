using System.Text.Json.Nodes;

namespace Waffle.Data.Tests;

/// <summary>A settings file of its own in a folder of its own, gone after the test.</summary>
public abstract class InFolder : IDisposable
{
    protected InFolder()
    {
        Folder = Path.Combine(Path.GetTempPath(), "waffle-data-tests", Guid.NewGuid().ToString("N"));
        File = JsonSettingsFile.InFolder(Folder);
    }

    protected string Folder { get; }

    protected JsonSettingsFile File { get; }

    /// <summary>The same file as the app would read it at its next launch.</summary>
    protected JsonSettingsFile Reopened() => JsonSettingsFile.InFolder(Folder);

    /// <summary>The settings file held by another program, so it can't be written — until the result is disposed.</summary>
    protected FileStream HoldTheFile() =>
        new(Path.Combine(Folder, "settings.json"), FileMode.Open, FileAccess.Read, FileShare.None);

    public void Dispose()
    {
        if (Directory.Exists(Folder))
        {
            Directory.Delete(Folder, recursive: true);
        }
        GC.SuppressFinalize(this);
    }
}

/// <summary>설정 파일 — 바뀔 때마다 통째로 쓰고, 정말 바뀐 것만 알리고, 읽을 수 없는 파일은 기본값이되 그 위에 쓰지 않는다.</summary>
public class JsonSettingsFileTests : InFolder
{
    [Fact]
    public void WhatIsWrittenIsThereAtTheNextLaunch()
    {
        Assert.False(File.Existed);
        File.SetInt("grid.columns", 8);
        File.SetString("appearanceMode", "dark");
        var reopened = Reopened();
        Assert.True(reopened.Existed);
        Assert.Equal(8, reopened.GetInt("grid.columns"));
        Assert.Equal("dark", reopened.GetString("appearanceMode"));
    }

    [Fact]
    public void OnlyARealChangeIsAnnounced()
    {
        var changed = new List<string>();
        File.Changed += changed.Add;
        File.SetBool("panel.keepsOpen", false);
        File.SetBool("panel.keepsOpen", false);
        File.Remove("panel.keepsOpen");
        File.Remove("panel.keepsOpen");
        Assert.Equal(["panel.keepsOpen", "panel.keepsOpen"], changed);
    }

    /// <summary>쓰지 못한 값도 이번 실행 동안은 그대로이고, 다음에 쓰기가 되면 함께 남는다 — 예외는 나오지 않는다.</summary>
    [Fact]
    public void AValueThatCantBeWrittenKeepsForThisRunAndGoesWithTheNextWrite()
    {
        File.SetInt("grid.columns", 8);
        var changed = new List<string>();
        File.Changed += changed.Add;
        using (HoldTheFile())
        {
            File.SetInt("grid.columns", 4);
            File.Remove("grid.rows");
            Assert.Equal(4, File.GetInt("grid.columns"));
        }
        Assert.Equal(["grid.columns"], changed);
        Assert.Equal(8, Reopened().GetInt("grid.columns"));
        File.SetBool("panel.keepsOpen", false);
        var reopened = Reopened();
        Assert.Equal(4, reopened.GetInt("grid.columns"));
        Assert.False(reopened.GetBool("panel.keepsOpen"));
    }

    /// <summary>
    /// JSON 객체가 아닌 파일(손으로 고치다 깨진 것 · 다른 것이 쓴 것)은 기본값이고, 옆으로 옮겨 둔다 — 다음 쓰기가 사용자의 원본을
    /// 덮지 않는다. 있던 파일이라 처음 실행은 아니다.
    /// </summary>
    [Theory]
    [InlineData("not json")]
    [InlineData("{ \"grid.columns\": 8, \"margins.top\": 30, }")]
    [InlineData("[ { \"grid.columns\": 8 } ]")]
    [InlineData("\"grid.columns\"")]
    public void AFileThatCantBeReadIsTheDefaultsAndIsKeptAside(string text)
    {
        Directory.CreateDirectory(Folder);
        System.IO.File.WriteAllText(SettingsPath, text);
        var reopened = Reopened();
        Assert.True(reopened.Existed);
        Assert.Empty(reopened.Keys);
        Assert.Equal(SettingsFileRead.MovedAside, reopened.HowRead);
        Assert.Equal("settings.unreadable.json", reopened.MovedAsideAs);
        reopened.SetBool("panel.keepsOpen", false);
        Assert.Equal(text, System.IO.File.ReadAllText(Path.Combine(Folder, "settings.unreadable.json")));
        var again = Reopened();
        Assert.Equal("panel.keepsOpen", Assert.Single(again.Keys));
        Assert.False(again.GetBool("panel.keepsOpen"));
    }

    /// <summary>옆에 옮겨 둔 것이 이미 있으면 그 옆에 — 앞의 것도 지우지 않는다.</summary>
    [Fact]
    public void ASecondFileThatCantBeReadIsKeptBesideTheFirst()
    {
        Directory.CreateDirectory(Folder);
        System.IO.File.WriteAllText(SettingsPath, "first");
        _ = Reopened();
        System.IO.File.WriteAllText(SettingsPath, "second");
        _ = Reopened();
        Assert.Equal("first", System.IO.File.ReadAllText(Path.Combine(Folder, "settings.unreadable.json")));
        Assert.Equal("second", System.IO.File.ReadAllText(Path.Combine(Folder, "settings.unreadable-2.json")));
        Assert.False(System.IO.File.Exists(SettingsPath));
    }

    /// <summary>
    /// 다른 프로그램이 잡고 있어 끝내 읽지 못한 파일은 그 실행 동안 쓰지 않는다 — 값은 그 실행 동안만 남고, 놓인 뒤에도 파일은
    /// 원본 그대로다. 여럿을 한꺼번에 바꾸는 것(가져오기 · 초기화)은 쓰지 못했다고 답한다.
    /// </summary>
    [Fact]
    public void AFileHeldAtLaunchIsNotWrittenThatRun()
    {
        File.SetInt("grid.columns", 8);
        var original = System.IO.File.ReadAllText(SettingsPath);
        JsonSettingsFile held;
        using (HoldTheFile())
        {
            held = Reopened();
        }
        Assert.True(held.Existed);
        Assert.Empty(held.Keys);
        Assert.Equal(SettingsFileRead.NotOpened, held.HowRead);
        Assert.Null(held.MovedAsideAs);
        held.SetBool("panel.keepsOpen", false);
        held.Remove("grid.columns");
        Assert.False(held.GetBool("panel.keepsOpen"));
        Assert.False(held.Replace([], [new("grid.rows", JsonValue.Create(4))]));
        Assert.False(held.Clear());
        Assert.Equal(original, System.IO.File.ReadAllText(SettingsPath));
        Assert.Equal(8, Reopened().GetInt("grid.columns"));
    }

    /// <summary>사람이 읽고 고치는 파일이라 글자와 기호를 그대로 적는다 — 이스케이프는 따옴표 · 역슬래시뿐이다. 다시 읽어도 같은 값이다.</summary>
    [Fact]
    public void TheFileWritesLettersAndSignsAsTheyAre()
    {
        File.SetString("hotkeys.showGridPanel", "Ctrl+Alt+G");
        File.SetString("support.shareMessage", "격자 — \"시험\"");
        var text = System.IO.File.ReadAllText(SettingsPath);
        Assert.Contains("\"Ctrl+Alt+G\"", text);
        Assert.Contains("\"격자 — \\\"시험\\\"\"", text);
        Assert.Equal("격자 — \"시험\"", Reopened().GetString("support.shareMessage"));
    }

    private string SettingsPath => Path.Combine(Folder, "settings.json");
}

/// <summary>설정의 이름은 맥판의 것이다 — 한쪽에서 내보낸 파일을 다른 쪽이 그대로 읽는다.</summary>
public class JsonSettingsRepositoryTests : InFolder
{
    [Fact]
    public void SettingsAreKeptUnderTheMacEditionsNames()
    {
        var store = new JsonSettingsRepository(File);
        store.SetInt(Setting.Columns, 8);
        store.SetBool(Setting.KeepsPanelOpen, false);
        store.SetDouble(Setting.GridOpacity, 0.55);
        store.SetBool(Setting.CornerPaletteEnabled, false);
        Assert.Equal(8, File.GetInt("grid.columns"));
        Assert.False(File.GetBool("panel.keepsOpen"));
        Assert.Equal(0.55, File.GetDouble("panel.gridOpacity"));
        Assert.False(File.GetBool("cornerPalette.enabled"));
    }

    /// <summary>
    /// 손으로 고친 값은 맥판과 같이 읽는다 — 정수 자리의 소수는 가까운 정수로(반은 짝수로), 켬끔 자리의 1 · 0 은 켬 · 끔. 그 밖의 다른
    /// 종류(글자, 켬끔 자리의 2, 숫자 자리의 켬끔)와 32비트 정수의 범위를 넘는 수는 없는 것이다.
    /// </summary>
    [Fact]
    public void AValueChangedByHandIsReadAsTheOtherEditionReadsIt()
    {
        Directory.CreateDirectory(Folder);
        System.IO.File.WriteAllText(Path.Combine(Folder, "settings.json"), """
            { "grid.columns": 7.5, "grid.rows": 8.5, "panel.keepsOpen": 1, "panel.showsPreview": 0, "margins.gapsEnabled": 2,
              "margins.top": true, "margins.left": "8", "panel.gridOpacity": "0.5", "panel.opacity": 1,
              "margins.right": 3000000000, "grid.lastColumns": 2147483647.4 }
            """);
        var store = new JsonSettingsRepository(Reopened());
        Assert.Equal(8, store.GetInt(Setting.Columns));
        Assert.Equal(8, store.GetInt(Setting.Rows));
        Assert.Null(store.GetInt(Setting.MarginRight));
        Assert.Equal(2_147_483_647, store.GetInt(Setting.LastColumns));
        Assert.True(store.GetBool(Setting.KeepsPanelOpen));
        Assert.False(store.GetBool(Setting.ShowsResizePreview));
        Assert.Null(store.GetBool(Setting.GapsEnabled));
        Assert.Null(store.GetInt(Setting.MarginTop));
        Assert.Null(store.GetInt(Setting.MarginLeft));
        Assert.Null(store.GetDouble(Setting.GridOpacity));
        Assert.Equal(1, store.GetDouble(Setting.BackgroundOpacity));
        Assert.Null(store.GetInt(Setting.MarginBottom));
    }

    [Fact]
    public void EverySettingHasANameOfItsOwn()
    {
        var store = new JsonSettingsRepository(File);
        var settings = Enum.GetValues<Setting>();
        foreach (var setting in settings)
        {
            store.SetInt(setting, 1);
        }
        Assert.Equal(settings.Length, File.Keys.Count);
    }

    [Fact]
    public void TheSystemsAppearanceAndLanguageAreNothingKept()
    {
        var store = new JsonSettingsRepository(File);
        store.SetAppearance(Appearance.Light);
        Assert.Equal("light", File.GetString("appearanceMode"));
        Assert.Equal(Appearance.Light, store.GetAppearance());
        store.SetAppearance(Appearance.System);
        Assert.Null(File.GetString("appearanceMode"));
        File.SetString("appearanceMode", "sepia");
        Assert.Null(store.GetAppearance());

        store.SetLanguage("ko");
        Assert.Equal("ko", File.GetString("uiLanguageOverride"));
        store.SetLanguage(null);
        Assert.Null(File.GetString("uiLanguageOverride"));
    }

    /// <summary>파일의 어느 값이 바뀌어도 알린다 — 자리 · 배치 · 밖에서 온 칸의 값까지.</summary>
    [Fact]
    public void AnyChangeToTheFileIsAnnounced()
    {
        var store = new JsonSettingsRepository(File);
        var changes = 0;
        store.Changed += () => changes++;
        File.SetString("support.shareMessage", "Hi");
        store.SetInt(Setting.Rows, 3);
        Assert.Equal(2, changes);
    }
}

/// <summary>모서리의 자리 · 배치 목록 · 단축키는 맥판과 같은 모양으로 적힌다.</summary>
public class JsonListsTests : InFolder
{
    [Fact]
    public void ASpotsPlacesComeBackAsTheyWereSaved()
    {
        var places = new JsonCornerPaletteRepository(File);
        List<CornerPaletteItem> saved =
        [
            new(Guid.NewGuid(), new GridSize(3, 1), new GridArea(0, 0, 1, 1)),
            new(Guid.NewGuid(), new GridSize(4, 4), new GridArea(1, 1, 2, 2)),
        ];
        places.Save(saved, ScreenSpot.Right);
        Assert.Equal(saved, places.Items(ScreenSpot.Right)?.Elements);
        Assert.False(places.Items(ScreenSpot.Right)?.HasUnreadable);
        Assert.Contains("\"columnSpan\":2", File.GetString("cornerPalette.right"));
        Assert.Null(places.Items(ScreenSpot.Left));
        places.KeepAside(ScreenSpot.Right);
        Assert.Equal(File.GetString("cornerPalette.right"), File.GetString("cornerPalette.right.unreadable"));
        places.Remove(ScreenSpot.Right);
        Assert.Null(File.GetString("cornerPalette.right"));
        Assert.NotNull(File.GetString("cornerPalette.right.unreadable"));
    }

    /// <summary>읽지 못하는 목록은 자리가 하나도 없는 목록으로 읽되 읽지 못했다고 알린다 — Domain 이 처음 목록을 편다. 옆에 두면 그 값이 그대로 제 이름 아래로 간다.</summary>
    [Theory]
    [InlineData("nonsense")]
    [InlineData("{}")]
    [InlineData("""[{ "grid": 3 }]""")]
    public void AListThatCantBeReadHasNoPlacesAndIsKeptAsideAsItIs(string text)
    {
        File.SetString("cornerPalette.left", text);
        var places = new JsonCornerPaletteRepository(File);
        var kept = places.Items(ScreenSpot.Left);
        Assert.NotNull(kept);
        Assert.Empty(kept.Elements);
        Assert.True(kept.HasUnreadable);
        places.KeepAside(ScreenSpot.Left);
        Assert.Equal(text, File.GetString("cornerPalette.left.unreadable"));
    }

    /// <summary>격자나 영역을 읽지 못하는 자리만 빠지고 나머지는 그대로다 — 빠진 것이 있다고 알린다.</summary>
    [Fact]
    public void APlaceThatCantBeReadIsLeftOut()
    {
        File.SetString("cornerPalette.right", """[{ "id": "11111111-2222-4333-8444-555555555555", "grid": { "columns": 2, "rows": 2 }, "area": { "column": 0, "row": 0, "columnSpan": 1, "rowSpan": 1 } }, { "grid": { "columns": 2 } }]""");
        var kept = new JsonCornerPaletteRepository(File).Items(ScreenSpot.Right);
        Assert.NotNull(kept);
        Assert.True(kept.HasUnreadable);
        Assert.Equal(new Guid("11111111-2222-4333-8444-555555555555"), Assert.Single(kept.Elements).Id);
    }

    /// <summary>id 가 없는 자리는 그 모서리와 차례의 id 를 받는다(Domain 의 KeptItems) — 다른 설정이 바뀐 뒤 다시 읽어도 같은 정체다.</summary>
    [Fact]
    public void APlaceWithoutAnIdReadsTheSameEveryTime()
    {
        File.SetString("cornerPalette.left", """[{ "grid": { "columns": 2, "rows": 2 }, "area": { "column": 0, "row": 1, "columnSpan": 1, "rowSpan": 1 } }]""");
        var places = new JsonCornerPaletteRepository(File);
        var place = Assert.Single(places.Items(ScreenSpot.Left)!.Elements);
        Assert.Equal(new Guid("e0000000-0000-4000-8000-000300000000"), place.Id);
        File.SetInt("grid.columns", 8);
        Assert.Equal(place, Assert.Single(places.Items(ScreenSpot.Left)!.Elements));
    }

    [Fact]
    public void ALayoutIsKeptInTheMacEditionsShape()
    {
        var layouts = new JsonLayoutShortcutRepository(File);
        var id = Guid.NewGuid();
        var layout = new LayoutShortcut(id, "Left half", new GridSize(2, 1), new GridArea(0, 0, 1, 1), IsEnabled: true, IsGlobal: false);
        layouts.Save([layout]);
        var stored = JsonNode.Parse(File.GetString("layoutShortcuts")!)!.AsArray()[0]!.AsObject();
        Assert.Equal(["id", "name", "grid", "area", "isEnabled", "isGlobal"], stored.Select(pair => pair.Key));
        Assert.Equal(id.ToString("D").ToUpperInvariant(), stored["id"]!.GetValue<string>());
        Assert.Equal([layout], layouts.Load().Elements);
        Assert.False(layouts.Load().HasUnreadable);
    }

    /// <summary>목록 안의 이름도 글자 그대로 적힌다 — 파일을 열면 배치의 이름이 읽힌다.</summary>
    [Fact]
    public void ALayoutsNameIsWrittenAsItIs()
    {
        var layouts = new JsonLayoutShortcutRepository(File);
        layouts.Save([new LayoutShortcut(Guid.NewGuid(), "왼쪽 절반", new GridSize(2, 1), new GridArea(0, 0, 1, 1), IsEnabled: true, IsGlobal: true)]);
        Assert.Contains("\"name\":\"왼쪽 절반\"", File.GetString("layoutShortcuts"));
        Assert.Equal("왼쪽 절반", Assert.Single(layouts.Load().Elements).Name);
    }

    /// <summary>id · 격자 · 영역을 읽지 못하는 배치만 빠지고 나머지는 그대로다 — 빠진 것이 있다고 알린다.</summary>
    [Fact]
    public void ALayoutThatCantBeReadIsLeftOut()
    {
        File.SetString("layoutShortcuts", """[{ "id": "nope" }, { "id": "8E2C2B39-4A7B-4E0A-9E48-3B1F1D2A5C11", "grid": { "columns": 2, "rows": 1 }, "area": { "column": 1, "row": 0, "columnSpan": 1, "rowSpan": 1 } }]""");
        var kept = new JsonLayoutShortcutRepository(File).Load();
        Assert.True(kept.HasUnreadable);
        var layout = Assert.Single(kept.Elements);
        Assert.Equal("", layout.Name);
        Assert.True(layout.IsEnabled);
        Assert.True(layout.IsGlobal);
    }

    /// <summary>
    /// 읽지 못하는 목록은 빈 목록으로 읽되 읽지 못했다고 알리고, 지우지 않는다. 옆에 두면 그 값이 그대로 제 이름 아래로 간다 — 같은 값은
    /// 한 번, 다른 값은 그다음 이름으로. 저장은 옆에 둔 것을 건드리지 않는다.
    /// </summary>
    [Fact]
    public void AListThatCantBeReadIsKeptAsideAsItIs()
    {
        File.SetString("layoutShortcuts", "not json");
        var layouts = new JsonLayoutShortcutRepository(File);
        var kept = layouts.Load();
        Assert.Empty(kept.Elements);
        Assert.True(kept.HasUnreadable);
        Assert.Equal("not json", File.GetString("layoutShortcuts"));
        layouts.KeepAside();
        layouts.KeepAside();
        Assert.Equal("not json", File.GetString("layoutShortcuts.unreadable"));
        Assert.DoesNotContain("layoutShortcuts.unreadable-2", File.Keys);

        File.SetInt("layoutShortcuts", 3);
        Assert.True(layouts.Load().HasUnreadable);
        layouts.KeepAside();
        Assert.Equal(3, File.GetInt("layoutShortcuts.unreadable-2"));

        layouts.Save([]);
        Assert.False(layouts.Load().HasUnreadable);
        Assert.Equal("not json", File.GetString("layoutShortcuts.unreadable"));
    }

    [Fact]
    public void KeysAreKeptAsTextUnderTheirSlot()
    {
        var keys = new JsonShortcutKeysRepository(File);
        var id = Guid.NewGuid();
        keys.SetKeys(new ShortcutSlot.GridPanel(), new Hotkey(HotkeyModifiers.Control | HotkeyModifiers.Alt, 0x47));
        keys.SetKeys(new ShortcutSlot.Layout(id), new Hotkey(HotkeyModifiers.Windows, 0x25));
        Assert.Equal("Ctrl+Alt+G", File.GetString("hotkeys.showGridPanel"));
        Assert.Equal("Win+Left", File.GetString($"hotkeys.layout-{id:D}"));
        Assert.Equal(new Hotkey(HotkeyModifiers.Windows, 0x25), keys.Keys(new ShortcutSlot.Layout(id)));
        keys.SetKeys(new ShortcutSlot.Layout(id), null);
        Assert.Null(File.GetString($"hotkeys.layout-{id:D}"));
    }
}

/// <summary>단축키는 설정에 영어 키 이름으로 적힌다 — 어느 자판 배열에서나 같은 글로 읽고 쓴다.</summary>
public class HotkeyTextTests
{
    [Theory]
    [InlineData("Ctrl+Alt+Left")]
    [InlineData("Win+Shift+F12")]
    [InlineData("Ctrl+Num+")]
    [InlineData("Alt+7")]
    [InlineData("Ctrl+Alt+Shift+K")]
    [InlineData("Ctrl+Oem102")]
    [InlineData("Win+VolumeUp")]
    public void TheTextReadsBackTheSame(string text) =>
        Assert.Equal(text, HotkeyText.Parse(text) is { } keys ? HotkeyText.Format(keys) : null);

    [Fact]
    public void ModifiersAreWrittenInWindowsOrderWhateverOrderTheyCameIn()
    {
        var keys = HotkeyText.Parse("shift+alt+ctrl+win+a");
        Assert.Equal("Win+Ctrl+Alt+Shift+A", keys is { } read ? HotkeyText.Format(read) : null);
        Assert.Equal(HotkeyModifiers.Windows | HotkeyModifiers.Control | HotkeyModifiers.Alt | HotkeyModifiers.Shift, keys?.Modifiers);
        Assert.Equal('A', keys?.Key);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Ctrl+")]
    [InlineData("Ctrl+Nothing")]
    [InlineData("F25")]
    [InlineData("Ctrl+VKE2")]
    public void AnythingElseReadsAsNone(string text) => Assert.Null(HotkeyText.Parse(text));

    /// <summary>조합을 끝낼 수 있는 키는 모두 이름이 있다 — Windows 의 키 번호로 적히는 키가 없고, 적힌 글은 같은 키로 읽힌다.</summary>
    [Fact]
    public void EveryKeyACombinationCanEndWithHasANameOfItsOwn()
    {
        for (var key = 1; key < 0xFF; key++)
        {
            if (!Hotkey.CanEnd(key))
            {
                continue;
            }
            var keys = new Hotkey(HotkeyModifiers.Control, key);
            var text = HotkeyText.Format(keys);
            Assert.DoesNotMatch("VK[0-9A-F]{2}$", text);
            Assert.Equal(keys, HotkeyText.Parse(text));
        }
    }
}

/// <summary>창과 밖에서 온 칸이 보는 설정 파일 — 목록으로 댄 제 키만 쓰고 읽는다. 그 밖의 키와 앱의 설정은 없는 것으로 보이고 바뀌지 않는다.</summary>
public class OutsideSettingsTests : InFolder
{
    [Fact]
    public void TheAppsSettingsArentAWindowsOrAPanes()
    {
        File.SetInt("grid.columns", 4);
        File.SetString("uiLanguageOverride", "ko");
        File.SetString("hotkeys.showGridPanel", "Ctrl+G");
        File.SetString("cornerPalette.topLeft", "[]");
        File.SetString("layoutShortcuts.unreadable", "kept");
        File.SetString("cornerPalette.left.unreadable-2", "kept");
        // Listed or not, the app's settings stay shut — a list kept aside too.
        var outside = new OutsideSettings(File, [
            "grid.columns", "uiLanguageOverride", "hotkeys.showGridPanel", "cornerPalette.topLeft", "cornerPalette.enabled",
            "layoutShortcuts", "appearanceMode", "layoutShortcuts.unreadable", "cornerPalette.left.unreadable-2"]);
        Assert.Null(outside.GetInt("grid.columns"));
        Assert.Null(outside.GetString("uiLanguageOverride"));
        Assert.Null(outside.GetString("hotkeys.showGridPanel"));
        Assert.Null(outside.GetString("cornerPalette.topLeft"));
        Assert.Null(outside.GetString("layoutShortcuts.unreadable"));
        outside.SetInt("grid.columns", 9);
        outside.SetBool("cornerPalette.enabled", false);
        outside.Remove("layoutShortcuts");
        outside.SetString("appearanceMode", "dark");
        outside.SetString("layoutShortcuts.unreadable", "theirs");
        outside.Remove("cornerPalette.left.unreadable-2");
        Assert.Equal(4, File.GetInt("grid.columns"));
        Assert.Null(File.GetBool("cornerPalette.enabled"));
        Assert.Null(File.GetString("appearanceMode"));
        Assert.Equal("kept", File.GetString("layoutShortcuts.unreadable"));
        Assert.Equal("kept", File.GetString("cornerPalette.left.unreadable-2"));
    }

    [Fact]
    public void TheirOwnKeysAreKeptInTheFile()
    {
        var outside = new OutsideSettings(File, ["preferenceTab", "share.customMessage", "review.enabled", "review.placements"]);
        outside.SetString("preferenceTab", "corner");
        outside.SetString("share.customMessage", "Hello");
        outside.SetBool("review.enabled", false);
        outside.SetInt("review.placements", 3);
        Assert.Equal("corner", Reopened().GetString("preferenceTab"));
        Assert.Equal(("Hello", false, 3), (outside.GetString("share.customMessage"), outside.GetBool("review.enabled"), outside.GetInt("review.placements")));
        outside.Remove("share.customMessage");
        Assert.Null(File.GetString("share.customMessage"));
    }

    [Fact]
    public void AKeyTheyDidntListIsntTheirs()
    {
        File.SetString("other.value", "theirs");
        var outside = new OutsideSettings(File, ["preferenceTab"]);
        Assert.Null(outside.GetString("other.value"));
        outside.SetString("other.value", "mine");
        outside.SetBool("other.flag", true);
        outside.Remove("other.value");
        Assert.Equal("theirs", File.GetString("other.value"));
        Assert.Null(File.GetBool("other.flag"));
    }
}

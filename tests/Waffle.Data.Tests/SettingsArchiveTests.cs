using System.Text.Json.Nodes;

namespace Waffle.Data.Tests;

/// <summary>설정 내보내기 · 가져오기 · 초기화 — 다른 컴퓨터로 갈 수 있는 것만 오가고, 이 앱의 파일이 아니면 아무것도 바꾸지 않는다.</summary>
public class JsonSettingsArchiveTests : InFolder
{
    private static SettingsPart[] Every => Enum.GetValues<SettingsPart>();

    private JsonSettingsArchive Archive => new(File, ["support.shareMessage"], ["extra.flag"]);

    private string ExportEverything() => Archive.Export(Every);

    /// <summary>The file in place of every part — what the app's import asks for.</summary>
    private ImportOutcome ImportEverything(string text) => Archive.Import(text, Every, Every);

    [Fact]
    public void ExportCarriesThePortableSettingsAndTheMark()
    {
        File.SetInt("grid.columns", 8);
        File.SetBool("panel.keepsOpen", false);
        File.SetBool("developerModeEnabled", true);
        File.SetDouble("panel.gridOpacity", 0.55);
        File.SetString("hotkeys.showGridPanel", "Ctrl+Alt+G");
        File.SetString("support.shareMessage", "Try it");
        File.SetString("preferenceTab", "grid");
        File.SetInt("review.successCount", 3);
        File.SetString("layoutShortcuts.unreadable", "kept");
        File.SetString("cornerPalette.left.unreadable", "kept");
        // A pane listing a list kept aside doesn't carry it either.
        var archive = new JsonSettingsArchive(File, ["support.shareMessage", "layoutShortcuts.unreadable"], ["extra.flag"]);
        var exported = JsonNode.Parse(archive.Export(Every))!.AsObject();
        Assert.Equal(JsonSettingsArchive.FormatVersion, exported[JsonSettingsArchive.FormatKey]!.GetValue<int>());
        Assert.Equal(8, exported["grid.columns"]!.GetValue<int>());
        Assert.False(exported["panel.keepsOpen"]!.GetValue<bool>());
        // Developer mode is a setting: it travels like the rest.
        Assert.True(exported["developerModeEnabled"]!.GetValue<bool>());
        Assert.Equal(0.55, exported["panel.gridOpacity"]!.GetValue<double>());
        Assert.Equal("Ctrl+Alt+G", exported["hotkeys.showGridPanel"]!.GetValue<string>());
        Assert.Equal("Try it", exported["support.shareMessage"]!.GetValue<string>());
        // Which pane was open last is this computer's, and a pane's own counters are its own: not settings to carry.
        Assert.False(exported.ContainsKey("preferenceTab"));
        Assert.False(exported.ContainsKey("review.successCount"));
        // A list kept aside stays on this computer.
        Assert.False(exported.ContainsKey("layoutShortcuts.unreadable"));
        Assert.False(exported.ContainsKey("cornerPalette.left.unreadable"));
    }

    /// <summary>
    /// 내보낸 파일의 글자 그대로 — 키의 차례 · 들여쓰기 · 이스케이프까지 같아야 한다. 사람이 읽고 고치는 파일이라 글자와 기호(+ · 줄표 ·
    /// 한글)는 그대로 쓰고 따옴표만 이스케이프한다.
    /// </summary>
    [Fact]
    public void TheExportedTextIsAsItWas()
    {
        File.SetInt("grid.columns", 8);
        File.SetBool("panel.keepsOpen", false);
        File.SetDouble("panel.gridOpacity", 0.55);
        File.SetBool("extra.flag", false);
        File.SetString("cornerPalette.topLeft", "[{\"id\":\"D0000000-0000-4000-8000-000000000000\",\"grid\":{\"columns\":2,\"rows\":2},\"area\":{\"column\":0,\"row\":0,\"columnSpan\":1,\"rowSpan\":1}}]");
        File.SetString("layoutShortcuts", "[]");
        File.SetString("hotkeys.showGridPanel", "Ctrl+Alt+G");
        File.SetString("hotkeys.layout-8e2c2b39-4a7b-4e0a-9e48-3b1f1d2a5c11", "Win+Left");
        File.SetString("appearanceMode", "dark");
        File.SetString("uiLanguageOverride", "ko");
        File.SetString("support.shareMessage", "Try it \u2014 \uACA9\uC790");
        File.SetString("preferenceTab", "grid");
        File.SetInt("review.successCount", 3);
        const string expected = """
            {
              "WaffleSettingsFormat": 1,
              "appearanceMode": "dark",
              "cornerPalette.topLeft": "[{\"id\":\"D0000000-0000-4000-8000-000000000000\",\"grid\":{\"columns\":2,\"rows\":2},\"area\":{\"column\":0,\"row\":0,\"columnSpan\":1,\"rowSpan\":1}}]",
              "extra.flag": false,
              "grid.columns": 8,
              "hotkeys.layout-8e2c2b39-4a7b-4e0a-9e48-3b1f1d2a5c11": "Win+Left",
              "hotkeys.showGridPanel": "Ctrl+Alt+G",
              "layoutShortcuts": "[]",
              "panel.gridOpacity": 0.55,
              "panel.keepsOpen": false,
              "support.shareMessage": "Try it — 격자",
              "uiLanguageOverride": "ko"
            }
            """;
        Assert.Equal(expected, ExportEverything().ReplaceLineEndings("\n"));
    }

    [Fact]
    public void ImportReplacesThePortableSettingsAndLeavesTheRest()
    {
        File.SetInt("grid.rows", 3);
        File.SetString("preferenceTab", "grid");
        var outcome = ImportEverything("""
            { "WaffleSettingsFormat": 1, "grid.columns": 4, "panel.keepsOpen": false, "unknown.key": 1, "grid.lastRows": "x",
              "panel.showsPreview": 1, "margins.gapsEnabled": 2, "margins.left": true }
            """);
        Assert.Equal(ImportOutcome.Imported, outcome);
        Assert.Equal(4, File.GetInt("grid.columns"));
        Assert.False(File.GetBool("panel.keepsOpen"));
        // Left out of the file: back to the default.
        Assert.Null(File.GetInt("grid.rows"));
        // Not portable, or not of its kind: left alone, skipped.
        Assert.Equal("grid", File.GetString("preferenceTab"));
        Assert.Null(File.GetString("unknown.key"));
        Assert.Null(File.GetInt("grid.lastRows"));
        // A switch written as 1 is taken as reading takes it — as the macOS edition does; a 2, or a switch in a number's place, isn't.
        Assert.True(File.GetBool("panel.showsPreview"));
        Assert.Null(File.GetBool("margins.gapsEnabled"));
        Assert.Null(File.GetInt("margins.left"));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("""{ "grid.columns": 4 }""")]
    public void AFileThatIsntThisAppsChangesNothing(string text)
    {
        File.SetInt("grid.columns", 9);
        Assert.Equal(ImportOutcome.NotASettingsFile, ImportEverything(text));
        Assert.Equal(9, File.GetInt("grid.columns"));
    }

    [Fact]
    public void AFileFromANewerVersionChangesNothing()
    {
        File.SetInt("grid.columns", 9);
        Assert.Equal(ImportOutcome.NewerFormat, ImportEverything("""{ "WaffleSettingsFormat": 99, "grid.columns": 2 }"""));
        Assert.Equal(9, File.GetInt("grid.columns"));
    }

    [Fact]
    public void WhatGoesOutComesBack()
    {
        File.SetInt("margins.top", 40);
        File.SetString("layoutShortcuts", "[]");
        File.SetString("cornerPalette.top", "[]");
        File.SetBool("extra.flag", false);
        var exported = ExportEverything();
        Assert.True(Archive.ResetAll());
        Assert.Empty(File.Keys);
        Assert.Equal(ImportOutcome.Imported, ImportEverything(exported));
        Assert.Equal(40, File.GetInt("margins.top"));
        Assert.Equal("[]", File.GetString("layoutShortcuts"));
        Assert.Equal("[]", File.GetString("cornerPalette.top"));
        Assert.False(File.GetBool("extra.flag"));
    }

    /// <summary>설정은 모두 오간다 — 켜고 끄는 것은 참 · 거짓으로, 나머지는 수로. 새 설정이 표에서 빠지면 여기서 알 수 있다.</summary>
    [Fact]
    public void EverySettingTravelsAsItsKind()
    {
        var store = new JsonSettingsRepository(File);
        bool Travels(Action write)
        {
            Archive.ResetAll();
            write();
            return JsonNode.Parse(ExportEverything())!.AsObject().Count == 2;
        }
        foreach (var setting in Enum.GetValues<Setting>())
        {
            var asSwitch = Travels(() => store.SetBool(setting, true));
            // Not 1 or 0: those are a switch's too, written by hand.
            var asNumber = Travels(() => store.SetInt(setting, 2));
            Assert.True(asSwitch != asNumber, $"{setting}");
        }
    }

    /// <summary>오가는 것은 부르는 쪽이 정한 부분만 — 지울 부분 · 쓸 부분이 따로다. 그 밖은 그대로 둔다.</summary>
    [Fact]
    public void OnlyThePartsAskedForComeAndGo()
    {
        File.SetInt("grid.columns", 8);
        File.SetString("uiLanguageOverride", "ko");
        File.SetString("layoutShortcuts", "[]");
        var exported = JsonNode.Parse(Archive.Export([SettingsPart.Settings]))!.AsObject();
        Assert.Equal(["WaffleSettingsFormat", "grid.columns"], exported.Select(pair => pair.Key));

        var outcome = Archive.Import(
            """{ "WaffleSettingsFormat": 1, "grid.rows": 3, "uiLanguageOverride": "ja", "hotkeys.showGridPanel": "Ctrl+G" }""",
            taking: [SettingsPart.Settings, SettingsPart.ShortcutKeys], clearing: [SettingsPart.Layouts]);
        Assert.Equal(ImportOutcome.Imported, outcome);
        Assert.Equal(8, File.GetInt("grid.columns"));          // not cleared: kept
        Assert.Equal(3, File.GetInt("grid.rows"));             // taken
        Assert.Equal("Ctrl+G", File.GetString("hotkeys.showGridPanel"));
        Assert.Equal("ko", File.GetString("uiLanguageOverride"));   // not taken: as it was
        Assert.Null(File.GetString("layoutShortcuts"));        // cleared, and the file had none
    }

    /// <summary>설정 파일을 쓰지 못하는 가져오기 · 초기화는 아무것도 바꾸지 않는다 — 반쯤 지워진 채로 남지 않는다.</summary>
    [Fact]
    public void AnImportOrAResetThatCantBeWrittenChangesNothing()
    {
        File.SetInt("grid.columns", 8);
        File.SetString("layoutShortcuts", "[]");
        using (HoldTheFile())
        {
            Assert.Equal(ImportOutcome.CouldNotSave, ImportEverything("""{ "WaffleSettingsFormat": 1, "grid.rows": 3 }"""));
            Assert.False(Archive.ResetAll());
            Assert.Equal(8, File.GetInt("grid.columns"));
            Assert.Equal("[]", File.GetString("layoutShortcuts"));
            Assert.Null(File.GetInt("grid.rows"));
        }
        var reopened = Reopened();
        Assert.Equal(8, reopened.GetInt("grid.columns"));
        Assert.Null(reopened.GetInt("grid.rows"));
    }
}

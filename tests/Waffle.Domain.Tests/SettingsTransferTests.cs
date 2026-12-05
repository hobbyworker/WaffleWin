using Waffle.Domain.UseCases;

namespace Waffle.Domain.Tests;

/// <summary>설정 내보내기 · 가져오기 · 초기화 — 가져오기와 초기화는 다시 실행해야 모두가 바뀐 것을 본다.</summary>
public class SettingsTransferTests
{
    private readonly FakeArchive archive = new() { Exported = """{ "WaffleSettingsFormat": 1 }""" };
    private readonly FakeFiles files = new();
    private readonly FakeAppSystem system = new();
    private readonly FakeSettings store = new();
    private readonly FakeLayouts kept = new();
    private readonly LayoutShortcuts layouts;

    public SettingsTransferTests() =>
        layouts = new LayoutShortcuts(kept, new FakeShortcutKeys(store), new FakeHotkeys(), new GridSettings(store), Guid.NewGuid);

    private SettingsTransfer Transfer => new(archive, files, system, layouts);

    [Fact]
    public async Task ExportWritesTheArchiveToTheFile()
    {
        Assert.Null(await Transfer.ExportAsync("settings.json"));
        Assert.Equal(archive.Exported, files.Files["settings.json"]);
        Assert.Equal(0, system.Relaunches);
    }

    [Fact]
    public async Task AFileThatCantBeWrittenSaysWhy()
    {
        files.WriteFails = FileWriteFailure.NoPermission;
        Assert.Equal(FileWriteFailure.NoPermission, await Transfer.ExportAsync("settings.json"));
        Assert.NotEqual(FileWriteFailure.OutOfSpace, await Transfer.ExportAsync("settings.json"));
        Assert.Empty(files.Files);
    }

    /// <summary>쓰지 못한 까닭은 그대로 건너간다 — 권한 · 공간 · 그 밖.</summary>
    [Fact]
    public async Task AWriteFailureKeepsItsReason()
    {
        foreach (var reason in Enum.GetValues<FileWriteFailure>())
        {
            files.WriteFails = reason;
            Assert.Equal(reason, await Transfer.ExportAsync("settings.json"));
        }
    }

    [Fact]
    public async Task AnImportRelaunches()
    {
        files.Files["settings.json"] = "{}";
        Assert.Equal(ImportOutcome.Imported, (await Transfer.ImportAsync("settings.json")).Outcome);
        Assert.Equal("{}", archive.Imported);
        Assert.Equal(1, system.Relaunches);
    }

    [Fact]
    public async Task AFileThatIsntThisAppsChangesNothingAndDoesntRelaunch()
    {
        files.Files["other.json"] = "[]";
        archive.Outcome = ImportOutcome.NotASettingsFile;
        Assert.Equal(ImportOutcome.NotASettingsFile, (await Transfer.ImportAsync("other.json")).Outcome);
        Assert.Equal(0, system.Relaunches);
    }

    /// <summary>새 판이 쓴 파일은 받지 않는다 — 다시 실행하지도 않는다.</summary>
    [Fact]
    public async Task ANewerFileIsRefused()
    {
        files.Files["newer.json"] = "{}";
        archive.Outcome = ImportOutcome.NewerFormat;
        Assert.Equal(ImportOutcome.NewerFormat, (await Transfer.ImportAsync("newer.json")).Outcome);
        Assert.Equal(0, system.Relaunches);
    }

    /// <summary>
    /// 읽지 못하는 파일(권한 · 다른 프로그램이 쥔 것)은 아무것도 바꾸지 않고, 설정 파일이 아닌 것과 따로 그렇다고 말한다 — 다시 실행하지도
    /// 않는다.
    /// </summary>
    [Fact]
    public async Task AFileThatCantBeReadChangesNothingAndSaysSo()
    {
        Assert.Equal(ImportOutcome.CouldNotRead, (await Transfer.ImportAsync("missing.json")).Outcome);
        Assert.Null(archive.Imported);
        Assert.Equal(0, system.Relaunches);
    }

    [Fact]
    public void AResetClearsEverythingAndRelaunches()
    {
        Assert.Equal((true, (RelaunchFailure?)null), Transfer.ResetAll());
        Assert.Equal(1, archive.Resets);
        Assert.Equal(1, system.Relaunches);
    }

    /// <summary>설정 파일에는 사용자가 둔 것이 모두 실린다 — 부분마다.</summary>
    [Fact]
    public async Task AnExportCarriesEveryPart()
    {
        await Transfer.ExportAsync("settings.json");
        Assert.Equal(Enum.GetValues<SettingsPart>(), archive.ExportedParts);
    }

    /// <summary>가져오기는 통째로 바꾼다 — 파일이 싣는 부분마다 남은 값을 지우고 파일의 것을 쓴다. 파일에 없는 것은 기본값으로 돌아간다.</summary>
    [Fact]
    public async Task AnImportReplacesEveryPartTheFileCarries()
    {
        files.Files["settings.json"] = "{}";
        await Transfer.ImportAsync("settings.json");
        Assert.Equal(Enum.GetValues<SettingsPart>(), archive.TakenParts);
        Assert.Equal(Enum.GetValues<SettingsPart>(), archive.ClearedParts);
    }

    /// <summary>설정 파일을 쓰지 못한 가져오기는 아무것도 바꾸지 않았다 — 다시 실행하지 않고 그렇다고 말한다.</summary>
    [Fact]
    public async Task AnImportThatCouldntBeSavedDoesntRelaunch()
    {
        files.Files["settings.json"] = "{}";
        archive.Outcome = ImportOutcome.CouldNotSave;
        Assert.Equal(ImportOutcome.CouldNotSave, (await Transfer.ImportAsync("settings.json")).Outcome);
        Assert.Equal(0, system.Relaunches);
    }

    /// <summary>설정 파일을 쓰지 못한 초기화도 — 다시 실행하지 않는다.</summary>
    [Fact]
    public void AResetThatCouldntBeSavedDoesntRelaunch()
    {
        archive.ResetWorks = false;
        Assert.Equal((false, (RelaunchFailure?)null), Transfer.ResetAll());
        Assert.Equal(0, system.Relaunches);
    }

    /// <summary>
    /// 새 사본이 뜨지 못한 가져오기는 까닭을 말하고, 이 사본이 배치 목록을 다시 읽는다 — 시작할 때 읽은 옛 목록이 가져온 목록을 덮어쓰지
    /// 않게.
    /// </summary>
    [Fact]
    public async Task AnImportTheRelaunchDidntFollowReadsTheLayoutsAgain()
    {
        files.Files["settings.json"] = "{}";
        system.Fails = new RelaunchFailure("Win32", 5);
        var imported = new LayoutShortcut(Guid.NewGuid(), "가져온 배치", new GridSize(6, 6), new GridArea(0, 0, 3, 6), true, true);
        kept.Saved = [imported];   // 가져오기가 쓴 목록
        Assert.Equal((ImportOutcome.Imported, new RelaunchFailure("Win32", 5)), await Transfer.ImportAsync("settings.json"));
        Assert.Equal([imported], layouts.All);
    }

    /// <summary>새 사본이 뜨지 못한 초기화도 — 이 사본이 빈 목록을 다시 읽는다.</summary>
    [Fact]
    public void AResetTheRelaunchDidntFollowReadsTheLayoutsAgain()
    {
        kept.Saved = [new LayoutShortcut(Guid.NewGuid(), "왼쪽", new GridSize(6, 6), new GridArea(0, 0, 3, 6), true, true)];
        var before = new LayoutShortcuts(kept, new FakeShortcutKeys(store), new FakeHotkeys(), new GridSettings(store), Guid.NewGuid);
        Assert.Single(before.All);
        system.Fails = new RelaunchFailure("IO", 32);
        kept.Saved = [];           // 초기화가 비운 목록
        Assert.Equal((true, new RelaunchFailure("IO", 32)), new SettingsTransfer(archive, files, system, before).ResetAll());
        Assert.Empty(before.All);
    }

    /// <summary>새 사본이 뜨면 이 사본은 물러나므로 목록을 다시 읽을 일이 없다.</summary>
    [Fact]
    public async Task ARelaunchThatStartedLeavesTheListAsItWas()
    {
        files.Files["settings.json"] = "{}";
        kept.Saved = [new LayoutShortcut(Guid.NewGuid(), "가져온 배치", new GridSize(6, 6), new GridArea(0, 0, 3, 6), true, true)];
        Assert.Equal((ImportOutcome.Imported, (RelaunchFailure?)null), await Transfer.ImportAsync("settings.json"));
        Assert.Empty(layouts.All);
    }
}

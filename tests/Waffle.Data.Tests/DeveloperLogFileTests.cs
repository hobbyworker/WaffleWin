using System.Text;
using System.Text.Json.Nodes;

namespace Waffle.Data.Tests;

/// <summary>개발자 로그의 파일 — JSON 줄, 초까지의 UTC 시각, 읽지 못하는 줄은 건너뛴다 — 과 사용자가 저장하는 사본. 맥판과 같은 꼴이다.</summary>
public sealed class DeveloperLogFileTests : IDisposable
{
    private static readonly TimeZoneInfo Seoul = TimeZoneInfo.CreateCustomTimeZone("Seoul", TimeSpan.FromHours(9), "Seoul", "Seoul");

    private static readonly DeveloperLogCopyHeading Heading = new("Waffle", "1.2.3", "com.example.Waffle", new Version(10, 0, 26100, 0));

    private readonly string folder = Path.Combine(Path.GetTempPath(), "waffle-data-tests", Guid.NewGuid().ToString("N"));

    public DeveloperLogFileTests() => Directory.CreateDirectory(folder);

    private string LogPath => Path.Combine(folder, "developer-log.jsonl");

    private DeveloperLogFile Log() => new(LogPath, Seoul, Heading);

    private static DeveloperLogEntry[] Entries(params string[] messages) =>
        [.. messages.Select(message => new DeveloperLogEntry(DateTimeOffset.MinValue, message))];

    public void Dispose() => Directory.Delete(folder, recursive: true);

    /// <summary>저장한 사본은 UTF-8 글 — 첫 줄, 그다음 한 줄에 하나씩: 사용자의 시간대의 시각, 빈칸 둘, 글. 줄마다 줄바꿈으로 끝난다.</summary>
    [Fact]
    public void ACopyIsTheHeadingThenALinePerEntryAsUTF8()
    {
        var copy = Path.Combine(folder, "Waffle-log.txt");
        Assert.Null(Log().SaveCopy(
            [new(DateTimeOffset.FromUnixTimeSeconds(1_764_032_400), "격자 6×6"),
             new(DateTimeOffset.FromUnixTimeSeconds(1_764_032_409), "  spaced  ")], copy));
        Assert.Equal(
            Encoding.UTF8.GetBytes("Waffle 1.2.3 · com.example.Waffle · Windows 10.0.26100\n"
                                   + "2025-11-25 10:00:00  격자 6×6\n2025-11-25 10:00:09    spaced  \n"),
            File.ReadAllBytes(copy));
        Assert.Equal("txt", Log().CopyFileExtension);
    }

    /// <summary>첫 줄은 빌드와 그것이 도는 Windows 를 댄다. 빌드가 대지 않는 것은 뺀다.</summary>
    [Fact]
    public void TheHeadingNamesTheBuildAndTheSystem()
    {
        Assert.Equal("Waffle 1.0.0 · me.example.Waffle.direct · Windows 10.0.26200",
                     new DeveloperLogCopyHeading("Waffle", "1.0.0", "me.example.Waffle.direct", new Version(10, 0, 26200, 0)).Line);
        Assert.Equal("Waffle · Windows 10.0.22631", new DeveloperLogCopyHeading("Waffle", "", "", new Version(10, 0, 22631)).Line);
    }

    [Fact]
    public void ACopyThatCantBeWrittenIsAFailure() =>
        Assert.NotNull(Log().SaveCopy(Entries("x"), Path.Combine(folder, "missing", "folder", "log.txt")));

    [Fact]
    public void AppendsLoadsAndClears()
    {
        var log = Log();
        var time = DateTimeOffset.FromUnixTimeSeconds(1_700_000_000);
        log.Append([new(time, "one")], 100);
        log.Append([new(time, "two")], 100);
        Assert.Equal(["one", "two"], log.Load().Select(entry => entry.Message));
        Assert.Equal(time, log.Load()[0].Timestamp);

        var text = File.ReadAllText(LogPath);
        Assert.StartsWith("{", text);
        Assert.Contains("2023-11-14T22:13:20Z", text);

        log.Clear();
        Assert.Empty(log.Load());
        Assert.False(File.Exists(LogPath));
    }

    /// <summary>한도를 넘으면 최근 줄만 — 남은 것이 오래된 것부터 빠지고, 한도보다 긴 묶음은 제 최근 줄만 남긴다.</summary>
    [Fact]
    public void OnlyTheLatestLinesAreKept()
    {
        var log = Log();
        log.Append(Entries("1", "2"), 3);
        log.Append(Entries("3"), 3);
        Assert.Equal(["1", "2", "3"], log.Load().Select(entry => entry.Message));

        log.Append(Entries("4", "5"), 3);
        Assert.Equal(["3", "4", "5"], log.Load().Select(entry => entry.Message));

        log.Append(Entries("6", "7", "8", "9"), 3);
        Assert.Equal(["7", "8", "9"], log.Load().Select(entry => entry.Message));
        var text = File.ReadAllText(LogPath);
        Assert.Equal(3, text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.EndsWith("\n", text);
    }

    /// <summary>한 줄은 맥판이 쓰는 것과 같은 JSON 이다 — 같은 열쇠, 같은 값, 글자는 그대로.</summary>
    [Fact]
    public void EachLineIsTheJsonTheMacEditionWrites()
    {
        Log().Append([new(DateTimeOffset.FromUnixTimeSeconds(1_764_000_000), "first \"quoted\" / line"),
                      new(DateTimeOffset.FromUnixTimeSeconds(1_764_000_001), "시작: 1.0.0")], 100);
        var lines = File.ReadAllLines(LogPath);
        Assert.Equal(2, lines.Length);
        var written = JsonNode.Parse(lines[0])!.AsObject();
        Assert.Equal("2025-11-24T16:00:00Z", written["timestamp"]!.GetValue<string>());
        Assert.Equal("first \"quoted\" / line", written["message"]!.GetValue<string>());
        Assert.Contains("\"시작: 1.0.0\"", lines[1]);
    }

    /// <summary>있지만 읽지 못하는 파일 위에는 쓰지 않는다 — 한도를 넘는 묶음도, 끝에 붙일 묶음도 버리고 파일은 그대로다(맥판과 같다).</summary>
    [Fact]
    public void AFileThatCantBeReadIsntWrittenOver()
    {
        var log = Log();
        log.Append(Entries("1", "2", "3"), 3);
        var before = File.ReadAllBytes(LogPath);
        using (new FileStream(LogPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            Assert.Empty(log.Load());
            log.Append(Entries("4", "5", "6", "7"), 3);
            log.Append(Entries("8"), 10);
        }
        Assert.Equal(before, File.ReadAllBytes(LogPath));
    }

    [Fact]
    public void AMalformedLineIsSkipped()
    {
        File.WriteAllText(LogPath, """
            {"timestamp":"2023-11-14T22:13:20Z","message":"kept"}
            {"timestamp":"2023-11-14T22:13
            {"timestamp":"2023-11-14T22:13:21Z","message":"also kept"}
            """);
        Assert.Equal(["kept", "also kept"], Log().Load().Select(entry => entry.Message));
    }
}

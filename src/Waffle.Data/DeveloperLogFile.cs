using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Unicode;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// <see cref="IDeveloperLogStore"/> as a JSON-Lines file beside the settings file — <c>%LOCALAPPDATA%\&lt;app&gt;\developer-log.jsonl</c>,
/// written as the macOS edition writes its own: one object a line, <c>{"timestamp":"2023-11-14T22:13:20Z","message":"…"}</c>.
/// A saved copy is plain UTF-8 text: the heading, then a line per entry — its time in the user's time zone, two spaces,
/// the message.
/// </summary>
/// <param name="path">The log file.</param>
/// <param name="timeZone">The user's, which a saved copy tells each line's time in.</param>
/// <param name="heading">The build and the system, which a saved copy names first.</param>
public sealed class DeveloperLogFile(string path, TimeZoneInfo timeZone, DeveloperLogCopyHeading heading) : IDeveloperLogStore
{
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

    /// <summary>Letters of any language as they are — the file reads like the macOS edition's.</summary>
    private readonly JsonSerializerOptions json = new() { Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) };

    /// <summary>A saved copy is plain text.</summary>
    public string CopyFileExtension => "txt";

    /// <summary>
    /// Missing file (first run): nothing. A malformed line — a partial write left by a crash — is skipped: losing one
    /// line beats losing the history. A file that can't be read (another program holds it, no permission) shows as
    /// nothing too, and nothing is lost: <see cref="Append"/> reads the file again before it writes and writes nothing
    /// when it can't, so the lines on disk stay as they are.
    /// </summary>
    public IReadOnlyList<DeveloperLogEntry> Load()
    {
        string[] lines;
        try
        {
            lines = File.ReadAllLines(path, Utf8);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return [];
        }
        var entries = new List<DeveloperLogEntry>();
        foreach (var line in lines)
        {
            if (Read(line) is { } entry)
            {
                entries.Add(entry);
            }
        }
        return entries;
    }

    /// <summary>
    /// One write for the whole batch. Past <paramref name="limit"/> lines the file is written again with the latest
    /// <paramref name="limit"/> only; below it the batch goes at the end. A write that fails drops the lines — the window
    /// still has them.
    /// </summary>
    public void Append(IReadOnlyList<DeveloperLogEntry> entries, int limit)
    {
        if (entries.Count == 0)
        {
            return;
        }
        var lines = entries.Select(Written).ToList();
        try
        {
            if (Path.GetDirectoryName(path) is { Length: > 0 } folder)
            {
                Directory.CreateDirectory(folder);
            }
            var kept = File.Exists(path) ? File.ReadAllLines(path, Utf8).Where(line => line.Length > 0).ToList() : [];
            if (kept.Count + lines.Count <= limit)
            {
                File.AppendAllText(path, string.Concat(lines.Select(line => line + "\n")), Utf8);
            }
            else
            {
                var latest = kept.Skip(Math.Max(0, kept.Count + lines.Count - limit)).Concat(lines).TakeLast(limit);
                var temporary = path + ".tmp";
                File.WriteAllText(temporary, string.Concat(latest.Select(line => line + "\n")), Utf8);
                File.Move(temporary, path, overwrite: true);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Disk full, no permission — the lines are dropped rather than the app stopping.
        }
    }

    public void Clear()
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Held by another program: it goes the next time.
        }
    }

    public FileWriteFailure? SaveCopy(IReadOnlyList<DeveloperLogEntry> entries, string path)
    {
        var text = new StringBuilder(heading.Line).Append('\n');
        foreach (var entry in entries)
        {
            var local = TimeZoneInfo.ConvertTime(entry.Timestamp, timeZone);
            _ = text.Append(local.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture))
                .Append("  ").Append(entry.Message).Append('\n');
        }
        try
        {
            File.WriteAllText(path, text.ToString(), Utf8);
            return null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return UserFiles.Failure(exception);
        }
    }

    /// <summary>The line as the file keeps it — the time to the second in UTC, as the macOS edition writes it.</summary>
    private string Written(DeveloperLogEntry entry) =>
        new JsonObject
        {
            ["timestamp"] = entry.Timestamp.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
            ["message"] = entry.Message,
        }.ToJsonString(json);

    private static DeveloperLogEntry? Read(string line)
    {
        try
        {
            if (JsonNode.Parse(line) is JsonObject record
                && record["timestamp"]?.GetValue<string>() is { } time
                && record["message"]?.GetValue<string>() is { } message
                && DateTimeOffset.TryParse(time, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var timestamp))
            {
                return new DeveloperLogEntry(timestamp, message);
            }
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException)
        {
            // Not a whole line: skipped.
        }
        return null;
    }
}

/// <summary>
/// What a saved copy's first line names: the build that kept the log and the system it ran on, so a copy sent with a
/// report says which edition and version it came from.
/// </summary>
/// <param name="App">The app's own name, the same in every language.</param>
/// <param name="Version">Its version; empty when the build names none.</param>
/// <param name="Edition">Which edition of the app this is, as its build names it; empty in a build that names none.</param>
/// <param name="System">The Windows it runs on.</param>
public sealed record DeveloperLogCopyHeading(string App, string Version, string Edition, Version System)
{
    /// <summary><c>Waffle 1.0.0 · &lt;edition&gt; · Windows 10.0.26100</c> — a part the build doesn't name is left out.</summary>
    public string Line =>
        string.Join(" · ", new[]
        {
            string.Join(" ", new[] { App, Version }.Where(part => part.Length > 0)),
            Edition,
            $"Windows {System.Major}.{System.Minor}.{System.Build}",
        }.Where(part => part.Length > 0));
}

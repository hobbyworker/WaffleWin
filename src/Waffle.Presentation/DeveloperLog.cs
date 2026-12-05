using System.Diagnostics;
using System.Globalization;
using Waffle.Domain;
using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>How the app started this time.</summary>
public enum LaunchKind
{
    Normal,

    /// <summary>Started by Windows at sign-in.</summary>
    AtLogin,

    /// <summary>A new copy a relaunch started — after the language changed, or an import.</summary>
    Relaunched,
}

/// <summary>How a launch is told: a relaunch's new copy, whoever started it; else at sign-in or by hand.</summary>
public static class LaunchKinds
{
    /// <param name="relaunched">A relaunch started this copy.</param>
    /// <param name="atSignIn">Windows started it at sign-in.</param>
    public static LaunchKind Of(bool relaunched, bool atSignIn) =>
        relaunched ? LaunchKind.Relaunched : atSignIn ? LaunchKind.AtLogin : LaunchKind.Normal;
}

/// <summary>Where a placement came from.</summary>
public enum PlacementSource
{
    GridPanel,
    LayoutShortcut,
    Corner,
}

/// <summary>
/// Why the app starts a new copy of itself. A reset relaunches too, but turns developer mode off: nothing after it is
/// kept.
/// </summary>
public enum RelaunchReason
{
    Language,
    ImportedSettings,
}

/// <summary>A kept list that couldn't be read whole, put aside before it was written over.</summary>
public abstract record KeptList
{
    private KeptList()
    {
    }

    public sealed record Layouts : KeptList;

    public sealed record CornerPlaces(PaletteSpot Spot) : KeptList;
}

/// <summary>
/// A placement's numbers, written the same in every language — device-independent pixels, a rectangle as
/// <c>x,y width×height</c>, a grid as <c>columns×rows</c>, its area as <c>column,row columns×rows</c> counted from 0. Null
/// where there was nothing to tell.
/// </summary>
/// <param name="App">The window's app, as its file names it.</param>
/// <param name="Screen">The work area of the screen the area stands on.</param>
/// <param name="From">Where the window was; <paramref name="To"/> where it was sent, <paramref name="Took"/> where it went.</param>
public sealed record PlacementFacts(
    string? App, string Grid, string Area, string? Screen, string? From, string? To, string? Took)
{
    internal static PlacementFacts Of(PlacementReport report) => new(
        report.AppName,
        $"{report.Grid.Columns}×{report.Grid.Rows}",
        $"{report.Area.Column},{report.Area.Row} {report.Area.ColumnSpan}×{report.Area.RowSpan}",
        report.WorkArea is { } screen ? Written(screen) : null,
        report.From is { } from ? Written(from) : null,
        report.To is { } to ? Written(to) : null,
        report.Outcome is PlacementOutcome.Placed placed ? Written(placed.Frame) : null);

    /// <summary><c>x,y width×height</c>.</summary>
    internal static string Written(Rect rect) =>
        $"{Written(rect.X)},{Written(rect.Y)} {Written(rect.Width)}×{Written(rect.Height)}";

    /// <summary>A whole number as it is, a fraction to one place — the same digits whatever the language.</summary>
    internal static string Written(double value) =>
        Math.Round(value) == value
            ? ((long)value).ToString(CultureInfo.InvariantCulture)
            : value.ToString("0.0", CultureInfo.InvariantCulture);
}

/// <summary>
/// A line of the developer log, as values. Whoever has something to say hands one over; the windows word it. The log
/// tells what the app did and what didn't go through — it names the app whose window was moved, never a window's title,
/// a layout's name, a file's path or a key typed.
/// </summary>
public abstract record DeveloperLogLine
{
    private DeveloperLogLine()
    {
    }

    /// <summary>The app started — how, and its version.</summary>
    public sealed record Started(LaunchKind Kind, string Version) : DeveloperLogLine;

    public sealed record Placed(PlacementSource Source, PlacementFacts Facts) : DeveloperLogLine;

    public sealed record NoWindow(PlacementSource Source) : DeveloperLogLine;

    /// <summary>The window wouldn't go where it was sent.</summary>
    public sealed record NotPlaced(PlacementSource Source, PlacementFacts Facts) : DeveloperLogLine;

    public sealed record CornerOpened(PaletteSpot Spot) : DeveloperLogLine;

    /// <summary>Closed without a place chosen.</summary>
    public sealed record CornerClosed(PaletteSpot Spot) : DeveloperLogLine;

    public sealed record KeptAside(KeptList List) : DeveloperLogLine;

    /// <summary>Export Settings… — null: it went through; else why the file couldn't be written.</summary>
    public sealed record SettingsExported(SaveFailure? Failure) : DeveloperLogLine;

    public sealed record SettingsImported(SettingsImport Outcome) : DeveloperLogLine;

    public sealed record SettingsReset : DeveloperLogLine;

    public sealed record Relaunching(RelaunchReason Reason) : DeveloperLogLine;

    /// <summary>The new copy couldn't be started — the error as Windows names it. This copy keeps running.</summary>
    public sealed record RelaunchFailed(string Domain, int Code) : DeveloperLogLine;

    /// <summary>
    /// Windows refused a hotkey — another app holds it: its keys, and a layout's grid and area (null: the grid panel's).
    /// </summary>
    public sealed record HotkeyRefused(ShortcutKeys Keys, string? Grid, string? Area) : DeveloperLogLine;

    /// <summary>What became of reading the settings file at launch, when it wasn't a plain read.</summary>
    public sealed record SettingsFileMovedAside(string Name) : DeveloperLogLine;

    public sealed record SettingsFileNotMovedAside : DeveloperLogLine;

    public sealed record SettingsFileNotOpened : DeveloperLogLine;

    /// <summary>A write of the settings file failed; the values stay for this run.</summary>
    public sealed record SettingsFileNotWritten : DeveloperLogLine;

    /// <summary>A placement as the Domain reported it.</summary>
    internal static DeveloperLogLine Placement(PlacementSource source, PlacementReport report) => report.Outcome switch
    {
        PlacementOutcome.Placed => new Placed(source, PlacementFacts.Of(report)),
        PlacementOutcome.NoWindow => new NoWindow(source),
        _ => new NotPlaced(source, PlacementFacts.Of(report)),
    };

    /// <summary>A refused hotkey as the Domain told of it — a layout by its grid and area, never its name.</summary>
    internal static DeveloperLogLine Refused(Hotkey keys, LayoutShortcut? layout) => layout is null
        ? new HotkeyRefused(new ShortcutKeys(keys), null, null)
        : new HotkeyRefused(new ShortcutKeys(keys), $"{layout.Grid.Columns}×{layout.Grid.Rows}",
                            $"{layout.Area.Column},{layout.Area.Row} {layout.Area.ColumnSpan}×{layout.Area.RowSpan}");
}

/// <summary>
/// Where a model writes its developer-log lines. Set by the composition root; null writes nothing. The lines are made
/// only while developer mode is on.
/// </summary>
public delegate void DeveloperLogWriter(Func<IReadOnlyList<DeveloperLogLine>> lines);

/// <summary>One line the log window shows. Its id identifies the row while the app runs — every load gives fresh ones.</summary>
public sealed record DeveloperLogRow(Guid Id, DateTimeOffset Timestamp, string Message);

/// <summary>
/// The developer log: the lines the app writes while developer mode is on, kept between launches through the Domain's
/// <see cref="DeveloperLogBook"/> — the latest <see cref="Capacity"/> of them. The log window reads <see cref="Rows"/>;
/// whoever has something to say appends lines.
/// </summary>
public sealed class DeveloperLog : ViewModel
{
    private readonly DeveloperLogBook book;
    private readonly Func<DateTimeOffset> now;
    private readonly TimeZoneInfo timeZone;
    private readonly Func<Guid> newId;
    private readonly CultureInfo culture;
    private readonly Func<DeveloperLogLine, string> words;
    private readonly List<DeveloperLogRow> rows;
    private bool isRecording;

    /// <param name="timeZone">The user's, which a saved copy's suggested name tells the time in.</param>
    /// <param name="newId">Each row's identity — handed in, like the clock.</param>
    /// <param name="culture">The user's language, which the search matches text by.</param>
    /// <param name="words">How a line reads — the windows' wording.</param>
    public DeveloperLog(DeveloperLogBook book, Func<DateTimeOffset> now, TimeZoneInfo timeZone, Func<Guid> newId,
                        CultureInfo culture, Func<DeveloperLogLine, string> words)
    {
        this.book = book;
        this.now = now;
        this.timeZone = timeZone;
        this.newId = newId;
        this.culture = culture;
        this.words = words;
        isRecording = book.IsRecording;
        rows = [.. book.Load().Select(entry => new DeveloperLogRow(newId(), entry.Timestamp, entry.Message))];
        book.SettingsNotWritten += () => Append(() => [new DeveloperLogLine.SettingsFileNotWritten()]);
    }

    /// <summary>
    /// The launch's lines: how the app started and its version, then what became of reading the settings, when it wasn't a
    /// plain read.
    /// </summary>
    public void Started(LaunchKind kind, string version) => Append(() => book.SettingsRead switch
    {
        SettingsFileRead.Read => [new DeveloperLogLine.Started(kind, version)],
        SettingsFileRead.MovedAside =>
            [new DeveloperLogLine.Started(kind, version), new DeveloperLogLine.SettingsFileMovedAside(book.SettingsMovedAsideAs ?? "")],
        SettingsFileRead.NotMovedAside => [new DeveloperLogLine.Started(kind, version), new DeveloperLogLine.SettingsFileNotMovedAside()],
        SettingsFileRead.NotOpened => [new DeveloperLogLine.Started(kind, version), new DeveloperLogLine.SettingsFileNotOpened()],
        _ => throw new UnreachableException(),
    });

    /// <summary>A line was added, or the lines were cleared — whatever shows them reads <see cref="Rows"/> again.</summary>
    public event Action? RowsChanged;

    public IReadOnlyList<DeveloperLogRow> Rows => rows;

    /// <summary>The most lines kept.</summary>
    public int Capacity => book.Capacity;

    /// <summary>Developer mode: lines are kept while it is on. Turning it off deletes them.</summary>
    public bool IsRecording
    {
        get => isRecording;
        set
        {
            if (!Set(ref isRecording, value))
            {
                return;
            }
            book.SetRecording(value);
            if (!value && rows.Count > 0)
            {
                rows.Clear();
                RowsChanged?.Invoke();
            }
        }
    }

    /// <summary>The filename extension a saved copy takes, without its dot.</summary>
    public string CopyFileExtension => book.CopyFileExtension;

    /// <summary>
    /// A row as the log window shows it: its time as <c>HH:mm:ss</c> in the user's time zone — the same digits whatever the
    /// language — two spaces, the message.
    /// </summary>
    public string Shown(DeveloperLogRow row) =>
        $"{TimeZoneInfo.ConvertTime(row.Timestamp, timeZone).ToString("HH:mm:ss", CultureInfo.InvariantCulture)}  {row.Message}";

    /// <summary>Many lines at once — one change and one write, not one per line.</summary>
    public void Append(IReadOnlyList<string> messages)
    {
        if (!isRecording || messages.Count == 0)
        {
            return;
        }
        var timestamp = now();
        var entries = messages.Select(message => new DeveloperLogEntry(timestamp, message)).ToList();
        rows.AddRange(entries.Select(entry => new DeveloperLogRow(newId(), entry.Timestamp, entry.Message)));
        if (rows.Count > book.Capacity)
        {
            rows.RemoveRange(0, rows.Count - book.Capacity);
        }
        book.Append(entries);
        RowsChanged?.Invoke();
    }

    /// <summary>Lines made only while developer mode is on, worded the way the windows word them.</summary>
    public void Append(Func<IReadOnlyList<DeveloperLogLine>> lines)
    {
        if (!isRecording)
        {
            return;
        }
        Append([.. lines().Select(words)]);
    }

    /// <summary>
    /// The rows whose message holds <paramref name="query"/>, case aside and as the user's language compares text — every
    /// row for an empty query. The log window's search.
    /// </summary>
    public IReadOnlyList<DeveloperLogRow> RowsMatching(string query) =>
        query.Length == 0
            ? rows
            : [.. rows.Where(row => culture.CompareInfo.IndexOf(row.Message, query, CompareOptions.IgnoreCase) >= 0)];

    /// <summary>Empties the log, kept copy included.</summary>
    public void Clear()
    {
        rows.Clear();
        book.Clear();
        RowsChanged?.Invoke();
    }

    /// <summary>
    /// The name the save dialog suggests for a copy — <c>&lt;fileStem&gt;-log-&lt;yyyyMMdd-HHmmss&gt;</c>, the moment it is
    /// saved in the user's time zone, in the Gregorian calendar and Western digits whatever the language.
    /// </summary>
    public string SuggestedCopyName(string fileStem) =>
        $"{fileStem}-log-{TimeZoneInfo.ConvertTime(now(), timeZone).ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)}";

    /// <summary>
    /// Saves <paramref name="shown"/> — the rows the window shows — to a file the user chose. Null when it went through;
    /// else why it couldn't be written, for the window to say.
    /// </summary>
    public SaveFailure? Export(IReadOnlyList<DeveloperLogRow> shown, string path) =>
        book.SaveCopy([.. shown.Select(row => new DeveloperLogEntry(row.Timestamp, row.Message))], path) is { } failure
            ? failure.Shown()
            : null;
}

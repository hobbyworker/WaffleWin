namespace Waffle.Domain.Repositories;

// The app's settings as Windows keeps them, the corner palette's places, the settings file, the files the user picks,
// starting at sign-in and relaunching. Where and under what names any of it is kept is the data layer's business.

/// <summary>Every setting the app keeps that is one value — what Settings and the panel read and write.</summary>
public enum Setting
{
    // Settings ▸ Grid

    Columns,
    Rows,

    /// <summary>On: the panel opens with <see cref="Columns"/> × <see cref="Rows"/>; off: with the grid it had last.</summary>
    StartsWithDefaultGrid,

    /// <summary>The panel's own grid — the one it had last.</summary>
    LastColumns,

    LastRows,

    // Settings ▸ Margins. The screen's edges and the gaps between windows switch on and off apart.

    EdgeMarginsEnabled,
    MarginTop,
    MarginLeft,
    MarginBottom,
    MarginRight,
    GapsEnabled,
    GapHorizontal,
    GapVertical,

    // The panel — Settings ▸ Grid, and the panel's own folded controls.

    KeepsPanelOpen,
    ShowsResizePreview,

    /// <summary>Everything in the panel but the grid.</summary>
    BackgroundOpacity,

    GridOpacity,

    /// <summary>Whether the panel's columns and rows controls are unfolded.</summary>
    ShowsGridControls,

    // Settings ▸ Shortcuts

    CyclesScreens,

    /// <summary>The grid of the layout saved last — a new one starts on it.</summary>
    LastLayoutColumns,

    LastLayoutRows,

    // Settings ▸ Corner

    CornerPaletteEnabled,

    // Settings ▸ Developer

    /// <summary>The developer log keeps lines only while it is on.</summary>
    DeveloperMode,
}

/// <summary>The app's own settings — one value each, and a few kinds of their own.</summary>
public interface ISettingsRepository
{
    /// <summary>
    /// A setting may have changed — any of the app's, the places and the layouts among them, written here or anywhere
    /// else in the app. Whatever shows one reads it again.
    /// </summary>
    event Action? Changed;

    /// <summary>A write failed — a full disk, no permission, another program holding the store. The values stay for this run.</summary>
    event Action? WriteFailed;

    /// <summary>What became of reading the settings at launch.</summary>
    SettingsFileRead HowRead { get; }

    /// <summary>The name what couldn't be read was moved aside to — null unless it was.</summary>
    string? MovedAsideAs { get; }

    /// <summary>Null: not set, or not kept as that kind.</summary>
    bool? GetBool(Setting setting);

    int? GetInt(Setting setting);

    double? GetDouble(Setting setting);

    void SetBool(Setting setting, bool value);

    void SetInt(Setting setting, int value);

    void SetDouble(Setting setting, double value);

    /// <summary>Null: none chosen, or none the app can read.</summary>
    Appearance? GetAppearance();

    void SetAppearance(Appearance appearance);

    /// <summary>The language chosen in the app ("ko", "pt-BR"); null when none is — the system's.</summary>
    string? GetLanguage();

    /// <summary>A language code, or null to follow the system.</summary>
    void SetLanguage(string? language);
}

/// <summary>What each spot of the corner palette offers, in order.</summary>
public interface ICornerPaletteRepository
{
    /// <summary>
    /// Null: none kept. A place that can't be read is left out, and so is all of it when the list itself can't be —
    /// <see cref="KeptList{T}.HasUnreadable"/> says so.
    /// </summary>
    KeptList<CornerPaletteItem>? Items(ScreenSpot spot);

    void Save(IReadOnlyList<CornerPaletteItem> items, ScreenSpot spot);

    /// <summary>The spot goes back to having nothing kept.</summary>
    void Remove(ScreenSpot spot);

    /// <summary>
    /// Keeps what the spot keeps now, as it is, under a name of its own on this PC — so that a change doesn't replace what
    /// couldn't be read. Once for the same value.
    /// </summary>
    void KeepAside(ScreenSpot spot);
}

/// <summary>
/// A part of what the user set, as a settings file carries it to another computer. Which parts go is the caller's
/// (<see cref="UseCases.SettingsTransfer"/>); under what names and as what kind of value each is kept is the data layer's.
/// </summary>
public enum SettingsPart
{
    /// <summary>Every <see cref="Setting"/>.</summary>
    Settings,

    /// <summary>What each spot of the corner palette offers.</summary>
    CornerPlaces,

    Layouts,

    /// <summary>The key combinations recorded for the panel and for each layout.</summary>
    ShortcutKeys,

    Appearance,

    Language,

    /// <summary>What the panes and the feature from outside the repository keep and list as theirs to carry.</summary>
    Outside,
}

/// <summary>Every setting at once — the settings file, and a reset.</summary>
public interface ISettingsArchive
{
    /// <summary>
    /// The kept values of <paramref name="parts"/>, as the text of a file of the app's own. Written even when nothing has
    /// been changed, so the export never silently does nothing.
    /// </summary>
    string Export(IReadOnlyCollection<SettingsPart> parts);

    /// <summary>
    /// The kept values of <paramref name="clearing"/> removed, then the file's values of <paramref name="taking"/> written —
    /// at once: all of it, or none (<see cref="ImportOutcome.CouldNotSave"/>). A value of the wrong kind is skipped, and
    /// a part in neither is left alone. A file that isn't this app's changes nothing. Which parts, and whether what the
    /// file leaves out goes back to its default, is the caller's.
    /// </summary>
    ImportOutcome Import(string text, IReadOnlyCollection<SettingsPart> taking, IReadOnlyCollection<SettingsPart> clearing);

    /// <summary>
    /// Every setting gone, whatever it is — what the app had when it first ran. False when that couldn't be kept: then
    /// nothing changed.
    /// </summary>
    bool ResetAll();

    /// <summary>The extension of the file <see cref="Export"/> writes ("json"), without its dot.</summary>
    string FileExtension { get; }
}

/// <summary>Files the user chose.</summary>
public interface IUserFiles
{
    /// <summary>Writes <paramref name="text"/> whole. Why it couldn't, else null.</summary>
    Task<FileWriteFailure?> WriteAsync(string path, string text);

    /// <summary>The file's text; null when it couldn't be read.</summary>
    Task<string?> ReadAsync(string path);
}

/// <summary>Whether Windows starts the app at sign-in — Windows' answer, not a stored setting.</summary>
public interface IStartupRegistration
{
    bool IsEnabled { get; }

    /// <summary>Asks for it; returns what it is afterwards — Windows, or the user in Task Manager, can say no.</summary>
    Task<bool> SetEnabledAsync(bool enabled);
}

/// <summary>The app as a running program.</summary>
public interface IAppSystem
{
    /// <summary>
    /// A new copy starts, and this one steps aside once it has — what the language, an import and a reset are read again
    /// by. Null once the new copy has started. When none can start, this one goes on as it was, and the result says why.
    /// </summary>
    RelaunchFailure? Relaunch();
}

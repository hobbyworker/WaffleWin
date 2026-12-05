using System.Diagnostics;
using Waffle.Presentation;

namespace Waffle.Views;

/// <summary>How the developer log's lines read — the same sentences as the macOS edition's, Windows' own where it differs.</summary>
public static class DeveloperLogWords
{
    /// <summary>What a part with nothing to tell reads as.</summary>
    private const string None = "—";

    /// <summary>How the developer log's lines read — for the composition root, which hands it to the log.</summary>
    public static Func<DeveloperLogLine, string> For(Strings words, string appName) => line => line.Text(words, appName);

    internal static string Text(this DeveloperLogLine line, Strings words, string appName) => line switch
    {
        DeveloperLogLine.Started { Kind: LaunchKind.Normal } started => words.T("Started: %@", started.Version),
        DeveloperLogLine.Started { Kind: LaunchKind.AtLogin } started => words.T("Started at login: %@", started.Version),
        DeveloperLogLine.Started started => words.T("Started again after a relaunch: %@", started.Version),
        DeveloperLogLine.Placed { Source: PlacementSource.GridPanel } placed =>
            words.T("Placed by the grid panel: %@", Placed(words, placed.Facts)),
        DeveloperLogLine.Placed { Source: PlacementSource.LayoutShortcut } placed =>
            words.T("Placed by a layout shortcut: %@", Placed(words, placed.Facts)),
        DeveloperLogLine.Placed placed => words.T("Placed by Corner: %@", Placed(words, placed.Facts)),
        DeveloperLogLine.NoWindow { Source: PlacementSource.GridPanel } => words.T("Grid panel found no window to place"),
        DeveloperLogLine.NoWindow { Source: PlacementSource.LayoutShortcut } => words.T("Layout shortcut found no window to place"),
        DeveloperLogLine.NoWindow => words.T("Corner found no window to place"),
        DeveloperLogLine.NotPlaced { Source: PlacementSource.GridPanel } failed =>
            words.T("Couldn't place with the grid panel: %@", NotPlaced(words, failed.Facts)),
        DeveloperLogLine.NotPlaced { Source: PlacementSource.LayoutShortcut } failed =>
            words.T("Couldn't place with a layout shortcut: %@", NotPlaced(words, failed.Facts)),
        DeveloperLogLine.NotPlaced failed => words.T("Couldn't place with Corner: %@", NotPlaced(words, failed.Facts)),
        DeveloperLogLine.CornerOpened opened => words.T("Corner opened: %@", Spot(words, opened.Spot)),
        DeveloperLogLine.CornerClosed closed => words.T("Corner closed without a choice: %@", Spot(words, closed.Spot)),
        DeveloperLogLine.KeptAside { List: KeptList.CornerPlaces places } =>
            words.T("Kept aside the places that couldn't be read: %@", Spot(words, places.Spot)),
        DeveloperLogLine.KeptAside => words.T("Kept aside the layouts that couldn't be read"),
        DeveloperLogLine.SettingsExported { Failure: null } => words.T("Settings exported"),
        DeveloperLogLine.SettingsExported exported => words.T("Settings not exported: %@", Reason(words, exported.Failure)),
        DeveloperLogLine.SettingsImported { Outcome: SettingsImport.Imported } => words.T("Settings imported"),
        DeveloperLogLine.SettingsImported imported =>
            words.T("Settings not imported: %@", Reason(words, imported.Outcome, appName)),
        DeveloperLogLine.SettingsReset => words.T("All settings reset"),
        DeveloperLogLine.Relaunching { Reason: RelaunchReason.Language } => words.T("Relaunching to apply the language"),
        DeveloperLogLine.Relaunching => words.T("Relaunching to apply the imported settings"),
        // The error as Windows names it — its kind and code — for the developer to look up.
        DeveloperLogLine.RelaunchFailed failed =>
            words.T("Couldn't start a new copy of the app: %@", $"{failed.Domain} {failed.Code}"),
        DeveloperLogLine.HotkeyRefused { Grid: null } refused =>
            words.T("Couldn't register the grid panel's shortcut: %@", KeyCaps.Text(refused.Keys)),
        DeveloperLogLine.HotkeyRefused refused =>
            words.T("Couldn't register a layout shortcut: %@ · grid %@ · area %@", KeyCaps.Text(refused.Keys),
                    refused.Grid ?? None, refused.Area ?? None),
        DeveloperLogLine.SettingsFileMovedAside moved =>
            words.T("The settings file couldn't be read and was moved aside: %@", moved.Name),
        DeveloperLogLine.SettingsFileNotMovedAside =>
            words.T("The settings file couldn't be read or moved aside, so it won't be written until the app starts again"),
        DeveloperLogLine.SettingsFileNotOpened =>
            words.T("The settings file couldn't be opened, so it won't be written until the app starts again"),
        DeveloperLogLine.SettingsFileNotWritten => words.T("Couldn't write the settings file"),
        _ => throw new UnreachableException(),
    };

    /// <summary>The app, the grid and its area, the screen, and the window: where it was → where it was sent, and where it went.</summary>
    private static string Placed(Strings words, PlacementFacts facts) =>
        words.T("%@ · grid %@ · area %@ · screen %@ · window %@ → %@, took %@", facts.App ?? None, facts.Grid, facts.Area,
                facts.Screen ?? None, facts.From ?? None, facts.To ?? None, facts.Took ?? None);

    /// <summary>The same, for a window that didn't move.</summary>
    private static string NotPlaced(Strings words, PlacementFacts facts) =>
        words.T("%@ · grid %@ · area %@ · screen %@ · window %@ → %@", facts.App ?? None, facts.Grid, facts.Area,
                facts.Screen ?? None, facts.From ?? None, facts.To ?? None);

    private static string Spot(Strings words, PaletteSpot spot) => spot switch
    {
        PaletteSpot.TopLeft => words.T("Top Left"),
        PaletteSpot.Top => words.T("Top"),
        PaletteSpot.TopRight => words.T("Top Right"),
        PaletteSpot.Left => words.T("Left"),
        PaletteSpot.Right => words.T("Right"),
        PaletteSpot.BottomLeft => words.T("Bottom Left"),
        PaletteSpot.BottomRight => words.T("Bottom Right"),
        _ => throw new UnreachableException(),
    };

    /// <summary>Why an export didn't go through — the sentences the alert says.</summary>
    private static string Reason(Strings words, SaveFailure? failure) => SaveFailureWords.Message(words, failure ?? SaveFailure.Other);

    /// <summary>Why an import didn't go through — the sentences the alert says.</summary>
    private static string Reason(Strings words, SettingsImport outcome, string appName) => outcome switch
    {
        SettingsImport.NotASettingsFile => words.T("This isn't a %@ settings file.", appName),
        SettingsImport.CouldNotRead => words.T("The file couldn't be read."),
        SettingsImport.NewerFormat => words.T("This file is from a newer version of %@.", appName),
        SettingsImport.CouldNotSave => words.T("Couldn't write the settings file"),
        // Imported — even when the app couldn't start again — isn't a reason.
        SettingsImport.Imported or SettingsImport.NotRelaunched or _ => throw new UnreachableException(),
    };
}

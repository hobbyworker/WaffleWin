using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// The names the settings are kept under — the macOS edition's, where it has the same setting, so a settings file
/// reads the same on both. Change one and the settings people already have are lost.
/// </summary>
internal static class SettingKeys
{
    public const string Appearance = "appearanceMode";
    public const string Language = "uiLanguageOverride";
    public const string LayoutShortcuts = "layoutShortcuts";

    /// <summary>The recorded key combinations: <c>hotkeys.showGridPanel</c>, <c>hotkeys.layout-&lt;id&gt;</c>.</summary>
    public const string ShortcutPrefix = "hotkeys.";

    public const string CornerPrefix = "cornerPalette.";

    private const string AsideMark = ".unreadable";

    public static string Of(Setting setting) => setting switch
    {
        Setting.Columns => "grid.columns",
        Setting.Rows => "grid.rows",
        Setting.StartsWithDefaultGrid => "grid.startsWithDefault",
        Setting.LastColumns => "grid.lastColumns",
        Setting.LastRows => "grid.lastRows",
        Setting.EdgeMarginsEnabled => "margins.edgesEnabled",
        Setting.MarginTop => "margins.top",
        Setting.MarginLeft => "margins.left",
        Setting.MarginBottom => "margins.bottom",
        Setting.MarginRight => "margins.right",
        Setting.GapsEnabled => "margins.gapsEnabled",
        Setting.GapHorizontal => "margins.gapHorizontal",
        Setting.GapVertical => "margins.gapVertical",
        Setting.KeepsPanelOpen => "panel.keepsOpen",
        Setting.ShowsResizePreview => "panel.showsPreview",
        Setting.BackgroundOpacity => "panel.opacity",
        Setting.GridOpacity => "panel.gridOpacity",
        Setting.ShowsGridControls => "panel.showsGridControls",
        Setting.CyclesScreens => "shortcuts.cyclesScreens",
        Setting.LastLayoutColumns => "shortcuts.lastColumns",
        Setting.LastLayoutRows => "shortcuts.lastRows",
        Setting.CornerPaletteEnabled => "cornerPalette.enabled",
        Setting.DeveloperMode => "developerModeEnabled",
        _ => throw new ArgumentOutOfRangeException(nameof(setting), setting, null),
    };

    /// <summary>
    /// Whether <paramref name="key"/> is one of the app's own settings — a setting, a spot's places, the layouts, a list
    /// kept aside, a recorded combination, the language or the appearance — not one a window or a pane keeps for itself.
    /// </summary>
    public static bool IsTheApps(string key) =>
        key is Appearance or Language or LayoutShortcuts
        || key.StartsWith(LayoutShortcuts + AsideMark, StringComparison.Ordinal)
        || key.StartsWith(ShortcutPrefix, StringComparison.Ordinal)
        || key.StartsWith(CornerPrefix, StringComparison.Ordinal)
        || Enum.GetValues<Setting>().Any(setting => Of(setting) == key);

    /// <summary>
    /// Where a list that couldn't be read is kept aside before it is written again: <c>&lt;key&gt;.unreadable</c>, then
    /// <c>&lt;key&gt;.unreadable-2</c> and on. On this PC only — the settings file doesn't carry it.
    /// </summary>
    public static string Aside(string key, int number) => number == 1 ? key + AsideMark : $"{key}{AsideMark}-{number}";

    /// <summary>A spot's list of places — its name is the macOS edition's.</summary>
    public static string Of(ScreenSpot spot) => CornerPrefix + spot switch
    {
        ScreenSpot.TopLeft => "topLeft",
        ScreenSpot.Top => "top",
        ScreenSpot.TopRight => "topRight",
        ScreenSpot.Left => "left",
        ScreenSpot.Right => "right",
        ScreenSpot.BottomLeft => "bottomLeft",
        ScreenSpot.BottomRight => "bottomRight",
        _ => throw new ArgumentOutOfRangeException(nameof(spot), spot, null),
    };

    /// <summary>Where a slot's key combination is kept.</summary>
    public static string Of(ShortcutSlot slot) => slot switch
    {
        ShortcutSlot.GridPanel => ShortcutPrefix + "showGridPanel",
        ShortcutSlot.Layout layout => $"{ShortcutPrefix}layout-{layout.Id:D}",
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, null),
    };
}

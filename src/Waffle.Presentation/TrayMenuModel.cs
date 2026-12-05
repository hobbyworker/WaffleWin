namespace Waffle.Presentation;

/// <summary>What a line of the tray icon's menu does.</summary>
public enum TrayCommand
{
    OpenPanel,

    /// <summary>Where the lines of a feature from outside the repository go — none in a build without one.</summary>
    Extra,
    Settings,
    Quit,
}

/// <summary>What the tray icon's name says when the pointer rests on it.</summary>
public enum TrayTooltip
{
    /// <summary>The app's name.</summary>
    Name,

    /// <summary>What a feature from outside the repository says while it marks the icon — as the menu-bar icon's dot on macOS.</summary>
    Marked,
}

/// <summary>One line of the tray icon's menu, by what it does; null in a list is a separator.</summary>
public sealed record TrayLine(TrayCommand Command, bool IsEnabled = true);

/// <summary>
/// What the tray icon offers: the panel, the lines of a feature from outside the repository right above Settings, and
/// Quit, the only way out of the app. While that feature marks the icon, its name says so.
/// </summary>
public sealed class TrayMenuModel
{
    /// <summary>What the icon's name says.</summary>
    public TrayTooltip Tooltip(bool marked) => marked ? TrayTooltip.Marked : TrayTooltip.Name;

    /// <summary>The menu, top to bottom; null is a separator.</summary>
    public IReadOnlyList<TrayLine?> Lines() =>
        [new(TrayCommand.OpenPanel), null, new(TrayCommand.Extra), new(TrayCommand.Settings), null, new(TrayCommand.Quit)];
}

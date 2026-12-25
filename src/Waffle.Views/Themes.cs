using System.Diagnostics;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Waffle.Presentation;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace Waffle.Views;

/// <summary>Light or dark for the app's windows, and the colours of what WinUI doesn't draw — the preview and the palette.</summary>
public static class Themes
{
    /// <summary>The theme a window's content takes: the user's choice, or the system's app mode.</summary>
    public static ElementTheme Element(AppearanceMode appearance) => appearance switch
    {
        AppearanceMode.Light => ElementTheme.Light,
        AppearanceMode.Dark => ElementTheme.Dark,
        AppearanceMode.System => ElementTheme.Default,
        _ => throw new UnreachableException(),
    };

    /// <summary>
    /// The theme of a window's title bar, its caption buttons with it, over content in <paramref name="theme"/> — left to
    /// Windows, the buttons keep the system's app mode and vanish over content of the other one.
    /// </summary>
    public static TitleBarTheme TitleBar(ElementTheme theme) => theme switch
    {
        ElementTheme.Light => TitleBarTheme.Light,
        ElementTheme.Dark => TitleBarTheme.Dark,
        ElementTheme.Default => TitleBarTheme.UseDefaultAppMode,
        _ => throw new UnreachableException(),
    };

    /// <summary>Whether the app's windows are dark now — by the choice, or by the system's app mode.</summary>
    public static bool IsDark(AppearanceMode appearance) => appearance switch
    {
        AppearanceMode.Light => false,
        AppearanceMode.Dark => true,
        // The system's app background: black in dark mode, white in light.
        AppearanceMode.System => SystemColor(UIColorType.Background) is var background && background.R < 128,
        _ => throw new UnreachableException(),
    };

    /// <summary>The accent as WinUI fills with it — lighter on dark, darker on light.</summary>
    public static Color Accent(bool dark) => SystemColor(dark ? UIColorType.AccentLight2 : UIColorType.AccentDark1);

    /// <summary>One of the system's colours as it is now — read where it is asked for, not kept.</summary>
    private static Color SystemColor(UIColorType type) => new UISettings().GetColorValue(type);
}

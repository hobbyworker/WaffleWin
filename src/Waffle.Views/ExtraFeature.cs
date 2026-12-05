using Microsoft.UI.Xaml;
using Waffle.Presentation;

namespace Waffle.Views;

/// <summary>
/// What a feature from outside the repository may know and do: the app's name — the brand's, and as the interface's
/// language writes it — its version, the interface's language, a place for its own values in the app's settings file
/// (under the keys its maker lists — <see cref="ExtraFeatureMaker.KeptKeys"/> — and no other), a way to open Settings on
/// a pane, and the Settings window's handle (for the system's dialogs — zero while it is closed).
/// </summary>
public sealed record ExtraFeatureContext(
    string Name,
    string DisplayName,
    string Version,
    string Language,
    IExtraPaneSettings Settings,
    Action<string?> OpenSettings,
    Func<nint> Window);

/// <summary>
/// A feature from outside the repository: lines for the tray's menu, cards for Settings ▸ General, buttons and a notice
/// for Settings ▸ About, what the tray icon's name says while the feature marks it, and the build's own way of starting
/// at sign-in. Which one a build has is decided when it is built (<c>BrandComposition</c>); the composition root makes it
/// once and puts it away when the app closes. A build without one shows none of these. Its words arrive in the
/// interface's language — the feature keeps its own translations.
/// </summary>
public interface IExtraFeature : IDisposable
{
    /// <summary>Its menu lines or what the icon's name says may have changed.</summary>
    event Action? Changed;

    /// <summary>Lines for the tray's menu, right above Settings… — asked each time the menu opens.</summary>
    IReadOnlyList<TrayMenuItem> MenuItems { get; }

    /// <summary>What the tray icon's name says while the feature marks the icon; null — the app's name only.</summary>
    string? Mark { get; }

    /// <summary>The build's own way of starting at sign-in; null — the app's (the Run key).</summary>
    IExtraStartup? Startup { get; }

    /// <summary>Cards for Settings ▸ General's App section, after the app's own — made each time the pane is.</summary>
    IReadOnlyList<UIElement> GeneralCards();

    /// <summary>Buttons for the top of Settings ▸ About's stack — made each time the pane is.</summary>
    IReadOnlyList<UIElement> AboutButtons();

    /// <summary>A notice for Settings ▸ About, under its buttons — the app has no main window to put one on; null for none.</summary>
    UIElement? Notice();

    /// <summary>A window went where the user asked. Nothing by default.</summary>
    void OnPlaced()
    {
    }
}

/// <summary>The feature from outside the repository hears of each window that went where it was asked.</summary>
/// <param name="feature">None in a build without one — then nobody hears.</param>
public sealed class ExtraFeaturePlacements(IExtraFeature? feature) : IPlacementNotice
{
    public void Placed() => feature?.OnPlaced();
}

/// <summary>A build's own way of starting at sign-in, in place of the app's.</summary>
public interface IExtraStartup
{
    bool IsEnabled { get; }

    /// <summary>On or off; false when the system refuses.</summary>
    Task<bool> SetEnabledAsync(bool on);

    /// <summary>Whether the system started this run at sign-in.</summary>
    bool StartedAtSignIn { get; }
}

/// <summary>
/// How a build makes its feature from outside the repository: the keys the feature keeps in the app's settings file —
/// known before it is made, so the place for its values opens those and no other — the switches among them that Export
/// Settings carries, and the making (null when the feature has nothing to offer in this run).
/// </summary>
public sealed record ExtraFeatureMaker(
    IReadOnlyCollection<string> KeptKeys,
    IReadOnlyCollection<string> ArchivedBoolKeys,
    Func<ExtraFeatureContext, IExtraFeature?> Make);

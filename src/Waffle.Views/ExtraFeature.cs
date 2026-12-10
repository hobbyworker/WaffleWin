using Microsoft.UI.Xaml;
using Waffle.Presentation;

namespace Waffle.Views;

/// <summary>
/// What a feature from outside the repository may know and do: the app's name — the brand's, and as the interface's
/// language writes it — its version, the interface's language, a place for its own values in the app's settings file
/// (under the keys its maker lists — <see cref="ExtraFeatureMaker.KeptKeys"/> — and no other), a way to open Settings on
/// a pane, the Settings window's handle (for the system's dialogs — zero while it is closed), and a way to close the grid
/// panel, kept open or not — a panel kept open stays on top and takes the window in front for its own, so it would follow
/// a system dialog the feature brings up.
/// </summary>
public sealed record ExtraFeatureContext(
    string Name,
    string DisplayName,
    string Version,
    string Language,
    IExtraPaneSettings Settings,
    Action<string?> OpenSettings,
    Func<nint> Window,
    Action ClosePanel);

/// <summary>
/// A button of the feature's beside the grid panel's gear: its icon (a Segoe Fluent Icons glyph), its name — read aloud
/// and shown as the gear's is — and the pane of Settings it opens.
/// </summary>
public sealed record ExtraPanelButton(string Glyph, string Name, string Pane);

/// <summary>
/// A feature from outside the repository: lines for the tray's menu, cards for Settings ▸ General, buttons and a notice
/// for Settings ▸ About, what the tray icon's name says while the feature marks it, the build's own way of starting at
/// sign-in, a button beside the grid panel's gear and a notice at its foot — and it hears of each window placed, and of
/// each value a pane from outside the repository writes. Which one a build has is decided
/// when it is built (<c>BrandComposition</c>); the composition root makes it once and puts it away when the app closes. A
/// build without one shows none of these. Its words arrive in the interface's language — the feature keeps its own
/// translations.
/// </summary>
public interface IExtraFeature : IDisposable
{
    /// <summary>Its menu lines, what the icon's name says or its button beside the grid panel's gear may have changed.</summary>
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

    /// <summary>
    /// A window went where the user asked — the panel, a layout shortcut, the corner palette. True when that brings a notice
    /// for the grid panel: it waits for the panel's next opening, which shows it (<see cref="PanelNotice(Action)"/>). Nothing,
    /// by default.
    /// </summary>
    bool OnPlaced() => false;

    /// <summary>
    /// A button beside the grid panel's gear, among its folded controls; pressed, it opens its pane of Settings as the gear
    /// opens Settings — the panel closes unless it is kept open. Asked again on <see cref="Changed"/>. None, by default.
    /// </summary>
    ExtraPanelButton? PanelButton => null;

    /// <summary>
    /// A pane from outside the repository wrote a value under one of its keys — the feature may show something that reads
    /// it (its button beside the gear: then it says <see cref="Changed"/>). Nothing, by default.
    /// </summary>
    void PaneValueChanged(string key)
    {
    }

    /// <summary>The panel opens with the notice <see cref="OnPlaced"/> brought waiting: false when it is no longer wanted.</summary>
    bool PanelNoticeStillWanted() => true;

    /// <summary>The notice at the grid panel's foot, made as the panel shows the one <see cref="OnPlaced"/> brought; null for none.</summary>
    /// <param name="closed">Tells the panel the notice is over — closed by its own button; the panel stays.</param>
    /// <param name="openPane">Brings Settings up on the pane with this id, as the gear does — the panel closes unless it is kept open.</param>
    UIElement? PanelNotice(Action closed, Action<string> openPane) => null;
}

/// <summary>
/// The feature from outside the repository hears of each window placed, and answers whether that brings the grid panel a
/// notice — the calls passed on.
/// </summary>
/// <param name="feature">None in a build without one — then nobody hears, and no notice comes.</param>
public sealed class ExtraFeaturePlacements(IExtraFeature? feature) : IPanelNoticeSource
{
    public bool Placed() => feature?.OnPlaced() ?? false;

    public bool StillWanted() => feature?.PanelNoticeStillWanted() ?? false;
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

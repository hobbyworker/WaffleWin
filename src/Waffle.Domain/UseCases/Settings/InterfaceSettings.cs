using System.Globalization;

namespace Waffle.Domain.UseCases;

/// <summary>
/// The interface itself: its language — read once, at launch, so a change takes a relaunch — and light or dark.
/// </summary>
public sealed class InterfaceSettings(ISettingsRepository store, IAppSystem system)
{
    /// <summary>The languages the app speaks, in the order Settings ▸ UI lists them. English first: it is the base.</summary>
    public static IReadOnlyList<string> Languages { get; } =
    [
        "en", "ko", "ja", "zh-Hans", "zh-Hant", "es", "es-419", "pt-PT", "pt-BR", "fr", "de", "it", "nl", "pl", "ru", "sv",
        "tr", "id", "vi", "th", "hi", "ar",
    ];

    /// <summary>
    /// Whether <paramref name="language"/> ("ar", "ko") is written right to left — by its writing's direction, not its name,
    /// so another language written that way needs nothing here. One the system doesn't know reads left to right.
    /// </summary>
    public static bool ReadsRightToLeft(string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
        {
            return false;
        }
        try
        {
            return CultureInfo.GetCultureInfo(language).TextInfo.IsRightToLeft;
        }
        catch (CultureNotFoundException)
        {
            return false;
        }
    }

    /// <summary>A setting may have changed — whatever shows one reads it again.</summary>
    public event Action? Changed
    {
        add => store.Changed += value;
        remove => store.Changed -= value;
    }

    /// <summary>A language code ("ko", "pt-BR"), or null to follow the system. One the app doesn't speak follows the system too.</summary>
    public string? Language
    {
        get => store.GetLanguage() is { Length: > 0 } code && Languages.Contains(code) ? code : null;
        set => store.SetLanguage(value);
    }

    /// <summary>Switching is live: every window of the app follows at once.</summary>
    public Appearance Appearance
    {
        get => store.GetAppearance() ?? Appearance.System;
        set => store.SetAppearance(value);
    }

    /// <summary>A new copy of the app, which reads the language again. Null once it started; else why it couldn't.</summary>
    public RelaunchFailure? Relaunch() => system.Relaunch();
}

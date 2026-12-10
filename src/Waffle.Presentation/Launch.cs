using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>
/// What the app shows as it starts. It has no window of its own, and Windows 11 hides a new tray icon: started by hand,
/// or for the first time, it opens Settings to say it is here; started by Windows at sign-in, it goes straight to the tray.
/// </summary>
public static class Launch
{
    /// <summary>The regions whose Spanish is Latin America's: Latin America itself (419), its countries and the US.</summary>
    private static readonly IReadOnlySet<string> LatinAmericanSpanish = new HashSet<string>
    {
        "419", "AR", "BO", "BR", "BZ", "CL", "CO", "CR", "CU", "DO", "EC", "GT", "HN", "MX", "NI", "PA", "PE", "PR", "PY", "SV",
        "US", "UY", "VE",
    };

    /// <summary>
    /// The regions whose Portuguese is Portugal's: Portugal and the countries that follow it — the CLDR's family of pt_PT,
    /// which macOS matches the same way. Any other Portuguese, or one with no region, is Brazil's.
    /// </summary>
    private static readonly IReadOnlySet<string> PortugalsPortuguese = new HashSet<string>
    {
        "PT", "AO", "CH", "CV", "FR", "GQ", "GW", "LU", "MO", "MZ", "ST", "TL",
    };

    /// <param name="firstLaunch">Nothing kept yet — the app's first run, or the first since its settings were deleted.</param>
    /// <param name="startedAtLogin">Windows started it at sign-in, not the user.</param>
    public static bool OpensSettings(bool firstLaunch, bool startedAtLogin) => firstLaunch || !startedAtLogin;

    /// <summary>
    /// The interface's language for this run, read once, as one of the languages the app speaks
    /// (<see cref="InterfaceSettings.Languages"/>): one asked for as the app was started — for trying a language — wins
    /// over the one chosen in Settings ▸ UI, and with neither it is the system's (<see cref="Match"/>).
    /// </summary>
    /// <param name="asked">What the start asked for (WAFFLE_LANGUAGE, in a Debug build), or nothing.</param>
    /// <param name="chosen">The language chosen in Settings ▸ UI, or null.</param>
    /// <param name="system">The system's language for the interface ("ko-KR").</param>
    public static string Language(string? asked, string? chosen, string system)
    {
        var language = string.IsNullOrEmpty(asked) ? chosen : asked;
        return Match(string.IsNullOrWhiteSpace(language) ? system : language);
    }

    /// <summary>
    /// The app's language for a language tag as Windows or the user gives it ("ko-KR", "zh-TW", "pt-PT", "es-MX") — Chinese
    /// by its script or region, Portuguese as Portugal's there and where its norm is followed and Brazil's anywhere else,
    /// Spanish as Latin America's there and in the US and Spain's anywhere else, any other by its language; "en" when the
    /// app doesn't speak it.
    /// </summary>
    public static string Match(string tag)
    {
        var parts = tag.Split('-', '_');
        var language = parts[0].ToLowerInvariant();
        if (language == "zh")
        {
            var traditional = parts.Skip(1).Any(part =>
                part.Equals("Hant", StringComparison.OrdinalIgnoreCase) || part.ToUpperInvariant() is "TW" or "HK" or "MO");
            return traditional ? "zh-Hant" : "zh-Hans";
        }
        if (language == "pt")
        {
            return parts.Skip(1).Any(part => PortugalsPortuguese.Contains(part.ToUpperInvariant())) ? "pt-PT" : "pt-BR";
        }
        if (language == "es")
        {
            return parts.Skip(1).Any(part => LatinAmericanSpanish.Contains(part.ToUpperInvariant())) ? "es-419" : "es";
        }
        return InterfaceSettings.Languages.Contains(language) ? language : "en";
    }
}

namespace Waffle.Presentation;

/// <summary>A piece of software the app comes with: its name, where it comes from, and its license text.</summary>
public sealed record LicenseNotice(string Name, string? Url, string Text);

/// <summary>What the app is called and where it lives — what About, the title bars and the tray say. Given by the composition root.</summary>
/// <param name="Name">The app's name in the interface's language — what its sentences say.</param>
/// <param name="Identifier">The name in file names, the same in every language.</param>
/// <param name="Website">The app's website, or null when the build names none.</param>
/// <param name="Language">The interface's language — the website's pages are in it where the site has them.</param>
/// <param name="IconPath">The app icon as a PNG, for About and the title bar; null draws none.</param>
/// <param name="WindowIconPath">The app icon as an .ico, for the windows' own icon; null leaves Windows' own.</param>
/// <param name="Licenses">The licenses of the software the app comes with, for About — listed by name; none, no such button.</param>
public sealed record AppInfo(
    string Name,
    string Identifier,
    string Version,
    string? Copyright,
    string? Website,
    string Language,
    string? IconPath,
    string? WindowIconPath,
    IReadOnlyList<LicenseNotice> Licenses)
{
    /// <summary>The licenses in the order About lists them: by name, whatever order they were found in.</summary>
    public IReadOnlyList<LicenseNotice> Licenses { get; init; } =
        [.. Licenses.OrderBy(license => license.Name, StringComparer.OrdinalIgnoreCase)];

    /// <summary>The site's home page in the interface's language.</summary>
    public Uri? HomePage => Sites.Url(Website, "/", Language);

    /// <summary>
    /// The home page as it is shared. The site's pages all end in "/" — the address it publishes — but a home page is
    /// written as the bare domain, so the English root drops it; a language's page ("/ko/") keeps it. The text is the link's
    /// <see cref="Uri.OriginalString"/>, which is what a shared message writes.
    /// </summary>
    public Uri? SharedHomePage =>
        HomePage is { AbsolutePath: "/" } home ? new Uri(home.GetLeftPart(UriPartial.Authority)) : HomePage;

    public Uri? SupportPage => Sites.Url(Website, "/support/", Language);

    public Uri? PrivacyPolicy => Sites.Url(Website, "/privacy/", Language);

    /// <summary>
    /// The app's facts as the build left them, each read once by the composition root, made into what the windows show:
    /// the name in the interface's language where the brand writes one, else the app's own; the version without the
    /// build's commit ("1.0.0+abc" is 1.0.0), the assembly's when there is no informational one; and the window icon
    /// only for a build with an icon of its own.
    /// </summary>
    /// <param name="identifier">The app's name — the same in every language.</param>
    /// <param name="localName">The name the brand writes for the interface's language, if any.</param>
    /// <param name="informationalVersion">The build's version, perhaps with "+" and the commit after it.</param>
    /// <param name="assemblyVersion">The assembly's version, for a build without the first.</param>
    /// <param name="iconPath">The PNG app icon next to the executable, if there is one.</param>
    /// <param name="windowIconPath">The .ico next to the executable, if there is one.</param>
    public static AppInfo Read(
        string identifier, string? localName, string? informationalVersion, string? assemblyVersion, string? copyright,
        string? website, string language, string? iconPath, string? windowIconPath, IReadOnlyList<LicenseNotice> licenses) =>
        new(localName ?? identifier, identifier, (informationalVersion ?? assemblyVersion ?? "").Split('+')[0], copyright,
            website, language, iconPath, iconPath is null ? null : windowIconPath, licenses);
}

/// <summary>
/// The pages of the app's website, in the interface's language. English is the base at the root; another language the
/// site publishes gets its own segment, lowercased (<c>/zh-hans/</c>), as the site's paths are.
/// </summary>
public static class Sites
{
    /// <summary>
    /// The languages the site publishes, by the app's codes. A language listed here that the site doesn't publish is a
    /// page that doesn't exist; a language the app has and the site doesn't lands on English.
    /// </summary>
    private static readonly IReadOnlySet<string> SiteLanguages = new HashSet<string>
    {
        "ko", "ja", "zh-Hans", "zh-Hant", "es", "es-419", "pt-PT", "pt-BR", "fr", "de", "it", "nl", "pl", "ru", "sv", "tr",
        "id", "vi", "th", "hi", "ar",
    };

    /// <summary>
    /// The site's path for a language that isn't its code lowercased: the site publishes Portugal's Portuguese as plain
    /// <c>pt</c> (Brazil's is <c>pt-br</c>), so <c>pt-pt</c> would be a page that doesn't exist.
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string> SiteSegments = new Dictionary<string, string>
    {
        ["pt-PT"] = "pt",
    };

    /// <summary>The page at <paramref name="path"/> ("/support/"), or null when the build names no website.</summary>
    public static Uri? Url(string? website, string path, string language)
    {
        if (string.IsNullOrWhiteSpace(website))
        {
            return null;
        }
        var prefix = SiteLanguages.Contains(language)
            ? "/" + (SiteSegments.TryGetValue(language, out var segment) ? segment : language.ToLowerInvariant())
            : "";
        return Uri.TryCreate(website.TrimEnd('/') + prefix + path, UriKind.Absolute, out var url) ? url : null;
    }
}

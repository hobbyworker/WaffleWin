namespace Waffle.Views;

/// <summary>
/// Each language's name as it writes it, for Settings ▸ UI — someone looking for theirs recognises it in its own script,
/// not in English. The same in every interface language, so not among the translations.
/// </summary>
internal static class LanguageNames
{
    private static readonly IReadOnlyDictionary<string, string> Names = new Dictionary<string, string>
    {
        ["en"] = "English",
        ["ko"] = "한국어",
        ["ja"] = "日本語",
        ["zh-Hans"] = "简体中文",
        ["zh-Hant"] = "繁體中文",
        ["es"] = "Español",
        ["es-419"] = "Español (Latinoamérica)",
        ["pt-PT"] = "Português (Portugal)",
        ["pt-BR"] = "Português (Brasil)",
        ["fr"] = "Français",
        ["de"] = "Deutsch",
        ["it"] = "Italiano",
        ["nl"] = "Nederlands",
        ["pl"] = "Polski",
        ["ru"] = "Русский",
        ["sv"] = "Svenska",
        ["tr"] = "Türkçe",
        ["id"] = "Bahasa Indonesia",
        ["vi"] = "Tiếng Việt",
        ["th"] = "ไทย",
        ["hi"] = "हिन्दी",
        ["ar"] = "العربية",
    };

    /// <summary>The language's own name; its code, for one not listed here.</summary>
    public static string Of(string code) => Names.TryGetValue(code, out var name) ? name : code;
}

using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.UI.Xaml;

namespace Waffle.Views;

/// <summary>
/// The interface's words, in the language decided at launch. Every text a user reads goes through here, looked up by its
/// English text — the same keys as the macOS edition's string catalog, <c>%lld</c> and <c>%@</c> and all, so its
/// translations carry over. The tables (<c>Translations/&lt;language&gt;.json</c>, built into the assembly) are made from
/// that catalog; a message a table lacks reads in English. The composition root makes one and hands it to the windows.
/// </summary>
public sealed partial class Strings
{
    private readonly IReadOnlyDictionary<string, string> table;

    private Strings(string current, bool rightToLeft, IReadOnlyDictionary<string, string> table)
    {
        Current = current;
        Flow = rightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        this.table = table;
    }

    /// <summary>What the interface reads in: "en", or one of the translated languages.</summary>
    public string Current { get; }

    /// <summary>
    /// <see cref="Current"/> as Windows names its languages, for the words the Windows App SDK draws itself — a switch's
    /// On and Off come from its own file for each language.
    /// </summary>
    public string WindowsLanguage => Current switch
    {
        "en" => "en-US",
        "ko" => "ko-KR",
        "ja" => "ja-JP",
        "zh-Hans" => "zh-CN",
        "zh-Hant" => "zh-TW",
        "es" => "es-ES",
        "es-419" => "es-MX",
        "fr" => "fr-FR",
        "de" => "de-DE",
        "it" => "it-IT",
        "nl" => "nl-NL",
        "sv" => "sv-SE",
        "pl" => "pl-PL",
        "ru" => "ru-RU",
        "tr" => "tr-TR",
        "id" => "id-ID",
        "vi" => "vi-VN",
        "th" => "th-TH",
        "hi" => "hi-IN",
        "ar" => "ar-SA",
        var language => language, // pt-PT, pt-BR
    };

    /// <summary>
    /// Which way <see cref="Current"/> is written, as it was given at launch. WinUI doesn't take it from the language; the
    /// windows set it on their content.
    /// </summary>
    public FlowDirection Flow { get; }

    /// <summary>
    /// The interface's words for this run — once, at launch, before the first word is looked up and before any window.
    /// <paramref name="language"/> is one of the app's languages, already matched (Launch.Language);
    /// <paramref name="readsRightToLeft"/> says which way it is written. The words the Windows App SDK draws itself (a
    /// switch's On and Off) come from its own file for each language, which Windows picks by the process's preferred
    /// languages — so the process takes the interface's.
    /// </summary>
    public static Strings Start(string language, Func<string, bool> readsRightToLeft)
    {
        var words = new Strings(language, readsRightToLeft(language), Load(language));
        _ = SetProcessPreferredUILanguages(MuiLanguageName, words.WindowsLanguage + "\0", out _);
        return words;
    }

    /// <summary>A message in the user's language.</summary>
    public string T(string message) => table.TryGetValue(message, out var text) ? text : message;

    /// <summary>A message in the user's language, with its values put in.</summary>
    public string T(string message, params object[] values) => Fill(T(message), values);

    private static Dictionary<string, string> Load(string language)
    {
        using var stream = typeof(Strings).Assembly.GetManifestResourceStream($"Translations.{language}.json");
        if (stream is null)
        {
            return [];
        }
        try
        {
            return JsonNode.Parse(stream) is JsonObject read
                ? read.Where(pair => pair.Value is JsonValue).ToDictionary(pair => pair.Key, pair => pair.Value!.GetValue<string>())
                : [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>
    /// Replaces <c>%lld</c>, <c>%ld</c>, <c>%d</c> and <c>%@</c> with <paramref name="values"/> in order, and
    /// <c>%1$lld</c>, <c>%2$@</c> with the value of that number; <c>%%</c> is a percent sign.
    /// </summary>
    public static string Fill(string template, IReadOnlyList<object> values)
    {
        var text = new StringBuilder(template.Length + 16);
        var next = 0;
        var index = 0;
        while (index < template.Length)
        {
            var start = template.IndexOf('%', index);
            if (start < 0)
            {
                _ = text.Append(template, index, template.Length - index);
                break;
            }
            _ = text.Append(template, index, start - index);
            var after = start + 1;
            if (after < template.Length && template[after] == '%')
            {
                _ = text.Append('%');
                index = after + 1;
                continue;
            }
            var digits = 0;
            while (after + digits < template.Length && char.IsAsciiDigit(template[after + digits]))
            {
                digits++;
            }
            int? position = null;
            var spec = after;
            if (digits > 0 && after + digits < template.Length && template[after + digits] == '$')
            {
                position = int.Parse(template.AsSpan(after, digits), CultureInfo.InvariantCulture) - 1;
                spec = after + digits + 1;
            }
            var length = SpecifierLength(template, spec);
            if (length == 0)
            {
                _ = text.Append('%');
                index = after;
                continue;
            }
            var value = position ?? next++;
            if (value >= 0 && value < values.Count)
            {
                _ = text.Append(Convert.ToString(values[value], CultureInfo.InvariantCulture));
            }
            index = spec + length;
        }
        return text.ToString();
    }

    private static int SpecifierLength(string template, int at)
    {
        foreach (var kind in (ReadOnlySpan<string>)["lld", "ld", "d", "@"])
        {
            if (string.CompareOrdinal(template, at, kind, 0, kind.Length) == 0)
            {
                return kind.Length;
            }
        }
        return 0;
    }

    /// <summary>Languages given by name ("pt-BR"), not by number.</summary>
    private const uint MuiLanguageName = 0x8;

    /// <summary><paramref name="languages"/> ends with an empty one: each name followed by a NUL, then one more.</summary>
    [LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetProcessPreferredUILanguages(uint flags, string languages, out uint count);
}

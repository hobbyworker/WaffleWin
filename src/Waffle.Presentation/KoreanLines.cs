using System.Text;

namespace Waffle.Presentation;

/// <summary>
/// Korean breaks between words — at its spaces — but WinUI's text breaks it between any two syllables, as it does Chinese
/// and Japanese, so a line can end in the middle of a word. A word joiner (U+2060, invisible) between the letters of a word
/// with Hangul in it leaves the spaces as the only places a Korean line breaks. For text on screen only: what is read
/// aloud, searched, copied or saved keeps the words as they were.
/// </summary>
public static class KoreanLines
{
    /// <summary>No break here — and nothing to see.</summary>
    public const char WordJoiner = '⁠';

    /// <summary>
    /// <paramref name="text"/> with a word joiner between each two of its letters that stand together and either of which
    /// is Hangul — the same text, unchanged, when it has no Hangul.
    /// </summary>
    public static string KeepWordsTogether(string text)
    {
        if (!text.Any(IsHangul))
        {
            return text;
        }
        var kept = new StringBuilder(text.Length * 2);
        for (var index = 0; index < text.Length; index++)
        {
            if (index > 0 && Joins(text[index - 1], text[index]))
            {
                kept.Append(WordJoiner);
            }
            kept.Append(text[index]);
        }
        return kept.ToString();
    }

    private static bool Joins(char before, char after) =>
        !char.IsWhiteSpace(before) && !char.IsWhiteSpace(after) && before != WordJoiner && after != WordJoiner
        && (IsHangul(before) || IsHangul(after));

    /// <summary>Hangul syllables and jamo — the letters, the compatibility letters and their extensions.</summary>
    private static bool IsHangul(char letter) =>
        letter is (>= '가' and <= '힣') or (>= 'ᄀ' and <= 'ᇿ') or (>= '㄰' and <= '㆏')
            or (>= 'ꥠ' and <= '꥿') or (>= 'ힰ' and <= '퟿');
}

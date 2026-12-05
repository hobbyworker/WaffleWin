using System.Diagnostics;
using System.Globalization;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// A key combination as the settings keep it: text in English key names ("Win+Ctrl+Alt+Shift+Left"), the same on every
/// keyboard layout. Change a name and the shortcuts people already have no longer read. Every key a combination can end
/// with (<see cref="Hotkey.CanEnd"/>) has a name here — a test goes through them all — so no key is written as its
/// Windows code.
/// </summary>
internal static class HotkeyText
{
    /// <summary>The names the text uses, for the keys that have one beyond a letter or a digit.</summary>
    private static readonly IReadOnlyDictionary<int, string> Names = new Dictionary<int, string>
    {
        [0x03] = "Break",
        [0x08] = "Backspace",
        [0x09] = "Tab",
        [0x0C] = "Clear",
        [0x0D] = "Enter",
        [0x13] = "Pause",
        [0x1B] = "Esc",
        [0x20] = "Space",
        [0x21] = "PageUp",
        [0x22] = "PageDown",
        [0x23] = "End",
        [0x24] = "Home",
        [0x25] = "Left",
        [0x26] = "Up",
        [0x27] = "Right",
        [0x28] = "Down",
        [0x29] = "Select",
        [0x2A] = "Print",
        [0x2B] = "Execute",
        [0x2C] = "PrintScreen",
        [0x2D] = "Insert",
        [0x2E] = "Delete",
        [0x2F] = "Help",
        [0x5F] = "Sleep",
        [0x6A] = "Num*",
        [0x6B] = "Num+",
        [0x6C] = "NumSeparator",
        [0x6D] = "Num-",
        [0x6E] = "Num.",
        [0x6F] = "Num/",
        [0x92] = "OemNecEqual",
        [0x93] = "OemMasshou",
        [0x94] = "OemTouroku",
        [0x95] = "OemLoya",
        [0x96] = "OemRoya",
        [0xA6] = "BrowserBack",
        [0xA7] = "BrowserForward",
        [0xA8] = "BrowserRefresh",
        [0xA9] = "BrowserStop",
        [0xAA] = "BrowserSearch",
        [0xAB] = "BrowserFavorites",
        [0xAC] = "BrowserHome",
        [0xAD] = "VolumeMute",
        [0xAE] = "VolumeDown",
        [0xAF] = "VolumeUp",
        [0xB0] = "MediaNext",
        [0xB1] = "MediaPrevious",
        [0xB2] = "MediaStop",
        [0xB3] = "MediaPlayPause",
        [0xB4] = "LaunchMail",
        [0xB5] = "LaunchMedia",
        [0xB6] = "LaunchApp1",
        [0xB7] = "LaunchApp2",
        [0xBA] = ";",
        [0xBB] = "=",
        [0xBC] = ",",
        [0xBD] = "-",
        [0xBE] = ".",
        [0xBF] = "/",
        [0xC0] = "`",
        [0xC1] = "AbntC1",
        [0xC2] = "AbntC2",
        [0xDB] = "[",
        [0xDC] = "\\",
        [0xDD] = "]",
        [0xDE] = "'",
        [0xDF] = "Oem8",
        [0xE1] = "OemAx",
        [0xE2] = "Oem102",
        [0xE3] = "IcoHelp",
        [0xE4] = "Ico00",
        [0xE6] = "IcoClear",
        [0xE9] = "OemReset",
        [0xEA] = "OemJump",
        [0xEB] = "OemPa1",
        [0xEC] = "OemPa2",
        [0xED] = "OemPa3",
        [0xEE] = "OemWsCtrl",
        [0xEF] = "OemCuSel",
        [0xF0] = "OemAttn",
        [0xF1] = "OemFinish",
        [0xF2] = "OemCopy",
        [0xF3] = "OemAuto",
        [0xF4] = "OemEnlw",
        [0xF5] = "OemBackTab",
        [0xF6] = "Attn",
        [0xF7] = "CrSel",
        [0xF8] = "ExSel",
        [0xF9] = "EraseEof",
        [0xFA] = "Play",
        [0xFB] = "Zoom",
        [0xFD] = "Pa1",
        [0xFE] = "OemClear",
    };

    private static readonly IReadOnlyDictionary<string, int> Codes =
        Names.ToDictionary(pair => pair.Value, pair => pair.Key, StringComparer.OrdinalIgnoreCase);

    /// <summary>The text: "Win+Ctrl+Alt+Shift+Key", the modifiers that are there, in the order Windows writes them.</summary>
    public static string Format(Hotkey keys)
    {
        var parts = new List<string>();
        if (keys.Modifiers.HasFlag(HotkeyModifiers.Windows))
        {
            parts.Add("Win");
        }
        if (keys.Modifiers.HasFlag(HotkeyModifiers.Control))
        {
            parts.Add("Ctrl");
        }
        if (keys.Modifiers.HasFlag(HotkeyModifiers.Alt))
        {
            parts.Add("Alt");
        }
        if (keys.Modifiers.HasFlag(HotkeyModifiers.Shift))
        {
            parts.Add("Shift");
        }
        parts.Add(KeyName(keys.Key));
        return string.Join('+', parts);
    }

    /// <summary>Reads the text; null for anything else.</summary>
    public static Hotkey? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }
        // "Num+" ends in its own plus: the key is whatever follows the last modifier.
        var modifiers = HotkeyModifiers.None;
        var rest = text.Trim();
        while (true)
        {
            var plus = rest.IndexOf('+', StringComparison.Ordinal);
            if (plus <= 0 || plus == rest.Length - 1)
            {
                break;
            }
            var modifier = rest[..plus] switch
            {
                var name when name.Equals("Win", StringComparison.OrdinalIgnoreCase) => HotkeyModifiers.Windows,
                var name when name.Equals("Ctrl", StringComparison.OrdinalIgnoreCase) => HotkeyModifiers.Control,
                var name when name.Equals("Alt", StringComparison.OrdinalIgnoreCase) => HotkeyModifiers.Alt,
                var name when name.Equals("Shift", StringComparison.OrdinalIgnoreCase) => HotkeyModifiers.Shift,
                _ => HotkeyModifiers.None,
            };
            if (modifier == HotkeyModifiers.None)
            {
                break;
            }
            modifiers |= modifier;
            rest = rest[(plus + 1)..];
        }
        return KeyCode(rest) is { } key ? new Hotkey(modifiers, key) : null;
    }

    /// <summary>
    /// The key's name: a letter, a digit, F1–F24, Num0–Num9, or one of the names above. A combination can't end with a
    /// key that has none (<see cref="Hotkey.CanEnd"/>).
    /// </summary>
    private static string KeyName(int key) => key switch
    {
        >= 0x30 and <= 0x39 or >= 0x41 and <= 0x5A => ((char)key).ToString(),
        >= 0x60 and <= 0x69 => $"Num{key - 0x60}",
        >= 0x70 and <= 0x87 => $"F{key - 0x6F}",
        _ when Names.TryGetValue(key, out var name) => name,
        _ => throw new UnreachableException($"No name for the key 0x{key:X2}, which a combination can't end with."),
    };

    private static int? KeyCode(string name)
    {
        if (name.Length == 1 && char.ToUpperInvariant(name[0]) is var c && (c is >= 'A' and <= 'Z' or >= '0' and <= '9'))
        {
            return c;
        }
        if (Codes.TryGetValue(name, out var named))
        {
            return named;
        }
        if (name.Length > 1 && (name[0] is 'F' or 'f') && int.TryParse(name.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out var function)
            && function is >= 1 and <= 24)
        {
            return 0x6F + function;
        }
        if (name.StartsWith("Num", StringComparison.OrdinalIgnoreCase) && name.Length == 4 && char.IsAsciiDigit(name[3]))
        {
            return 0x60 + (name[3] - '0');
        }
        return null;
    }
}

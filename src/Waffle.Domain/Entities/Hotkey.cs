namespace Waffle.Domain;

/// <summary>The modifier keys of a combination — the same bits RegisterHotKey takes (MOD_ALT, MOD_CONTROL …).</summary>
[Flags]
public enum HotkeyModifiers
{
    None = 0,
    Alt = 0x1,
    Control = 0x2,
    Shift = 0x4,
    Windows = 0x8,
}

/// <summary>
/// A key combination: modifiers and one key, the key as a Windows virtual-key code. What can be a shortcut is decided
/// here; how a combination is written down — in the settings, on screen — is the outer layers' business.
/// </summary>
public readonly record struct Hotkey(HotkeyModifiers Modifiers, int Key)
{
    public const int Backspace = 0x08;

    /// <summary>The way out — of recording a combination, of the panel. Never the key of a shortcut.</summary>
    public const int Escape = 0x1B;

    public const int Delete = 0x2E;

    /// <summary>
    /// Codes that are never the key of a combination: keys that are only ever part of one or that switch a state, and
    /// codes no keyboard sends as a key of its own — mouse buttons, game pads, and the codes Windows leaves reserved.
    /// </summary>
    private static readonly IReadOnlySet<int> NotAKey = new HashSet<int>(
    [
        0x10, 0x11, 0x12, 0x5B, 0x5C, 0xA0, 0xA1, 0xA2, 0xA3, 0xA4, 0xA5, // Shift, Ctrl, Alt, Win and their sides
        0x14, 0x90, 0x91, // Caps Lock, Num Lock, Scroll Lock
        0x15, 0x16, 0x17, 0x18, 0x19, 0x1A, 0x1C, 0x1D, 0x1E, 0x1F, 0xE5, // the IME's keys (Hangul/English, Hanja, convert …) and its own
        0x5D, // the menu key
        0x01, 0x02, 0x04, 0x05, 0x06, // mouse buttons
        .. Enumerable.Range(0x88, 8), .. Enumerable.Range(0xC3, 24), // UI navigation, game pads
        0xE7, 0xFC, // a character sent as a key, no name
        0x07, 0x0A, 0x0B, 0x0E, 0x0F, 0x5E, 0xB8, 0xB9, 0xE0, 0xE8, .. Enumerable.Range(0x3A, 7), .. Enumerable.Range(0x97, 9), // reserved, unassigned
    ]);

    public bool IsFunctionKey => Key is >= 0x70 and <= 0x87;

    /// <summary>
    /// Whether it can be a shortcut: a key with Ctrl, Alt or Win — Shift alone would take a key away from typing — or
    /// a function key, alone or with any modifier. Esc stays the way out of recording.
    /// </summary>
    public bool IsUsable =>
        !NotAKey.Contains(Key) && Key is > 0 and < 0xFF && Key != Escape
        && (IsFunctionKey || (Modifiers & (HotkeyModifiers.Control | HotkeyModifiers.Alt | HotkeyModifiers.Windows)) != 0);

    /// <summary>Whether <paramref name="key"/> can end a combination being recorded — any key but a modifier or a lock.</summary>
    public static bool CanEnd(int key) => !NotAKey.Contains(key) && key is > 0 and < 0xFF;
}

/// <summary>
/// Where a key combination is kept. A layout's keys are kept under its id, so renaming the layout keeps them and
/// deleting it drops them.
/// </summary>
public abstract record ShortcutSlot
{
    private ShortcutSlot()
    {
    }

    /// <summary>
    /// Opens and closes the grid panel from anywhere. Empty until the user records keys: an unasked-for global hotkey
    /// collides with the user's own.
    /// </summary>
    public sealed record GridPanel : ShortcutSlot;

    public sealed record Layout(Guid Id) : ShortcutSlot;
}

/// <summary>Who has a key combination already.</summary>
public abstract record ShortcutConflict
{
    private ShortcutConflict()
    {
    }

    /// <summary>The grid panel's own shortcut.</summary>
    public sealed record GridPanel : ShortcutConflict;

    /// <summary>Another layout, by its name.</summary>
    public sealed record Layout(string Name) : ShortcutConflict;

    /// <summary>Windows, or another app.</summary>
    public sealed record OtherApp : ShortcutConflict;
}

using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Waffle.Presentation;
using Windows.System;
using Windows.UI.Core;

namespace Waffle.Views;

/// <summary>A combination's keys as they read on the keyboard — the letter keys as the keyboard layout prints them.</summary>
internal static partial class KeyCaps
{
    private const uint MapVkToChar = 2;

    /// <summary>Each key of the combination, modifiers first, as it is printed.</summary>
    public static IReadOnlyList<string> Of(ShortcutKeys keys) => [.. ModifierNames(keys.Modifiers).Append(KeyLabel(keys.Key))];

    /// <summary>The combination as one line of text ("Ctrl+Alt+←").</summary>
    public static string Text(ShortcutKeys keys) => string.Join('+', Of(keys));

    /// <summary>The modifier keys held down now, as the keyboard reports them to this thread.</summary>
    public static ModifierKeys Held()
    {
        static bool Down(VirtualKey key) =>
            InputKeyboardSource.GetKeyStateForCurrentThread(key).HasFlag(CoreVirtualKeyStates.Down);

        var modifiers = ModifierKeys.None;
        if (Down(VirtualKey.Control))
        {
            modifiers |= ModifierKeys.Control;
        }
        if (Down(VirtualKey.Menu))
        {
            modifiers |= ModifierKeys.Alt;
        }
        if (Down(VirtualKey.Shift))
        {
            modifiers |= ModifierKeys.Shift;
        }
        if (Down(VirtualKey.LeftWindows) || Down(VirtualKey.RightWindows))
        {
            modifiers |= ModifierKeys.Windows;
        }
        return modifiers;
    }

    private static string KeyLabel(int key)
    {
        switch (key)
        {
            case 0x25:
                return "←";
            case 0x26:
                return "↑";
            case 0x27:
                return "→";
            case 0x28:
                return "↓";
        }
        // A punctuation key prints differently from one layout to the next: ask the layout.
        if (key is >= 0xBA and <= 0xE2 && MapVirtualKeyW((uint)key, MapVkToChar) is var mapped && (mapped & 0x7FFFFFFF) is var c && c > 0x20)
        {
            return char.ToUpperInvariant((char)c).ToString();
        }
        return KeyName(key);
    }

    /// <summary>The modifiers as their keys are labelled, in the order Windows writes them.</summary>
    private static IEnumerable<string> ModifierNames(ModifierKeys modifiers)
    {
        if (modifiers.HasFlag(ModifierKeys.Windows))
        {
            yield return "Win";
        }
        if (modifiers.HasFlag(ModifierKeys.Control))
        {
            yield return "Ctrl";
        }
        if (modifiers.HasFlag(ModifierKeys.Alt))
        {
            yield return "Alt";
        }
        if (modifiers.HasFlag(ModifierKeys.Shift))
        {
            yield return "Shift";
        }
    }

    /// <summary>
    /// A key's name on its cap: a letter, a digit, F1–F24, Num0–Num9, a named key; else its code. The same in every
    /// language — its numbers are written without the user's (<see cref="CultureInfo.InvariantCulture"/>).
    /// </summary>
    private static string KeyName(int key) => key switch
    {
        >= 0x30 and <= 0x39 or >= 0x41 and <= 0x5A => ((char)key).ToString(),
        >= 0x60 and <= 0x69 => string.Create(CultureInfo.InvariantCulture, $"Num{key - 0x60}"),
        >= 0x70 and <= 0x87 => string.Create(CultureInfo.InvariantCulture, $"F{key - 0x6F}"),
        _ when Names.TryGetValue(key, out var name) => name,
        _ => string.Create(CultureInfo.InvariantCulture, $"VK{key:X2}"),
    };

    /// <summary>The keys with a name of their own beyond a letter or a digit.</summary>
    private static readonly IReadOnlyDictionary<int, string> Names = new Dictionary<int, string>
    {
        [0x08] = "Backspace",
        [0x09] = "Tab",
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
        [0x2C] = "PrintScreen",
        [0x2D] = "Insert",
        [0x2E] = "Delete",
        [0x6A] = "Num*",
        [0x6B] = "Num+",
        [0x6D] = "Num-",
        [0x6E] = "Num.",
        [0x6F] = "Num/",
        [0xBA] = ";",
        [0xBB] = "=",
        [0xBC] = ",",
        [0xBD] = "-",
        [0xBE] = ".",
        [0xBF] = "/",
        [0xC0] = "`",
        [0xDB] = "[",
        [0xDC] = "\\",
        [0xDD] = "]",
        [0xDE] = "'",
    };

    [LibraryImport("user32.dll")]
    private static partial uint MapVirtualKeyW(uint code, uint mapType);
}

/// <summary>
/// The field that records a key combination (<see cref="ShortcutRecorderModel"/>): the keys as caps, the prompt while it
/// records, the invitation to record — and, under it, why a combination wasn't taken.
/// </summary>
internal sealed class HotkeyRecorder
{
    private readonly ShortcutRecorderModel model;
    private readonly StackPanel root = new() { Spacing = 4 };
    private readonly Button field = new() { MinWidth = 160, MinHeight = 32, HorizontalContentAlignment = HorizontalAlignment.Left };
    private readonly Button clear;
    private readonly TextBlock problem = Ui.Caption("");
    private readonly string name;
    private readonly Strings words;

    /// <param name="name">What it records, for screen readers.</param>
    public HotkeyRecorder(Strings words, ShortcutRecorderModel model, string name)
    {
        this.words = words;
        this.model = model;
        this.name = name;
        clear = Ui.IconButton(Glyphs.Close, words.T("Clear Shortcut"));
        clear.Click += (_, _) => model.Clear();
        field.Click += (_, _) => model.Click();
        field.PreviewKeyDown += (_, args) => args.Handled = model.KeyDown(KeyCaps.Held(), (int)args.Key) || args.Handled;
        field.LostFocus += (_, _) => model.StopRecording();
        problem.Visibility = Visibility.Collapsed;
        problem.Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SystemFillColorCriticalBrush"];
        var line = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { field, clear } };
        line.FlowDirection = FlowDirection.LeftToRight;
        root.Children.Add(line);
        root.Children.Add(problem);
        var recording = false;
        model.PropertyChanged += (_, _) =>
        {
            Show();
            // Recording takes the keyboard, so the keys go to the field.
            if (model.IsRecording && !recording)
            {
                _ = field.Focus(FocusState.Programmatic);
            }
            recording = model.IsRecording;
        };
        Show();
    }

    public FrameworkElement Root => root;

    /// <summary>The keys as caps, the prompt while recording, or the invitation to record — and the problem, if there is one.</summary>
    private void Show()
    {
        if (model.Problem is { } refused)
        {
            Ui.Wrapped(problem, Shortcuts.Refusal(words, refused));
            problem.Visibility = Visibility.Visible;
        }
        else
        {
            problem.Visibility = Visibility.Collapsed;
        }
        clear.Visibility = model.CanClear ? Visibility.Visible : Visibility.Collapsed;
        if (model.IsRecording)
        {
            field.Content = Ui.Text(words.T("Press Shortcut"), "SecondaryTextStyle");
            AutomationProperties.SetName(field, $"{name}: {words.T("Press Shortcut")}");
            return;
        }
        if (model.Value is not { } keys)
        {
            field.Content = Ui.Text(words.T("Record Shortcut"), "SecondaryTextStyle");
            AutomationProperties.SetName(field, $"{name}: {words.T("Record Shortcut")}");
            return;
        }
        var caps = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
        foreach (var cap in KeyCaps.Of(keys))
        {
            caps.Children.Add(new Border
            {
                Style = Styles.Get("KeyCapBorderStyle"),
                Child = new TextBlock { Text = cap, FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center },
            });
        }
        field.Content = caps;
        AutomationProperties.SetName(field, $"{name}: {KeyCaps.Text(keys)}");
    }
}

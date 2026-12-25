using System.Runtime.InteropServices;
using CommunityToolkit.WinUI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Waffle.Geometry;
using Waffle.Presentation;
using Windows.UI;

namespace Waffle.Views;

/// <summary>Small pieces the windows are built from.</summary>
public static partial class Ui
{
    /// <summary>The system's critical colour (SystemFillColorCritical) in the light theme and the dark.</summary>
    private static readonly IReadOnlyList<(string Theme, Color Red)> CriticalReds =
    [
        ("Light", Color.FromArgb(255, 0xC4, 0x2B, 0x1C)),
        ("Dark", Color.FromArgb(255, 0xFF, 0x99, 0xA4)),
    ];

    /// <summary>
    /// Text that reads the way its place does (<see cref="FrameworkElement.FlowDirection"/>), not the way its first letter
    /// does — XAML's default. Text that wraps keeps its Korean words whole (<see cref="Wrapped"/>).
    /// </summary>
    public static TextBlock Text(string text, string style = "BodyTextBlockStyle", bool wrap = false)
    {
        var block = new TextBlock
        {
            Style = Styles.Get(style),
            TextWrapping = wrap ? TextWrapping.WrapWholeWords : TextWrapping.NoWrap,
            TextReadingOrder = TextReadingOrder.UseFlowDirection,
        };
        if (wrap)
        {
            Wrapped(block, text);
        }
        else
        {
            block.Text = text;
        }
        return block;
    }

    /// <summary>
    /// Text that wraps, set or set again: its Korean lines break at spaces only (<see cref="KoreanLines"/>), and what is read
    /// aloud — its name — is the text as written.
    /// </summary>
    public static void Wrapped(TextBlock block, string text)
    {
        var shown = KoreanLines.KeepWordsTogether(text);
        block.Text = shown;
        if (ReferenceEquals(shown, text))
        {
            block.ClearValue(AutomationProperties.NameProperty);
        }
        else
        {
            AutomationProperties.SetName(block, text);
        }
    }

    /// <summary>
    /// A notice bar's title and message, set or set again: their Korean lines break at spaces only (<see cref="KoreanLines"/>),
    /// and what is read aloud — the bar's name — is the title as written.
    /// </summary>
    public static void Wrapped(InfoBar bar, string title, string? message = null)
    {
        bar.Title = KoreanLines.KeepWordsTogether(title);
        bar.Message = message is null ? null : KoreanLines.KeepWordsTogether(message);
        AutomationProperties.SetName(bar, title);
    }

    /// <summary>Small, dimmed text that wraps.</summary>
    public static TextBlock Caption(string text) => Text(text, "CaptionDimTextStyle", wrap: true);

    public static FontIcon Icon(string glyph, double size = 16) => new() { Glyph = glyph, FontSize = size };

    /// <summary>A section's name in a settings pane.</summary>
    public static TextBlock SectionHeader(string title) => Text(title, "SectionHeaderTextStyle");

    /// <summary>A note under a section's cards.</summary>
    public static TextBlock Footer(string text)
    {
        var footer = Caption(text);
        footer.Margin = new Thickness(1, 6, 0, 0);
        return footer;
    }

    /// <summary>One setting as the Windows 11 apps show it: its icon, its name, a line on what it does, its control on the right.</summary>
    public static SettingsCard Card(string? glyph, string header, string? description, object? content) =>
        Card(glyph is null ? null : Icon(glyph), header, description, content);

    public static SettingsCard Card(IconElement? icon, string header, string? description, object? content)
    {
        var shown = Wrapping(header);
        var card = new SettingsCard { Header = shown, Content = content };
        // The card names its control after its header only when the header is a string; a Korean header is a text of its
        // own (Wrapped), so the control is named here — after the header as written — as the card would have. A button keeps
        // the name of what it says, as in the card.
        if (shown is not string && content is DependencyObject control and not ButtonBase
            && string.IsNullOrEmpty(AutomationProperties.GetName(control)))
        {
            AutomationProperties.SetName(control, header);
        }
        if (icon is not null)
        {
            card.HeaderIcon = icon;
        }
        if (description is not null)
        {
            card.Description = Wrapping(description);
        }
        return card;
    }

    /// <summary>
    /// A card's header or its line on what it does, both of which wrap — Korean in a text of its own, so its words stay whole
    /// (<see cref="Wrapped"/>); anything else as it is.
    /// </summary>
    private static object Wrapping(string text)
    {
        if (ReferenceEquals(KoreanLines.KeepWordsTogether(text), text))
        {
            return text;
        }
        var block = new TextBlock { TextWrapping = TextWrapping.WrapWholeWords };
        Wrapped(block, text);
        return block;
    }

    /// <summary>A button with nothing but an icon, its name for screen readers and as its tooltip.</summary>
    public static Button IconButton(string glyph, string name, double size = 12)
    {
        var button = new Button { Content = Icon(glyph, size), Style = Styles.Get("SubtleButtonStyle") };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(button, name);
        ToolTipService.SetToolTip(button, name);
        return button;
    }

    /// <summary>A settings pane: a scrolling column, as wide as reads well, under the pane's name.</summary>
    public static (ScrollViewer Root, StackPanel Column) Page(string title)
    {
        var column = new StackPanel { Spacing = 4, MaxWidth = 1000, Margin = new Thickness(32, 0, 32, 32) };
        var heading = Text(title, "TitleTextBlockStyle");
        heading.Margin = new Thickness(1, 24, 0, 4);
        column.Children.Add(heading);
        var root = new ScrollViewer
        {
            Content = column,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        return (root, column);
    }

    /// <summary>The theme's text colour at <paramref name="alpha"/> — what the drawn grids are made of, as on macOS.</summary>
    public static SolidColorBrush Primary(bool dark, double alpha)
    {
        var level = dark ? (byte)255 : (byte)0;
        return new SolidColorBrush(Color.FromArgb((byte)Math.Round(alpha * 255), level, level, level));
    }

    public static SolidColorBrush Accent(bool dark) => new(Themes.Accent(dark));

    /// <summary>
    /// A button that starts something that can't be undone, its text in the system's critical red — as macOS reddens
    /// it. Set as the button's own resources, so the red stays under the pointer and while pressed.
    /// </summary>
    public static Button Destructive(Button button)
    {
        foreach (var (theme, red) in CriticalReds)
        {
            var brush = new SolidColorBrush(red);
            button.Resources.ThemeDictionaries[theme] = new ResourceDictionary
            {
                ["ButtonForeground"] = brush,
                ["ButtonForegroundPointerOver"] = brush,
                ["ButtonForegroundPressed"] = brush,
            };
        }
        return button;
    }

    /// <summary>
    /// The button that does it: filled in the critical red with white text, with an accent button's states — a little
    /// lighter under the pointer and deeper pressed — so it never turns into a plain white button.
    /// </summary>
    public static Button DestructiveFilled(Button button)
    {
        var red = CriticalReds[0].Red;
        SolidColorBrush Red(double alpha) => new(Color.FromArgb((byte)Math.Round(alpha * 255), red.R, red.G, red.B));
        SolidColorBrush White(double alpha) => new(Color.FromArgb((byte)Math.Round(alpha * 255), 255, 255, 255));
        button.Style = Styles.Get("AccentButtonStyle");
        button.Resources["AccentButtonBackground"] = Red(1);
        button.Resources["AccentButtonBackgroundPointerOver"] = Red(0.9);
        button.Resources["AccentButtonBackgroundPressed"] = Red(0.8);
        button.Resources["AccentButtonForeground"] = White(1);
        button.Resources["AccentButtonForegroundPointerOver"] = White(1);
        button.Resources["AccentButtonForegroundPressed"] = White(0.7);
        return button;
    }

    public static bool IsDark(FrameworkElement element) => element.ActualTheme == ElementTheme.Dark;

    /// <summary>Says no — a key that can't be used, a placement that didn't happen.</summary>
    public static void Beep() => _ = MessageBeep(0);

    /// <summary>
    /// Opens a page in the browser, as a hyperlink does: Windows' launcher hands it to the user's browser. A button that
    /// opens a link, for where a link-styled control would not look like the buttons it stands with.
    /// </summary>
    public static void OpenLink(Uri url) => _ = Windows.System.Launcher.LaunchUriAsync(url);

    /// <summary>The main screen's shape (height ÷ width), within reason — what the editors' grids take.</summary>
    public static double MainScreenAspect()
    {
        var width = GetSystemMetrics(0);
        var height = GetSystemMetrics(1);
        return width > 0 && height > 0 ? Math.Clamp((double)height / width, 0.4, 1.0) : 0.625;
    }

    /// <summary>The grid an editor draws on, <paramref name="width"/> wide, in the main screen's shape.</summary>
    public static Size EditorGridSize(double width) =>
        new(width, Math.Clamp(Math.Round(width * MainScreenAspect()), 160, 260));

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool MessageBeep(uint type);

    [LibraryImport("user32.dll")]
    private static partial int GetSystemMetrics(int index);
}

/// <summary>The presentation's "no", as the system's sound.</summary>
public sealed class SystemBeep : IFailureFeedback
{
    public void SayNo() => Ui.Beep();
}

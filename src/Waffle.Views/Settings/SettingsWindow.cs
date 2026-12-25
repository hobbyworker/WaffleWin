using System.ComponentModel;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Waffle.Presentation;
using Windows.Graphics;

namespace Waffle.Views;

/// <summary>A settings pane from outside the repository, its title already in the interface's language.</summary>
public sealed record ExtraPane(string Id, string Title, string Glyph, Func<UIElement> Content);

/// <summary>Panes from outside the repository — a build that has none simply has fewer panes.</summary>
public interface IExtraPaneProvider
{
    IReadOnlyList<ExtraPane> Panes(ExtraPaneContext context);

    /// <summary>Every key these panes keep a value under — their settings open these and no other.</summary>
    IReadOnlyCollection<string> KeptKeys { get; }

    /// <summary>The text settings of these panes that Export Settings carries.</summary>
    IReadOnlyCollection<string> ArchivedTextKeys { get; }
}

/// <summary>
/// The values a pane from outside the repository keeps for itself, under the keys its provider lists
/// (<see cref="IExtraPaneProvider.KeptKeys"/>) — in the app's settings file, so Export Settings carries those it names
/// (<see cref="IExtraPaneProvider.ArchivedTextKeys"/>) and Reset All Settings clears them. Only those keys open; the app
/// itself never reads them.
/// </summary>
public interface IExtraPaneSettings
{
    string? GetString(string key);

    void SetString(string key, string value);

    bool? GetBool(string key);

    void SetBool(string key, bool value);

    int? GetInt(string key);

    void SetInt(string key, int value);

    void Remove(string key);
}

/// <summary>
/// What the windows keep for themselves between runs — the Settings pane open last — under the keys they list
/// (<see cref="SettingsWindow.KeptKeys"/>), in the app's settings file: the composition root connects it to the file,
/// those keys only. Nothing but the windows reads it.
/// </summary>
public interface IWindowSettings
{
    string? GetString(string key);

    void SetString(string key, string value);
}

/// <summary>
/// What an extra pane may know: the app's name — the brand's, and as the interface's language writes it — its version,
/// the site's home page in the interface's language as it is shared (null when the build names no site), the interface's
/// language, a place for its own values, and the Settings window's handle (for the system's dialogs — zero while it is
/// closed).
/// </summary>
public sealed record ExtraPaneContext(
    string Name,
    string DisplayName,
    string Version,
    Uri? SharedHomePage,
    string Language,
    IExtraPaneSettings Settings,
    Func<nint> Window);

/// <summary>Everything the Settings window shows and changes, given by the composition root.</summary>
public sealed class SettingsContext
{
    /// <summary>The interface's words, and which way they are written.</summary>
    public required Strings Words { get; init; }

    public required AppInfo Info { get; init; }

    public required GeneralSettingsViewModel General { get; init; }

    public required InterfaceSettingsViewModel Interface { get; init; }

    public required GridSettingsViewModel Grid { get; init; }

    public required CornerPaletteSettingsViewModel Corner { get; init; }

    public required LayoutShortcutsViewModel Layouts { get; init; }

    /// <summary>The developer log, and its window — Settings ▸ Developer turns it on and opens it.</summary>
    public required DeveloperLog DeveloperLog { get; init; }

    public required LogWindowOpener LogWindow { get; init; }

    /// <summary>A feature from outside the repository — none in a build without one: its cards, buttons and notice.</summary>
    public IExtraFeature? ExtraFeature { get; init; }

    public IReadOnlyList<ExtraPane> ExtraPanes { get; init; } = [];

    /// <summary>Where the window keeps the pane it showed last.</summary>
    public required IWindowSettings WindowSettings { get; init; }
}

/// <summary>
/// The Settings window, made the first time it is asked for and again after it was closed — the tray's menu, the panel's
/// gear, a second copy of the app and the first launch all open it here.
/// </summary>
public sealed class SettingsWindowOpener(SettingsContext context)
{
    private SettingsWindow? window;

    /// <summary>The window while it is open, else null.</summary>
    public SettingsWindow? Window => window;

    /// <summary>The window's handle, for the system's dialogs over it — zero while it is closed.</summary>
    public nint Handle => window is { } open ? WinRT.Interop.WindowNative.GetWindowHandle(open) : 0;

    /// <summary>Opens the window — or brings it forward — on <paramref name="pane"/>, or where it was last.</summary>
    public void Open(string? pane = null)
    {
        if (window is null)
        {
            window = new SettingsWindow(context);
            window.Closed += (_, _) => window = null;
        }
        window.Open(pane);
    }

    public void Close() => window?.Close();
}

/// <summary>
/// Settings: a sidebar with the everyday panes on top, then About and the panes from outside. Each pane is a column of
/// cards, as the Windows 11 apps lay theirs out. What changes here is saved at once; what changes elsewhere — the
/// panel's own switches — shows here at once.
/// </summary>
public sealed partial class SettingsWindow : Window
{
    /// <summary>
    /// Where the pane open last is kept — the macOS edition's name for it, so the settings file reads the same on both.
    /// Change it and the pane people had open is forgotten.
    /// </summary>
    private const string PaneKey = "preferenceTab";

    /// <summary>The keys the windows keep their own values under (<see cref="IWindowSettings"/>).</summary>
    public static IReadOnlyCollection<string> KeptKeys => [PaneKey, LogWindowOpener.AlwaysOnTopKey];

    private static readonly IReadOnlyList<(string Id, string Title, string Glyph)> Primary =
    [
        ("general", "General", Glyphs.Settings),
        ("grid", "Grid", Glyphs.Grid),
        ("margins", "Margins", Glyphs.Margins),
        ("shortcuts", "Shortcuts", Glyphs.Keyboard),
        ("cornerPalette", "Corner", Glyphs.Corner),
        ("ui", "UI", Glyphs.Personalize),
    ];

    private readonly SettingsContext context;
    private readonly Bindings bindings = new();
    private readonly Grid root = new();
    private readonly NavigationView navigation;
    private readonly Dictionary<string, UIElement> panes = [];
    private readonly DialogHost dialogs;

    public SettingsWindow(SettingsContext context)
    {
        this.context = context;
        var words = context.Words;
        dialogs = new DialogHost(words, root, WinRT.Interop.WindowNative.GetWindowHandle(this));
        root.FlowDirection = words.Flow;
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(48) });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

        // The title bar: the app's icon and name, where Windows' own would be — on the left in every language, as in the
        // log window's system title bar. The window's caption buttons stay on the right even when the content mirrors.
        var titleBar = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            // On both sides: the window around it may run either way, and the margin follows that way, not this one's.
            Margin = new Thickness(16, 0, 16, 0),
            VerticalAlignment = VerticalAlignment.Center,
            FlowDirection = FlowDirection.LeftToRight,
        };
        if (context.Info.IconPath is { } icon)
        {
            titleBar.Children.Add(new Image { Source = new BitmapImage(new Uri(icon)), Width = 16, Height = 16 });
        }
        titleBar.Children.Add(Ui.Text(context.Info.Name, "CaptionTextBlockStyle"));
        root.Children.Add(titleBar);

        navigation = new NavigationView
        {
            PaneDisplayMode = NavigationViewPaneDisplayMode.Left,
            IsBackButtonVisible = NavigationViewBackButtonVisible.Collapsed,
            IsSettingsVisible = false,
            IsPaneToggleButtonVisible = false,
            OpenPaneLength = 220,
            AlwaysShowHeader = false,
        };
        foreach (var (id, title, glyph) in Primary)
        {
            navigation.MenuItems.Add(Item(id, words.T(title), glyph));
        }
        navigation.MenuItems.Add(new NavigationViewItemSeparator());
        navigation.MenuItems.Add(Item("developer", words.T("Developer"), Glyphs.Developer));
        navigation.MenuItems.Add(Item("about", words.T("About"), Glyphs.Info));
        foreach (var extra in context.ExtraPanes)
        {
            navigation.MenuItems.Add(Item(extra.Id, extra.Title, extra.Glyph));
        }
        navigation.SelectionChanged += (_, args) =>
        {
            if (args.SelectedItem is NavigationViewItem { Tag: string id })
            {
                ShowPane(id);
            }
        };
        Grid.SetRow(navigation, 1);
        root.Children.Add(navigation);
        Content = root;

        Title = context.Info.Name;
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(titleBar);
        SystemBackdrop = new MicaBackdrop();
        if (context.Info.WindowIconPath is { } windowIcon)
        {
            AppWindow.SetIcon(windowIcon);
        }
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsMaximizable = false;
            presenter.PreferredMinimumWidth = 760;
            presenter.PreferredMinimumHeight = 520;
        }
        this.WhenClosed(bindings.Dispose);
        ShowTheme();
        bindings.On(context.Interface, ShowTheme);
    }

    /// <summary>Opens the window — or brings it forward — on <paramref name="pane"/>, or where it was last.</summary>
    public void Open(string? pane = null)
    {
        var items = navigation.MenuItems.OfType<NavigationViewItem>().ToList();
        var id = SettingsPanes.Shown(pane ?? context.WindowSettings.GetString(PaneKey), [.. items.Select(each => (string)each.Tag)]);
        navigation.SelectedItem = items.First(each => (string)each.Tag == id);
        if (!AppWindow.IsVisible)
        {
            var scale = Math.Max(1, (Content as FrameworkElement)?.XamlRoot?.RasterizationScale ?? DisplayScale());
            AppWindow.Resize(new SizeInt32((int)(940 * scale), (int)(680 * scale)));
            Center();
        }
        Activate();
        WindowForeground.Bring(this);
    }

#if DEBUG
    /// <summary>
    /// For the debug screenshots: opens one of the window's dialogs, as its button would — or, with <c>click=</c>, presses
    /// the first button whose screen-reader name, or else its text, starts with what follows.
    /// </summary>
    public void OpenDialog(string name)
    {
        // click:<name> — the button a screen reader calls by that name, pressed.
        if (name.StartsWith("click=", StringComparison.Ordinal))
        {
            var wanted = name["click=".Length..];
            var button = Descendants(root).OfType<Button>().FirstOrDefault(each =>
                (Microsoft.UI.Xaml.Automation.AutomationProperties.GetName(each) is { Length: > 0 } spoken ? spoken : each.Content as string ?? "")
                    .StartsWith(wanted, StringComparison.Ordinal));
            if (button is not null)
            {
                new Microsoft.UI.Xaml.Automation.Peers.ButtonAutomationPeer(button).Invoke();
            }
            return;
        }
        _ = name switch
        {
            "new-layout" => Editors.EditLayoutAsync(dialogs, context.Layouts, null),
            "new-place" => context.Corner.NewPlace(PaletteSpot.TopLeft) is { } editor ? Editors.EditPlaceAsync(dialogs, editor) : Task.CompletedTask,
            "reset" => ResetDialog.ShowAsync(dialogs, context.Info.Name, context.General.ResetHold, () => { }),
            "licenses" => LicensesDialog.ShowAsync(dialogs, context.Info),
            _ => Task.CompletedTask,
        };
    }
#endif

#if DEBUG
    private static IEnumerable<DependencyObject> Descendants(DependencyObject parent)
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
        {
            var child = VisualTreeHelper.GetChild(parent, index);
            yield return child;
            foreach (var descendant in Descendants(child))
            {
                yield return descendant;
            }
        }
    }
#endif

    private static NavigationViewItem Item(string id, string title, string glyph) =>
        new() { Content = title, Tag = id, Icon = Ui.Icon(glyph) };

    private void ShowPane(string id)
    {
        if (!panes.TryGetValue(id, out var pane))
        {
            pane = id switch
            {
                "general" => new GeneralPane(context, bindings, dialogs).Root,
                "grid" => GridPane.Create(context, bindings),
                "margins" => MarginsPane.Create(context, bindings),
                "shortcuts" => new ShortcutsPane(context, bindings, dialogs).Root,
                "cornerPalette" => new CornerPane(context, bindings, dialogs).Root,
                "ui" => InterfacePane.Create(context, dialogs),
                "developer" => new DeveloperPane(context).Root,
                "about" => new AboutPane(context, dialogs).Root,
                _ => context.ExtraPanes.FirstOrDefault(extra => extra.Id == id)?.Content() ?? new Grid(),
            };
            panes[id] = pane;
        }
        navigation.Content = pane;
        context.WindowSettings.SetString(PaneKey, id);
    }

    private void ShowTheme()
    {
        var theme = Themes.Element(context.Interface.Appearance);
        root.RequestedTheme = theme;
        AppWindow.TitleBar.PreferredTheme = Themes.TitleBar(theme);
    }

    private double DisplayScale() => WindowForeground.Scale(this);

    /// <summary>In the middle of the screen the pointer is on.</summary>
    private void Center()
    {
        var area = DisplayArea.GetFromPoint(WindowForeground.Pointer(), DisplayAreaFallback.Primary).WorkArea;
        var size = AppWindow.Size;
        AppWindow.Move(new PointInt32(area.X + ((area.Width - size.Width) / 2), area.Y + ((area.Height - size.Height) / 2)));
    }
}

/// <summary>
/// Keeps controls in step with the view models: whatever a view model says changed — in the panel, in another pane —
/// the controls bound to it show again. Gone with the window.
/// </summary>
internal sealed class Bindings : IDisposable
{
    private readonly List<Action> undo = [];

    /// <summary>Calls <paramref name="update"/> whenever <paramref name="source"/> says something changed.</summary>
    public void On(INotifyPropertyChanged source, Action update)
    {
        void Changed(object? sender, PropertyChangedEventArgs args) => update();
        source.PropertyChanged += Changed;
        undo.Add(() => source.PropertyChanged -= Changed);
    }

    /// <summary>Calls <paramref name="update"/> whenever an event fires — one <paramref name="add"/> and <paramref name="remove"/> attach to.</summary>
    public void When(Action<Action> add, Action<Action> remove, Action update)
    {
        add(update);
        undo.Add(() => remove(update));
    }

    /// <summary>A switch that shows a setting and changes it.</summary>
    public ToggleSwitch Toggle(INotifyPropertyChanged source, Func<bool> get, Action<bool> set)
    {
        var toggle = new ToggleSwitch { IsOn = get(), MinWidth = 0 };
        var applying = false;
        toggle.Toggled += (_, _) =>
        {
            if (!applying)
            {
                set(toggle.IsOn);
            }
        };
        On(source, () =>
        {
            applying = true;
            toggle.IsOn = get();
            applying = false;
        });
        return toggle;
    }

    /// <summary>A slider that shows a setting and changes it.</summary>
    public void Slider(Slider slider, INotifyPropertyChanged source, Func<double> get, Action<double> set)
    {
        var applying = false;
        slider.Value = get();
        slider.ValueChanged += (_, args) =>
        {
            if (!applying)
            {
                set(args.NewValue);
            }
        };
        On(source, () =>
        {
            applying = true;
            slider.Value = get();
            applying = false;
        });
    }

    public void Dispose()
    {
        foreach (var each in undo)
        {
            each();
        }
        undo.Clear();
    }
}

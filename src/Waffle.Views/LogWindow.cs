using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Waffle.Presentation;
using Windows.Graphics;
using Windows.Storage.Pickers;

namespace Waffle.Views;

/// <summary>
/// The log window, made the first time it is asked for and kept while open. Settings ▸ Developer opens it; turning
/// developer mode off closes it.
/// </summary>
/// <param name="fileStem">The app's file name, which a saved copy's suggested name starts with.</param>
/// <param name="theme">The theme the windows are in now.</param>
/// <param name="settings">Where the window keeps whether it stays on top.</param>
public sealed class LogWindowOpener(
    DeveloperLog log, Strings words, string appName, string fileStem, string? iconPath, Func<ElementTheme> theme,
    IWindowSettings settings)
{
    /// <summary>Whether the log window stays above other apps' windows — the macOS edition's name for it.</summary>
    public const string AlwaysOnTopKey = "developerMode.logWindow.alwaysOnTop";

    private LogWindow? window;

    /// <summary>The window while it is open, else null.</summary>
    public Window? Window => window;

    /// <summary>Whether the log window stays above other apps' windows. Settings ▸ Developer and the window's bar show it alike.</summary>
    public bool AlwaysOnTop
    {
        get => settings.GetString(AlwaysOnTopKey) == "true";
        set
        {
            settings.SetString(AlwaysOnTopKey, value ? "true" : "false");
            window?.KeepOnTop(value);
        }
    }

    public void Open()
    {
        if (window is null)
        {
            window = new LogWindow(this, log, words, appName, fileStem, iconPath, theme());
            window.Closed += (_, _) => window = null;
        }
        window.Activate();
    }

    public void Close() => window?.Close();
}

/// <summary>
/// The developer log's window: the rows with their times in a selectable monospaced column, a search on top, and below
/// it Quick Options (Always on top) and Save Log…, Jump to latest and Clear Log. Follows the newest line while the list
/// is at its end; scrolling up lets go, scrolling back down takes hold again.
/// </summary>
internal sealed partial class LogWindow : Window
{
    /// <summary>Within this many pixels of the end still counts as the end.</summary>
    private const double EndTolerance = 24;

    /// <summary>Rows as close as lines of text — a list's own rows are taller, for touch.</summary>
    private const string RowStyle =
        "<Style xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" TargetType=\"ListViewItem\">" +
        "<Setter Property=\"MinHeight\" Value=\"0\" /><Setter Property=\"Padding\" Value=\"12,0,12,0\" /></Style>";

    private const string Template =
        "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">" +
        "<TextBlock Text=\"{Binding}\" TextWrapping=\"Wrap\" IsTextSelectionEnabled=\"True\" " +
        "FontFamily=\"Cascadia Mono, Consolas\" FontSize=\"13\" Margin=\"0,2,0,2\" /></DataTemplate>";

    private readonly LogWindowOpener opener;
    private readonly DeveloperLog log;
    private readonly Strings words;
    private readonly string fileStem;
    private readonly TextBox search;
    private readonly ListView list;
    private readonly TextBlock empty;
    private readonly Button save;
    private readonly Button jump;
    private readonly Button clear;
    private readonly DialogHost dialogs;
    private IReadOnlyList<DeveloperLogRow> shown = [];
    private ScrollViewer? scroller;
    private bool atEnd = true;

    public LogWindow(LogWindowOpener opener, DeveloperLog log, Strings words, string appName, string fileStem,
                     string? iconPath, ElementTheme theme)
    {
        this.opener = opener;
        this.log = log;
        this.words = words;
        this.fileStem = fileStem;

        var root = new Grid { RequestedTheme = theme, FlowDirection = words.Flow };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        search = new TextBox { PlaceholderText = words.T("Search log"), Margin = new Thickness(12, 8, 12, 8) };
        search.TextChanged += (_, _) => Show();
        root.Children.Add(search);

        list = new ListView
        {
            SelectionMode = ListViewSelectionMode.None,
            IsItemClickEnabled = false,
            Padding = new Thickness(4, 4, 4, 8),
            ItemTemplate = (DataTemplate)XamlReader.Load(Template),
            ItemContainerStyle = (Style)XamlReader.Load(RowStyle),
        };
        empty = Ui.Text("", "BodyTextBlockStyle");
        empty.HorizontalAlignment = HorizontalAlignment.Center;
        empty.Margin = new Thickness(0, 20, 0, 0);
        empty.Opacity = 0.6;
        var middle = new Grid();
        middle.Children.Add(list);
        middle.Children.Add(empty);
        Grid.SetRow(middle, 1);
        root.Children.Add(middle);

        var onTop = new CheckBox { Content = words.T("Always on top"), IsChecked = opener.AlwaysOnTop };
        ToolTipService.SetToolTip(onTop, words.T("Keeps the log window above other apps' windows so nothing covers it."));
        onTop.Click += (_, _) => opener.AlwaysOnTop = onTop.IsChecked == true;
        var options = new Expander
        {
            Header = words.T("Quick Options"),
            Content = onTop,
            IsExpanded = true,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(12, 4, 12, 0),
        };
        Grid.SetRow(options, 2);
        root.Children.Add(options);

        save = new Button { Content = words.T("Save Log…") };
        save.Click += async (_, _) => await SaveAsync();
        jump = new Button { Content = words.T("Jump to latest"), IsEnabled = false };
        jump.Click += (_, _) => ScrollToEnd();
        clear = new Button { Content = words.T("Clear Log") };
        clear.Click += (_, _) => log.Clear();
        var buttons = new Grid { Margin = new Thickness(12, 8, 12, 12), ColumnSpacing = 8 };
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.Children.Add(save);
        Grid.SetColumn(jump, 2);
        buttons.Children.Add(jump);
        Grid.SetColumn(clear, 3);
        buttons.Children.Add(clear);
        Grid.SetRow(buttons, 3);
        root.Children.Add(buttons);

        Content = root;
        dialogs = new DialogHost(words, root, WinRT.Interop.WindowNative.GetWindowHandle(this));
        // "<app> Log", not "Log": the taskbar tells it from other apps' logs.
        Title = words.T("%@ Log", appName);
        SystemBackdrop = new MicaBackdrop();
        AppWindow.TitleBar.PreferredTheme = Themes.TitleBar(theme);
        if (iconPath is not null)
        {
            AppWindow.SetIcon(iconPath);
        }
        var scale = WindowForeground.Scale(this);
        AppWindow.Resize(new SizeInt32((int)(640 * scale), (int)(480 * scale)));
        KeepOnTop(opener.AlwaysOnTop);

        log.RowsChanged += RowsChanged;
        this.WhenClosed(() => log.RowsChanged -= RowsChanged);
        list.Loaded += (_, _) =>
        {
            scroller = FindScroller(list);
            if (scroller is not null)
            {
                scroller.ViewChanged += (_, _) => FollowEnd();
            }
            ScrollToEnd();
        };
        Show();
    }

    /// <summary>Keeps the window above other apps' windows while <paramref name="on"/>.</summary>
    public void KeepOnTop(bool on)
    {
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsAlwaysOnTop = on;
        }
    }

    private void RowsChanged()
    {
        var follow = atEnd;
        Show();
        if (follow)
        {
            ScrollToEnd();
        }
    }

    /// <summary>The rows the search keeps — every row while it is empty — and what shows when there are none.</summary>
    private void Show()
    {
        shown = log.RowsMatching(search.Text);
        list.ItemsSource = shown.Select(log.Shown).ToList();
        empty.Text = search.Text.Length == 0 ? words.T("No log entries yet.") : words.T("No matching entries.");
        empty.Visibility = shown.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        save.IsEnabled = shown.Count > 0;
        clear.IsEnabled = log.Rows.Count > 0;
    }

    private void ScrollToEnd()
    {
        if (list.Items.Count > 0)
        {
            list.ScrollIntoView(list.Items[^1]);
        }
        atEnd = true;
        jump.IsEnabled = false;
    }

    private void FollowEnd()
    {
        if (scroller is null)
        {
            return;
        }
        atEnd = scroller.VerticalOffset >= scroller.ScrollableHeight - EndTolerance;
        jump.IsEnabled = !atEnd;
    }

    /// <summary>Saves the rows shown — the search's, when there is one: what is saved is what is seen.</summary>
    private async Task SaveAsync()
    {
        var rows = shown;
        if (rows.Count == 0)
        {
            return;
        }
        var picker = new FileSavePicker { SuggestedFileName = log.SuggestedCopyName(fileStem) };
        picker.FileTypeChoices.Add(words.T("Log"), ["." + log.CopyFileExtension]);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, dialogs.WindowHandle);
        if (await picker.PickSaveFileAsync() is { } file && log.Export(rows, file.Path) is { } failure)
        {
            await dialogs.AlertAsync(words.T("Save Log"), SaveFailureWords.Message(words, failure));
        }
    }

    private static ScrollViewer? FindScroller(DependencyObject element)
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(element); index++)
        {
            var child = VisualTreeHelper.GetChild(element, index);
            if (child is ScrollViewer scroller)
            {
                return scroller;
            }
            if (FindScroller(child) is { } inner)
            {
                return inner;
            }
        }
        return null;
    }
}

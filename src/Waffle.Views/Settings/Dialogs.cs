using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Waffle.Presentation;

namespace Waffle.Views;

/// <summary>Shows a window's dialogs — Settings', the log's — one at a time, in its light or dark.</summary>
internal sealed class DialogHost(Strings words, FrameworkElement root, nint window)
{
    private Task showing = Task.CompletedTask;

    /// <summary>The window's handle — the file pickers open over it, and without it they don't open at all.</summary>
    public nint WindowHandle => window;

    /// <summary>The interface's words, for the dialogs.</summary>
    public Strings Words => words;

    /// <summary>A dialog with the app's look.</summary>
    public ContentDialog Create() =>
        new() { Style = Styles.Get("DefaultContentDialogStyle"), FlowDirection = words.Flow };

    public async Task<ContentDialogResult> ShowAsync(ContentDialog dialog)
    {
        var previous = showing;
        var done = new TaskCompletionSource();
        showing = done.Task;
        try
        {
            await previous;
            if (root.XamlRoot is not { } xamlRoot)
            {
                return ContentDialogResult.None;
            }
            dialog.XamlRoot = xamlRoot;
            dialog.RequestedTheme = root.ActualTheme;
            return await dialog.ShowAsync();
        }
        finally
        {
            done.SetResult();
        }
    }

    /// <summary>Says what went wrong, with one button to close it.</summary>
    public Task AlertAsync(string title, string message)
    {
        var dialog = Create();
        dialog.Title = title;
        dialog.Content = Ui.Text(message, wrap: true);
        dialog.CloseButtonText = words.T("OK");
        dialog.DefaultButton = ContentDialogButton.Close;
        return ShowAsync(dialog);
    }
}

/// <summary>Key combinations in words, for the recorders and the list.</summary>
internal static class Shortcuts
{
    /// <summary>Why a combination wasn't taken: who has it — another layout or the panel — or that Windows or another app does.</summary>
    public static string Refusal(Strings words, ShortcutProblem problem) => problem switch
    {
        ShortcutProblem.GridPanel => words.T("This shortcut is already used by “%@”.", words.T("Show Grid Panel")),
        ShortcutProblem.Layout layout => words.T("This shortcut is already used by “%@”.", layout.Name),
        _ => words.T("This shortcut is used by Windows or another app."),
    };

    /// <summary>A combination as one line, or that there is none.</summary>
    public static string Describe(Strings words, ShortcutKeys? keys) => keys is { } recorded ? KeyCaps.Text(recorded) : words.T("No shortcut");
}

/// <summary>
/// The reset confirmation. Hold to confirm: Reset counts down in its own label and only a press that lasts to zero
/// resets anything, so a slip of the mouse can't reach something that can't be undone.
/// </summary>
internal static class ResetDialog
{
    /// <summary>How long and whether the press lasted is <paramref name="hold"/>'s; this says when it starts and ends.</summary>
    public static async Task ShowAsync(DialogHost dialogs, string appName, Func<Action, ResetHold> hold, Action confirmed)
    {
        var words = dialogs.Words;
        var dialog = dialogs.Create();
        dialog.Title = words.T("Reset all settings?");
        dialog.CloseButtonText = words.T("Cancel");
        // Neither is the default: Enter must never reach a reset, and Cancel needs no accent to be found.
        dialog.DefaultButton = ContentDialogButton.None;

        var label = new TextBlock { Text = words.T("Reset"), MinWidth = 64, TextAlignment = TextAlignment.Center };
        var reset = Ui.DestructiveFilled(new Button { Content = label, HorizontalAlignment = HorizontalAlignment.Right });
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetHelpText(reset, words.T("Hold Reset until the countdown ends."));
        var model = hold(() =>
        {
            dialog.Hide();
            confirmed();
        });
        model.Changed += () => label.Text = model.Remaining is { } left ? $"{left}" : words.T("Reset");
        CancellationTokenSource? press = null;
        void Release()
        {
            press?.Cancel();
            press = null;
        }
        // The press starts it — a button reports only a finished click, so the press is heard before the button takes it.
        reset.AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler((_, args) =>
        {
            Release();
            press = new CancellationTokenSource();
            _ = reset.CapturePointer(args.Pointer);
            _ = model.HoldAsync(press.Token);
        }), handledEventsToo: true);
        reset.AddHandler(UIElement.PointerReleasedEvent, new PointerEventHandler((_, _) => Release()), handledEventsToo: true);
        reset.AddHandler(UIElement.PointerCaptureLostEvent, new PointerEventHandler((_, _) => Release()), handledEventsToo: true);
        reset.AddHandler(UIElement.PointerExitedEvent, new PointerEventHandler((_, _) => Release()), handledEventsToo: true);

        dialog.Content = new StackPanel
        {
            Spacing = 10,
            MaxWidth = 380,
            Children =
            {
                Ui.Text(words.T("Every setting returns to its default — your layouts and their shortcuts too — and %@ relaunches. This can't be undone.", appName), wrap: true),
                Ui.Caption(words.T("Hold Reset until the countdown ends.")),
                reset,
            },
        };
        dialog.Closed += (_, _) => Release();
        _ = await dialogs.ShowAsync(dialog);
    }
}

/// <summary>The licenses of the software the app comes with, each folded under its name, below a line on what they are.</summary>
internal static class LicensesDialog
{
    public static Task ShowAsync(DialogHost dialogs, AppInfo info)
    {
        var words = dialogs.Words;
        var list = new StackPanel { Spacing = 4 };
        list.Children.Add(Ui.Text(
            words.T("%@ uses the following open source packages. Below is the original license each package publishes in its source repository.", info.Name),
            wrap: true));
        foreach (var license in info.Licenses ?? [])
        {
            var body = new StackPanel { Spacing = 8 };
            if (Uri.TryCreate(license.Url, UriKind.Absolute, out var uri))
            {
                body.Children.Add(new HyperlinkButton
                {
                    Content = uri.Host + uri.AbsolutePath.TrimEnd('/'),
                    NavigateUri = uri,
                    Padding = new Thickness(0),
                });
            }
            body.Children.Add(new TextBlock
            {
                Text = license.Text,
                FontFamily = new FontFamily("Cascadia Mono, Consolas"),
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                IsTextSelectionEnabled = true,
                FlowDirection = FlowDirection.LeftToRight,
            });
            list.Children.Add(new Expander
            {
                Header = license.Name,
                Content = body,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Left,
            });
        }
        var dialog = dialogs.Create();
        dialog.Title = words.T("Open Source Licenses");
        dialog.Content = new ScrollViewer { Content = list, MaxHeight = 520 };
        dialog.CloseButtonText = words.T("Close");
        dialog.DefaultButton = ContentDialogButton.Close;
        dialog.Resources["ContentDialogMaxWidth"] = 760.0;
        return dialogs.ShowAsync(dialog);
    }
}

/// <summary>
/// The editors of a layout shortcut and of a corner's place: a grid of its own — not Settings ▸ Grid's, which can change
/// afterwards — and an area dragged out on it. Cancel leaves everything as it was.
/// </summary>
internal static class Editors
{
    /// <summary>Narrower than on macOS: a dialog shares the Settings window's height with its buttons.</summary>
    private const double GridWidth = 400;

    /// <summary>New (<paramref name="existing"/> null) or edit: the name, the keys, the grid, the area and the two switches.</summary>
    public static async Task EditLayoutAsync(DialogHost dialogs, LayoutShortcutsViewModel layouts, LayoutItem? existing)
    {
        var words = dialogs.Words;
        var editor = layouts.Editor(existing?.Id);

        var name = new TextBox { PlaceholderText = words.T("Name"), Text = editor.Name, MinWidth = 220 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(name, words.T("Name"));
        name.TextChanged += (_, _) => editor.Name = name.Text;
        var recorder = new HotkeyRecorder(words, editor.Recorder, words.T("Shortcut"));
        var top = new Grid { ColumnSpacing = 12 };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(recorder.Root, 1);
        top.Children.Add(name);
        top.Children.Add(recorder.Root);

        var (sizes, selection) = GridChooser(words, editor.Area);
        var enabled = new CheckBox { Content = words.T("Enable shortcut"), IsChecked = editor.IsEnabled };
        enabled.Checked += (_, _) => editor.IsEnabled = true;
        enabled.Unchecked += (_, _) => editor.IsEnabled = false;
        var global = new CheckBox { Content = words.T("Global shortcut"), IsChecked = editor.IsGlobal };
        global.Checked += (_, _) => editor.IsGlobal = true;
        global.Unchecked += (_, _) => editor.IsGlobal = false;
        var switches = new Grid();
        switches.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        switches.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(global, 1);
        switches.Children.Add(enabled);
        switches.Children.Add(global);

        var dialog = dialogs.Create();
        dialog.Title = words.T(editor.IsNew ? "New Layout Shortcut" : "Edit Layout Shortcut");
        dialog.Content = new StackPanel
        {
            Spacing = 12,
            Width = GridWidth,
            Children =
            {
                top,
                sizes,
                selection.Root,
                Ui.Caption(words.T("Drag across the grid to choose the area.")),
                switches,
                Ui.Caption(words.T("A global shortcut works anywhere. Turned off, it works only while the grid panel has focus.")),
            },
        };
        dialog.PrimaryButtonText = words.T("Save");
        dialog.CloseButtonText = words.T("Cancel");
        dialog.DefaultButton = ContentDialogButton.Primary;
        dialog.IsPrimaryButtonEnabled = editor.CanSave;
        editor.PropertyChanged += (_, _) => dialog.IsPrimaryButtonEnabled = editor.CanSave;

        if (await dialogs.ShowAsync(dialog) == ContentDialogResult.Primary)
        {
            _ = editor.Save();
        }
        else
        {
            editor.Close();
        }
    }

    /// <summary>New or edit: a place's grid and its area. Returns the place saved, or null.</summary>
    public static async Task<PalettePlace?> EditPlaceAsync(DialogHost dialogs, PlaceEditor editor)
    {
        var words = dialogs.Words;
        var (sizes, selection) = GridChooser(words, editor.Area);
        var dialog = dialogs.Create();
        dialog.Title = words.T(editor.IsNew ? "New Place" : "Edit Place");
        dialog.Content = new StackPanel
        {
            Spacing = 14,
            Width = GridWidth,
            Children = { sizes, selection.Root, Ui.Caption(words.T("Drag across the grid to choose the area.")) },
        };
        dialog.PrimaryButtonText = words.T("Save");
        dialog.CloseButtonText = words.T("Cancel");
        dialog.DefaultButton = ContentDialogButton.Primary;
        dialog.IsPrimaryButtonEnabled = editor.CanSave;
        editor.Area.PropertyChanged += (_, _) => dialog.IsPrimaryButtonEnabled = editor.CanSave;
        return await dialogs.ShowAsync(dialog) == ContentDialogResult.Primary ? editor.Result() : null;
    }

    /// <summary>The columns and rows sliders over the grid to drag on — both the editor's.</summary>
    private static (FrameworkElement Sizes, GridSelection Selection) GridChooser(Strings words, GridAreaEditor editor)
    {
        var selection = new GridSelection(words, Ui.EditorGridSize(GridWidth), editor);
        var (columnsRoot, columns) = GridSizeSlider.Create(editor.Grid.Columns, words.T("Columns"), 300);
        var (rowsRoot, rows) = GridSizeSlider.Create(editor.Grid.Rows, words.T("Rows"), 300);
        void Moved() => editor.SetGrid(new GridDimensions((int)Math.Round(columns.Value), (int)Math.Round(rows.Value)));
        columns.ValueChanged += (_, _) => Moved();
        rows.ValueChanged += (_, _) => Moved();
        var sizes = new Grid { ColumnSpacing = 10, RowSpacing = 6 };
        sizes.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        sizes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        sizes.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        sizes.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var columnsLabel = Ui.Text(words.T("Columns"));
        var rowsLabel = Ui.Text(words.T("Rows"));
        columnsLabel.VerticalAlignment = rowsLabel.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(columnsRoot, 1);
        Grid.SetRow(rowsLabel, 1);
        Grid.SetRow(rowsRoot, 1);
        Grid.SetColumn(rowsRoot, 1);
        sizes.Children.Add(columnsLabel);
        sizes.Children.Add(columnsRoot);
        sizes.Children.Add(rowsLabel);
        sizes.Children.Add(rowsRoot);
        return (sizes, selection);
    }
}

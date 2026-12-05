using System.Diagnostics;
using System.Globalization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using Waffle.Presentation;
using Windows.Storage.Pickers;

namespace Waffle.Views;

/// <summary>
/// Settings ▸ General: the app — starting at sign-in, and the cards of a feature from outside the repository — the
/// shortcut that opens the panel, and the whole-settings actions at the foot.
/// </summary>
internal sealed class GeneralPane
{
    private readonly SettingsContext context;
    private readonly DialogHost dialogs;
    private readonly Strings words;

    public GeneralPane(SettingsContext context, Bindings bindings, DialogHost dialogs)
    {
        this.context = context;
        this.dialogs = dialogs;
        words = context.Words;
        var general = context.General;
        var (root, column) = Ui.Page(words.T("General"));
        Root = root;

        var extraCards = context.ExtraFeature?.GeneralCards() ?? [];
        if (general.HasLaunchAtLogin || extraCards.Count > 0)
        {
            column.Children.Add(Ui.SectionHeader(words.T("App")));
            if (general.HasLaunchAtLogin)
            {
                column.Children.Add(Ui.Card(Glyphs.Power, words.T("Launch at login"), null, LaunchToggle(general)));
            }
            foreach (var card in extraCards)
            {
                column.Children.Add(card);
            }
        }

        // An empty recorder is off — one control, one meaning.
        column.Children.Add(Ui.SectionHeader(words.T("Shortcut")));
        var recorder = new HotkeyRecorder(words, context.Layouts.PanelRecorder(), words.T("Show Grid Panel"));
        column.Children.Add(Ui.Card(Glyphs.Keyboard, words.T("Show Grid Panel"), null, recorder.Root));
        column.Children.Add(Ui.Footer(words.T("Opens the grid panel for the front window from anywhere; pressing it again closes the panel. Leave it empty to open the panel from the taskbar icon only.")));

        column.Children.Add(Ui.SectionHeader(words.T("Settings")));
        var export = new Button { Content = words.T("Export Settings…") };
        export.Click += async (_, _) => await ExportAsync();
        var import = new Button { Content = words.T("Import Settings…") };
        import.Click += async (_, _) => await ImportAsync();
        var reset = Ui.Destructive(new Button { Content = words.T("Reset All Settings…") });
        reset.Click += async (_, _) =>
        {
            SettingsResetResult? result = null;
            await ResetDialog.ShowAsync(dialogs, context.Info.Name, general.ResetHold, () => result = general.ResetAll());
            switch (result)
            {
                case SettingsResetResult.CouldNotSave:
                    await dialogs.AlertAsync(words.T("The settings couldn't be reset."), CouldNotWrite());
                    break;
                case SettingsResetResult.NotRelaunched:
                    await NotRelaunchedAsync(dialogs, words, context.Info.Name);
                    break;
                case SettingsResetResult.Reset or null:
                    break;
                default:
                    throw new UnreachableException();
            }
        };
        var actions = new Grid { ColumnSpacing = 8, Margin = new Thickness(0, 4, 0, 0) };
        actions.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        actions.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        actions.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        actions.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(import, 1);
        Grid.SetColumn(reset, 3);
        actions.Children.Add(export);
        actions.Children.Add(import);
        actions.Children.Add(reset);
        column.Children.Add(actions);
    }

    public FrameworkElement Root { get; }

    /// <summary>Windows is the one that knows: a refusal — or a switch turned off in Task Manager — snaps it back.</summary>
    private static ToggleSwitch LaunchToggle(GeneralSettingsViewModel general)
    {
        var toggle = new ToggleSwitch { IsOn = general.LaunchesAtLogin, MinWidth = 0 };
        var applying = false;
        toggle.Toggled += async (_, _) =>
        {
            if (applying)
            {
                return;
            }
            var actual = await general.SetLaunchesAtLoginAsync(toggle.IsOn);
            if (actual != toggle.IsOn)
            {
                applying = true;
                toggle.IsOn = actual;
                applying = false;
            }
        };
        return toggle;
    }

    private async Task ExportAsync()
    {
        var picker = new FileSavePicker { SuggestedFileName = context.General.ExportFileName() };
        picker.FileTypeChoices.Add(words.T("Settings"), ["." + context.General.FileExtension]);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, dialogs.WindowHandle);
        var file = await picker.PickSaveFileAsync();
        if (file is null)
        {
            return;
        }
        if (await context.General.ExportAsync(file.Path) is { } failure)
        {
            await dialogs.AlertAsync(words.T("The settings couldn't be saved."), SaveFailureWords.Message(words, failure));
        }
    }

    /// <summary>The settings changed, but no new copy of the app could start to read them: quitting and opening it again does.</summary>
    internal static Task NotRelaunchedAsync(DialogHost dialogs, Strings words, string name) =>
        dialogs.AlertAsync(words.T("Couldn't restart %@.", name), words.T("Quit %@ and open it again.", name));

    /// <summary>Why an import or a reset changed nothing: the app's own settings file couldn't be written — another program may hold it.</summary>
    private string CouldNotWrite() =>
        words.T("The settings file couldn't be written. Make sure no other program is using it, check the disk space and permissions, and try again.");

    /// <summary>Replaces the settings with the file's, then relaunches; a file that isn't this app's, or can't be read, changes nothing and says so.</summary>
    private async Task ImportAsync()
    {
        var picker = new FileOpenPicker();
        picker.FileTypeFilter.Add("." + context.General.FileExtension);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, dialogs.WindowHandle);
        var file = await picker.PickSingleFileAsync();
        if (file is null)
        {
            return;
        }
        var name = context.Info.Name;
        switch (await context.General.ImportAsync(file.Path))
        {
            case SettingsImport.Imported:
                break;
            case SettingsImport.NotRelaunched:
                await NotRelaunchedAsync(dialogs, words, name);
                break;
            case SettingsImport.NewerFormat:
                await dialogs.AlertAsync(words.T("This file is from a newer version of %@.", name), words.T("Update %@, then import it again.", name));
                break;
            case SettingsImport.CouldNotRead:
                await dialogs.AlertAsync(
                    words.T("The file couldn't be read."), words.T("Another app may be using it, or you may not have permission to open it."));
                break;
            case SettingsImport.CouldNotSave:
                await dialogs.AlertAsync(words.T("The settings couldn't be imported."), CouldNotWrite());
                break;
            default:
                await dialogs.AlertAsync(words.T("This isn't a %@ settings file.", name), words.T("Choose a file saved with Export Settings."));
                break;
        }
    }
}

/// <summary>Settings ▸ Grid: the grid the panel opens with, its opacity and how it behaves.</summary>
internal static class GridPane
{
    public static FrameworkElement Create(SettingsContext context, Bindings bindings)
    {
        var words = context.Words;
        var settings = context.Grid;
        var (root, column) = Ui.Page(words.T("Grid"));

        column.Children.Add(Ui.SectionHeader(words.T("Grid")));
        var (columnsRoot, columns) = GridSizeSlider.Create(settings.Columns, words.T("Columns"));
        bindings.Slider(columns, settings, () => settings.Columns, value => settings.Columns = (int)Math.Round(value));
        var (rowsRoot, rows) = GridSizeSlider.Create(settings.Rows, words.T("Rows"));
        bindings.Slider(rows, settings, () => settings.Rows, value => settings.Rows = (int)Math.Round(value));
        column.Children.Add(Ui.Card(Glyphs.Columns, words.T("Columns"), null, columnsRoot));
        // The columns' picture, turned on its side.
        var rowsIcon = Ui.Icon(Glyphs.Columns);
        rowsIcon.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
        rowsIcon.RenderTransform = new Microsoft.UI.Xaml.Media.RotateTransform { Angle = 90 };
        column.Children.Add(Ui.Card(rowsIcon, words.T("Rows"), null, rowsRoot));
        column.Children.Add(Ui.Card(Glyphs.Grid, words.T("Start the panel with this grid every time"), null, bindings.Toggle(
            settings, () => settings.StartsWithDefaultGrid, on => settings.StartsWithDefaultGrid = on)));
        column.Children.Add(Ui.Footer(words.T("When this is on, columns and rows can't be changed in the panel. When it's off, the panel keeps the grid you last set in it.")));

        column.Children.Add(Ui.SectionHeader(words.T("Opacity")));
        column.Children.Add(Ui.Card(Glyphs.Brightness, words.T("Grid"), null, OpacitySlider(words, bindings, settings, words.T("Grid"),
            () => settings.GridOpacity, value => settings.GridOpacity = value)));
        column.Children.Add(Ui.Card(Glyphs.Brightness, words.T("Background"), null, OpacitySlider(words, bindings, settings, words.T("Background"),
            () => settings.BackgroundOpacity, value => settings.BackgroundOpacity = value)));
        column.Children.Add(Ui.Footer(words.T("The grid and the rest of the panel have their own opacity. The lower the value, the more the windows behind show through.")));

        column.Children.Add(Ui.SectionHeader(words.T("Panel")));
        column.Children.Add(Ui.Card(Glyphs.Pin, words.T("Keep the panel open until dismissed"), null, bindings.Toggle(
            settings, () => settings.KeepsPanelOpen, on => settings.KeepsPanelOpen = on)));
        column.Children.Add(Ui.Card(Glyphs.View, words.T("Preview where the window will land"), null, bindings.Toggle(
            settings, () => settings.ShowsResizePreview, on => settings.ShowsResizePreview = on)));
        column.Children.Add(Ui.Footer(words.T("With the panel kept open, you can arrange one window after another. Press Esc to close it.")));
        return root;
    }

    /// <summary>30–100 % in fives, the value beside it as the language writes a percentage.</summary>
    private static FrameworkElement OpacitySlider(
        Strings words, Bindings bindings, GridSettingsViewModel settings, string name, Func<double> get, Action<double> set)
    {
        var slider = new Slider
        {
            Minimum = GridSettingsViewModel.MinOpacity * 100,
            Maximum = GridSettingsViewModel.MaxOpacity * 100,
            StepFrequency = 5,
            SnapsTo = Microsoft.UI.Xaml.Controls.Primitives.SliderSnapsTo.StepValues,
            IsThumbToolTipEnabled = false,
            Width = 180,
            VerticalAlignment = VerticalAlignment.Center,
        };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(slider, name);
        var shown = new TextBlock
        {
            Width = 44,
            TextAlignment = TextAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Style = Styles.Get("SecondaryTextStyle"),
        };
        void Show(double percent) =>
            shown.Text = (Math.Round(percent) / 100).ToString("P0", CultureInfo.GetCultureInfo(words.Current is "en" ? "en-US" : words.Current));
        bindings.Slider(slider, settings, () => get() * 100, percent => set(percent / 100));
        slider.ValueChanged += (_, args) => Show(args.NewValue);
        Show(slider.Value);
        return new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { slider, shown } };
    }
}

/// <summary>
/// Settings ▸ Margins: how far windows are kept from the edges of the screen and from each other — by the grid panel,
/// the layout shortcuts and the corner palette alike.
/// </summary>
internal static class MarginsPane
{
    public static FrameworkElement Create(SettingsContext context, Bindings bindings)
    {
        var words = context.Words;
        var settings = context.Grid;
        var (root, column) = Ui.Page(words.T("Margins"));

        column.Children.Add(Ui.SectionHeader(words.T("Screen Edges")));
        var edges = new List<FrameworkElement>
        {
            Field(bindings, settings, words.T("Top"), MarginSide.Top),
            Field(bindings, settings, words.T("Bottom"), MarginSide.Bottom),
            Field(bindings, settings, words.T("Left"), MarginSide.Left),
            Field(bindings, settings, words.T("Right"), MarginSide.Right),
        };
        column.Children.Add(Ui.Card(Glyphs.Margins, words.T("Use edge margins"), null, bindings.Toggle(
            settings, () => settings.EdgeMarginsEnabled, on => settings.EdgeMarginsEnabled = on)));
        foreach (var field in edges)
        {
            column.Children.Add(field);
        }
        column.Children.Add(Ui.Footer(words.T("Windows are placed this far from the edges of the screen. The slider moves in tens of pixels; type anything up to 200.")));
        EnableWith(bindings, settings, edges, () => settings.EdgeMarginsEnabled);

        column.Children.Add(Ui.SectionHeader(words.T("Between Windows")));
        var gaps = new List<FrameworkElement>
        {
            Field(bindings, settings, words.T("Between columns"), MarginSide.BetweenColumns),
            Field(bindings, settings, words.T("Between rows"), MarginSide.BetweenRows),
        };
        column.Children.Add(Ui.Card(Glyphs.Margins, words.T("Use gaps between windows"), null, bindings.Toggle(
            settings, () => settings.GapsEnabled, on => settings.GapsEnabled = on)));
        foreach (var field in gaps)
        {
            column.Children.Add(field);
        }
        column.Children.Add(Ui.Footer(words.T("Windows placed side by side are kept this far apart. The slider moves in tens of pixels; type anything up to 200.")));
        EnableWith(bindings, settings, gaps, () => settings.GapsEnabled);
        return root;
    }

    private static void EnableWith(Bindings bindings, GridSettingsViewModel settings, List<FrameworkElement> cards, Func<bool> on)
    {
        void Apply()
        {
            foreach (var card in cards)
            {
                if (card is Control control)
                {
                    control.IsEnabled = on();
                }
            }
        }
        bindings.On(settings, Apply);
        Apply();
    }

    /// <summary>A whole-pixel value: a slider over the everyday range, a field for the rest.</summary>
    private static FrameworkElement Field(Bindings bindings, GridSettingsViewModel settings, string title, MarginSide side)
    {
        var slider = new Slider
        {
            Minimum = 0,
            Maximum = GridSettingsViewModel.SliderMaxMargin,
            StepFrequency = GridSettingsViewModel.MarginStep,
            SnapsTo = Microsoft.UI.Xaml.Controls.Primitives.SliderSnapsTo.StepValues,
            IsThumbToolTipEnabled = false,
            Width = 160,
            VerticalAlignment = VerticalAlignment.Center,
        };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(slider, title);
        var number = new NumberBox
        {
            Minimum = 0,
            Maximum = GridSettingsViewModel.MaxMargin,
            SmallChange = 1,
            LargeChange = GridSettingsViewModel.MarginStep,
            SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Hidden,
            ValidationMode = NumberBoxValidationMode.InvalidInputOverwritten,
            Width = 72,
            VerticalAlignment = VerticalAlignment.Center,
        };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(number, title);
        var applying = false;
        void Show()
        {
            applying = true;
            var value = settings.Margin(side);
            // A value past the slider's end pins it full; dragging pulls the value back in.
            slider.Value = Math.Min(value, GridSettingsViewModel.SliderMaxMargin);
            number.Value = value;
            applying = false;
        }
        slider.ValueChanged += (_, args) =>
        {
            if (!applying)
            {
                settings.SetMargin(side, (int)Math.Round(args.NewValue));
            }
        };
        number.ValueChanged += (_, args) =>
        {
            if (!applying && !double.IsNaN(args.NewValue))
            {
                settings.SetMargin(side, (int)Math.Round(args.NewValue));
            }
        };
        bindings.On(settings, Show);
        Show();
        var unit = Ui.Text("px", "SecondaryTextStyle");
        unit.VerticalAlignment = VerticalAlignment.Center;
        var control = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Children = { slider, number, unit },
            FlowDirection = FlowDirection.LeftToRight,
        };
        return Ui.Card((string?)null, title, null, control);
    }
}

/// <summary>Settings ▸ UI: the interface's language — read at launch, so a change offers to relaunch — and light or dark.</summary>
internal static class InterfacePane
{
    public static FrameworkElement Create(SettingsContext context, DialogHost dialogs)
    {
        var words = context.Words;
        var settings = context.Interface;
        var (root, column) = Ui.Page("UI");
        // One category for both, named for both — "Display" would read as a monitor in an app that moves windows between them.
        column.Children.Add(Ui.SectionHeader(words.T("Language & Appearance")));

        var languages = InterfaceSettingsViewModel.Languages;
        var language = new ComboBox { MinWidth = 200 };
        language.Items.Add(words.T("Follow System"));
        foreach (var code in languages)
        {
            language.Items.Add(LanguageNames.Of(code));
        }
        language.SelectedIndex = languages.ToList().IndexOf(settings.Language ?? "") + 1;
        column.Children.Add(Ui.Card(Glyphs.Globe, words.T("Language"),
            words.T("The base language is English. You can follow the system language or choose one yourself."), language));

        var appearance = new ComboBox { MinWidth = 200 };
        appearance.Items.Add(words.T("Follow System"));
        appearance.Items.Add(words.T("Light"));
        appearance.Items.Add(words.T("Dark"));
        appearance.SelectedIndex = (int)settings.Appearance;
        column.Children.Add(Ui.Card(Glyphs.Color, words.T("Appearance"), null, appearance));

        var relaunch = new InfoBar
        {
            Title = words.T("Language Changed"),
            Message = words.T("%@ needs to relaunch to apply the change.", context.Info.Name),
            Severity = InfoBarSeverity.Informational,
            IsOpen = false,
            Margin = new Thickness(0, 8, 0, 0),
        };
        var relaunchNow = new Button { Content = words.T("Relaunch Now") };
        relaunchNow.Click += async (_, _) =>
        {
            if (!settings.Relaunch())
            {
                await GeneralPane.NotRelaunchedAsync(dialogs, words, context.Info.Name);
            }
        };
        relaunch.ActionButton = relaunchNow;
        column.Children.Add(relaunch);

        language.SelectionChanged += (_, _) =>
        {
            var index = language.SelectedIndex;
            settings.Language = index <= 0 ? null : languages[index - 1];
            relaunch.IsOpen = settings.AsksToRelaunch;
        };
        appearance.SelectionChanged += (_, _) => settings.Appearance = (AppearanceMode)Math.Max(0, appearance.SelectedIndex);
        return root;
    }
}

/// <summary>
/// Settings ▸ About: the app, its version, the buttons of a feature from outside the repository, its help and its
/// licenses — and that feature's notice under them.
/// </summary>
internal sealed class AboutPane
{
    public AboutPane(SettingsContext context, DialogHost dialogs)
    {
        var words = context.Words;
        var info = context.Info;
        var column = new StackPanel
        {
            Spacing = 12,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(32),
        };
        if (info.IconPath is { } icon)
        {
            column.Children.Add(new Image { Source = new BitmapImage(new Uri(icon)), Width = 96, Height = 96 });
        }
        var name = Ui.Text(info.Name, "SubtitleTextBlockStyle");
        name.HorizontalAlignment = HorizontalAlignment.Center;
        column.Children.Add(name);
        var version = Ui.Text(words.T("Version %@", info.Version), "SecondaryTextStyle");
        version.HorizontalAlignment = HorizontalAlignment.Center;
        column.Children.Add(version);

        // A feature from outside the repository first, then help, then licenses — and the feature's notice under them.
        var buttons = new StackPanel { Spacing = 8, Width = 220, Margin = new Thickness(0, 8, 0, 0) };
        column.Children.Add(buttons);
        if (context.ExtraFeature is { } feature)
        {
            foreach (var button in feature.AboutButtons())
            {
                buttons.Children.Add(button);
            }
            if (feature.Notice() is { } notice)
            {
                column.Children.Add(notice);
            }
        }
        if (info.SupportPage is { } support)
        {
            var help = new Button { Content = words.T("Support"), HorizontalAlignment = HorizontalAlignment.Stretch };
            help.Click += (_, _) => Ui.OpenLink(support);
            buttons.Children.Add(help);
        }
        if (info.Licenses is { Count: > 0 })
        {
            var licenses = new Button { Content = words.T("Open Source Licenses"), HorizontalAlignment = HorizontalAlignment.Stretch };
            licenses.Click += async (_, _) => await LicensesDialog.ShowAsync(dialogs, info);
            buttons.Children.Add(licenses);
        }

        // A document to reach for once, with the copyright rather than among the actions.
        var foot = new StackPanel { Spacing = 4, Margin = new Thickness(0, 24, 0, 0) };
        if (info.PrivacyPolicy is { } privacy)
        {
            foot.Children.Add(new HyperlinkButton { Content = words.T("Privacy Policy"), NavigateUri = privacy, HorizontalAlignment = HorizontalAlignment.Center });
        }
        if (info.Copyright is { Length: > 0 } copyright)
        {
            var line = Ui.Caption(copyright);
            line.HorizontalAlignment = HorizontalAlignment.Center;
            foot.Children.Add(line);
        }
        column.Children.Add(foot);
        Root = new ScrollViewer { Content = column, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    }

    public FrameworkElement Root { get; }
}

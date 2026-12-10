using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Waffle.Geometry;
using Waffle.Presentation;
using Windows.Graphics;

namespace Waffle.Views;

/// <summary>
/// The grid panel: a small window over the screen the window to move is on, with that screen's shape as a grid. Press
/// a cell, or drag across several, and the window goes there. Under the grid, the columns and rows fold away behind a
/// handle, and under them a notice from outside the repository shows while the state says so. What happens here goes to
/// <see cref="IGridPanelEvents"/>; what it shows comes in as a <see cref="GridPanelState"/>.
/// </summary>
/// <remarks>
/// Two regions, not two layers: the grid's patch of surface and all the surface around it, each with its own opacity —
/// cutting the grid's rectangle out of the outer surface is what keeps them apart. The window itself draws nothing
/// behind them.
/// </remarks>
public sealed partial class GridPanelWindow : Window, IGridPanelView, IDisposable
{
    /// <summary>The grid's longer side, in device-independent pixels — on every screen.</summary>
    public const double GridSide = 360;

    /// <summary>The app's icon in the header, in device-independent pixels.</summary>
    public const double IconSide = 18;

    private const double Gutter = 16;
    private const double Gap = 12;

    /// <summary>The least room between the hint beside the gear and the centred handle; with less, the hint is left out.</summary>
    private const double HintGap = 8;

    /// <summary>
    /// The notice at the foot is never narrower than this — its words and buttons share one line. On a rotated screen the
    /// panel grows wider than the grid while it shows one, the grid in the middle.
    /// </summary>
    private const double NoticeMinWidth = 320;

    /// <summary>
    /// The buttons at the handle's line ride over it, taking no height of their own: they are taller than the handle, and the
    /// line would grow as they come and go with the folded controls — the handle would shift down. They reach this far above
    /// and below it, out of the gaps either side.
    /// </summary>
    private const double GearOverhang = 16;

    private readonly Grid root = new();
    private readonly Microsoft.UI.Xaml.Shapes.Path surroundSurface = new();
    private readonly Rectangle gridSurface = new();
    private readonly StackPanel content = new() { Padding = new Thickness(Gutter), Spacing = Gap };
    private readonly Canvas canvas = new() { Background = new SolidColorBrush(Colors.Transparent) };
    private readonly ContentControl gridHost;
    private readonly Rectangle selection = new() { RadiusX = 3, RadiusY = 3, Visibility = Visibility.Collapsed };
    private readonly Grid header = new() { ColumnSpacing = 8, MinHeight = 24 };
    private readonly Image icon = new() { Width = IconSide, Height = IconSide, Stretch = Stretch.Uniform };
    private readonly TextBlock title = new()
    {
        FontWeight = FontWeights.SemiBold,
        TextTrimming = TextTrimming.CharacterEllipsis,
        MaxLines = 1,
        VerticalAlignment = VerticalAlignment.Center,
    };
    private readonly Strings words;
    private readonly TextBlock escapeHint;
    private readonly StackPanel controls = new() { Spacing = 8 };
    private readonly TextBlock handleText = Ui.Caption("");
    private readonly FontIcon chevron = new() { FontSize = 10 };
    private readonly Button handle = new();
    private readonly StackPanel gear = new()
    {
        Orientation = Orientation.Horizontal,
        Spacing = 6,
        HorizontalAlignment = HorizontalAlignment.Right,
        VerticalAlignment = VerticalAlignment.Center,
        Margin = new Thickness(0, -GearOverhang, 0, -GearOverhang),
    };
    private readonly Grid handleLine = new();
    private readonly TextBlock gearHint;
    private readonly StackPanel unfolded = new() { Spacing = 6 };
    private readonly Slider columns = SizeSlider();
    private readonly Slider rows = SizeSlider();
    private readonly TextBlock columnsValue = Ui.Caption("");
    private readonly TextBlock rowsValue = Ui.Caption("");
    private readonly TextBlock fixedNote;
    private readonly CheckBox keepsOpen;
    private readonly CheckBox showsPreview;
    private readonly ResizePreviewWindow preview = new();
    /// <summary>The panel's foot: the notice a feature from outside the repository makes, while the state shows one.</summary>
    private readonly Border noticeSlot = new() { Visibility = Visibility.Collapsed };
    private readonly IExtraFeature? feature;
    /// <summary>The feature's button beside the gear, while it has one, and what it was made from.</summary>
    private Button? extraButton;
    private ExtraPanelButton? extraShown;

    private IGridPanelEvents? events;
    private GridPanelState? state;
    private GridPicture? picture;
    private (GridDimensions Grid, Rect WorkArea, PlacementMargins Margins, double Width, bool Dark)? drawn;
    private AppIconImage? shownIcon;
    private CellPosition? anchor;
    private CellArea? chosen;

    /// <summary>Set while the state is put into the controls, so the controls don't report it back as a change.</summary>
    private bool applying;

    /// <param name="words">The interface's words, and which way they are written.</param>
    /// <param name="appearance">Light or dark, as Settings ▸ UI says — followed as it changes.</param>
    /// <param name="appName">The window's name where Windows says it — to screen readers; the panel draws no title bar.</param>
    /// <param name="feature">A feature from outside the repository — the notice at the panel's foot is its; none without one.</param>
    public GridPanelWindow(Strings words, InterfaceSettingsViewModel appearance, string appName, IExtraFeature? feature)
    {
        this.words = words;
        this.feature = feature;
        Title = appName;
        escapeHint = Ui.Caption(words.T("Esc to close"));
        gearHint = Ui.Caption(words.T("Open Settings"));
        fixedNote = Ui.Caption(
            words.T("“Start the panel with this grid every time” is on in Settings ▸ Grid, so the grid can't be changed here."));
        keepsOpen = Check(words.T("Keep the panel open until dismissed"));
        showsPreview = Check(words.T("Preview where the window will land"));
        content.FlowDirection = words.Flow;

        // The header: which app's window the panel will move, and the way out.
        var close = Ui.IconButton(Glyphs.Close, words.T("Close"));
        close.VerticalAlignment = VerticalAlignment.Center;
        ToolTipService.SetToolTip(close, null);
        AutomationProperties.SetHelpText(close, words.T("Esc to close"));
        close.Click += (_, _) => events?.Close();
        // The Esc hint shows beside the close button only while the pointer is on it — no tooltip saying it again.
        escapeHint.Visibility = Visibility.Collapsed;
        escapeHint.VerticalAlignment = VerticalAlignment.Center;
        escapeHint.TextWrapping = TextWrapping.NoWrap;
        AutomationProperties.SetAccessibilityView(escapeHint, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
        close.PointerEntered += (_, _) => escapeHint.Visibility = Visibility.Visible;
        close.PointerExited += (_, _) => escapeHint.Visibility = Visibility.Collapsed;
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        icon.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(title, 1);
        Grid.SetColumn(escapeHint, 2);
        Grid.SetColumn(close, 3);
        header.Children.Add(icon);
        header.Children.Add(title);
        header.Children.Add(escapeHint);
        header.Children.Add(close);

        // The grid stands for the screen, which doesn't turn round in a right-to-left language.
        gridHost = new ContentControl
        {
            Content = canvas,
            IsTabStop = true,
            UseSystemFocusVisuals = false,
            FlowDirection = FlowDirection.LeftToRight,
            HorizontalAlignment = HorizontalAlignment.Center,
            HorizontalContentAlignment = HorizontalAlignment.Left,
            VerticalContentAlignment = VerticalAlignment.Top,
        };
        canvas.PointerPressed += OnPressed;
        canvas.PointerMoved += OnMoved;
        canvas.PointerReleased += OnReleased;
        canvas.PointerCaptureLost += (_, _) => DropSelection(report: true);

        // Under the grid: the grid size as a handle, and behind it the columns and rows and the panel's two switches.
        handle.Content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { handleText, chevron } };
        handle.Style = Styles.Get("SubtleButtonStyle");
        handle.HorizontalAlignment = HorizontalAlignment.Center;
        handle.Padding = new Thickness(8, 2, 8, 2);
        AutomationProperties.SetName(handle, words.T("Grid Size"));
        handle.Click += (_, _) => events?.ToggleGridControls();
        handleText.FlowDirection = FlowDirection.LeftToRight;
        handleText.TextWrapping = TextWrapping.NoWrap;

        // The gear rides the handle's line at the far edge — under the header's ✕ — laid over the line rather than
        // beside the handle, so the handle doesn't shift when it comes and goes. A feature's button sits to its left; the
        // hint left of both names the one the pointer is on.
        var settings = Ui.IconButton(Glyphs.Settings, words.T("Open Settings"));
        ToolTipService.SetToolTip(settings, null);
        settings.Click += (_, _) => events?.OpenSettings();
        gearHint.VerticalAlignment = VerticalAlignment.Center;
        gearHint.TextWrapping = TextWrapping.NoWrap;
        gearHint.Visibility = Visibility.Collapsed;
        AutomationProperties.SetAccessibilityView(gearHint, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
        gear.Children.Add(gearHint);
        Hints(settings, words.T("Open Settings"));
        gear.Children.Add(settings);
        // The feature's button comes and goes as the feature says, taken up on the panel's own thread.
        PlaceExtraButton();
        if (feature is not null)
        {
            feature.Changed += () => DispatcherQueue.TryEnqueue(PlaceExtraButton);
        }
        handleLine.Children.Add(handle);
        handleLine.Children.Add(gear);

        var sizes = new Grid { ColumnSpacing = 10, RowSpacing = 2 };
        sizes.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        sizes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        sizes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
        sizes.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        sizes.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        AddSizeRow(sizes, 0, words.T("Columns"), columns, columnsValue);
        AddSizeRow(sizes, 1, words.T("Rows"), rows, rowsValue);
        columns.ValueChanged += (_, _) => GridSizeMoved();
        rows.ValueChanged += (_, _) => GridSizeMoved();

        fixedNote.TextAlignment = TextAlignment.Center;
        keepsOpen.Click += (_, _) => events?.SetKeepsPanelOpen(keepsOpen.IsChecked == true);
        showsPreview.Click += (_, _) => events?.SetShowsResizePreview(showsPreview.IsChecked == true);
        var switches = new StackPanel { Spacing = 0, Children = { keepsOpen, showsPreview } };
        var divider = new Rectangle { Height = 1, Margin = new Thickness(0, 4, 0, 2) };
        unfolded.Children.Add(sizes);
        unfolded.Children.Add(fixedNote);
        unfolded.Children.Add(divider);
        unfolded.Children.Add(switches);
        controls.Children.Add(handleLine);
        controls.Children.Add(unfolded);

        content.Children.Add(header);
        content.Children.Add(gridHost);
        content.Children.Add(controls);
        content.Children.Add(noticeSlot);
        root.Children.Add(surroundSurface);
        root.Children.Add(gridSurface);
        root.Children.Add(content);
        root.ActualThemeChanged += (_, _) =>
        {
            divider.Fill = Ui.Primary(Ui.IsDark(root), 0.1);
            Redraw();
        };
        divider.Loaded += (_, _) => divider.Fill = Ui.Primary(Ui.IsDark(root), 0.1);
        // Before any control sees it: a slider or a box with the keyboard would keep Esc to itself.
        root.PreviewKeyDown += OnKeyDown;
        Content = root;
        SystemBackdrop = new TransparentBackdrop();

        root.RequestedTheme = Themes.Element(appearance.Appearance);
        appearance.PropertyChanged += (_, _) => root.RequestedTheme = Themes.Element(appearance.Appearance);

        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsResizable = false;
            presenter.IsMaximizable = false;
            presenter.IsMinimizable = false;
            presenter.IsAlwaysOnTop = true;
            presenter.SetBorderAndTitleBar(true, false);
        }
        AppWindow.IsShownInSwitchers = false;
        AppWindow.Closing += (_, args) =>
        {
            args.Cancel = true;
            events?.Close();
        };
        Activated += (_, args) =>
        {
            if (args.WindowActivationState == WindowActivationState.Deactivated)
            {
                events?.Deactivated();
            }
        };
    }

    public bool IsVisible => AppWindow.IsVisible;

    private nint Handle => WinRT.Interop.WindowNative.GetWindowHandle(this);

    public void Bind(IGridPanelEvents events) => this.events = events;

    public void Present(GridPanelState state)
    {
        DropSelection(report: false);
        Center(state);
        if (!AppWindow.IsVisible)
        {
            AppWindow.Show(true);
        }
        Activate();
        _ = SetForegroundWindow(Handle);
        _ = gridHost.Focus(FocusState.Programmatic);
    }

    /// <summary>The window in front went to another screen: the panel follows without taking the keyboard back.</summary>
    public void Relocate(GridPanelState state)
    {
        DropSelection(report: false);
        Center(state);
    }

    /// <summary>
    /// Redraws in place. The top edge stays put, so the handle stays under the pointer as the controls fold — and the
    /// middle, when the width changes (a notice wider than the grid closing), so the grid stays where it was.
    /// </summary>
    public void Update(GridPanelState state)
    {
        var before = AppWindow.Size.Width;
        Apply(state);
        SetClientSize(ClientSize(state));
        var after = AppWindow.Size.Width;
        if (after != before)
        {
            var at = AppWindow.Position;
            AppWindow.Move(new PointInt32(at.X + ((before - after) / 2), at.Y));
        }
    }

    public void CancelSelection() => DropSelection(report: false);

    /// <summary>Hides the panel; the notice it showed goes with it — the next one is made anew.</summary>
    public void Dismiss()
    {
        DropSelection(report: false);
        preview.Hide();
        ShowNotice(false, 0);
        if (AppWindow.IsVisible)
        {
            AppWindow.Hide();
        }
    }

    public void ShowPreview(Rect frame)
    {
        if (state is not null)
        {
            preview.Show(frame, Themes.Accent(Ui.IsDark(root)), state.Scale, Handle);
        }
    }

    public void HidePreview() => preview.Hide();

    public void Dispose() => preview.Dispose();

    // Showing the state

    /// <summary>Onto the screen first — its scale settles the window's — then the size, then centred with the frame it has.</summary>
    private void Center(GridPanelState state)
    {
        Apply(state);
        var area = state.WorkArea;
        AppWindow.Move(new PointInt32((int)area.MidX, (int)area.MidY));
        SetClientSize(ClientSize(state));
        var outer = AppWindow.Size;
        AppWindow.Move(new PointInt32(
            (int)Math.Round(area.MidX - (outer.Width / 2.0)), (int)Math.Round(area.MidY - (outer.Height / 2.0))));
    }

    private void Apply(GridPanelState state)
    {
        this.state = state;
        applying = true;
        try
        {
            ShowTarget(state.Target);
            var size = GridViewSize(state.WorkArea);
            canvas.Width = size.Width;
            canvas.Height = size.Height;
            // The drawing fades with the grid's opacity, and the surface under it too — each region once.
            canvas.Opacity = state.GridOpacity;
            gridSurface.Opacity = state.GridOpacity;
            surroundSurface.Opacity = state.BackgroundOpacity;
            header.Opacity = state.BackgroundOpacity;
            controls.Opacity = state.BackgroundOpacity;
            controls.Width = size.Width;
            header.Width = size.Width;
            Redraw();

            handleText.Text = $"{state.Grid.Columns}×{state.Grid.Rows}";
            chevron.Glyph = state.ShowsGridControls ? Glyphs.ChevronUp : Glyphs.ChevronDown;
            var hint = words.T(state.ShowsGridControls ? "Hide Columns and Rows" : "Show Columns and Rows");
            ToolTipService.SetToolTip(handle, hint);
            AutomationProperties.SetHelpText(handle, hint);
            AutomationProperties.SetItemStatus(handle, $"{state.Grid.Columns} × {state.Grid.Rows}");
            unfolded.Visibility = state.ShowsGridControls ? Visibility.Visible : Visibility.Collapsed;
            gear.Visibility = state.ShowsGridControls ? Visibility.Visible : Visibility.Collapsed;
            columns.Value = state.Grid.Columns;
            rows.Value = state.Grid.Rows;
            columnsValue.Text = $"{state.Grid.Columns}";
            rowsValue.Text = $"{state.Grid.Rows}";
            columns.IsEnabled = rows.IsEnabled = !state.GridIsFixed;
            fixedNote.Visibility = state.GridIsFixed ? Visibility.Visible : Visibility.Collapsed;
            keepsOpen.IsChecked = state.KeepsPanelOpen;
            showsPreview.IsChecked = state.ShowsResizePreview;
            ShowNotice(state.ShowsNotice, NoticeWidth(size.Width));
            noticeSlot.Opacity = state.BackgroundOpacity;
        }
        finally
        {
            applying = false;
        }
    }

    /// <summary>
    /// The feature's notice at the foot, as wide as the grid but never narrower than <see cref="NoticeMinWidth"/> — made
    /// when the state first shows one, dropped when it no longer does. Its own close and a pane it asks for tell the panel.
    /// </summary>
    private void ShowNotice(bool shows, double width)
    {
        if (!shows)
        {
            noticeSlot.Child = null;
            noticeSlot.Visibility = Visibility.Collapsed;
            return;
        }
        noticeSlot.Child ??= feature?.PanelNotice(() => events?.CloseNotice(), pane => events?.OpenPane(pane));
        noticeSlot.Width = width;
        noticeSlot.Visibility = noticeSlot.Child is null ? Visibility.Collapsed : Visibility.Visible;
    }

    private void ShowTarget(TargetInfo target)
    {
        // An app's name is shown as it is — not a string to translate.
        title.Text = target.Name ?? words.T("No window to arrange");
        if (!Equals(target.Icon, shownIcon))
        {
            shownIcon = target.Icon;
            icon.Source = target.Icon is { } image ? Bitmap(image) : null;
        }
        icon.Visibility = icon.Source is null ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>
    /// The notice's width for a grid this wide: the grid's, or <see cref="NoticeMinWidth"/> — widened by whole pairs of
    /// pixels, so the grid in the middle sits on a whole pixel.
    /// </summary>
    private static double NoticeWidth(double gridWidth) =>
        gridWidth >= NoticeMinWidth ? gridWidth : gridWidth + (2 * Math.Ceiling((NoticeMinWidth - gridWidth) / 2));

    /// <summary>The grid's size on screen: the work area's shape, its longer side <see cref="GridSide"/>. Never clamped — clamping squashes a portrait screen.</summary>
    private static Size GridViewSize(Rect workArea)
    {
        var aspect = workArea.Height / Math.Max(workArea.Width, 1);
        if (!double.IsFinite(aspect) || aspect <= 0)
        {
            return new Size(GridSide, GridSide);
        }
        return aspect <= 1
            ? new Size(GridSide, Math.Round(GridSide * aspect))
            : new Size(Math.Round(GridSide / aspect), GridSide);
    }

    /// <summary>
    /// The window's inside, in the screen's pixels: as wide as the grid — or the notice, when one shows and is wider — as
    /// tall as what shows. The two surfaces are cut to it here, where the grid's place in the window is known: in the
    /// middle.
    /// </summary>
    private SizeInt32 ClientSize(GridPanelState state)
    {
        var grid = GridViewSize(state.WorkArea);
        var inner = noticeSlot.Visibility == Visibility.Visible ? Math.Max(grid.Width, noticeSlot.Width) : grid.Width;
        var width = inner + (2 * Gutter);
        content.Measure(new Windows.Foundation.Size(width, double.PositiveInfinity));
        var height = content.DesiredSize.Height;
        var gridLeft = Gutter + ((inner - grid.Width) / 2);
        var gridTop = Gutter + header.DesiredSize.Height + Gap;
        var gridRect = new Windows.Foundation.Rect(gridLeft, gridTop, grid.Width, grid.Height);
        surroundSurface.Data = new GeometryGroup
        {
            FillRule = FillRule.EvenOdd,
            Children =
            {
                new RectangleGeometry { Rect = new Windows.Foundation.Rect(0, 0, width, height) },
                new RectangleGeometry { Rect = gridRect },
            },
        };
        gridSurface.Width = grid.Width;
        gridSurface.Height = grid.Height;
        gridSurface.HorizontalAlignment = HorizontalAlignment.Left;
        gridSurface.VerticalAlignment = VerticalAlignment.Top;
        gridSurface.Margin = new Thickness(gridLeft, gridTop, 0, 0);
        return new SizeInt32((int)Math.Ceiling(width * state.Scale), (int)Math.Ceiling(height * state.Scale));
    }

    /// <summary>
    /// The inside to exactly <paramref name="size"/>, by the frame the window really has: Windows reckons a window without
    /// a title bar as if it had one, and its inside comes out a title bar taller.
    /// </summary>
    private void SetClientSize(SizeInt32 size)
    {
        _ = GetWindowRect(Handle, out var window);
        _ = GetClientRect(Handle, out var client);
        if (client.Right - client.Left == size.Width && client.Bottom - client.Top == size.Height)
        {
            return;
        }
        var frameWidth = (window.Right - window.Left) - (client.Right - client.Left);
        var frameHeight = (window.Bottom - window.Top) - (client.Bottom - client.Top);
        AppWindow.Resize(new SizeInt32(size.Width + frameWidth, size.Height + frameHeight));
    }

    /// <summary>The surfaces' colour and the grid's drawing — again when the grid, the screen or light and dark changed.</summary>
    private void Redraw()
    {
        if (state is null)
        {
            return;
        }
        var dark = Ui.IsDark(root);
        var surface = new SolidColorBrush(dark ? Windows.UI.Color.FromArgb(255, 0x2C, 0x2C, 0x2C) : Windows.UI.Color.FromArgb(255, 0xF9, 0xF9, 0xF9));
        surroundSurface.Fill = surface;
        gridSurface.Fill = surface;
        var size = GridViewSize(state.WorkArea);
        if (drawn == (state.Grid, state.WorkArea, state.Margins, size.Width, dark))
        {
            return;
        }
        drawn = (state.Grid, state.WorkArea, state.Margins, size.Width, dark);
        picture = new GridPicture(state.Grid, size, new Size(state.WorkArea.Width, state.WorkArea.Height), state.Margins);
        Draw(state.Grid, size, dark);
    }

    /// <summary>The work area as a frame, the cells as the windows would sit, and the selection over them.</summary>
    private void Draw(GridDimensions grid, Size size, bool dark)
    {
        canvas.Children.Clear();
        if (picture is null)
        {
            return;
        }
        canvas.Children.Add(new Rectangle
        {
            Width = size.Width,
            Height = size.Height,
            RadiusX = 4,
            RadiusY = 4,
            Fill = Ui.Primary(dark, 0.05),
        });
        for (var row = 0; row < grid.Rows; row++)
        {
            for (var column = 0; column < grid.Columns; column++)
            {
                Place(new Rectangle { Fill = Ui.Primary(dark, 0.10), Stroke = Ui.Primary(dark, 0.16), StrokeThickness = 0.5 },
                    picture.RectOf(new CellPosition(column, row)));
            }
        }
        selection.Fill = Ui.Accent(dark);
        canvas.Children.Add(selection);
        canvas.Children.Add(new Rectangle
        {
            Width = size.Width,
            Height = size.Height,
            RadiusX = 4,
            RadiusY = 4,
            Stroke = Ui.Primary(dark, 0.32),
            StrokeThickness = 1,
            IsHitTestVisible = false,
        });
        if (chosen is { } area)
        {
            Select(area);
        }
    }

    private void Place(FrameworkElement element, Rect rect)
    {
        element.Width = Math.Max(0, rect.Width);
        element.Height = Math.Max(0, rect.Height);
        Canvas.SetLeft(element, rect.X);
        Canvas.SetTop(element, rect.Y);
        if (element.Parent is null)
        {
            canvas.Children.Add(element);
        }
    }

    // Keys

    /// <summary>Esc, or a panel-only layout shortcut: the panel's, not its controls'.</summary>
    private void OnKeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (events?.KeyDown(KeyCaps.Held(), (int)args.Key) == true)
        {
            args.Handled = true;
        }
    }

    // Choosing an area

    private void Select(CellArea area)
    {
        if (picture is null)
        {
            return;
        }
        Place(selection, picture.RectOf(area));
        selection.Visibility = Visibility.Visible;
    }

    /// <summary>Forgets the area being dragged out; the rest of that drag places nothing.</summary>
    private void DropSelection(bool report)
    {
        var had = anchor is not null;
        anchor = null;
        chosen = null;
        selection.Visibility = Visibility.Collapsed;
        canvas.ReleasePointerCaptures();
        if (report && had)
        {
            events?.SelectionChanged(null);
        }
    }

    private CellPosition CellUnder(PointerRoutedEventArgs args)
    {
        var position = args.GetCurrentPoint(canvas).Position;
        return picture?.CellAt(new Point(position.X, position.Y)) ?? new CellPosition(0, 0);
    }

    private void Choose(CellArea area)
    {
        if (chosen == area)
        {
            return;
        }
        chosen = area;
        Select(area);
        events?.SelectionChanged(area);
    }

    private void OnPressed(object sender, PointerRoutedEventArgs args)
    {
        if (picture is null || !args.GetCurrentPoint(canvas).Properties.IsLeftButtonPressed)
        {
            return;
        }
        _ = gridHost.Focus(FocusState.Pointer);
        _ = canvas.CapturePointer(args.Pointer);
        var cell = CellUnder(args);
        anchor = cell;
        Choose(CellArea.Spanning(cell, cell));
        args.Handled = true;
    }

    private void OnMoved(object sender, PointerRoutedEventArgs args)
    {
        if (anchor is { } from)
        {
            Choose(CellArea.Spanning(from, CellUnder(args)));
        }
    }

    private void OnReleased(object sender, PointerRoutedEventArgs args)
    {
        if (anchor is not { } from)
        {
            return;
        }
        var area = CellArea.Spanning(from, CellUnder(args));
        anchor = null;
        chosen = null;
        selection.Visibility = Visibility.Collapsed;
        canvas.ReleasePointerCapture(args.Pointer);
        events?.Commit(area);
    }

    // The folded controls

    private void GridSizeMoved()
    {
        if (applying || state is null)
        {
            return;
        }
        var grid = new GridDimensions((int)Math.Round(columns.Value), (int)Math.Round(rows.Value));
        if (grid != state.Grid)
        {
            events?.GridChanged(grid);
        }
    }

    private static void AddSizeRow(Grid grid, int row, string label, Slider slider, TextBlock value)
    {
        var name = Ui.Text(label, "SecondaryTextStyle");
        name.VerticalAlignment = VerticalAlignment.Center;
        AutomationProperties.SetName(slider, label);
        value.VerticalAlignment = VerticalAlignment.Center;
        value.TextAlignment = TextAlignment.Right;
        value.FlowDirection = FlowDirection.LeftToRight;
        Grid.SetRow(name, row);
        Grid.SetRow(slider, row);
        Grid.SetColumn(slider, 1);
        Grid.SetRow(value, row);
        Grid.SetColumn(value, 2);
        grid.Children.Add(name);
        grid.Children.Add(slider);
        grid.Children.Add(value);
    }

    private static Slider SizeSlider() => new()
    {
        Minimum = GridDimensions.Min,
        Maximum = GridDimensions.Max,
        StepFrequency = 1,
        SnapsTo = Microsoft.UI.Xaml.Controls.Primitives.SliderSnapsTo.StepValues,
        IsThumbToolTipEnabled = false,
        VerticalAlignment = VerticalAlignment.Center,
    };

    /// <summary>
    /// The feature's button left of the gear, as the feature has it now — put in, swapped or taken out; left as it is when
    /// it is the same (the feature says Changed for its other things too). One taken out takes the hint with it, since the
    /// pointer leaving it is no longer heard.
    /// </summary>
    private void PlaceExtraButton()
    {
        var wanted = feature?.PanelButton;
        if (extraButton is not null && wanted == extraShown)
        {
            return;
        }
        extraShown = wanted;
        if (extraButton is not null)
        {
            gear.Children.Remove(extraButton);
            extraButton = null;
            gearHint.Visibility = Visibility.Collapsed;
        }
        if (wanted is not { } extra)
        {
            return;
        }
        var button = Ui.IconButton(extra.Glyph, extra.Name);
        ToolTipService.SetToolTip(button, null);
        button.Click += (_, _) => events?.OpenPane(extra.Pane);
        Hints(button, extra.Name);
        gear.Children.Insert(gear.Children.IndexOf(gearHint) + 1, button);
        extraButton = button;
    }

    /// <summary>The hint left of the buttons names <paramref name="button"/> while the pointer is on it — where it fits.</summary>
    private void Hints(Button button, string name)
    {
        button.PointerEntered += (_, _) =>
        {
            gearHint.Text = name;
            gearHint.Visibility = HintFits() ? Visibility.Visible : Visibility.Collapsed;
        };
        button.PointerExited += (_, _) => gearHint.Visibility = Visibility.Collapsed;
    }

    /// <summary>
    /// Whether the hint, as it reads now, fits between the centred handle and the buttons at the line's end — a long
    /// language's words or a narrow panel would run it into the handle, so then it is left out.
    /// </summary>
    private bool HintFits()
    {
        // A collapsed element measures as nothing, so the hint takes part in layout while it is measured.
        gearHint.Visibility = Visibility.Visible;
        gearHint.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
        var buttons = gear.Children.OfType<Button>().ToList();
        var buttonsWidth = buttons.Sum(button => button.ActualWidth) + (gear.Spacing * buttons.Count);
        var handleEnd = (handleLine.ActualWidth + handle.ActualWidth) / 2;
        return handleLine.ActualWidth - buttonsWidth - gearHint.DesiredSize.Width >= handleEnd + HintGap;
    }

    /// <summary>
    /// A switch in the panel's small type. The stock check box sets its text at the top, padded down to meet a box of the
    /// stock size; with smaller text and a shorter row the text sat above the box, so it is centred on the box instead.
    /// </summary>
    private static CheckBox Check(string text)
    {
        var check = new CheckBox
        {
            Content = Label(text),
            MinWidth = 0,
            MinHeight = 28,
            Padding = new Thickness(6, 0, 0, 0),
            VerticalContentAlignment = VerticalAlignment.Center,
        };
        // Its name is the words as written, not as shown (Ui.Wrapped).
        AutomationProperties.SetName(check, text);
        return check;
    }

    /// <summary>A switch's words in the panel's small type, wrapping with their Korean words whole (<see cref="Ui.Wrapped"/>).</summary>
    private static TextBlock Label(string text)
    {
        var label = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap };
        Ui.Wrapped(label, text);
        return label;
    }

    /// <summary>The icon's pixels as a picture XAML can show — the same layout, premultiplied BGRA.</summary>
    private static WriteableBitmap Bitmap(AppIconImage image)
    {
        var bitmap = new WriteableBitmap(image.Width, image.Height);
        using (var stream = bitmap.PixelBuffer.AsStream())
        {
            stream.Write(image.Pixels);
        }
        bitmap.Invalidate();
        return bitmap;
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetForegroundWindow(nint window);

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetWindowRect(nint window, out RECT rect);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetClientRect(nint window, out RECT rect);
}

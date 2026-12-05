using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Waffle.Geometry;
using Waffle.Presentation;

namespace Waffle.Views;

/// <summary>
/// A grid to choose an area on, for the editors: press a cell, or drag across several, and the area stays chosen. It
/// stands for no particular screen, so it has no margins; it takes the main screen's shape.
/// </summary>
internal sealed class GridSelection
{
    private readonly Canvas canvas = new() { Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
    private readonly Size size;
    private readonly GridAreaEditor editor;
    private CellPosition? anchor;

    /// <param name="editor">The grid and the area — the editor's, drawn here as they change.</param>
    public GridSelection(Strings words, Size size, GridAreaEditor editor)
    {
        this.size = size;
        this.editor = editor;
        canvas.Width = size.Width;
        canvas.Height = size.Height;
        canvas.FlowDirection = FlowDirection.LeftToRight;
        AutomationProperties.SetName(canvas, words.T("Grid"));
        canvas.PointerPressed += OnPressed;
        canvas.PointerMoved += OnMoved;
        canvas.PointerReleased += (_, args) =>
        {
            anchor = null;
            canvas.ReleasePointerCapture(args.Pointer);
        };
        canvas.PointerCaptureLost += (_, _) => anchor = null;
        canvas.ActualThemeChanged += (_, _) => Draw();
        canvas.Loaded += (_, _) => Draw();
        editor.PropertyChanged += (_, _) => Draw();
        Draw();
    }

    public FrameworkElement Root => canvas;

    private GridPicture Picture => new(editor.Grid, size, null, PlacementMargins.None);

    private void Draw()
    {
        var dark = Ui.IsDark(canvas);
        var picture = Picture;
        canvas.Children.Clear();
        canvas.Children.Add(new Rectangle
        {
            Width = size.Width,
            Height = size.Height,
            RadiusX = 4,
            RadiusY = 4,
            Fill = Ui.Primary(dark, 0.05),
        });
        for (var row = 0; row < editor.Grid.Rows; row++)
        {
            for (var column = 0; column < editor.Grid.Columns; column++)
            {
                Add(new Rectangle { Fill = Ui.Primary(dark, 0.10), Stroke = Ui.Primary(dark, 0.16), StrokeThickness = 0.5 },
                    picture.RectOf(new CellPosition(column, row)));
            }
        }
        if (editor.Area is { } chosen)
        {
            Add(new Rectangle { Fill = Ui.Accent(dark) }, picture.RectOf(chosen));
        }
        canvas.Children.Add(new Rectangle
        {
            Width = size.Width,
            Height = size.Height,
            RadiusX = 4,
            RadiusY = 4,
            Stroke = Ui.Primary(dark, 0.32),
            StrokeThickness = 1,
        });
    }

    private void Add(Rectangle shape, Rect rect)
    {
        shape.Width = Math.Max(0, rect.Width);
        shape.Height = Math.Max(0, rect.Height);
        Canvas.SetLeft(shape, rect.X);
        Canvas.SetTop(shape, rect.Y);
        canvas.Children.Add(shape);
    }

    private CellPosition CellUnder(PointerRoutedEventArgs args)
    {
        var position = args.GetCurrentPoint(canvas).Position;
        return Picture.CellAt(new Point(position.X, position.Y));
    }

    private void OnPressed(object sender, PointerRoutedEventArgs args)
    {
        if (!args.GetCurrentPoint(canvas).Properties.IsLeftButtonPressed)
        {
            return;
        }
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

    private void Choose(CellArea chosen) => editor.Choose(chosen);
}

/// <summary>The still picture of an area on its grid, for lists: the cells, the area's in the accent colour.</summary>
internal static class GridThumbnail
{
    private const double Spacing = 1.5;

    public static FrameworkElement Create(GridDimensions grid, CellArea area, double width, double height)
    {
        var canvas = new Canvas { Width = width, Height = height, FlowDirection = FlowDirection.LeftToRight };
        void Draw()
        {
            var dark = Ui.IsDark(canvas);
            canvas.Children.Clear();
            var cellWidth = (width - (Spacing * (grid.Columns - 1))) / grid.Columns;
            var cellHeight = (height - (Spacing * (grid.Rows - 1))) / grid.Rows;
            for (var row = 0; row < grid.Rows; row++)
            {
                for (var column = 0; column < grid.Columns; column++)
                {
                    var inside = area.Contains(new CellPosition(column, row));
                    var cell = new Rectangle
                    {
                        Width = Math.Max(0, cellWidth),
                        Height = Math.Max(0, cellHeight),
                        RadiusX = 1,
                        RadiusY = 1,
                        Fill = inside ? Ui.Accent(dark) : Ui.Primary(dark, 0.15),
                    };
                    Canvas.SetLeft(cell, column * (cellWidth + Spacing));
                    Canvas.SetTop(cell, row * (cellHeight + Spacing));
                    canvas.Children.Add(cell);
                }
            }
        }
        canvas.ActualThemeChanged += (_, _) => Draw();
        canvas.Loaded += (_, _) => Draw();
        Draw();
        AutomationProperties.SetAccessibilityView(canvas, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
        return canvas;
    }
}

/// <summary>A columns or rows slider over 1…12 with its value beside it, for the editors and Settings ▸ Grid.</summary>
internal static class GridSizeSlider
{
    public static (FrameworkElement Root, Slider Slider) Create(int value, string name, double width = 180)
    {
        var slider = new Slider
        {
            Minimum = GridDimensions.Min,
            Maximum = GridDimensions.Max,
            StepFrequency = 1,
            SnapsTo = Microsoft.UI.Xaml.Controls.Primitives.SliderSnapsTo.StepValues,
            IsThumbToolTipEnabled = false,
            Width = width,
            Value = GridDimensions.Clamp(value),
            VerticalAlignment = VerticalAlignment.Center,
        };
        AutomationProperties.SetName(slider, name);
        var shown = new TextBlock
        {
            Text = $"{GridDimensions.Clamp(value)}",
            Width = 24,
            TextAlignment = TextAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Style = Styles.Get("SecondaryTextStyle"),
        };
        slider.ValueChanged += (_, args) => shown.Text = $"{(int)Math.Round(args.NewValue)}";
        var root = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { slider, shown } };
        return (root, slider);
    }
}

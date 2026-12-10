using System.Collections.ObjectModel;
using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Waffle.Presentation;

namespace Waffle.Views;

/// <summary>
/// Settings ▸ Corner: the switch, every spot at once around a screen, and the places of the one picked as small
/// pictures in the order they open out — click one to change it, drag to reorder, its × to delete it. A place is drawn on
/// a grid, as a layout shortcut's area is. The timings and sizes are the app's, and the margins Settings ▸ Margins'.
/// </summary>
internal sealed class CornerPane
{
    private const double TileWidth = 72;
    private const double TileHeight = 45;

    private readonly DialogHost dialogs;
    private readonly Strings words;
    private readonly CornerPaletteSettingsViewModel settings;
    private readonly Dictionary<PaletteSpot, Button> cards = [];
    private readonly ObservableCollection<GridViewItem> tiles = [];
    private readonly GridView places;
    private readonly TextBlock note = Ui.Footer("");
    private readonly StackPanel body;
    private PaletteSpot spot = PaletteSpot.TopLeft;
    private bool rebuilding;
    private Action? paintScreen;

    public CornerPane(SettingsContext context, Bindings bindings, DialogHost dialogs)
    {
        this.dialogs = dialogs;
        words = context.Words;
        settings = context.Corner;
        var (root, column) = Ui.Page(words.T("Corner"));
        Root = root;

        column.Children.Add(Ui.Card(Glyphs.Corner, words.T("Corner"),
            words.T("Drag a window into a corner of the screen and pause, and the places it can go open up. Let go over the one you want. Let go right away and Windows snaps it as usual."),
            bindings.Toggle(settings, () => settings.IsEnabled, on => settings.IsEnabled = on)));

        places = new GridView
        {
            ItemsSource = tiles,
            SelectionMode = ListViewSelectionMode.None,
            IsItemClickEnabled = true,
            CanReorderItems = true,
            CanDragItems = true,
            AllowDrop = true,
            FlowDirection = FlowDirection.LeftToRight,
        };
        // A tile is its own container, and a click hands over its content rather than the tile — both carry the tag.
        places.ItemClick += async (_, args) =>
        {
            var tag = (args.ClickedItem as FrameworkElement)?.Tag;
            if (tag is Guid id)
            {
                await EditAsync(id);
            }
            else if (tag is "add")
            {
                await AddAsync();
            }
        };
        // The add cell stays where it is: last.
        places.DragItemsStarting += (_, args) => args.Cancel = args.Items.Any(item => item is GridViewItem { Tag: "add" });
        places.DragItemsCompleted += (_, _) =>
        {
            if (rebuilding)
            {
                return;
            }
            settings.Reorder(spot, [.. tiles.Select(tile => tile.Tag).OfType<Guid>()]);
        };

        var reset = new Button { Content = words.T("Reset"), HorizontalAlignment = HorizontalAlignment.Right };
        reset.Click += (_, _) => settings.RestoreDefaults(spot);
        body = new StackPanel
        {
            Spacing = 12,
            Margin = new Thickness(0, 16, 0, 0),
            Children =
            {
                Board(),
                Divider(),
                places,
                reset,
                note,
            },
        };
        column.Children.Add(body);
        bindings.On(settings, EnableBody);
        bindings.When(changed => settings.PlacesChanged += changed, changed => settings.PlacesChanged -= changed, () =>
        {
            if (!rebuilding)
            {
                Load();
            }
        });
        EnableBody();
        Load();
    }

    public FrameworkElement Root { get; }

    private static Border Divider()
    {
        var line = new Border { Height = 1, Margin = new Thickness(0, 4, 0, 4) };
        void Paint() => line.Background = Ui.Primary(Ui.IsDark(line), 0.08);
        line.Loaded += (_, _) => Paint();
        line.ActualThemeChanged += (_, _) => Paint();
        return line;
    }

    private void EnableBody()
    {
        body.Opacity = settings.IsEnabled ? 1 : 0.45;
        body.IsHitTestVisible = settings.IsEnabled;
    }

    /// <summary>The picked spot's places, and every card's picture.</summary>
    private void Load()
    {
        ShowPlaces();
        foreach (var each in PaletteSpots.All)
        {
            ShowCard(each);
        }
    }

    private async Task EditAsync(Guid id)
    {
        if (settings.EditPlace(spot, id) is { } editor && await Editors.EditPlaceAsync(dialogs, editor) is { } saved)
        {
            settings.Save(saved, spot);
        }
    }

    /// <summary>A new place, on the grid of the last one — while there is room.</summary>
    private async Task AddAsync()
    {
        if (settings.NewPlace(spot) is { } editor && await Editors.EditPlaceAsync(dialogs, editor) is { } added)
        {
            settings.Save(added, spot);
        }
    }

    private void ShowPlaces()
    {
        rebuilding = true;
        tiles.Clear();
        foreach (var item in settings.Places(spot))
        {
            tiles.Add(PlaceTile(item));
        }
        tiles.Add(AddTile(settings.CanAddPlace(spot)));
        Ui.Wrapped(note, settings.Opens(spot)
            ? words.T("They open out from the corner in this order. Drag to reorder.")
            : words.T("Nothing opens at this corner — Windows snaps the window as usual."));
        rebuilding = false;
    }

    private GridViewItem PlaceTile(PalettePlace item)
    {
        var plate = new Border
        {
            Width = TileWidth,
            Height = TileHeight,
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(6),
            Child = GridThumbnail.Create(item.Grid, item.Area, TileWidth - 12, TileHeight - 12),
        };
        plate.Loaded += (_, _) => plate.Background = Ui.Primary(Ui.IsDark(plate), 0.06);
        var remove = new Button
        {
            Content = Ui.Icon(Glyphs.Close, 8),
            Width = 18,
            Height = 18,
            Padding = new Thickness(0),
            CornerRadius = new CornerRadius(9),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, -6, -6, 0),
        };
        AutomationProperties.SetName(remove, words.T("Delete"));
        ToolTipService.SetToolTip(remove, words.T("Delete"));
        remove.Click += (_, _) => settings.Delete(item.Id, spot);
        var menu = new MenuFlyout();
        var editItem = new MenuFlyoutItem { Text = words.T("Edit…") };
        editItem.Click += async (_, _) => await EditAsync(item.Id);
        var deleteItem = new MenuFlyoutItem { Text = words.T("Delete") };
        deleteItem.Click += (_, _) => settings.Delete(item.Id, spot);
        menu.Items.Add(editItem);
        menu.Items.Add(deleteItem);
        var tile = new GridViewItem
        {
            Content = new Grid { Children = { plate, remove }, Tag = item.Id },
            Tag = item.Id,
            ContextFlyout = menu,
            Padding = new Thickness(6),
        };
        AutomationProperties.SetName(tile, $"{item.Grid.Columns} × {item.Grid.Rows}");
        return tile;
    }

    /// <summary>Always last: adds a place — dimmed once there are as many as fit.</summary>
    private GridViewItem AddTile(bool canAdd)
    {
        var dash = new Rectangle
        {
            Width = TileWidth,
            Height = TileHeight,
            RadiusX = 6,
            RadiusY = 6,
            StrokeThickness = 1,
            StrokeDashArray = new DoubleCollection { 3, 3 },
        };
        dash.Loaded += (_, _) => dash.Stroke = Ui.Primary(Ui.IsDark(dash), 0.3);
        var tile = new GridViewItem
        {
            Content = new Grid { Children = { dash, Ui.Icon(Glyphs.Add, 12) }, Tag = "add" },
            Tag = "add",
            CanDrag = false,
            IsEnabled = canAdd,
            Opacity = canAdd ? 1 : 0.4,
            Padding = new Thickness(6),
        };
        AutomationProperties.SetName(tile, words.T("Add"));
        ToolTipService.SetToolTip(tile, words.T("Add"));
        return tile;
    }

    /// <summary>
    /// Every spot at once, around a screen — the left and right edges between the corners; the top edge is Windows' own
    /// (<see cref="CornerPaletteSettingsViewModel.Offers"/>). Each card shows what opens there; the one picked is the one whose places
    /// are below. Spots are places on the screen: right stays right.
    /// </summary>
    private FrameworkElement Board()
    {
        var board = new Grid { ColumnSpacing = 10, Padding = new Thickness(10), FlowDirection = FlowDirection.LeftToRight };
        board.Loaded += (_, _) => board.Background = Ui.Primary(Ui.IsDark(board), 0.04);
        board.CornerRadius = new CornerRadius(10);
        board.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        board.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        board.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        StackPanel Column(params PaletteSpot[] spots)
        {
            var stack = new StackPanel { Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
            foreach (var each in spots.Where(Offered))
            {
                stack.Children.Add(Card(each));
            }
            return stack;
        }
        var left = Column(PaletteSpot.TopLeft, PaletteSpot.Left, PaletteSpot.BottomLeft);
        var right = Column(PaletteSpot.TopRight, PaletteSpot.Right, PaletteSpot.BottomRight);
        var middle = Column(PaletteSpot.Top);
        middle.Children.Add(Screen());
        Grid.SetColumn(middle, 1);
        Grid.SetColumn(right, 2);
        board.Children.Add(left);
        board.Children.Add(middle);
        board.Children.Add(right);
        return board;
    }

    private Button Card(PaletteSpot each)
    {
        var card = new Button
        {
            Height = 30,
            Padding = new Thickness(8, 0, 8, 0),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = each.IsRight() ? HorizontalAlignment.Right
                : each.IsLeft() ? HorizontalAlignment.Left : HorizontalAlignment.Center,
            BorderThickness = new Thickness(2),
        };
        AutomationProperties.SetName(card, SpotName(each));
        card.Click += (_, _) => Pick(each);
        card.ActualThemeChanged += (_, _) => ShowCard(each);
        cards[each] = card;
        return card;
    }

    /// <summary>What a card shows: the first places on the spot's side — or a dash where Windows is left to snap as usual.</summary>
    private void ShowCard(PaletteSpot each)
    {
        if (!cards.TryGetValue(each, out var card))
        {
            return;
        }
        var shown = settings.Places(each);
        var dark = Ui.IsDark(card);
        var picked = each == spot;
        card.Background = picked ? new SolidColorBrush(WithAlpha(Themes.Accent(dark), 0.15)) : Ui.Primary(dark, 0.06);
        card.BorderBrush = picked ? Ui.Accent(dark) : new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        if (!settings.Opens(each))
        {
            card.Content = Ui.Text("—", "SecondaryTextStyle");
            return;
        }
        // As many as a card holds; past that, three and a count.
        const int fits = 4;
        var first = shown.Take(shown.Count > fits ? fits - 1 : fits).ToList();
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
        var pictures = each.IsRight() ? Enumerable.Reverse(first) : first;
        var more = shown.Count - first.Count;
        if (each.IsRight() && more > 0)
        {
            row.Children.Add(Ui.Text($"+{more}", "CaptionDimTextStyle"));
        }
        foreach (var item in pictures)
        {
            var picture = GridThumbnail.Create(item.Grid, item.Area, 26, 17);
            picture.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(picture);
        }
        if (!each.IsRight() && more > 0)
        {
            row.Children.Add(Ui.Text($"+{more}", "CaptionDimTextStyle"));
        }
        card.Content = row;
    }

    private void Pick(PaletteSpot each)
    {
        if (each == spot)
        {
            return;
        }
        var before = spot;
        spot = each;
        ShowPlaces();
        ShowCard(before);
        ShowCard(spot);
        paintScreen?.Invoke();
    }

    /// <summary>A screen with its spots marked — triangles at the corners, bars at the edges. Clicking near a spot picks it.</summary>
    private FrameworkElement Screen()
    {
        const double width = 160;
        var height = Math.Round(width * Ui.MainScreenAspect());
        var canvas = new Canvas { Width = width, Height = height, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        var face = new Rectangle { Width = width, Height = height, RadiusX = 6, RadiusY = 6, StrokeThickness = 1 };
        canvas.Children.Add(face);
        var marks = new Dictionary<PaletteSpot, Shape>();
        foreach (var each in PaletteSpots.All.Where(Offered))
        {
            Shape mark;
            if (each.IsCorner())
            {
                const double side = 12;
                var x = each.IsLeft() ? 4 : width - 4 - side;
                var y = each.IsTop() ? 4 : height - 4 - side;
                var cornerX = each.IsLeft() ? x : x + side;
                var cornerY = each.IsTop() ? y : y + side;
                mark = new Polygon
                {
                    Points = new PointCollection
                    {
                        new Windows.Foundation.Point(cornerX, cornerY),
                        new Windows.Foundation.Point(each.IsLeft() ? x + side : x, cornerY),
                        new Windows.Foundation.Point(cornerX, each.IsTop() ? y + side : y),
                    },
                };
            }
            else
            {
                var top = each == PaletteSpot.Top;
                mark = new Rectangle { Width = top ? 18 : 4, Height = top ? 4 : 18, RadiusX = 2, RadiusY = 2 };
                Canvas.SetLeft(mark, top ? (width - 18) / 2 : each == PaletteSpot.Left ? 4 : width - 8);
                Canvas.SetTop(mark, top ? 4 : (height - 18) / 2);
            }
            marks[each] = mark;
            canvas.Children.Add(mark);
        }
        void Paint()
        {
            var dark = Ui.IsDark(canvas);
            face.Fill = Ui.Primary(dark, 0.12);
            face.Stroke = Ui.Primary(dark, 0.2);
            foreach (var (each, mark) in marks)
            {
                mark.Fill = each == spot ? Ui.Accent(dark) : Ui.Primary(dark, 0.35);
            }
        }
        canvas.Loaded += (_, _) => Paint();
        canvas.ActualThemeChanged += (_, _) => Paint();
        canvas.Tapped += (_, args) =>
        {
            var point = args.GetPosition(canvas);
            var columnIndex = point.X < width / 3 ? 0 : point.X > width * 2 / 3 ? 2 : 1;
            var rowIndex = point.Y < height / 3 ? 0 : point.Y > height * 2 / 3 ? 2 : 1;
            PaletteSpot? found = (rowIndex, columnIndex) switch
            {
                (0, 0) => PaletteSpot.TopLeft,
                (0, 1) => PaletteSpot.Top,
                (0, 2) => PaletteSpot.TopRight,
                (1, 0) => PaletteSpot.Left,
                (1, 2) => PaletteSpot.Right,
                (2, 0) => PaletteSpot.BottomLeft,
                (2, 2) => PaletteSpot.BottomRight,
                _ => null,
            };
            if (found is { } picked && Offered(picked))
            {
                Pick(picked);
            }
        };
        paintScreen = Paint;
        AutomationProperties.SetAccessibilityView(canvas, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
        return new Viewbox { Child = canvas, MaxHeight = 66, Stretch = Stretch.Uniform };
    }

    /// <summary>Whether the palette can open at a spot — every one but those Windows keeps for itself.</summary>
    private bool Offered(PaletteSpot each) => settings.Offers(each);

    private static Windows.UI.Color WithAlpha(Windows.UI.Color color, double alpha) =>
        Windows.UI.Color.FromArgb((byte)Math.Round(alpha * 255), color.R, color.G, color.B);

    /// <summary>What a screen reader says for a spot. The sides are the margin labels' words.</summary>
    private string SpotName(PaletteSpot each) => each switch
    {
        PaletteSpot.TopLeft => words.T("Top Left"),
        PaletteSpot.Top => words.T("Top"),
        PaletteSpot.TopRight => words.T("Top Right"),
        PaletteSpot.Left => words.T("Left"),
        PaletteSpot.Right => words.T("Right"),
        PaletteSpot.BottomLeft => words.T("Bottom Left"),
        PaletteSpot.BottomRight => words.T("Bottom Right"),
        _ => throw new UnreachableException(),
    };
}

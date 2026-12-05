using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Waffle.Presentation;

namespace Waffle.Views;

/// <summary>
/// Settings ▸ Shortcuts: the saved layouts — each with its keys, its switch and a picture of its area; drag to reorder,
/// double-click to edit — the editor for one, and screen cycling.
/// </summary>
internal sealed class ShortcutsPane
{
    private readonly SettingsContext context;
    private readonly DialogHost dialogs;
    private readonly ObservableCollection<ListViewItem> rows = [];
    private readonly ListView list;
    private readonly StackPanel empty;
    private readonly Strings words;
    private readonly Button edit;
    private readonly Button delete;
    private bool rebuilding;

    public ShortcutsPane(SettingsContext context, Bindings bindings, DialogHost dialogs)
    {
        this.context = context;
        this.dialogs = dialogs;
        words = context.Words;
        edit = new() { Content = words.T("Edit…"), IsEnabled = false };
        delete = new() { Content = words.T("Delete"), IsEnabled = false };
        var (root, column) = Ui.Page(words.T("Shortcuts"));
        Root = root;

        list = new ListView
        {
            ItemsSource = rows,
            SelectionMode = ListViewSelectionMode.Single,
            CanReorderItems = true,
            CanDragItems = true,
            AllowDrop = true,
            MinHeight = 240,
            MaxHeight = 380,
        };
        list.SelectionChanged += (_, _) => edit.IsEnabled = delete.IsEnabled = Selected is not null;
        list.DoubleTapped += async (_, _) => await EditAsync(Selected);
        // The order means nothing to the shortcuts themselves, but it is kept.
        list.DragItemsCompleted += (_, _) =>
        {
            if (!rebuilding)
            {
                context.Layouts.Reorder([.. rows.Select(row => (Guid)row.Tag)]);
            }
        };

        empty = new StackPanel
        {
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MaxWidth = 360,
            Children =
            {
                Ui.Icon(Glyphs.Grid, 32),
                Centred(Ui.Text(words.T("No Layout Shortcuts"), "BodyStrongTextBlockStyle")),
                Centred(Ui.Caption(words.T("Save the layouts you use often, and send the front window to one with a single shortcut."))),
            },
        };
        var listArea = new Grid
        {
            Children =
            {
                new Border
                {
                    Child = list,
                    Style = Styles.Get("FieldBorderStyle"),
                    Padding = new Thickness(4),
                    MinHeight = 240,
                },
                empty,
            },
            Margin = new Thickness(0, 12, 0, 0),
        };
        column.Children.Add(listArea);

        var add = new Button { Content = words.T("New…") };
        add.Click += async (_, _) => await EditAsync(null);
        edit.Click += async (_, _) => await EditAsync(Selected);
        delete.Click += (_, _) =>
        {
            if (Selected is { } layout)
            {
                context.Layouts.Delete(layout.Id);
            }
        };
        column.Children.Add(new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Margin = new Thickness(0, 8, 0, 0),
            Children = { add, edit, delete },
        });

        var cycles = Ui.Card(Glyphs.Monitor, words.T("Press the same shortcut again to move to the next screen"), null, bindings.Toggle(
            context.Grid, () => context.Grid.CyclesScreens, on => context.Grid.CyclesScreens = on));
        cycles.Margin = new Thickness(0, 24, 0, 0);
        column.Children.Add(cycles);
        column.Children.Add(Ui.Footer(words.T("With several displays, pressing a layout shortcut again sends the window to the same spot on the next screen, and around again.")));

        bindings.When(changed => context.Layouts.Changed += changed, changed => context.Layouts.Changed -= changed, Rebuild);
        Rebuild();
    }

    public FrameworkElement Root { get; }

    private LayoutItem? Selected =>
        list.SelectedItem is ListViewItem { Tag: Guid id } ? context.Layouts.Layout(id) : null;

    private static TextBlock Centred(TextBlock text)
    {
        text.HorizontalAlignment = HorizontalAlignment.Center;
        text.TextAlignment = TextAlignment.Center;
        return text;
    }

    private async Task EditAsync(LayoutItem? layout)
    {
        await Editors.EditLayoutAsync(dialogs, context.Layouts, layout);
    }

    /// <summary>The rows again, from the store — keeping the selection.</summary>
    private void Rebuild()
    {
        rebuilding = true;
        var selected = (list.SelectedItem as ListViewItem)?.Tag as Guid?;
        rows.Clear();
        foreach (var layout in context.Layouts.Layouts)
        {
            rows.Add(Row(layout));
        }
        list.SelectedItem = rows.FirstOrDefault(row => (Guid)row.Tag == selected);
        empty.Visibility = rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        rebuilding = false;
    }

    private ListViewItem Row(LayoutItem layout)
    {
        var keys = context.Layouts.Keys(layout.Id);
        var line = Shortcuts.Describe(words, keys) + (layout.IsGlobal ? " " + words.T("· Global") : "");
        var text = new StackPanel
        {
            Spacing = 2,
            VerticalAlignment = VerticalAlignment.Center,
            Opacity = layout.IsEnabled ? 1 : 0.5,
            Children = { Ui.Text(layout.Name, "BodyStrongTextBlockStyle"), Ui.Text(line, "SecondaryTextStyle") },
        };
        // On and off without opening the editor; the switch stays fully there so a row turned off reads as one to turn on.
        var toggle = new ToggleSwitch { IsOn = layout.IsEnabled, OnContent = "", OffContent = "", MinWidth = 0 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(toggle, words.T("Enable shortcut"));
        toggle.Toggled += (_, _) => context.Layouts.SetEnabled(toggle.IsOn, layout.Id);
        var picture = GridThumbnail.Create(layout.Grid, layout.Area, 64, 40);
        picture.Opacity = layout.IsEnabled ? 1 : 0.5;
        picture.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 12, Padding = new Thickness(4, 6, 4, 6) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(toggle, 1);
        Grid.SetColumn(picture, 2);
        row.Children.Add(text);
        row.Children.Add(toggle);
        row.Children.Add(picture);

        var menu = new MenuFlyout();
        var editItem = new MenuFlyoutItem { Text = words.T("Edit…") };
        editItem.Click += async (_, _) => await EditAsync(context.Layouts.Layout(layout.Id));
        var deleteItem = new MenuFlyoutItem { Text = words.T("Delete") };
        deleteItem.Click += (_, _) => context.Layouts.Delete(layout.Id);
        menu.Items.Add(editItem);
        menu.Items.Add(deleteItem);
        return new ListViewItem
        {
            Content = row,
            Tag = layout.Id,
            ContextFlyout = menu,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
        };
    }
}

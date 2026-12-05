using Waffle.Domain;
using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>A grid of an editor's own and the area drawn on it. A new grid drops the area: it was drawn on the old one.</summary>
public sealed class GridAreaEditor : ViewModel
{
    private GridDimensions grid;
    private CellArea? area;

    public GridAreaEditor(GridDimensions grid, CellArea? area)
    {
        this.grid = grid;
        this.area = area;
    }

    public GridDimensions Grid => grid;

    /// <summary>The area chosen; null until one is.</summary>
    public CellArea? Area => area;

    public void SetGrid(GridDimensions newGrid)
    {
        if (Set(ref grid, newGrid, nameof(Grid)))
        {
            Set(ref area, null, nameof(Area));
        }
    }

    public void Choose(CellArea chosen) => Set(ref area, chosen, nameof(Area));
}

/// <summary>
/// The editor of a layout shortcut, new or saved: its name, keys, grid, area and two switches. The keys it records are
/// kept here until Save; Cancel — or closing it — leaves the layout and its keys as they were.
/// </summary>
public sealed class LayoutEditor : ViewModel
{
    private readonly LayoutShortcuts layouts;
    private readonly Guid id;
    private ShortcutKeys? keys;
    private string name;
    private bool isEnabled;
    private bool isGlobal;

    internal LayoutEditor(LayoutShortcuts layouts, LayoutShortcut start, bool isNew, ShortcutRecorderModel recorder)
    {
        this.layouts = layouts;
        id = start.Id;
        IsNew = isNew;
        name = start.Name;
        isEnabled = start.IsEnabled;
        isGlobal = start.IsGlobal;
        Recorder = recorder;
        keys = recorder.Value;
        recorder.Recorded += recorded => keys = recorded;
        // A new layout has no area until one is drawn.
        Area = new GridAreaEditor(new GridDimensions(start.Grid), isNew ? null : new CellArea(start.Area));
        Area.PropertyChanged += (_, _) => Announce(nameof(CanSave));
    }

    public bool IsNew { get; }

    /// <summary>The field for its keys.</summary>
    public ShortcutRecorderModel Recorder { get; }

    public GridAreaEditor Area { get; }

    /// <summary>The name as typed; it is saved without the space around it.</summary>
    public string Name
    {
        get => name;
        set
        {
            if (Set(ref name, value))
            {
                Announce(nameof(CanSave));
            }
        }
    }

    public bool IsEnabled
    {
        get => isEnabled;
        set => Set(ref isEnabled, value);
    }

    public bool IsGlobal
    {
        get => isGlobal;
        set => Set(ref isGlobal, value);
    }

    /// <summary>Save waits for a name and an area.</summary>
    public bool CanSave => LayoutShortcuts.Name(name) is not null && Area.Area is not null;

    /// <summary>The editor goes away, saved or not: recording stops.</summary>
    public void Close() => Recorder.StopRecording();

    /// <summary>The layout, with the keys recorded here. False — and nothing saved — while Save waits.</summary>
    public bool Save()
    {
        Close();
        if (LayoutShortcuts.Name(name) is not { } named || Area.Area is not { } area)
        {
            return false;
        }
        layouts.Save(new LayoutShortcut(id, named, Area.Grid.Size, area.Area, isEnabled, isGlobal), keys?.Hotkey);
        return true;
    }
}

/// <summary>
/// The editor of a corner's place, new or saved: its grid and its area. Made by <see cref="CornerPaletteSettingsViewModel.NewPlace"/>
/// or <see cref="CornerPaletteSettingsViewModel.EditPlace"/>, so whether it is new is how it came to be.
/// </summary>
public sealed class PlaceEditor
{
    private readonly PalettePlace place;

    /// <param name="place">The place to edit — a new one starts on its grid, its area still to be drawn.</param>
    /// <param name="isNew">Not kept yet: the editor starts on its grid with no area.</param>
    internal PlaceEditor(PalettePlace place, bool isNew)
    {
        this.place = place;
        IsNew = isNew;
        Area = new GridAreaEditor(place.Grid, isNew ? null : place.Area);
    }

    public bool IsNew { get; }

    public GridAreaEditor Area { get; }

    /// <summary>Save waits for an area.</summary>
    public bool CanSave => Area.Area is not null;

    /// <summary>The place as edited, with its id, or null while Save waits.</summary>
    public PalettePlace? Result() => Area.Area is not { } area ? null : place with { Grid = Area.Grid, Area = area };
}

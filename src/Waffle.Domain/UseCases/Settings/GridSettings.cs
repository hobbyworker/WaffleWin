namespace Waffle.Domain.UseCases;

/// <summary>
/// The grid, margin, panel and shortcut settings: each with its default and its range, and what the placements and the
/// panel make of them — margins switched on and off and kept to their range, opacities kept where the panel stays
/// visible.
/// </summary>
public sealed class GridSettings(ISettingsRepository store)
{
    /// <summary>Margins are whole device-independent pixels, 0…<see cref="MaxMargin"/>.</summary>
    public const int MaxMargin = 200;

    /// <summary>Below 30 % the panel gets hard to make out over a busy screen.</summary>
    public const double MinOpacity = 0.3;

    public const double MaxOpacity = 1.0;

    /// <summary>A setting may have changed — whatever shows one reads it again.</summary>
    public event Action? Changed
    {
        add => store.Changed += value;
        remove => store.Changed -= value;
    }

    /// <summary>Settings ▸ Grid's columns and rows — the panel's grid when it starts with this one, and a new layout's at first.</summary>
    public GridSize DefaultGrid
    {
        get => new(store.GetInt(Setting.Columns) ?? Defaults.Columns, store.GetInt(Setting.Rows) ?? Defaults.Rows);
        set
        {
            store.SetInt(Setting.Columns, value.Columns);
            store.SetInt(Setting.Rows, value.Rows);
        }
    }

    /// <summary>The grid the panel last had, when it doesn't start with the default one.</summary>
    public GridSize LastGrid
    {
        get
        {
            var fallback = DefaultGrid;
            return new(store.GetInt(Setting.LastColumns) ?? fallback.Columns, store.GetInt(Setting.LastRows) ?? fallback.Rows);
        }
        set
        {
            store.SetInt(Setting.LastColumns, value.Columns);
            store.SetInt(Setting.LastRows, value.Rows);
        }
    }

    /// <summary>On: the panel's own columns and rows can't be changed, since a change there would be gone next time.</summary>
    public bool StartsWithDefaultGrid
    {
        get => store.GetBool(Setting.StartsWithDefaultGrid) ?? Defaults.StartsWithDefaultGrid;
        set => store.SetBool(Setting.StartsWithDefaultGrid, value);
    }

    /// <summary>The grid the panel opens with.</summary>
    public GridSize PanelGrid => StartsWithDefaultGrid ? DefaultGrid : LastGrid;

    /// <summary>The margins every placement keeps, in device-independent pixels. A part that is switched off gives 0.</summary>
    public GridMargins Margins
    {
        get
        {
            var edges = EdgeMarginsEnabled;
            var gaps = GapsEnabled;
            return new GridMargins(
                edges ? MarginTop : 0, edges ? MarginLeft : 0, edges ? MarginBottom : 0, edges ? MarginRight : 0,
                gaps ? GapHorizontal : 0, gaps ? GapVertical : 0);
        }
    }

    public bool EdgeMarginsEnabled
    {
        get => store.GetBool(Setting.EdgeMarginsEnabled) ?? Defaults.EdgeMarginsEnabled;
        set => store.SetBool(Setting.EdgeMarginsEnabled, value);
    }

    public bool GapsEnabled
    {
        get => store.GetBool(Setting.GapsEnabled) ?? Defaults.GapsEnabled;
        set => store.SetBool(Setting.GapsEnabled, value);
    }

    // Each margin as set, whether or not its part is switched on — held to 0…MaxMargin both ways.

    public int MarginTop
    {
        get => Margin(Setting.MarginTop);
        set => SetMargin(Setting.MarginTop, value);
    }

    public int MarginLeft
    {
        get => Margin(Setting.MarginLeft);
        set => SetMargin(Setting.MarginLeft, value);
    }

    public int MarginBottom
    {
        get => Margin(Setting.MarginBottom);
        set => SetMargin(Setting.MarginBottom, value);
    }

    public int MarginRight
    {
        get => Margin(Setting.MarginRight);
        set => SetMargin(Setting.MarginRight, value);
    }

    public int GapHorizontal
    {
        get => Margin(Setting.GapHorizontal);
        set => SetMargin(Setting.GapHorizontal, value);
    }

    public int GapVertical
    {
        get => Margin(Setting.GapVertical);
        set => SetMargin(Setting.GapVertical, value);
    }

    /// <summary>The panel's folded controls offer this as well as Settings ▸ Grid.</summary>
    public bool KeepsPanelOpen
    {
        get => store.GetBool(Setting.KeepsPanelOpen) ?? Defaults.KeepsPanelOpen;
        set => store.SetBool(Setting.KeepsPanelOpen, value);
    }

    /// <summary>The panel's folded controls offer this as well as Settings ▸ Grid. The corner palette follows it too.</summary>
    public bool ShowsResizePreview
    {
        get => store.GetBool(Setting.ShowsResizePreview) ?? Defaults.ShowsResizePreview;
        set => store.SetBool(Setting.ShowsResizePreview, value);
    }

    /// <summary>Whether the panel's columns and rows controls are unfolded. The panel sets it.</summary>
    public bool ShowsGridControls
    {
        get => store.GetBool(Setting.ShowsGridControls) ?? Defaults.ShowsGridControls;
        set => store.SetBool(Setting.ShowsGridControls, value);
    }

    /// <summary>Pressing a layout shortcut again moves the window on to the next screen.</summary>
    public bool CyclesScreens
    {
        get => store.GetBool(Setting.CyclesScreens) ?? Defaults.CyclesScreens;
        set => store.SetBool(Setting.CyclesScreens, value);
    }

    /// <summary>The grid a new layout starts on: the last saved layout's, or the default grid until one has been saved.</summary>
    public GridSize LastLayoutGrid
    {
        get
        {
            var fallback = DefaultGrid;
            return new(store.GetInt(Setting.LastLayoutColumns) ?? fallback.Columns,
                       store.GetInt(Setting.LastLayoutRows) ?? fallback.Rows);
        }
        set
        {
            store.SetInt(Setting.LastLayoutColumns, value.Columns);
            store.SetInt(Setting.LastLayoutRows, value.Rows);
        }
    }

    /// <summary>Everything in the panel but the grid — never so faint the panel can't be made out.</summary>
    public double BackgroundOpacity
    {
        get => Opacity(Setting.BackgroundOpacity, Defaults.BackgroundOpacity);
        set => store.SetDouble(Setting.BackgroundOpacity, Math.Clamp(value, MinOpacity, MaxOpacity));
    }

    /// <summary>The grid's own opacity in the panel.</summary>
    public double GridOpacity
    {
        get => Opacity(Setting.GridOpacity, Defaults.GridOpacity);
        set => store.SetDouble(Setting.GridOpacity, Math.Clamp(value, MinOpacity, MaxOpacity));
    }

    private int Margin(Setting setting) => Math.Clamp(store.GetInt(setting) ?? Defaults.Margin, 0, MaxMargin);

    private void SetMargin(Setting setting, int value) => store.SetInt(setting, Math.Clamp(value, 0, MaxMargin));

    private double Opacity(Setting setting, double fallback) =>
        Math.Clamp(store.GetDouble(setting) ?? fallback, MinOpacity, MaxOpacity);

    public static class Defaults
    {
        public const int Columns = 6;
        public const int Rows = 6;
        public const bool StartsWithDefaultGrid = false;
        public const bool EdgeMarginsEnabled = false;
        public const bool GapsEnabled = false;
        public const int Margin = 10;
        public const bool KeepsPanelOpen = true;
        public const bool ShowsResizePreview = true;
        public const double BackgroundOpacity = 1.0;
        public const double GridOpacity = 0.8;
        public const bool ShowsGridControls = false;
        public const bool CyclesScreens = false;
    }
}

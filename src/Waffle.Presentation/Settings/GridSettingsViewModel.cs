using Waffle.Domain;
using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>One of the six margins of Settings ▸ Margins.</summary>
public enum MarginSide
{
    Top,
    Bottom,
    Left,
    Right,
    BetweenColumns,
    BetweenRows,
}

/// <summary>
/// Settings ▸ Grid and Settings ▸ Margins, and Settings ▸ Shortcuts' screen cycling: each setting as the panes show it,
/// written back as it changes, and changed here whenever it changed elsewhere — the panel's own switches among them.
/// </summary>
public sealed class GridSettingsViewModel : ViewModel
{
    public const int MaxMargin = GridSettings.MaxMargin;

    /// <summary>The sliders stop short of <see cref="MaxMargin"/> and move in tens; a bigger margin is typed in.</summary>
    public const int SliderMaxMargin = 80;

    public const int MarginStep = 10;

    public const double MinOpacity = GridSettings.MinOpacity;

    public const double MaxOpacity = GridSettings.MaxOpacity;

    private readonly GridSettings settings;
    private int columns;
    private int rows;
    private bool startsWithDefaultGrid;
    private double gridOpacity;
    private double backgroundOpacity;
    private bool keepsPanelOpen;
    private bool showsResizePreview;
    private bool edgeMarginsEnabled;
    private bool gapsEnabled;
    private int marginTop;
    private int marginBottom;
    private int marginLeft;
    private int marginRight;
    private int gapHorizontal;
    private int gapVertical;
    private bool cyclesScreens;

    public GridSettingsViewModel(GridSettings settings)
    {
        this.settings = settings;
        Read();
        settings.Changed += Read;
    }

    public int Columns
    {
        get => columns;
        set
        {
            if (Set(ref columns, value))
            {
                settings.DefaultGrid = new GridSize(value, settings.DefaultGrid.Rows);
            }
        }
    }

    public int Rows
    {
        get => rows;
        set
        {
            if (Set(ref rows, value))
            {
                settings.DefaultGrid = new GridSize(settings.DefaultGrid.Columns, value);
            }
        }
    }

    public bool StartsWithDefaultGrid
    {
        get => startsWithDefaultGrid;
        set
        {
            if (Set(ref startsWithDefaultGrid, value))
            {
                settings.StartsWithDefaultGrid = value;
            }
        }
    }

    /// <summary><see cref="MinOpacity"/>…<see cref="MaxOpacity"/>.</summary>
    public double GridOpacity
    {
        get => gridOpacity;
        set
        {
            if (Set(ref gridOpacity, value))
            {
                settings.GridOpacity = value;
            }
        }
    }

    public double BackgroundOpacity
    {
        get => backgroundOpacity;
        set
        {
            if (Set(ref backgroundOpacity, value))
            {
                settings.BackgroundOpacity = value;
            }
        }
    }

    public bool KeepsPanelOpen
    {
        get => keepsPanelOpen;
        set
        {
            if (Set(ref keepsPanelOpen, value))
            {
                settings.KeepsPanelOpen = value;
            }
        }
    }

    public bool ShowsResizePreview
    {
        get => showsResizePreview;
        set
        {
            if (Set(ref showsResizePreview, value))
            {
                settings.ShowsResizePreview = value;
            }
        }
    }

    public bool EdgeMarginsEnabled
    {
        get => edgeMarginsEnabled;
        set
        {
            if (Set(ref edgeMarginsEnabled, value))
            {
                settings.EdgeMarginsEnabled = value;
            }
        }
    }

    public bool GapsEnabled
    {
        get => gapsEnabled;
        set
        {
            if (Set(ref gapsEnabled, value))
            {
                settings.GapsEnabled = value;
            }
        }
    }

    public bool CyclesScreens
    {
        get => cyclesScreens;
        set
        {
            if (Set(ref cyclesScreens, value))
            {
                settings.CyclesScreens = value;
            }
        }
    }

    /// <summary>One margin as set, whether or not its part is switched on — 0…<see cref="MaxMargin"/>.</summary>
    public int Margin(MarginSide side) => side switch
    {
        MarginSide.Top => marginTop,
        MarginSide.Bottom => marginBottom,
        MarginSide.Left => marginLeft,
        MarginSide.Right => marginRight,
        MarginSide.BetweenColumns => gapHorizontal,
        MarginSide.BetweenRows => gapVertical,
        _ => throw new ArgumentOutOfRangeException(nameof(side), side, null),
    };

    public void SetMargin(MarginSide side, int value)
    {
        switch (side)
        {
            case MarginSide.Top:
                settings.MarginTop = value;
                break;
            case MarginSide.Bottom:
                settings.MarginBottom = value;
                break;
            case MarginSide.Left:
                settings.MarginLeft = value;
                break;
            case MarginSide.Right:
                settings.MarginRight = value;
                break;
            case MarginSide.BetweenColumns:
                settings.GapHorizontal = value;
                break;
            case MarginSide.BetweenRows:
                settings.GapVertical = value;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(side), side, null);
        }
    }

    /// <summary>Everything again from the settings — each property that moved says so.</summary>
    private void Read()
    {
        var grid = settings.DefaultGrid;
        Set(ref columns, grid.Columns, nameof(Columns));
        Set(ref rows, grid.Rows, nameof(Rows));
        Set(ref startsWithDefaultGrid, settings.StartsWithDefaultGrid, nameof(StartsWithDefaultGrid));
        Set(ref gridOpacity, settings.GridOpacity, nameof(GridOpacity));
        Set(ref backgroundOpacity, settings.BackgroundOpacity, nameof(BackgroundOpacity));
        Set(ref keepsPanelOpen, settings.KeepsPanelOpen, nameof(KeepsPanelOpen));
        Set(ref showsResizePreview, settings.ShowsResizePreview, nameof(ShowsResizePreview));
        Set(ref edgeMarginsEnabled, settings.EdgeMarginsEnabled, nameof(EdgeMarginsEnabled));
        Set(ref gapsEnabled, settings.GapsEnabled, nameof(GapsEnabled));
        Set(ref cyclesScreens, settings.CyclesScreens, nameof(CyclesScreens));
        // The margins have no property of their own: a change to one is a change to "the margins".
        var margins = marginTop != settings.MarginTop || marginBottom != settings.MarginBottom
            || marginLeft != settings.MarginLeft || marginRight != settings.MarginRight
            || gapHorizontal != settings.GapHorizontal || gapVertical != settings.GapVertical;
        marginTop = settings.MarginTop;
        marginBottom = settings.MarginBottom;
        marginLeft = settings.MarginLeft;
        marginRight = settings.MarginRight;
        gapHorizontal = settings.GapHorizontal;
        gapVertical = settings.GapVertical;
        if (margins)
        {
            Announce(nameof(Margin));
        }
    }
}

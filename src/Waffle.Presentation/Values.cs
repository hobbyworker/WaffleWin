using System.Diagnostics;
using Waffle.Domain;
using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

// What the windows draw and edit, as the windows see it. The windows don't reference the domain: a grid, an area of it,
// the margins, a spot, a place, a layout and a key combination come to them as these, and go back to the domain through
// them. Each takes its domain value apart and puts it back together, so the rules — clamping, the default places — stay
// the domain's.

/// <summary>Columns × rows, as the windows show and change them (the domain's GridSize) — held to Min…Max the same way.</summary>
public readonly record struct GridDimensions
{
    public const int Min = GridSize.Min;

    public const int Max = GridSize.Max;

    public GridDimensions(int columns, int rows)
        : this(new GridSize(columns, rows))
    {
    }

    internal GridDimensions(GridSize size)
    {
        Columns = size.Columns;
        Rows = size.Rows;
    }

    public int Columns { get; }

    public int Rows { get; }

    /// <summary>The whole grid, as one area.</summary>
    public CellArea Everything => new(Size.Everything);

    internal GridSize Size => new(Columns, Rows);

    /// <summary>A columns or rows value held to Min…Max.</summary>
    public static int Clamp(int value) => GridSize.Clamp(value);
}

/// <summary>A cell of a grid: its column and row, row 0 the top one (the domain's GridCell).</summary>
public readonly record struct CellPosition(int Column, int Row)
{
    internal CellPosition(GridCell cell)
        : this(cell.Column, cell.Row)
    {
    }

    internal GridCell Cell => new(Column, Row);
}

/// <summary>
/// A rectangle of cells — its top-left cell and how many columns and rows it spans — as the windows show and pick it
/// (the domain's GridArea).
/// </summary>
public readonly record struct CellArea
{
    public CellArea(int column, int row, int columnSpan, int rowSpan)
        : this(new GridArea(column, row, columnSpan, rowSpan))
    {
    }

    internal CellArea(GridArea area)
    {
        Column = area.Column;
        Row = area.Row;
        ColumnSpan = area.ColumnSpan;
        RowSpan = area.RowSpan;
    }

    public int Column { get; }

    public int Row { get; }

    public int ColumnSpan { get; }

    public int RowSpan { get; }

    internal GridArea Area => new(Column, Row, ColumnSpan, RowSpan);

    /// <summary>The area two cells mark out, whichever way the drag between them went.</summary>
    public static CellArea Spanning(CellPosition a, CellPosition b) => new(GridArea.Spanning(a.Cell, b.Cell));

    public bool Contains(CellPosition cell) => Area.Contains(cell.Cell);

    /// <summary>What of the area lies on <paramref name="grid"/> — the whole grid when none of it does. What a window is sent to.</summary>
    public CellArea Within(GridDimensions grid) => new(Area.ClampedTo(grid.Size) ?? grid.Size.Everything);
}

/// <summary>
/// The space every placement keeps free — at the screen's edges and between windows — as the grid panel draws it into its
/// grid, in the screen's own units (the domain's GridMargins).
/// </summary>
public readonly record struct PlacementMargins
{
    internal PlacementMargins(GridMargins margins)
    {
        Top = margins.Top;
        Left = margins.Left;
        Bottom = margins.Bottom;
        Right = margins.Right;
        HorizontalGap = margins.HorizontalGap;
        VerticalGap = margins.VerticalGap;
    }

    public static PlacementMargins None => default;

    public double Top { get; }

    public double Left { get; }

    public double Bottom { get; }

    public double Right { get; }

    public double HorizontalGap { get; }

    public double VerticalGap { get; }

    internal GridMargins Margins => new(Top, Left, Bottom, Right, HorizontalGap, VerticalGap);
}

/// <summary>A spot on a screen's border where the corner palette opens, as Settings ▸ Corner shows it (the domain's ScreenSpot).</summary>
public enum PaletteSpot
{
    TopLeft,
    Top,
    TopRight,
    Left,
    Right,
    BottomLeft,
    BottomRight,
}

public static class PaletteSpots
{
    public static IReadOnlyList<PaletteSpot> All { get; } = [.. Enum.GetValues<PaletteSpot>()];

    public static bool IsCorner(this PaletteSpot spot) => spot.Spot().IsCorner();

    /// <summary>On the top side: the top corners and the top edge.</summary>
    public static bool IsTop(this PaletteSpot spot) => spot.Spot().IsTop();

    /// <summary>On the left side: the left corners and the left edge.</summary>
    public static bool IsLeft(this PaletteSpot spot) => spot.Spot().IsLeft();

    /// <summary>On the right side: the right corners and the right edge.</summary>
    public static bool IsRight(this PaletteSpot spot) => spot.Spot().IsRight();

    // Each conversion between an enum of the domain and one of the windows names every value, so a value added to either
    // doesn't build until it has a case: IDE0072 is an error (.editorconfig). The discard arm is for the values an enum has
    // no name for, which can't come from the domain.
    internal static ScreenSpot Spot(this PaletteSpot spot) => spot switch
    {
        PaletteSpot.TopLeft => ScreenSpot.TopLeft,
        PaletteSpot.Top => ScreenSpot.Top,
        PaletteSpot.TopRight => ScreenSpot.TopRight,
        PaletteSpot.Left => ScreenSpot.Left,
        PaletteSpot.Right => ScreenSpot.Right,
        PaletteSpot.BottomLeft => ScreenSpot.BottomLeft,
        PaletteSpot.BottomRight => ScreenSpot.BottomRight,
        _ => throw new UnreachableException(),
    };

    internal static PaletteSpot Shown(this ScreenSpot spot) => spot switch
    {
        ScreenSpot.TopLeft => PaletteSpot.TopLeft,
        ScreenSpot.Top => PaletteSpot.Top,
        ScreenSpot.TopRight => PaletteSpot.TopRight,
        ScreenSpot.Left => PaletteSpot.Left,
        ScreenSpot.Right => PaletteSpot.Right,
        ScreenSpot.BottomLeft => PaletteSpot.BottomLeft,
        ScreenSpot.BottomRight => PaletteSpot.BottomRight,
        _ => throw new UnreachableException(),
    };
}

/// <summary>One place a spot offers — an area of a grid of its own — as Settings ▸ Corner shows and edits it, and as the palette draws it.</summary>
public sealed record PalettePlace(Guid Id, GridDimensions Grid, CellArea Area)
{
    internal PalettePlace(CornerPaletteItem item)
        : this(item.Id, new GridDimensions(item.Grid), new CellArea(item.Area))
    {
    }

    internal CornerPaletteItem Item => new(Id, Grid.Size, Area.Area);
}

/// <summary>A saved layout, as Settings ▸ Shortcuts lists and edits it (the domain's LayoutShortcut). Its keys are kept apart.</summary>
/// <param name="Grid">The grid the area was drawn on — changing the panel's grid must not reshape it.</param>
/// <param name="IsGlobal">Global shortcuts work anywhere; the others only while the grid panel has focus.</param>
public sealed record LayoutItem(Guid Id, string Name, GridDimensions Grid, CellArea Area, bool IsEnabled, bool IsGlobal)
{
    internal LayoutItem(LayoutShortcut layout)
        : this(layout.Id, layout.Name, new GridDimensions(layout.Grid), new CellArea(layout.Area), layout.IsEnabled, layout.IsGlobal)
    {
    }

    internal LayoutShortcut Layout => new(Id, Name, Grid.Size, Area.Area, IsEnabled, IsGlobal);
}

/// <summary>Light, dark or the system's, as Settings ▸ UI offers it (the domain's Appearance).</summary>
public enum AppearanceMode
{
    System,
    Light,
    Dark,
}

internal static class AppearanceModes
{
    public static AppearanceMode ToMode(this Appearance appearance) => appearance switch
    {
        Appearance.System => AppearanceMode.System,
        Appearance.Light => AppearanceMode.Light,
        Appearance.Dark => AppearanceMode.Dark,
        _ => throw new UnreachableException(),
    };

    public static Appearance ToAppearance(this AppearanceMode mode) => mode switch
    {
        AppearanceMode.System => Appearance.System,
        AppearanceMode.Light => Appearance.Light,
        AppearanceMode.Dark => Appearance.Dark,
        _ => throw new UnreachableException(),
    };
}

/// <summary>The modifier keys of a combination, as the windows read them off the keyboard (the domain's HotkeyModifiers).</summary>
[Flags]
public enum ModifierKeys
{
    None = 0,
    Alt = 0x1,
    Control = 0x2,
    Shift = 0x4,
    Windows = 0x8,
}

/// <summary>A key combination as the windows show it: its modifiers and its key, a Windows virtual-key code (the domain's Hotkey).</summary>
public readonly record struct ShortcutKeys(ModifierKeys Modifiers, int Key)
{
    internal ShortcutKeys(Hotkey keys)
        : this(ModifierKeysOf(keys.Modifiers), keys.Key)
    {
    }

    internal Hotkey Hotkey => new(HotkeyModifiersOf(Modifiers), Key);

    internal static ModifierKeys ModifierKeysOf(HotkeyModifiers modifiers) =>
        (modifiers.HasFlag(HotkeyModifiers.Alt) ? ModifierKeys.Alt : ModifierKeys.None)
        | (modifiers.HasFlag(HotkeyModifiers.Control) ? ModifierKeys.Control : ModifierKeys.None)
        | (modifiers.HasFlag(HotkeyModifiers.Shift) ? ModifierKeys.Shift : ModifierKeys.None)
        | (modifiers.HasFlag(HotkeyModifiers.Windows) ? ModifierKeys.Windows : ModifierKeys.None);

    internal static HotkeyModifiers HotkeyModifiersOf(ModifierKeys modifiers) =>
        (modifiers.HasFlag(ModifierKeys.Alt) ? HotkeyModifiers.Alt : HotkeyModifiers.None)
        | (modifiers.HasFlag(ModifierKeys.Control) ? HotkeyModifiers.Control : HotkeyModifiers.None)
        | (modifiers.HasFlag(ModifierKeys.Shift) ? HotkeyModifiers.Shift : HotkeyModifiers.None)
        | (modifiers.HasFlag(ModifierKeys.Windows) ? HotkeyModifiers.Windows : HotkeyModifiers.None);
}

/// <summary>Why a combination wasn't taken — who has it already (the domain's ShortcutConflict).</summary>
public abstract record ShortcutProblem
{
    private ShortcutProblem()
    {
    }

    /// <summary>The grid panel's own shortcut.</summary>
    public sealed record GridPanel : ShortcutProblem;

    /// <summary>Another layout, by its name.</summary>
    public sealed record Layout(string Name) : ShortcutProblem;

    /// <summary>Windows, or another app.</summary>
    public sealed record OtherApp : ShortcutProblem;

    internal static ShortcutProblem Of(ShortcutConflict conflict) => conflict switch
    {
        ShortcutConflict.GridPanel => new GridPanel(),
        ShortcutConflict.Layout layout => new Layout(layout.Name),
        _ => new OtherApp(),
    };
}

/// <summary>What became of an import, as the windows tell it (the domain's ImportOutcome).</summary>
public enum SettingsImport
{
    Imported,

    /// <summary>Not a settings file, or not one of this app's.</summary>
    NotASettingsFile,

    /// <summary>The file couldn't be read; nothing changed.</summary>
    CouldNotRead,

    /// <summary>Written by a newer version, in a form this one may not read right.</summary>
    NewerFormat,

    /// <summary>The app's own settings couldn't be written; nothing changed, and the app doesn't relaunch.</summary>
    CouldNotSave,

    /// <summary>Imported, but the app couldn't start again — this copy goes on with the imported settings.</summary>
    NotRelaunched,
}

/// <summary>What became of Reset All Settings.</summary>
public enum SettingsResetResult
{
    /// <summary>Reset — the app is relaunching.</summary>
    Reset,

    /// <summary>The app's own settings couldn't be written; nothing changed.</summary>
    CouldNotSave,

    /// <summary>Reset, but the app couldn't start again — this copy goes on with the defaults.</summary>
    NotRelaunched,
}

/// <summary>Why a file the user chose couldn't be saved — exported settings, a copy of the log — as the windows tell it (the domain's FileWriteFailure).</summary>
public enum SaveFailure
{
    /// <summary>The place can't be written to: no permission, or it is read-only.</summary>
    NoPermission,

    /// <summary>The disk is full.</summary>
    OutOfSpace,

    /// <summary>Anything else.</summary>
    Other,
}

internal static class Outcomes
{
    public static SettingsImport Shown(this ImportOutcome outcome) => outcome switch
    {
        ImportOutcome.Imported => SettingsImport.Imported,
        ImportOutcome.NotASettingsFile => SettingsImport.NotASettingsFile,
        ImportOutcome.CouldNotRead => SettingsImport.CouldNotRead,
        ImportOutcome.NewerFormat => SettingsImport.NewerFormat,
        ImportOutcome.CouldNotSave => SettingsImport.CouldNotSave,
        _ => throw new UnreachableException(),
    };

    public static SaveFailure Shown(this FileWriteFailure failure) => failure switch
    {
        FileWriteFailure.NoPermission => SaveFailure.NoPermission,
        FileWriteFailure.OutOfSpace => SaveFailure.OutOfSpace,
        FileWriteFailure.Other => SaveFailure.Other,
        _ => throw new UnreachableException(),
    };
}

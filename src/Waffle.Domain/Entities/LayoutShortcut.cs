namespace Waffle.Domain;

/// <summary>
/// A saved layout: a name and an area of a grid that a shortcut sends the front window to. Its keys are kept apart from
/// it, under its id (<see cref="ShortcutSlot.Layout"/>) — renaming keeps them, deleting the layout drops them.
/// </summary>
/// <param name="Grid">The grid the area was drawn on — changing the panel's grid must not reshape it.</param>
/// <param name="IsGlobal">Global shortcuts work anywhere; the others only while the grid panel has focus.</param>
public sealed record LayoutShortcut(Guid Id, string Name, GridSize Grid, GridArea Area, bool IsEnabled, bool IsGlobal)
{
    /// <summary>
    /// A kept layout, read back. What was kept without its switches reads as a new layout starts — on and global — and
    /// without a name as none.
    /// </summary>
    public static LayoutShortcut Kept(Guid id, string? name, GridSize grid, GridArea area, bool? isEnabled, bool? isGlobal) =>
        new(id, name ?? "", grid, area, isEnabled ?? true, isGlobal ?? true);
}

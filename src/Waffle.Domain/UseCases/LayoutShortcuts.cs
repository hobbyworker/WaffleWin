namespace Waffle.Domain.UseCases;

/// <summary>
/// The saved layouts and their keys, and the grid panel's own shortcut: their order, saving one, switching one off,
/// deleting one — its keys go with it — and who has a combination already. <see cref="Changed"/> follows every change;
/// the global hotkeys are registered again from it. A kept list with something in it that can't be read shows what can
/// be, and is kept aside before it is first written again.
/// </summary>
public sealed class LayoutShortcuts
{
    private readonly ILayoutShortcutRepository repository;
    private readonly IShortcutKeysRepository keys;
    private readonly IHotkeyGateway hotkeys;
    private readonly GridSettings settings;
    private readonly Func<Guid> newId;
    private List<LayoutShortcut> layouts;

    /// <summary>The kept list holds something that couldn't be read — it goes aside before the first save.</summary>
    private bool keepsAsideBeforeSaving;

    /// <param name="newId">Gives a new layout its id.</param>
    public LayoutShortcuts(
        ILayoutShortcutRepository repository, IShortcutKeysRepository keys, IHotkeyGateway hotkeys, GridSettings settings,
        Func<Guid> newId)
    {
        this.repository = repository;
        this.keys = keys;
        this.hotkeys = hotkeys;
        this.settings = settings;
        this.newId = newId;
        (layouts, keepsAsideBeforeSaving) = Read(repository);
    }

    public event Action? Changed;

    /// <summary>
    /// The kept list, holding something that couldn't be read, went aside before a save — the developer log tells of it.
    /// </summary>
    public event Action? KeptAside;

    /// <summary>The layouts, in the order the list shows them.</summary>
    public IReadOnlyList<LayoutShortcut> All => layouts;

    /// <summary>The shortcut that opens and closes the grid panel from anywhere.</summary>
    public Hotkey? PanelKeys
    {
        get => keys.Keys(new ShortcutSlot.GridPanel());
        set
        {
            keys.SetKeys(new ShortcutSlot.GridPanel(), value);
            Changed?.Invoke();
        }
    }

    /// <summary>The grid a new layout starts on: the one the last layout was saved on.</summary>
    public GridSize NewLayoutGrid => settings.LastLayoutGrid;

    /// <summary>A layout not saved yet: an id of its own, no name, the whole of <see cref="NewLayoutGrid"/>, on and global.</summary>
    public LayoutShortcut NewLayout()
    {
        var grid = NewLayoutGrid;
        return new LayoutShortcut(newId(), "", grid, grid.Everything, IsEnabled: true, IsGlobal: true);
    }

    /// <summary>The name a layout is saved under, from what was typed: without the space around it. Null when nothing is left — a layout has a name.</summary>
    public static string? Name(string typed) => typed.Trim() is { Length: > 0 } name ? name : null;

    public LayoutShortcut? Layout(Guid id) => layouts.FirstOrDefault(layout => layout.Id == id);

    public Hotkey? Keys(Guid id) => keys.Keys(new ShortcutSlot.Layout(id));

    /// <summary>
    /// Adds the layout, or replaces the one with its id, with the keys the editor recorded for it. A new layout starts
    /// on its grid from now on.
    /// </summary>
    public void Save(LayoutShortcut layout, Hotkey? recorded)
    {
        var index = layouts.FindIndex(existing => existing.Id == layout.Id);
        if (index >= 0)
        {
            layouts[index] = layout;
        }
        else
        {
            layouts.Add(layout);
        }
        keys.SetKeys(new ShortcutSlot.Layout(layout.Id), recorded);
        Persist();
        settings.LastLayoutGrid = layout.Grid;
    }

    /// <summary>The layout and its keys.</summary>
    public void Delete(Guid id)
    {
        if (layouts.RemoveAll(layout => layout.Id == id) == 0)
        {
            return;
        }
        keys.SetKeys(new ShortcutSlot.Layout(id), null);
        Persist();
    }

    /// <summary>The list's switch — the same flag the editor sets, without opening it.</summary>
    public void SetEnabled(bool isEnabled, Guid id)
    {
        var index = layouts.FindIndex(layout => layout.Id == id);
        if (index < 0 || layouts[index].IsEnabled == isEnabled)
        {
            return;
        }
        layouts[index] = layouts[index] with { IsEnabled = isEnabled };
        Persist();
    }

    /// <summary>
    /// The list in a new order. The order is only what the list shows — a shortcut fires the same wherever its row is —
    /// but it is kept, so it survives a restart and an export.
    /// </summary>
    public void Reorder(IReadOnlyList<Guid> order)
    {
        int Rank(LayoutShortcut layout)
        {
            for (var index = 0; index < order.Count; index++)
            {
                if (order[index] == layout.Id)
                {
                    return index;
                }
            }
            return int.MaxValue;
        }
        var ranked = layouts.OrderBy(Rank).ToList();
        if (ranked.SequenceEqual(layouts))
        {
            return;
        }
        layouts = ranked;
        Persist();
    }

    /// <summary>The enabled, panel-only layout these keys belong to — what a key pressed in the open panel runs.</summary>
    public LayoutShortcut? PanelLayout(Hotkey pressed) =>
        layouts.FirstOrDefault(layout => layout.IsEnabled && !layout.IsGlobal && Keys(layout.Id) == pressed);

    /// <summary>
    /// Who has <paramref name="recorded"/> already, other than <paramref name="owner"/>: the panel's shortcut, another
    /// layout, or Windows or another app. Null when they are free for it.
    /// </summary>
    public ShortcutConflict? ConflictFor(Hotkey recorded, ShortcutSlot owner)
    {
        if (owner is not ShortcutSlot.GridPanel && PanelKeys == recorded)
        {
            return new ShortcutConflict.GridPanel();
        }
        var ownerId = (owner as ShortcutSlot.Layout)?.Id;
        if (layouts.FirstOrDefault(layout => layout.Id != ownerId && Keys(layout.Id) == recorded) is { } other)
        {
            return new ShortcutConflict.Layout(other.Name);
        }
        return recorded.IsUsable && hotkeys.IsAvailable(recorded) ? null : new ShortcutConflict.OtherApp();
    }

    /// <summary>
    /// The kept list again, in place of the one this run read at its start — for when the kept one changed under it (an
    /// import or a reset the relaunch didn't follow). The global hotkeys follow (<see cref="Changed"/>).
    /// </summary>
    public void Reload()
    {
        (layouts, keepsAsideBeforeSaving) = Read(repository);
        Changed?.Invoke();
    }

    private static (List<LayoutShortcut> Layouts, bool HasUnreadable) Read(ILayoutShortcutRepository repository)
    {
        var kept = repository.Load();
        return ([.. kept.Elements], kept.HasUnreadable);
    }

    private void Persist()
    {
        if (keepsAsideBeforeSaving)
        {
            repository.KeepAside();
            keepsAsideBeforeSaving = false;
            KeptAside?.Invoke();
        }
        repository.Save(layouts);
        Changed?.Invoke();
    }
}

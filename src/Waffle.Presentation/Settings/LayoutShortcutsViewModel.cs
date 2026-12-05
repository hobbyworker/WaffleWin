using Waffle.Domain;
using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>
/// Settings ▸ Shortcuts and the grid panel's own shortcut: the saved layouts with their keys, switching one off,
/// deleting one, the order, the editor's saving — and the fields that record the keys.
/// </summary>
public sealed class LayoutShortcutsViewModel
{
    private readonly LayoutShortcuts layouts;
    private readonly GlobalHotkeys hotkeys;
    private readonly IFailureFeedback feedback;
    private readonly Func<DateTimeOffset> now;

    /// <param name="now">The clock — the composition root's, or the tests'.</param>
    public LayoutShortcutsViewModel(
        LayoutShortcuts layouts, GlobalHotkeys hotkeys, IFailureFeedback feedback, Func<DateTimeOffset> now)
    {
        this.layouts = layouts;
        this.hotkeys = hotkeys;
        this.feedback = feedback;
        this.now = now;
    }

    /// <summary>Every change to the layouts or their keys.</summary>
    public event Action? Changed
    {
        add => layouts.Changed += value;
        remove => layouts.Changed -= value;
    }

    /// <summary>The layouts, in the order the list shows them.</summary>
    public IReadOnlyList<LayoutItem> Layouts => [.. layouts.All.Select(layout => new LayoutItem(layout))];

    /// <summary>The grid a new layout starts on: the one the last layout was saved on.</summary>
    public GridDimensions NewLayoutGrid => new(layouts.NewLayoutGrid);

    public LayoutItem? Layout(Guid id) => layouts.Layout(id) is { } layout ? new LayoutItem(layout) : null;

    public ShortcutKeys? Keys(Guid id) => layouts.Keys(id) is { } keys ? new ShortcutKeys(keys) : null;

    /// <summary>The name a layout is saved under, from what was typed; null when there is none — Save waits for one.</summary>
    public static string? Name(string typed) => LayoutShortcuts.Name(typed);

    /// <summary>Adds the layout, or replaces the one with its id, with the keys its editor recorded.</summary>
    public void Save(LayoutItem layout, ShortcutKeys? keys) => layouts.Save(layout.Layout, keys?.Hotkey);

    public void Delete(Guid id) => layouts.Delete(id);

    public void SetEnabled(bool isEnabled, Guid id) => layouts.SetEnabled(isEnabled, id);

    public void Reorder(IReadOnlyList<Guid> order) => layouts.Reorder(order);

    /// <summary>The field for the grid panel's shortcut: what it records is the panel's at once.</summary>
    public ShortcutRecorderModel PanelRecorder()
    {
        var recorder = new ShortcutRecorderModel(
            new ShortcutSlot.GridPanel(), layouts.PanelKeys, layouts, hotkeys, feedback, now);
        recorder.Recorded += keys => layouts.PanelKeys = keys?.Hotkey;
        return recorder;
    }

    /// <summary>The editor of the layout with <paramref name="id"/>, or — with none, or one not saved — of a new layout.</summary>
    public LayoutEditor Editor(Guid? id)
    {
        var saved = id is { } known ? layouts.Layout(known) : null;
        var start = saved ?? layouts.NewLayout();
        return new LayoutEditor(layouts, start, saved is null, LayoutRecorder(start.Id));
    }

    /// <summary>The editor's field for a layout's keys: it keeps what it records until Save — Cancel leaves the layout's as they were.</summary>
    private ShortcutRecorderModel LayoutRecorder(Guid id) =>
        new(new ShortcutSlot.Layout(id), layouts.Keys(id), layouts, hotkeys, feedback, now);
}

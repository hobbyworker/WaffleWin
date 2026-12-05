namespace Waffle.Domain.UseCases;

/// <summary>
/// The hotkeys that work anywhere: the grid panel's, and one per enabled global layout — a panel-only layout is the open
/// panel's to read. Registered again whenever a layout or a combination changes; set aside while a combination is being
/// recorded, so pressing one records it rather than running it. A combination runs one thing: the panel's first, then
/// the first such layout in the list that has it.
/// </summary>
public sealed class GlobalHotkeys(IHotkeyGateway hotkeys, LayoutShortcuts layouts)
{
    private Action? gridPanel;
    private Action<LayoutShortcut>? runLayout;
    private bool paused;

    /// <summary>
    /// Windows refused a combination — another app holds it: its keys, and the layout it was for (null: the grid panel's).
    /// The developer log tells of it, by the layout's grid and area — never its name.
    /// </summary>
    public event Action<Hotkey, LayoutShortcut?>? Refused;

    /// <summary>Registers the panel's hotkey and the layouts', and follows the layouts from now on.</summary>
    public void Install(Action gridPanel, Action<LayoutShortcut> runLayout)
    {
        this.gridPanel = gridPanel;
        this.runLayout = runLayout;
        layouts.Changed += Sync;
        Sync();
    }

    /// <summary>Stands aside (true) while a combination is being recorded, and comes back (false).</summary>
    public void Pause(bool on)
    {
        paused = on;
        Sync();
    }

    private void Sync()
    {
        hotkeys.StopWatchingAll();
        if (paused || gridPanel is not { } openPanel)
        {
            return;
        }
        // The recorders refuse a combination someone has, so two hold one only from before they did, or from a settings
        // file changed by hand.
        var taken = new HashSet<Hotkey>();
        if (layouts.PanelKeys is { IsUsable: true } panel)
        {
            if (!hotkeys.Watch(new ShortcutSlot.GridPanel(), panel, openPanel))
            {
                Refused?.Invoke(panel, null);
            }
            taken.Add(panel);
        }
        foreach (var layout in layouts.All.Where(layout => layout.IsEnabled && layout.IsGlobal))
        {
            if (layouts.Keys(layout.Id) is not { IsUsable: true } keys || !taken.Add(keys))
            {
                continue;
            }
            var id = layout.Id;
            // The layout is looked up when the keys are pressed, so an edit needs nothing registered again.
            var watched = hotkeys.Watch(new ShortcutSlot.Layout(id), keys, () =>
            {
                if (layouts.Layout(id) is { IsEnabled: true } current)
                {
                    runLayout?.Invoke(current);
                }
            });
            if (!watched)
            {
                Refused?.Invoke(keys, layout);
            }
        }
    }
}

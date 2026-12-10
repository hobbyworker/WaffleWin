using Waffle.Domain;
using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>An app's icon as pixels: premultiplied BGRA, top row first.</summary>
public sealed record AppIconImage(int Width, int Height, byte[] Pixels);

/// <summary>The window the panel will move, as its header shows it. No name: there is no window.</summary>
public sealed record TargetInfo(string? Name, AppIconImage? Icon)
{
    public static TargetInfo None { get; } = new(null, null);
}

/// <summary>Everything the panel shows.</summary>
/// <param name="WorkArea">The work area the grid stands for, in the screen's pixels.</param>
/// <param name="Scale">That screen's pixels per device-independent pixel.</param>
/// <param name="Margins">In the screen's pixels — drawn into the grid at the same scale.</param>
/// <param name="GridIsFixed">Settings ▸ Grid's "Start the panel with this grid every time": the panel can't change it.</param>
/// <param name="ShowsNotice">
/// A notice from outside the repository sits at the panel's foot — from the opening it waited for until the panel closes or
/// the notice is closed (<see cref="PanelNotice"/>).
/// </param>
public sealed record GridPanelState(
    TargetInfo Target, GridDimensions Grid, Rect WorkArea, double Scale, PlacementMargins Margins, double GridOpacity,
    double BackgroundOpacity, bool ShowsGridControls, bool GridIsFixed, bool KeepsPanelOpen, bool ShowsResizePreview,
    bool ShowsNotice);

/// <summary>What happens in the panel — the view calls these.</summary>
public interface IGridPanelEvents
{
    /// <summary>The area being dragged out changed; null when the drag ended without one.</summary>
    void SelectionChanged(CellArea? area);

    void Commit(CellArea area);

    void GridChanged(GridDimensions grid);

    void ToggleGridControls();

    void SetKeepsPanelOpen(bool on);

    void SetShowsResizePreview(bool on);

    /// <summary>A key went down in the panel, before its controls saw it. True when it was the panel's: Esc, or a panel-only layout shortcut.</summary>
    bool KeyDown(ModifierKeys modifiers, int key);

    void OpenSettings();

    void Close();

    /// <summary>The notice's own close.</summary>
    void CloseNotice();

    /// <summary>A pane of Settings asked for from the panel — by the notice's action, or the button beside the gear.</summary>
    void OpenPane(string pane);

    /// <summary>Something else took the keyboard.</summary>
    void Deactivated();
}

/// <summary>The panel as the model drives it — the WinUI window, or a fake in the tests.</summary>
public interface IGridPanelView
{
    bool IsVisible { get; }

    void Bind(IGridPanelEvents events);

    /// <summary>Shows the panel centred on <see cref="GridPanelState.WorkArea"/>, and gives it the keyboard.</summary>
    void Present(GridPanelState state);

    /// <summary>Moves the panel, already up, to centre on another work area — leaving the keyboard where it is.</summary>
    void Relocate(GridPanelState state);

    /// <summary>Redraws in place; the panel grows or shrinks around what it shows.</summary>
    void Update(GridPanelState state);

    /// <summary>Drops the area being dragged out; the rest of that drag places nothing.</summary>
    void CancelSelection();

    void Dismiss();

    /// <summary>Where the window will land, in the screen's pixels.</summary>
    void ShowPreview(Rect frame);

    void HidePreview();
}

/// <summary>
/// The grid panel at work: opens it over the front window's screen, turns what happens in it into placements, and
/// draws the preview while an area is being chosen. A panel kept open follows the front window — its header, and
/// the screen it sits on. A notice waiting for the panel (<see cref="PanelNotice"/>) shows at its foot from the opening it
/// waited for until the panel closes or the notice is closed.
/// </summary>
public sealed class GridPanelModel : IGridPanelEvents
{
    /// <summary>A tray click can take the keyboard first (Deactivated → dismiss) and only then ask to open: that click meant close.</summary>
    private static readonly TimeSpan ReopenGuard = TimeSpan.FromMilliseconds(300);

    private readonly PlaceWindowUseCase place;
    private readonly GridSettings settings;
    private readonly LayoutShortcuts layouts;
    private readonly LayoutRunner runner;
    private readonly IGridPanelView view;
    private readonly IFailureFeedback feedback;
    /// <summary>Told of each window the panel places; it holds the notice that waits for the panel.</summary>
    private readonly PanelNotice notice;
    private readonly double iconSide;
    /// <summary>Where each placement is written. Set by the composition root.</summary>
    public DeveloperLogWriter? DeveloperLog { get; set; }

    private readonly Func<DateTimeOffset> now;
    private DisplayScreen? screen;
    private GridSize grid;
    private TargetInfo target = TargetInfo.None;
    private bool choosing;
    private bool following;
    private bool showsNotice;
    private DateTimeOffset? closedByFocusLoss;

    /// <param name="iconSide">The header's app icon, in device-independent pixels — the icon is read at that size on the panel's screen.</param>
    /// <param name="now">The clock — the composition root's, or the tests'.</param>
    public GridPanelModel(PlaceWindowUseCase place, GridSettings settings, LayoutShortcuts layouts, LayoutRunner runner,
                          IGridPanelView view, IFailureFeedback feedback, PanelNotice notice, double iconSide,
                          Func<DateTimeOffset> now)
    {
        this.notice = notice;
        this.place = place;
        this.settings = settings;
        this.layouts = layouts;
        this.runner = runner;
        this.view = view;
        this.feedback = feedback;
        this.iconSide = iconSide;
        this.now = now;
        view.Bind(this);
        settings.Changed += SettingChanged;
    }

    /// <summary>The panel asked for Settings — the gear (null: the pane it was left on), or a pane (<see cref="OpenPane"/>).</summary>
    public event Action<string?>? SettingsRequested;

    /// <summary>The panel shortcut and the tray icon both toggle the panel.</summary>
    public void Toggle()
    {
        if (view.IsVisible)
        {
            Dismiss();
            return;
        }
        if (closedByFocusLoss is { } closed && now() - closed < ReopenGuard)
        {
            return;
        }
        Show();
    }

    /// <summary>The same as a click on the tray icon — but it only opens: an open panel stays.</summary>
    public void Open()
    {
        if (!view.IsVisible)
        {
            Show();
        }
    }

    public void Show()
    {
        if (place.CurrentContext() is not { } context)
        {
            feedback.SayNo();
            return;
        }
        screen = context.Screen;
        grid = settings.PanelGrid;
        choosing = false;
        target = Describe(context.Window);
        // A notice that waited for the panel is this opening's — part of the state the panel is sized with.
        if (notice.Take())
        {
            showsNotice = true;
        }
        FollowFrontWindowWhileKeptOpen();
        view.Present(State());
    }

    /// <summary>Closes the panel, and with it the notice it shows: that one is over.</summary>
    public void Dismiss()
    {
        choosing = false;
        view.HidePreview();
        StopFollowing();
        view.Dismiss();
        showsNotice = false;
    }

    /// <summary>The notice's own close: it is over, and the panel stays — fitted around what is left.</summary>
    public void CloseNotice()
    {
        if (!showsNotice)
        {
            return;
        }
        showsNotice = false;
        Refresh();
    }

    // The panel's events

    public void SelectionChanged(CellArea? area)
    {
        choosing = area is not null;
        if (!settings.ShowsResizePreview || area is not { } chosen || screen is null)
        {
            view.HidePreview();
            return;
        }
        view.ShowPreview(place.FrameFor(chosen.Area, grid, screen));
    }

    public void Commit(CellArea area)
    {
        choosing = false;
        view.HidePreview();
        if (screen is null)
        {
            return;
        }
        var report = place.Execute(area.Area, grid, screen);
        DeveloperLog?.Invoke(() => [DeveloperLogLine.Placement(PlacementSource.GridPanel, report)]);
        if (report.Outcome is PlacementOutcome.Placed)
        {
            notice.Placed();
        }
        else
        {
            feedback.SayNo();
        }
        FinishAction();
    }

    public void GridChanged(GridDimensions grid)
    {
        this.grid = grid.Size;
        choosing = false;
        settings.LastGrid = grid.Size;
        view.HidePreview();
        Refresh();
    }

    /// <summary>Folds or unfolds the columns and rows controls, and remembers it.</summary>
    public void ToggleGridControls() => settings.ShowsGridControls = !settings.ShowsGridControls;

    /// <summary>The panel's own copies of the two Settings ▸ Grid switches — writing the setting is enough; the panel hears it.</summary>
    public void SetKeepsPanelOpen(bool on) => settings.KeepsPanelOpen = on;

    public void SetShowsResizePreview(bool on) => settings.ShowsResizePreview = on;

    /// <summary>Esc first; then a panel-only layout shortcut, if the keys are one.</summary>
    public bool KeyDown(ModifierKeys modifiers, int key)
    {
        if (key == Hotkey.Escape && modifiers == ModifierKeys.None)
        {
            Escape();
            return true;
        }
        var keys = new ShortcutKeys(modifiers, key).Hotkey;
        return keys.IsUsable && RunPanelShortcut(keys);
    }

    /// <summary>Mid-drag, Esc drops the area being chosen and leaves the panel open; any other time it closes the panel.</summary>
    public void Escape()
    {
        if (choosing)
        {
            choosing = false;
            view.CancelSelection();
            view.HidePreview();
        }
        else
        {
            Dismiss();
        }
    }

    public void OpenSettings()
    {
        if (!settings.KeepsPanelOpen)
        {
            Dismiss();
        }
        SettingsRequested?.Invoke(null);
    }

    /// <summary>
    /// A pane asked for from the panel — the button beside the gear, a notice's action: as the gear does — Settings comes up,
    /// on that pane, and the panel closes unless it is kept open.
    /// </summary>
    public void OpenPane(string pane)
    {
        if (!settings.KeepsPanelOpen)
        {
            Dismiss();
        }
        SettingsRequested?.Invoke(pane);
    }

    public void Close() => Dismiss();

    /// <summary>Losing the keyboard means the user moved on — unless the panel is kept open.</summary>
    public void Deactivated()
    {
        if (settings.KeepsPanelOpen || !view.IsVisible)
        {
            return;
        }
        closedByFocusLoss = now();
        Dismiss();
    }

    // Behind the scenes

    /// <summary>A panel-only layout shortcut places the front window, and the panel stays or goes as after a placement. Never mid-drag.</summary>
    private bool RunPanelShortcut(Hotkey keys)
    {
        if (choosing || layouts.PanelLayout(keys) is not { } layout)
        {
            return false;
        }
        runner.Run(layout);
        FinishAction();
        return true;
    }

    private GridPanelState State() =>
        new(target, new GridDimensions(grid), screen!.WorkArea, screen.Scale,
            new PlacementMargins(settings.Margins.Scaled(screen.Scale)), settings.GridOpacity, settings.BackgroundOpacity,
            settings.ShowsGridControls, settings.StartsWithDefaultGrid, settings.KeepsPanelOpen, settings.ShowsResizePreview,
            showsNotice);

    private void Refresh()
    {
        if (view.IsVisible && screen is not null)
        {
            view.Update(State());
        }
    }

    /// <summary>The window's app, its icon read at the size the header shows it on this screen.</summary>
    private TargetInfo Describe(TargetWindow? window)
    {
        if (window is not { } found || screen is null)
        {
            return TargetInfo.None;
        }
        var app = place.AppOf(found, (int)Math.Round(iconSide * screen.Scale));
        return new TargetInfo(app.Name, app.Icon is { } icon ? new AppIconImage(icon.Width, icon.Height, icon.Pixels) : null);
    }

    /// <summary>After a placement: stay for the next window, or get out of the way.</summary>
    private void FinishAction()
    {
        if (settings.KeepsPanelOpen)
        {
            target = Describe(place.CurrentContext()?.Window);
            Refresh();
        }
        else
        {
            Dismiss();
        }
    }

    /// <summary>Watching the front window is what "keep the panel open" buys; it starts and stops with the switch.</summary>
    private void FollowFrontWindowWhileKeptOpen()
    {
        if (settings.KeepsPanelOpen)
        {
            following = true;
            place.WatchFrontWindow(FollowFrontWindow);
        }
        else
        {
            StopFollowing();
        }
    }

    private void StopFollowing()
    {
        following = false;
        place.StopWatchingFrontWindow();
    }

    /// <summary>
    /// The front window became another one while the panel stayed open. The header follows it, and a window on
    /// another screen brings the panel there so the grid still stands for the screen it will move on. Never mid-drag.
    /// </summary>
    private void FollowFrontWindow()
    {
        if (!settings.KeepsPanelOpen || !view.IsVisible || choosing || place.CurrentContext() is not { } context)
        {
            return;
        }
        // An app with no window open leaves nothing to stand for: the panel stays.
        var moves = context.Window is not null && context.Screen.Id != screen?.Id;
        if (moves)
        {
            screen = context.Screen;
        }
        target = Describe(context.Window);
        if (moves)
        {
            view.Relocate(State());
        }
        else
        {
            Refresh();
        }
    }

    /// <summary>A setting the panel shows may have moved — in Settings or in the panel's own controls — so the panel takes it at once.</summary>
    private void SettingChanged()
    {
        if (!view.IsVisible)
        {
            return;
        }
        if (settings.KeepsPanelOpen != following)
        {
            FollowFrontWindowWhileKeptOpen();
        }
        if (!settings.ShowsResizePreview)
        {
            view.HidePreview();
        }
        // The grid size is left alone: changing it would drop the area being chosen under the pointer.
        Refresh();
    }
}

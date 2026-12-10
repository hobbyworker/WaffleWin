namespace Waffle.Presentation;

/// <summary>
/// What hears of each window placed from outside the repository — the windows pass it on. Its answer is whether that brings
/// a notice for the grid panel.
/// </summary>
public interface IPanelNoticeSource
{
    /// <summary>A window went where it was asked. True when that brings a notice for the panel.</summary>
    bool Placed();

    /// <summary>The panel opens with a notice waiting: false when it is no longer wanted — it is dropped.</summary>
    bool StillWanted();
}

/// <summary>
/// The grid panel's notice. Each window that goes where it was asked — whichever way: the panel, a layout shortcut, the
/// corner palette — is told to what came from outside the repository, and its answer may be a notice for the panel. The
/// notice waits for the panel's next opening and sits at its foot while that opening lasts: it is over when the panel
/// closes or the notice is closed. One still waiting when the app quits is gone, and so is one no longer wanted when the
/// panel opens (its switch turned off in the meantime). What the notice says, and when one is due, are not the app's — the
/// windows pass them on (<see cref="IPanelNoticeSource"/>).
/// </summary>
public sealed class PanelNotice(IPanelNoticeSource source) : IPlacementNotice
{
    /// <summary>A notice was brought, and the panel hasn't opened since.</summary>
    private bool waits;

    public void Placed()
    {
        if (source.Placed())
        {
            waits = true;
        }
    }

    /// <summary>
    /// The panel opens: true when a notice was waiting and is still wanted — it is this opening's now. Either way it waits
    /// no more.
    /// </summary>
    internal bool Take()
    {
        var taken = waits && source.StillWanted();
        waits = false;
        return taken;
    }
}

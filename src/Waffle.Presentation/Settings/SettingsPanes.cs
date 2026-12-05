namespace Waffle.Presentation;

/// <summary>
/// Which pane Settings opens on. The pane left open is the window's to keep; what to show when it is gone — a removed
/// pane, or one this build doesn't have — is decided here.
/// </summary>
public static class SettingsPanes
{
    /// <summary>The pane to show: <paramref name="kept"/>, while it is one of <paramref name="panes"/> — the first of them otherwise.</summary>
    public static string? Shown(string? kept, IReadOnlyList<string> panes) =>
        kept is not null && panes.Contains(kept) ? kept : panes.FirstOrDefault();
}

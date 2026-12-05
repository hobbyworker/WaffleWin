#if DEBUG
namespace Waffle.Presentation;

/// <summary>Which window a debug screenshot run looks at.</summary>
public abstract record ScreenshotTarget
{
    private ScreenshotTarget()
    {
    }

    /// <summary>The grid panel, its size controls unfolded or not.</summary>
    public sealed record Panel(bool Unfolded) : ScreenshotTarget;

    /// <summary>The developer log's window.</summary>
    public sealed record Log : ScreenshotTarget;

    /// <summary>Settings on <paramref name="Pane"/> (General with none), with one of its dialogs open when one is named.</summary>
    public sealed record Settings(string? Pane, string? Dialog) : ScreenshotTarget;

    /// <summary>
    /// What a run's window says: <c>panel</c>, <c>panel:unfolded</c>, <c>log</c>, or <c>settings:&lt;pane&gt;</c> (<c>general</c>,
    /// <c>grid</c>, <c>margins</c>, <c>shortcuts</c>, <c>cornerPalette</c>, <c>ui</c>, <c>developer</c>, <c>about</c>) with, after
    /// another colon, one of that window's dialogs.
    /// </summary>
    public static ScreenshotTarget Of(string window)
    {
        if (window.StartsWith("panel", StringComparison.Ordinal))
        {
            return new Panel(window == "panel:unfolded");
        }
        if (window == "log")
        {
            return new Log();
        }
        var parts = window.Split(':');
        return new Settings(parts.Length > 1 ? parts[1] : null, parts.Length > 2 ? parts[2] : null);
    }
}

/// <summary>A debug screenshot run's request — read from the launch's environment by the composition root.</summary>
/// <param name="Path">The PNG to write.</param>
/// <param name="Delay">How long the window is given to settle.</param>
public sealed record ScreenshotRequest(string Path, ScreenshotTarget Target, TimeSpan Delay)
{
    /// <summary>What a run was asked for: the window (Settings ▸ General with none) and how long to let it settle, in milliseconds (1.5 s with none, or one that isn't a number).</summary>
    public static ScreenshotRequest Asked(string path, string? window, string? delay) =>
        new(path, ScreenshotTarget.Of(window ?? "settings:general"),
            TimeSpan.FromMilliseconds(int.TryParse(delay, out var milliseconds) ? milliseconds : 1500));
}

/// <summary>The windows a screenshot run opens — each opening says how to take a picture of what it opened, if anything.</summary>
public interface IScreenshotWindows
{
    Func<Task<byte[]>>? ShowPanel(bool unfolded);

    /// <summary>Folds the panel's controls back, after a run that unfolded them.</summary>
    void FoldPanel();

    Func<Task<byte[]>>? OpenLog();

    Func<Task<byte[]>>? OpenSettings(string? pane);

    void OpenDialog(string dialog);
}

/// <summary>
/// The order of a debug screenshot run: open the window, let it settle, take what the screen shows there, save it, quit.
/// Nothing is clicked or typed. Time passing, saving and keeping the display on are handed in.
/// </summary>
public static class ScreenshotRun
{
    /// <summary>Before anything opens — the app has just started.</summary>
    public static readonly TimeSpan Start = TimeSpan.FromMilliseconds(500);

    /// <summary>Before a Settings dialog opens over its pane.</summary>
    public static readonly TimeSpan BeforeDialog = TimeSpan.FromMilliseconds(600);

    public static async Task RunAsync(
        ScreenshotRequest request, IScreenshotWindows windows, Func<TimeSpan, Task> wait, Func<string, byte[], Task> save,
        Action keepDisplayOn, Action done)
    {
        keepDisplayOn();
        await wait(Start);
        var take = request.Target switch
        {
            ScreenshotTarget.Panel panel => windows.ShowPanel(panel.Unfolded),
            ScreenshotTarget.Log => windows.OpenLog(),
            ScreenshotTarget.Settings settings => windows.OpenSettings(settings.Pane),
            _ => throw new System.Diagnostics.UnreachableException(),
        };
        if (request.Target is ScreenshotTarget.Settings { Dialog: { } dialog } && take is not null)
        {
            await wait(BeforeDialog);
            windows.OpenDialog(dialog);
        }
        await wait(request.Delay);
        if (take is not null)
        {
            await save(request.Path, await take());
        }
        if (request.Target is ScreenshotTarget.Panel { Unfolded: true })
        {
            windows.FoldPanel();
        }
        done();
    }
}
#endif

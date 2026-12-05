using System.Runtime.InteropServices;

namespace Waffle.Data;

/// <summary>
/// One copy of the app at a time, by a named lock. A copy that ended without letting go (a crash) leaves the lock
/// abandoned: that copy is gone, so the next one takes it.
/// </summary>
/// <param name="name">The app's name — the lock's.</param>
public sealed partial class SingleInstance(string name) : IDisposable
{
    private readonly Mutex running = new(false, $@"Local\{name}.Running");
    private bool held;

    /// <summary>How long a copy a relaunch started waits for the one it replaces to let go.</summary>
    private const int ReplacingWaitMilliseconds = 10_000;

    /// <summary>
    /// Whether this is the only copy running. <paramref name="replacing"/>: a relaunch started this copy — it waits a few
    /// seconds for the copy it replaces to let go first.
    /// </summary>
    public bool Take(bool replacing)
    {
        try
        {
            held = running.WaitOne(replacing ? ReplacingWaitMilliseconds : 0);
        }
        catch (AbandonedMutexException)
        {
            held = true;
        }
        return held;
    }

    /// <summary>
    /// Asks the copy already running to come forward: <paramref name="message"/> (a registered window message) to its
    /// window of class <paramref name="windowClass"/>. False when there is none.
    /// </summary>
    public static bool AskRunningToComeForward(string windowClass, string message)
    {
        var running = FindWindowW(windowClass, null);
        return running != 0 && PostMessageW(running, RegisterWindowMessageW(message), 0, 0);
    }

    /// <summary>Lets go, so a new copy can start at once.</summary>
    public void Dispose()
    {
        if (held)
        {
            running.ReleaseMutex();
            held = false;
        }
        running.Dispose();
    }

    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint FindWindowW(string className, string? windowName);

    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterWindowMessageW(string name);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PostMessageW(nint window, uint message, nint wParam, nint lParam);
}

using System.Runtime.InteropServices;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// Other apps' windows over Win32. "The front window" is the last one in front that wasn't this app's or the shell's:
/// opening the panel from the tray brings the taskbar forward, then the panel itself — the window to place is the
/// one before them. Watched with a WinEvent hook, which reports on the thread that sets it — the UI thread.
/// </summary>
/// <remarks>
/// The hook takes every process's events; this app's own windows are left out by <see cref="IsPlaceable"/>, so no change
/// is lost to a filter on who caused it. And a change can still go by unseen — a window that comes forward before it
/// shows is passed over then, and nothing reports it again — so while the panel follows the front window, the
/// foreground is also read four times a second.
/// </remarks>
public sealed unsafe class Win32Windows : IWindowGateway, IDisposable
{
    /// <summary>The shell's own windows, never a window to place.</summary>
    private static readonly IReadOnlySet<string> ShellClasses = new HashSet<string>
    {
        "Shell_TrayWnd", "Shell_SecondaryTrayWnd", "Progman", "WorkerW", "NotifyIconOverflowWindow",
        "TopLevelWindowForOverflowXamlIsland", "Windows.UI.Core.CoreWindow", "XamlExplorerHostIslandWindow",
    };

    /// <summary>How often the foreground is read while the panel follows it.</summary>
    private static readonly TimeSpan LookAgain = TimeSpan.FromMilliseconds(250);

    private readonly uint ownProcess = (uint)Environment.ProcessId;
    private readonly SynchronizationContext? context = SynchronizationContext.Current;

    /// <summary>An app's icon doesn't change while it runs: read once for each file and size.</summary>
    private readonly Dictionary<(string Path, int Size), AppIcon?> icons = [];

    /// <summary>The hook's callback — this gateway's own, held for as long as the hook is set.</summary>
    private readonly Native.WinEventProc onForeground;

    private readonly nint hook;
    private readonly Timer look;
    private nint front;
    private Action? frontChanged;

    public Win32Windows()
    {
        onForeground = OnForeground;
        hook = Native.SetWinEventHook(
            Native.EventSystemForeground, Native.EventSystemForeground, onForeground, Native.WinEventOutOfContext);
        look = new Timer(_ => OnUiThread(() => Remember(Native.GetForegroundWindow())));
        Remember(Native.GetForegroundWindow());
    }

    public TargetWindow? FrontmostWindow()
    {
        Remember(Native.GetForegroundWindow());
        return front != 0 && Native.IsWindow(front) && FrameOf(new WindowHandle(front)) is { } frame
            ? new TargetWindow(new WindowHandle(front), frame)
            : null;
    }

    public TargetWindow? WindowAt(Point point)
    {
        var under = Native.WindowFromPoint(new Native.POINT { X = (int)point.X, Y = (int)point.Y });
        var window = Native.GetAncestor(under, Native.GaRoot);
        return IsPlaceable(window) && FrameOf(new WindowHandle(window)) is { } frame
            ? new TargetWindow(new WindowHandle(window), frame)
            : null;
    }

    public Rect? FrameOf(WindowHandle window) => VisibleFrame(window.Value);

    public AppDescription AppOf(WindowHandle window, int iconSize) => Win32Apps.Describe(window, iconSize, icons);

    public string? AppNameOf(WindowHandle window) => Win32Apps.NameOf(window);

    /// <summary>
    /// Moves the window so that what shows of it fills <paramref name="frame"/>. A window's rectangle holds invisible
    /// resize borders around what shows (DWM's extended frame), so it is asked for that much more on each side.
    /// </summary>
    public Rect? SetFrame(Rect frame, WindowHandle window)
    {
        var hwnd = window.Value;
        if (!Native.IsWindow(hwnd))
        {
            return null;
        }
        if (Native.IsZoomed(hwnd) || Native.IsIconic(hwnd))
        {
            RestoreTo(hwnd, frame);
        }
        if (!Native.GetWindowRect(hwnd, out var outer) || VisibleFrame(hwnd) is not { } shown)
        {
            return null;
        }
        var left = shown.MinX - outer.Left;
        var top = shown.MinY - outer.Top;
        var right = outer.Right - shown.MaxX;
        var bottom = outer.Bottom - shown.MaxY;
        var x = (int)Math.Round(frame.MinX - left);
        var y = (int)Math.Round(frame.MinY - top);
        var width = (int)Math.Round(frame.Width + left + right);
        var height = (int)Math.Round(frame.Height + top + bottom);
        const uint flags = Native.SwpNoZOrder | Native.SwpNoActivate | Native.SwpNoOwnerZOrder;
        if (!Native.SetWindowPos(hwnd, 0, x, y, width, height, flags))
        {
            return null;
        }
        // Moved onto a display of another scale, the app answers with a size of its own (WM_DPICHANGED): once more.
        _ = Native.SetWindowPos(hwnd, 0, x, y, width, height, flags);
        return VisibleFrame(hwnd);
    }

    public void WatchFrontWindow(Action changed)
    {
        frontChanged = changed;
        // Read on the UI thread only, where the watcher lives; without one to post to, the hook alone.
        if (context is not null)
        {
            _ = look.Change(LookAgain, LookAgain);
        }
    }

    public void StopWatchingFrontWindow()
    {
        frontChanged = null;
        _ = look.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
    }

    public void Dispose()
    {
        look.Dispose();
        _ = Native.UnhookWinEvent(hook);
    }

    /// <summary>Out of the hook's callback first: what a change sets off may take its time, and may throw.</summary>
    private void OnForeground(nint hook, uint eventType, nint window, int objectId, int childId, uint thread, uint time) =>
        OnUiThread(() => Remember(window));

    private void OnUiThread(Action action)
    {
        if (context is not null)
        {
            context.Post(_ => action(), null);
        }
        else
        {
            action();
        }
    }

    private void Remember(nint window)
    {
        var root = Native.GetAncestor(window, Native.GaRoot);
        if (!IsPlaceable(root) || root == front)
        {
            return;
        }
        front = root;
        frontChanged?.Invoke();
    }

    private bool IsPlaceable(nint window)
    {
        if (window == 0 || !Native.IsWindowVisible(window))
        {
            return false;
        }
        _ = Native.GetWindowThreadProcessId(window, out var processId);
        if (processId == ownProcess || IsCloaked(window) || ShellClasses.Contains(Native.ClassName(window)))
        {
            return false;
        }
        long style = Native.GetWindowLongPtr(window, Native.GwlStyle);
        long exStyle = Native.GetWindowLongPtr(window, Native.GwlExStyle);
        return (exStyle & Native.WsExToolWindow) == 0 && (style & (Native.WsCaption | Native.WsThickFrame)) != 0;
    }

    /// <summary>
    /// Out of a maximized or minimized window. Restoring alone shows it at the place it had before, and the move then carries
    /// it on — a jump through somewhere else. So that place becomes <paramref name="frame"/> first, and the window is
    /// restored straight there; the move after it only fits the invisible borders.
    /// </summary>
    private static void RestoreTo(nint hwnd, Rect frame)
    {
        var placement = new Native.WINDOWPLACEMENT { Length = (uint)sizeof(Native.WINDOWPLACEMENT) };
        var target = new Native.RECT
        {
            Left = (int)Math.Round(frame.MinX),
            Top = (int)Math.Round(frame.MinY),
            Right = (int)Math.Round(frame.MaxX),
            Bottom = (int)Math.Round(frame.MaxY),
        };
        var monitor = Native.MonitorFromRect(&target, Native.MonitorDefaultToNearest);
        var info = new Native.MONITORINFOEXW { Size = sizeof(Native.MONITORINFOEXW) };
        if (Native.GetWindowPlacement(hwnd, &placement) && Native.GetMonitorInfo(monitor, &info))
        {
            // The place to return to is in workspace coordinates: off from the screen's by a taskbar at the top or left.
            var dx = info.Work.Left - info.Monitor.Left;
            var dy = info.Work.Top - info.Monitor.Top;
            placement.NormalPosition = new Native.RECT
            {
                Left = target.Left - dx,
                Top = target.Top - dy,
                Right = target.Right - dx,
                Bottom = target.Bottom - dy,
            };
            placement.ShowCmd = Native.SwRestore;
            placement.Flags &= ~Native.WpfRestoreToMaximized;
            if (Native.SetWindowPlacement(hwnd, &placement))
            {
                return;
            }
        }
        _ = Native.ShowWindow(hwnd, Native.SwRestore);
    }

    /// <summary>Hidden by DWM — on another virtual desktop, or a suspended app's frame.</summary>
    private static bool IsCloaked(nint window)
    {
        int cloaked;
        return Native.DwmGetWindowAttribute(window, Native.DwmwaCloaked, &cloaked, sizeof(int)) == 0 && cloaked != 0;
    }

    /// <summary>What shows of the window: DWM's extended frame, without the invisible resize borders.</summary>
    private static Rect? VisibleFrame(nint window)
    {
        Native.RECT rect;
        if (Native.DwmGetWindowAttribute(window, Native.DwmwaExtendedFrameBounds, &rect, sizeof(Native.RECT)) == 0
            || Native.GetWindowRect(window, out rect))
        {
            return new Rect(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
        }
        return null;
    }
}

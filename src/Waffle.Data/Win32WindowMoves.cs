using System.Runtime.InteropServices;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// Other apps' windows moved with the mouse, from Windows' own word that a move or resize loop began and ended (a
/// WinEvent hook). Whether a loop is a move or a resize is the corner palette's to tell, by the window's frame; a loop
/// begun from the keyboard (Alt+Space ▸ Move) has no button down and is left out. The events come on the thread that
/// made this — the UI thread — after the hook's callback has returned.
/// </summary>
public sealed partial class Win32WindowMoves : IWindowMoveWatcher, IDisposable
{
    private const uint EventSystemMoveSizeStart = 0x000A;
    private const uint EventSystemMoveSizeEnd = 0x000B;
    private const int ObjectIdWindow = 0;
    private const int VkLButton = 0x01;
    private const int VkRButton = 0x02;

    private readonly SynchronizationContext? context = SynchronizationContext.Current;

    /// <summary>The hook's callback — this watcher's own, held for as long as the hook is set.</summary>
    private readonly Native.WinEventProc onEvent;

    private readonly nint hook;
    private bool moving;

    public Win32WindowMoves()
    {
        onEvent = OnEvent;
        hook = Native.SetWinEventHook(
            EventSystemMoveSizeStart, EventSystemMoveSizeEnd, onEvent,
            Native.WinEventOutOfContext | Native.WinEventSkipOwnProcess);
    }

    public event Action? Started;

    public event Action? Ended;

    public void Dispose() => _ = Native.UnhookWinEvent(hook);

    private void OnEvent(nint hook, uint eventType, nint window, int objectId, int childId, uint thread, uint time)
    {
        if (objectId != ObjectIdWindow)
        {
            return;
        }
        if (eventType == EventSystemMoveSizeStart)
        {
            // Either button: with the buttons swapped, the primary one is the right.
            if (GetAsyncKeyState(VkLButton) >= 0 && GetAsyncKeyState(VkRButton) >= 0)
            {
                return;
            }
            moving = true;
            Post(() => Started?.Invoke());
        }
        else if (eventType == EventSystemMoveSizeEnd && moving)
        {
            moving = false;
            Post(() => Ended?.Invoke());
        }
    }

    /// <summary>Out of the hook's callback first: what the events set off may take its time, and may throw.</summary>
    private void Post(Action action)
    {
        if (context is null)
        {
            action();
        }
        else
        {
            context.Post(_ => action(), null);
        }
    }

    [LibraryImport("user32.dll")]
    private static partial short GetAsyncKeyState(int key);
}

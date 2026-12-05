using System.Runtime.InteropServices;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// Key combinations that work anywhere, through Windows' RegisterHotKey — no keyboard hook, nothing read but the
/// combinations themselves. A hidden window of its own hears them; what they set off runs on the thread that made this —
/// the UI thread — after the key's message has been handled.
/// </summary>
public sealed unsafe partial class Win32Hotkeys : IHotkeyGateway, IDisposable
{
    private const string ClassName = "Waffle.Hotkeys";
    private const uint WmHotkey = 0x0312;
    private const uint ModNoRepeat = 0x4000;

    /// <summary>The grid panel's id; a layout's is handed out the first time it is watched, and kept.</summary>
    private const int PanelId = 1;

    /// <summary>The id <see cref="IsAvailable"/> borrows for a moment — above every one handed out.</summary>
    private const int ProbeId = 0xBFFF;

    private readonly SynchronizationContext? context = SynchronizationContext.Current;
    private readonly nint window;

    /// <summary>This, as the window keeps it (its user data) — how the window procedure finds the hotkeys it belongs to.</summary>
    private GCHandle self;
    private readonly Dictionary<int, Action> pressed = [];
    private readonly Dictionary<Guid, int> layoutIds = [];

    public Win32Hotkeys()
    {
        var module = GetModuleHandleW(null);
        fixed (char* name = ClassName)
        {
            var windowClass = new WNDCLASSEXW
            {
                Size = sizeof(WNDCLASSEXW),
                WindowProc = &WindowProc,
                Instance = module,
                ClassName = name,
            };
            _ = RegisterClassExW(&windowClass);
            // A message-only window: hotkeys need a window, not a visible one.
            window = CreateWindowExW(0, name, name, 0, 0, 0, 0, 0, HwndMessage, 0, module, 0);
        }
        self = GCHandle.Alloc(this);
        _ = Native.SetWindowLongPtr(window, Native.GwlpUserData, GCHandle.ToIntPtr(self));
    }

    public bool Watch(ShortcutSlot slot, Hotkey keys, Action action)
    {
        var id = IdOf(slot);
        Unregister(id);
        if (!RegisterHotKey(window, id, (uint)keys.Modifiers | ModNoRepeat, (uint)keys.Key))
        {
            return false;
        }
        pressed[id] = action;
        return true;
    }

    public void StopWatching(ShortcutSlot slot) => Unregister(IdOf(slot));

    public void StopWatchingAll()
    {
        foreach (var id in pressed.Keys.ToList())
        {
            Unregister(id);
        }
    }

    public bool IsAvailable(Hotkey keys)
    {
        if (!RegisterHotKey(window, ProbeId, (uint)keys.Modifiers | ModNoRepeat, (uint)keys.Key))
        {
            return false;
        }
        _ = UnregisterHotKey(window, ProbeId);
        return true;
    }

    public void Dispose()
    {
        StopWatchingAll();
        _ = DestroyWindow(window);
        if (self.IsAllocated)
        {
            self.Free();
        }
    }

    private int IdOf(ShortcutSlot slot)
    {
        if (slot is not ShortcutSlot.Layout layout)
        {
            return PanelId;
        }
        if (!layoutIds.TryGetValue(layout.Id, out var id))
        {
            id = PanelId + 1 + layoutIds.Count;
            layoutIds[layout.Id] = id;
        }
        return id;
    }

    private void Unregister(int id)
    {
        if (pressed.Remove(id))
        {
            _ = UnregisterHotKey(window, id);
        }
    }

    /// <summary>Out of the window procedure first: what a hotkey sets off may take its time, and may throw.</summary>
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

    [UnmanagedCallersOnly]
    private static nint WindowProc(nint window, uint message, nint wParam, nint lParam)
    {
        if (message == WmHotkey && Owner(window) is { } hotkeys && hotkeys.pressed.TryGetValue((int)wParam, out var action))
        {
            hotkeys.Post(action);
            return 0;
        }
        return DefWindowProcW(window, message, wParam, lParam);
    }

    /// <summary>The hotkeys <paramref name="window"/> belongs to — none until it has been handed them, just after it was made.</summary>
    private static Win32Hotkeys? Owner(nint window) =>
        Native.GetWindowLongPtr(window, Native.GwlpUserData) is var data && data != 0
            ? GCHandle.FromIntPtr(data).Target as Win32Hotkeys
            : null;

    private static readonly nint HwndMessage = -3;

    [StructLayout(LayoutKind.Sequential)]
    private struct WNDCLASSEXW
    {
        public int Size;
        public uint Style;
        public delegate* unmanaged<nint, uint, nint, nint, nint> WindowProc;
        public int ClassExtra;
        public int WindowExtra;
        public nint Instance;
        public nint Icon;
        public nint Cursor;
        public nint Background;
        public char* MenuName;
        public char* ClassName;
        public nint SmallIcon;
    }

    [LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint GetModuleHandleW(string? name);

    [LibraryImport("user32.dll")]
    private static partial ushort RegisterClassExW(WNDCLASSEXW* windowClass);

    [LibraryImport("user32.dll")]
    private static partial nint CreateWindowExW(
        uint exStyle, char* className, char* windowName, uint style, int x, int y, int width, int height,
        nint parent, nint menu, nint instance, nint parameter);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DestroyWindow(nint window);

    [LibraryImport("user32.dll")]
    private static partial nint DefWindowProcW(nint window, uint message, nint wParam, nint lParam);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool RegisterHotKey(nint window, int id, uint modifiers, uint key);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool UnregisterHotKey(nint window, int id);
}

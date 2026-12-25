using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Waffle.Presentation;

namespace Waffle.Views;

/// <summary>One line of the tray icon's menu.</summary>
public sealed record TrayMenuItem(string Title, Action Chosen, bool IsEnabled = true);

/// <summary>
/// The tray icon's menu and name in the interface's words: what <see cref="TrayMenuModel"/> says — with the lines of a
/// feature from outside the repository where it puts them — and what each line does.
/// </summary>
/// <param name="name">The app's name in the interface's language.</param>
/// <param name="feature">A feature from outside the repository — none in a build without one.</param>
/// <param name="openSettings">Opens Settings on a pane, or where it was last.</param>
public sealed class TrayMenu(
    Strings words, string name, TrayMenuModel model, IExtraFeature? feature, Action openPanel, Action<string?> openSettings,
    Action quit)
{
    /// <summary>The icon's name or the menu changed.</summary>
    public event Action? Changed
    {
        add
        {
            if (feature is not null)
            {
                feature.Changed += value;
            }
        }
        remove
        {
            if (feature is not null)
            {
                feature.Changed -= value;
            }
        }
    }

    /// <summary>What the icon says when the pointer rests on it.</summary>
    public string Tooltip => model.Tooltip(marked: feature?.Mark is not null) switch
    {
        TrayTooltip.Name => name,
        TrayTooltip.Marked => feature?.Mark ?? name,
        _ => throw new UnreachableException(),
    };

    /// <summary>Whether the menu lies right to left — Windows lays out a Win32 menu the way it is asked, not as its words read.</summary>
    public bool RightToLeft => words.Flow == FlowDirection.RightToLeft;

    /// <summary>The menu, top to bottom; null is a separator.</summary>
    public IReadOnlyList<TrayMenuItem?> Items()
    {
        var items = new List<TrayMenuItem?>();
        foreach (var line in model.Lines())
        {
            if (line is null)
            {
                items.Add(null);
            }
            else
            {
                items.AddRange(Lines(line));
            }
        }
        return items;
    }

    private IEnumerable<TrayMenuItem?> Lines(TrayLine line) => line.Command switch
    {
        TrayCommand.OpenPanel => [new(words.T("Open %@", name), openPanel, line.IsEnabled)],
        TrayCommand.Extra => feature?.MenuItems ?? [],
        TrayCommand.Settings => [new(words.T("Settings…"), () => openSettings(null), line.IsEnabled)],
        TrayCommand.Quit => [new(words.T("Quit"), quit, line.IsEnabled)],
        _ => throw new UnreachableException(),
    };
}

/// <summary>
/// The app's icon in the notification area: a click opens the grid panel, the right-click menu has the rest. WinUI has
/// no tray icon, so this is Win32's Shell_NotifyIcon, with a hidden window of its own for the icon's messages. Made on
/// the UI thread, whose message loop delivers them; what they ask for runs on that thread's queue, after the message.
/// </summary>
public sealed unsafe partial class TrayIcon : IDisposable
{
    /// <summary>The hidden window's class — how a second copy of the app finds this one.</summary>
    public const string ClassName = "Waffle.TrayIcon";

    /// <summary>What a second copy of the app sends this one before it quits: come forward (RegisterWindowMessage).</summary>
    public const string ActivateMessage = "Waffle.TrayIcon.Activate";

    private const uint CallbackMessage = 0x8001;      // WM_APP + 1
    private const uint NimAdd = 0;
    private const uint NimModify = 1;
    private const uint NimDelete = 2;
    private const uint NifMessage = 0x1;
    private const uint NifIcon = 0x2;
    private const uint NifTip = 0x4;
    private const uint WmNull = 0x0000;
    private const uint WmLButtonUp = 0x0202;
    private const uint WmRButtonUp = 0x0205;
    private const uint MfString = 0x0000;
    private const uint MfGrayed = 0x0001;
    private const uint MfSeparator = 0x0800;
    private const uint TpmRightButton = 0x0002;
    private const uint TpmNoNotify = 0x0080;
    private const uint TpmReturnCmd = 0x0100;
    private const uint TpmLayoutRtl = 0x8000;
    private const nint IdiApplication = 32512;
    private const uint ImageIcon = 1;
    private const uint LrLoadFromFile = 0x0010;
    private const int SmCxSmIcon = 49;
    private const int GwlpUserData = -21;

    private readonly DispatcherQueue queue = DispatcherQueue.GetForCurrentThread();
    private readonly Action clicked;
    private readonly TrayMenu menu;
    private readonly Action activated;
    private readonly nint window;
    private readonly nint icon;
    private readonly bool ownsIcon;
    private readonly uint taskbarCreated;
    private readonly uint activate;
    private string tooltip;

    /// <summary>This, as the hidden window keeps it (its user data) — how the window procedure finds the icon it belongs to.</summary>
    private GCHandle self;

    /// <param name="menu">The right-click menu and the icon's name, as they are now.</param>
    /// <param name="iconFile">An .ico for it — the brand's; without one, Windows' generic icon.</param>
    /// <param name="clicked">A click on the icon.</param>
    /// <param name="activated">A second copy of the app was started — what to show instead.</param>
    public TrayIcon(TrayMenu menu, string? iconFile, Action clicked, Action activated)
    {
        tooltip = menu.Tooltip;
        this.clicked = clicked;
        this.menu = menu;
        this.activated = activated;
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
            // A plain hidden window, not a message-only one: only top-level windows hear that the taskbar came back.
            window = CreateWindowExW(0, name, name, 0, 0, 0, 0, 0, 0, 0, module, 0);
        }
        self = GCHandle.Alloc(this);
        _ = SetWindowLongPtrW(window, GwlpUserData, GCHandle.ToIntPtr(self));
        // The notification area's size at this display's scale, from the file's nearest picture.
        var size = GetSystemMetricsForDpi(SmCxSmIcon, GetDpiForWindow(window));
        icon = iconFile is not null ? LoadImageW(0, iconFile, ImageIcon, size, size, LrLoadFromFile) : 0;
        ownsIcon = icon != 0;
        if (!ownsIcon)
        {
            icon = LoadIconW(0, IdiApplication);
        }
        taskbarCreated = RegisterWindowMessageW("TaskbarCreated");
        activate = RegisterWindowMessageW(ActivateMessage);
        // Windows keeps messages from processes below this one's integrity level away; a second copy runs at the same.
        _ = ChangeWindowMessageFilterEx(window, activate, MsgfltAllow, 0);
        Add();
        menu.Changed += () => SetTooltip(menu.Tooltip);
    }

    /// <summary>What the icon says when the pointer rests on it.</summary>
    public void SetTooltip(string text)
    {
        tooltip = text;
        var data = Data();
        data.Flags = NifTip;
        SetTip(ref data);
        _ = Shell_NotifyIconW(NimModify, &data);
    }

    public void Dispose()
    {
        var data = Data();
        _ = Shell_NotifyIconW(NimDelete, &data);
        _ = DestroyWindow(window);
        if (ownsIcon)
        {
            _ = DestroyIcon(icon);
        }
        if (self.IsAllocated)
        {
            self.Free();
        }
    }

    private NOTIFYICONDATAW Data() => new() { Size = sizeof(NOTIFYICONDATAW), Window = window, Id = 1 };

    /// <summary>Puts the icon in the notification area — again whenever Explorer restarts and the taskbar comes back.</summary>
    private void Add()
    {
        var data = Data();
        data.Flags = NifMessage | NifIcon | NifTip;
        data.CallbackMessage = CallbackMessage;
        data.Icon = icon;
        SetTip(ref data);
        _ = Shell_NotifyIconW(NimAdd, &data);
    }

    private void SetTip(ref NOTIFYICONDATAW data)
    {
        var tip = tooltip.AsSpan(0, Math.Min(tooltip.Length, 127));
        fixed (char* field = data.Tip)
        {
            var target = new Span<char>(field, 128);
            target.Clear();
            tip.CopyTo(target);
        }
    }

    private void ShowMenu()
    {
        var items = menu.Items();
        var popup = CreatePopupMenu();
        for (var index = 0; index < items.Count; index++)
        {
            _ = items[index] is { } item
                ? AppendMenuW(popup, MfString | (item.IsEnabled ? 0 : MfGrayed), (nuint)(index + 1), item.Title)
                : AppendMenuW(popup, MfSeparator, 0, null);
        }
        _ = GetCursorPos(out var point);
        // In front first, or the menu stays up when the user clicks elsewhere.
        _ = SetForegroundWindow(window);
        var flags = TpmReturnCmd | TpmRightButton | TpmNoNotify | (menu.RightToLeft ? TpmLayoutRtl : 0);
        var chosen = TrackPopupMenuEx(popup, flags, point.X, point.Y, window, 0);
        _ = PostMessageW(window, WmNull, 0, 0);
        _ = DestroyMenu(popup);
        if (chosen > 0 && chosen <= items.Count && items[chosen - 1] is { } picked)
        {
            _ = queue.TryEnqueue(() => picked.Chosen());
        }
    }

    [UnmanagedCallersOnly]
    private static nint WindowProc(nint window, uint message, nint wParam, nint lParam)
    {
        if (Owner(window) is { } tray)
        {
            if (message == CallbackMessage)
            {
                switch ((uint)lParam)
                {
                    case WmLButtonUp:
                        _ = tray.queue.TryEnqueue(() => tray.clicked());
                        return 0;
                    case WmRButtonUp:
                        tray.ShowMenu();
                        return 0;
                }
            }
            else if (message == tray.taskbarCreated)
            {
                tray.Add();
                return 0;
            }
            else if (message == tray.activate)
            {
                _ = tray.queue.TryEnqueue(() => tray.activated());
                return 0;
            }
        }
        return DefWindowProcW(window, message, wParam, lParam);
    }

    /// <summary>The tray icon <paramref name="window"/> belongs to — none until it has been handed it, just after it was made.</summary>
    private static TrayIcon? Owner(nint window) =>
        GetWindowLongPtrW(window, GwlpUserData) is var data && data != 0 ? GCHandle.FromIntPtr(data).Target as TrayIcon : null;

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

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

    [StructLayout(LayoutKind.Sequential)]
    private struct NOTIFYICONDATAW
    {
        public int Size;
        public nint Window;
        public uint Id;
        public uint Flags;
        public uint CallbackMessage;
        public nint Icon;
        public fixed char Tip[128];
        public uint State;
        public uint StateMask;
        public fixed char Info[256];
        public uint TimeoutOrVersion;
        public fixed char InfoTitle[64];
        public uint InfoFlags;
        public Guid Item;
        public nint BalloonIcon;
    }

    [LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint GetModuleHandleW(string? name);

    [LibraryImport("user32.dll")]
    private static partial nint LoadIconW(nint instance, nint name);

    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint LoadImageW(nint instance, string name, uint type, int width, int height, uint flags);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DestroyIcon(nint icon);

    [LibraryImport("user32.dll")]
    private static partial int GetSystemMetricsForDpi(int index, uint dpi);

    [LibraryImport("user32.dll")]
    private static partial uint GetDpiForWindow(nint window);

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

    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterWindowMessageW(string name);

    [LibraryImport("shell32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool Shell_NotifyIconW(uint message, NOTIFYICONDATAW* data);

    [LibraryImport("user32.dll")]
    private static partial nint CreatePopupMenu();

    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool AppendMenuW(nint menu, uint flags, nuint id, string? title);

    [LibraryImport("user32.dll")]
    private static partial int TrackPopupMenuEx(nint menu, uint flags, int x, int y, nint window, nint parameters);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DestroyMenu(nint menu);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PostMessageW(nint window, uint message, nint wParam, nint lParam);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetForegroundWindow(nint window);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPos(out POINT point);

    [LibraryImport("user32.dll")]
    private static partial nint GetWindowLongPtrW(nint window, int index);

    [LibraryImport("user32.dll")]
    private static partial nint SetWindowLongPtrW(nint window, int index, nint value);

    private const uint MsgfltAllow = 1;

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ChangeWindowMessageFilterEx(nint window, uint message, uint action, nint filter);
}

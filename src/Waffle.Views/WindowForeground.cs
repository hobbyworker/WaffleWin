using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using Windows.Graphics;

namespace Waffle.Views;

/// <summary>Bringing a window in front, and what it needs to know about the screen to place itself.</summary>
internal static partial class WindowForeground
{
    /// <summary>
    /// In front and with the keyboard. A tray app isn't the foreground app when its icon is clicked or its hotkey
    /// pressed, so Windows may only flash the taskbar button: asking with the window's own handle is what works.
    /// </summary>
    public static void Bring(Window window) => _ = SetForegroundWindow(WinRT.Interop.WindowNative.GetWindowHandle(window));

    /// <summary>The window's screen's pixels per device-independent pixel.</summary>
    public static double Scale(Window window) =>
        GetDpiForWindow(WinRT.Interop.WindowNative.GetWindowHandle(window)) is var dpi and > 0 ? dpi / 96.0 : 1;

    public static PointInt32 Pointer() => GetCursorPos(out var point) ? new PointInt32(point.X, point.Y) : default;

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetForegroundWindow(nint window);

    [LibraryImport("user32.dll")]
    private static partial uint GetDpiForWindow(nint window);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPos(out POINT point);
}

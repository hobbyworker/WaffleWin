using System.Runtime.InteropServices;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>The displays, their work areas (the display minus the taskbar) and their scale; the pointer.</summary>
public sealed unsafe class Win32Screens : IScreenGateway
{
    public IReadOnlyList<DisplayScreen> Screens()
    {
        var screens = new List<DisplayScreen>();
        var handle = GCHandle.Alloc(screens);
        try
        {
            _ = Native.EnumDisplayMonitors(0, 0, &Collect, GCHandle.ToIntPtr(handle));
        }
        finally
        {
            handle.Free();
        }
        return screens;
    }

    public Point PointerLocation() => Native.GetCursorPos(out var point) ? new Point(point.X, point.Y) : default;

    [UnmanagedCallersOnly]
    private static int Collect(nint monitor, nint deviceContext, Native.RECT* clip, nint data)
    {
        if (GCHandle.FromIntPtr(data).Target is List<DisplayScreen> screens && Read(monitor) is { } screen)
        {
            screens.Add(screen);
        }
        return 1;
    }

    private static DisplayScreen? Read(nint monitor)
    {
        var info = new Native.MONITORINFOEXW { Size = sizeof(Native.MONITORINFOEXW) };
        if (!Native.GetMonitorInfo(monitor, &info))
        {
            return null;
        }
        var scale = Native.GetDpiForMonitor(monitor, Native.MdtEffectiveDpi, out var dpi, out _) == 0 ? dpi / 96.0 : 1;
        return new DisplayScreen(new string(info.Device), Rect(info.Monitor), Rect(info.Work), scale);
    }

    private static Rect Rect(Native.RECT rect) => new(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
}

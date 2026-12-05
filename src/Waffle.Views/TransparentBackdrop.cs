using System.Runtime.InteropServices;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace Waffle.Views;

/// <summary>
/// No backdrop at all: the window is see-through wherever its content draws nothing. The grid panel draws its own
/// surfaces on it — the grid's and the rest — each with its own opacity.
/// </summary>
/// <remarks>
/// A clear backdrop brush alone isn't see-through: behind the content Windows erases the window with its class brush —
/// the system's window colour, white — and shows that. So the window erases in black, and DWM is told to blend the window
/// by its alpha (blur behind a region off the window — nothing is blurred), which makes that black clear.
/// </remarks>
internal sealed unsafe partial class TransparentBackdrop : SystemBackdrop
{
    private const int DqTypeThreadCurrent = 2;
    private const int DqtatComSta = 2;
    private const uint WmEraseBackground = 0x0014;
    private const int BlackBrush = 4;
    private const nuint SubclassId = 1;
    private const uint DwmBbEnable = 0x1;
    private const uint DwmBbBlurRegion = 0x2;

    private Windows.UI.Composition.Compositor? compositor;

    /// <summary>The system compositor needs a queue of the system's own on this thread — kept as long as this backdrop.</summary>
    private nint queueController;

    private nint window;

    protected override void OnTargetConnected(ICompositionSupportsSystemBackdrop connectedTarget, XamlRoot xamlRoot)
    {
        base.OnTargetConnected(connectedTarget, xamlRoot);
        connectedTarget.SystemBackdrop = Compositor().CreateColorBrush(Windows.UI.Color.FromArgb(0, 0, 0, 0));
        window = xamlRoot.ContentIslandEnvironment is { } environment
            ? Win32Interop.GetWindowFromWindowId(environment.AppWindowId)
            : 0;
        if (window != 0)
        {
            var nowhere = CreateRectRgn(-2, -2, -1, -1);
            var behind = new DWM_BLURBEHIND { Flags = DwmBbEnable | DwmBbBlurRegion, Enable = 1, BlurRegion = nowhere };
            _ = DwmEnableBlurBehindWindow(window, behind);
            _ = DeleteObject(nowhere);
            _ = SetWindowSubclass(window, &PaintBackgroundBlack, SubclassId, 0);
            _ = InvalidateRect(window, 0, true);
        }
    }

    protected override void OnTargetDisconnected(ICompositionSupportsSystemBackdrop disconnectedTarget)
    {
        base.OnTargetDisconnected(disconnectedTarget);
        disconnectedTarget.SystemBackdrop = null;
        if (window != 0)
        {
            _ = RemoveWindowSubclass(window, &PaintBackgroundBlack, SubclassId);
            window = 0;
        }
    }

    /// <summary>
    /// Nothing follows the system's settings here: a clear brush is the same in light and dark, active or not. The base
    /// method isn't called — after a theme change it can fail for this target (E_INVALIDARG), and that ends the app.
    /// </summary>
    protected override void OnDefaultSystemBackdropConfigurationChanged(ICompositionSupportsSystemBackdrop target, XamlRoot xamlRoot)
    {
    }

    private Windows.UI.Composition.Compositor Compositor()
    {
        if (compositor is null)
        {
            if (Windows.System.DispatcherQueue.GetForCurrentThread() is null)
            {
                var options = new DispatcherQueueOptions
                {
                    Size = Marshal.SizeOf<DispatcherQueueOptions>(),
                    ThreadType = DqTypeThreadCurrent,
                    ApartmentType = DqtatComSta,
                };
                _ = CreateDispatcherQueueController(options, out queueController);
            }
            compositor = new Windows.UI.Composition.Compositor();
        }
        return compositor;
    }

    /// <summary>The window's background in black, which DWM shows as clear, in place of the class brush's white.</summary>
    [UnmanagedCallersOnly]
    private static nint PaintBackgroundBlack(nint window, uint message, nint wParam, nint lParam, nuint id, nuint data)
    {
        if (message == WmEraseBackground && GetClientRect(window, out var area) != 0)
        {
            _ = FillRect(wParam, area, GetStockObject(BlackBrush));
            return 1;
        }
        return DefSubclassProc(window, message, wParam, lParam);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DispatcherQueueOptions
    {
        public int Size;
        public int ThreadType;
        public int ApartmentType;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DWM_BLURBEHIND
    {
        public uint Flags;
        public int Enable;
        public nint BlurRegion;
        public int TransitionOnMaximized;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [LibraryImport("CoreMessaging.dll")]
    private static partial int CreateDispatcherQueueController(DispatcherQueueOptions options, out nint controller);

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmEnableBlurBehindWindow(nint window, in DWM_BLURBEHIND blurBehind);

    [LibraryImport("gdi32.dll")]
    private static partial nint CreateRectRgn(int left, int top, int right, int bottom);

    [LibraryImport("gdi32.dll")]
    private static partial int DeleteObject(nint gdiObject);

    [LibraryImport("comctl32.dll")]
    private static partial int SetWindowSubclass(
        nint window, delegate* unmanaged<nint, uint, nint, nint, nuint, nuint, nint> procedure, nuint id, nuint data);

    [LibraryImport("comctl32.dll")]
    private static partial int RemoveWindowSubclass(
        nint window, delegate* unmanaged<nint, uint, nint, nint, nuint, nuint, nint> procedure, nuint id);

    [LibraryImport("comctl32.dll")]
    private static partial nint DefSubclassProc(nint window, uint message, nint wParam, nint lParam);

    [LibraryImport("user32.dll")]
    private static partial int GetClientRect(nint window, out RECT rect);

    [LibraryImport("user32.dll")]
    private static partial int FillRect(nint deviceContext, in RECT rect, nint brush);

    [LibraryImport("user32.dll")]
    private static partial int InvalidateRect(nint window, nint rect, [MarshalAs(UnmanagedType.Bool)] bool erase);

    [LibraryImport("gdi32.dll")]
    private static partial nint GetStockObject(int kind);
}

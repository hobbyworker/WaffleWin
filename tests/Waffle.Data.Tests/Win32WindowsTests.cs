using System.Runtime.InteropServices;

namespace Waffle.Data.Tests;

/// <summary>
/// 최대화된 창을 자리에 놓기 — 최대화를 풀 때 최대화 전의 자리를 거쳐 가지 않고 곧장 그 자리로 간다. 이 스레드에 진짜 창(STATIC)을
/// 하나 만들어, 그 창이 지나간 자리를 WM_WINDOWPOSCHANGED 마다 받아 적는다. 창은 만든 스레드에서만 다룬다.
/// </summary>
public sealed partial class Win32WindowsTests
{
    private const uint WsOverlappedWindow = 0x00CF0000;
    private const int GwlpWndProc = -4;
    private const uint WmWindowPosChanged = 0x0047;
    private const int SwMaximize = 3;

    private static readonly Rect Before = new(100, 100, 400, 300);

    private readonly List<Rect> passed = [];
    private nint original;

    private delegate nint WindowProcedure(nint window, uint message, nint wParam, nint lParam);

    [Fact]
    public void AMaximizedWindowGoesStraightToItsPlace()
    {
        var window = CreateWindowEx(
            0, "STATIC", "Waffle.Data.Tests", WsOverlappedWindow,
            (int)Before.X, (int)Before.Y, (int)Before.Width, (int)Before.Height, 0, 0, 0, 0);
        Assert.NotEqual(0, window);
        WindowProcedure record = Record;
        try
        {
            original = Native.SetWindowLongPtr(window, GwlpWndProc, Marshal.GetFunctionPointerForDelegate(record));
            _ = Native.ShowWindow(window, SwMaximize);
            Assert.True(Native.IsZoomed(window));
            passed.Clear();

            using var windows = new Win32Windows();
            var place = new Rect(300, 200, 640, 360);
            var placed = windows.SetFrame(place, new WindowHandle(window));

            Assert.False(Native.IsZoomed(window));
            Assert.Equal(place, placed);
            Assert.NotEmpty(passed);
            Assert.DoesNotContain(Before, passed);
        }
        finally
        {
            _ = DestroyWindow(window);
            GC.KeepAlive(record);
        }
    }

    /// <summary>Where the window is each time it has moved or changed size.</summary>
    private nint Record(nint window, uint message, nint wParam, nint lParam)
    {
        var result = CallWindowProc(original, window, message, wParam, lParam);
        if (message == WmWindowPosChanged && Native.GetWindowRect(window, out var rect))
        {
            passed.Add(new Rect(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top));
        }
        return result;
    }

    [LibraryImport("user32.dll", EntryPoint = "CreateWindowExW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint CreateWindowEx(
        uint exStyle, string className, string name, uint style, int x, int y, int width, int height,
        nint parent, nint menu, nint instance, nint param);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DestroyWindow(nint window);

    [LibraryImport("user32.dll", EntryPoint = "CallWindowProcW")]
    private static partial nint CallWindowProc(nint procedure, nint window, uint message, nint wParam, nint lParam);
}

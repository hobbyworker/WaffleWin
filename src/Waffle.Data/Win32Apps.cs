using System.Diagnostics;
using System.Runtime.InteropServices;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// Which app a window belongs to, for the panel's header. A Store app's window is a frame of ApplicationFrameHost's
/// with the app's own window inside; the app is the one inside. Used on the UI thread only.
/// </summary>
internal static unsafe class Win32Apps
{
    private const string FrameClass = "ApplicationFrameWindow";
    private const string FrameContentClass = "Windows.UI.Core.CoreWindow";

    /// <param name="iconSize">The icon's side in pixels — the size it is shown at, so it is drawn sharp.</param>
    /// <param name="icons">The icons read from apps' files so far, by file and size — the caller's, kept as long as it runs.</param>
    public static AppDescription Describe(WindowHandle window, int iconSize, Dictionary<(string Path, int Size), AppIcon?> icons)
    {
        var hwnd = window.Value;
        var isFrame = Native.ClassName(hwnd) == FrameClass;
        var process = AppProcess(hwnd, isFrame);
        var path = ImagePath(process);
        return new AppDescription(PackagedName(process) ?? Name(hwnd, path, isFrame), Icon(hwnd, path, iconSize, icons));
    }

    /// <summary>
    /// The file's description ("Microsoft Edge"), else the window's title. A Store app's frame is titled with the
    /// app's name, and its file says less.
    /// </summary>
    private static string Name(nint window, string? path, bool isFrame)
    {
        if (!isFrame && path is not null)
        {
            try
            {
                var description = FileVersionInfo.GetVersionInfo(path).FileDescription;
                if (!string.IsNullOrWhiteSpace(description))
                {
                    return description.Trim();
                }
            }
            catch (FileNotFoundException)
            {
                // Gone since it started: the title says enough.
            }
        }
        var title = Native.WindowText(window);
        return title.Length > 0 || path is null ? title : Path.GetFileNameWithoutExtension(path);
    }

    /// <summary>The icon in the app's file — read once for each file and size — else the one the window shows.</summary>
    private static AppIcon? Icon(nint window, string? path, int size, Dictionary<(string Path, int Size), AppIcon?> icons)
    {
        if (path is not null)
        {
            if (!icons.TryGetValue((path, size), out var icon))
            {
                icon = FileIcon(path, size);
                icons[(path, size)] = icon;
            }
            if (icon is not null)
            {
                return icon;
            }
        }
        return WindowIcon(window);
    }

    /// <summary>
    /// The window's app as its file names it — the file's description ("Microsoft Edge"), else the file's name; never the
    /// window's title. A Store app's frame names the app inside it. Null when the file can't be read.
    /// </summary>
    public static string? NameOf(WindowHandle window)
    {
        var hwnd = window.Value;
        var process = AppProcess(hwnd, Native.ClassName(hwnd) == FrameClass);
        if (PackagedName(process) is { } packaged)
        {
            return packaged;
        }
        if (ImagePath(process) is not { } path)
        {
            return null;
        }
        try
        {
            if (FileVersionInfo.GetVersionInfo(path).FileDescription is { } description && !string.IsNullOrWhiteSpace(description))
            {
                return description.Trim();
            }
        }
        catch (FileNotFoundException)
        {
            // Gone since it ran: its name is all there is.
        }
        return Path.GetFileName(path);
    }

    private static uint AppProcess(nint window, bool isFrame)
    {
        _ = Native.GetWindowThreadProcessId(window, out var process);
        if (isFrame && Native.FindWindowEx(window, 0, FrameContentClass, null) is var inside && inside != 0)
        {
            _ = Native.GetWindowThreadProcessId(inside, out var app);
            if (app != 0)
            {
                return app;
            }
        }
        return process;
    }

    /// <summary>Start's Apps folder, which names a packaged app as Start does — in the user's language.</summary>
    private static readonly Guid AppsFolder = new("1e87508d-89c2-42f0-8a7e-645a0f50ca58");

    private static readonly Guid ShellItemInterface = new("43826d1e-e718-42ee-bc55-a1e261c37bfe");

    /// <summary>IShellItem::GetDisplayName's slot in the interface's table.</summary>
    private const int GetDisplayNameSlot = 5;

    /// <summary>
    /// A packaged app's name as Start shows it ("메모장"), null for a process that isn't packaged or can't be read. A
    /// packaged app's file often says little — Notepad's description is "Notepad.exe".
    /// </summary>
    internal static string? PackagedName(uint processId)
    {
        var process = Native.OpenProcess(Native.ProcessQueryLimitedInformation, false, processId);
        if (process == 0)
        {
            return null;
        }
        string id;
        try
        {
            var buffer = stackalloc char[256];
            uint length = 256;
            if (Native.GetApplicationUserModelId(process, ref length, buffer) != 0 || length <= 1)
            {
                return null;
            }
            id = new string(buffer, 0, (int)length - 1);
        }
        finally
        {
            _ = Native.CloseHandle(process);
        }
        if (Native.SHCreateItemInKnownFolder(AppsFolder, 0, id, ShellItemInterface, out var item) != 0 || item == 0)
        {
            return null;
        }
        try
        {
            var table = *(nint**)item;
            var getDisplayName = (delegate* unmanaged[Stdcall]<nint, int, char**, int>)table[GetDisplayNameSlot];
            char* name = null;
            if (getDisplayName(item, 0 /* SIGDN_NORMALDISPLAY */, &name) != 0 || name == null)
            {
                return null;
            }
            try
            {
                var text = new string(name).Trim();
                return text.Length > 0 ? text : null;
            }
            finally
            {
                Native.CoTaskMemFree((nint)name);
            }
        }
        finally
        {
            Marshal.Release(item);
        }
    }

    /// <summary>The process's file — readable for a process run as administrator too, which keeps its modules to itself.</summary>
    private static string? ImagePath(uint processId)
    {
        var process = Native.OpenProcess(Native.ProcessQueryLimitedInformation, false, processId);
        if (process == 0)
        {
            return null;
        }
        try
        {
            var buffer = stackalloc char[1024];
            var length = 1024;
            return Native.QueryFullProcessImageName(process, 0, buffer, ref length) ? new string(buffer, 0, length) : null;
        }
        finally
        {
            _ = Native.CloseHandle(process);
        }
    }

    private static AppIcon? FileIcon(string path, int size)
    {
        nint icon = 0;
        // S_OK only: S_FALSE is a file with no icon in it.
        if (Native.SHDefExtractIcon(path, 0, 0, &icon, null, (uint)size) != 0 || icon == 0)
        {
            return null;
        }
        try
        {
            return Pixels(icon);
        }
        finally
        {
            _ = Native.DestroyIcon(icon);
        }
    }

    /// <summary>The window's own icon — the app's, not ours to destroy. A hung app isn't waited on.</summary>
    private static AppIcon? WindowIcon(nint window)
    {
        var icon = Native.SendMessageTimeout(window, Native.WmGetIcon, Native.IconBig, 0, Native.SmtoAbortIfHung, 100, out var answer) != 0
            ? answer
            : 0;
        if (icon == 0)
        {
            icon = Native.GetClassLongPtr(window, Native.GclpHIcon);
        }
        return icon == 0 ? null : Pixels(icon);
    }

    /// <summary>
    /// An icon drawn into pixels. One with an alpha channel comes out premultiplied; an old one without takes its
    /// shape from its mask, which is black where the icon shows.
    /// </summary>
    private static AppIcon? Pixels(nint icon)
    {
        if (!Native.GetIconInfo(icon, out var info))
        {
            return null;
        }
        try
        {
            Native.BITMAP bitmap;
            if (Native.GetObject(info.Color != 0 ? info.Color : info.Mask, sizeof(Native.BITMAP), &bitmap) == 0)
            {
                return null;
            }
            var width = bitmap.Width;
            // A black-and-white icon keeps its image under its mask, in one bitmap twice as tall.
            var height = info.Color != 0 ? bitmap.Height : bitmap.Height / 2;
            if (width is <= 0 or > 256 || height is <= 0 or > 256
                || Draw(icon, width, height, Native.DiNormal) is not { } pixels)
            {
                return null;
            }
            for (var alpha = 3; alpha < pixels.Length; alpha += 4)
            {
                if (pixels[alpha] != 0)
                {
                    return new AppIcon(width, height, pixels);
                }
            }
            if (Draw(icon, width, height, Native.DiMask) is not { } mask)
            {
                return null;
            }
            for (var pixel = 0; pixel < pixels.Length; pixel += 4)
            {
                if (mask[pixel] == 0 && mask[pixel + 1] == 0 && mask[pixel + 2] == 0)
                {
                    pixels[pixel + 3] = 255;
                }
                else
                {
                    pixels.AsSpan(pixel, 4).Clear();
                }
            }
            return new AppIcon(width, height, pixels);
        }
        finally
        {
            if (info.Color != 0)
            {
                _ = Native.DeleteObject(info.Color);
            }
            if (info.Mask != 0)
            {
                _ = Native.DeleteObject(info.Mask);
            }
        }
    }

    /// <summary>Draws the icon onto clear pixels — a new DIB section starts out zeroed.</summary>
    private static byte[]? Draw(nint icon, int width, int height, uint flags)
    {
        var context = Native.CreateCompatibleDC(0);
        if (context == 0)
        {
            return null;
        }
        var header = new Native.BITMAPINFOHEADER
        {
            Size = sizeof(Native.BITMAPINFOHEADER),
            Width = width,
            Height = -height,   // top row first
            Planes = 1,
            BitCount = 32,
        };
        void* bits;
        var dib = Native.CreateDIBSection(context, &header, 0, &bits, 0, 0);
        if (dib == 0)
        {
            _ = Native.DeleteDC(context);
            return null;
        }
        var previous = Native.SelectObject(context, dib);
        try
        {
            if (!Native.DrawIconEx(context, 0, 0, icon, width, height, 0, 0, flags))
            {
                return null;
            }
            _ = Native.GdiFlush();
            return new ReadOnlySpan<byte>(bits, width * height * 4).ToArray();
        }
        finally
        {
            _ = Native.SelectObject(context, previous);
            _ = Native.DeleteObject(dib);
            _ = Native.DeleteDC(context);
        }
    }
}

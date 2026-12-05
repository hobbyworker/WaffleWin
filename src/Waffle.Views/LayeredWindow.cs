using System.Runtime.InteropServices;
using Windows.UI;

namespace Waffle.Views;

/// <summary>
/// A window that only shows: drawn by hand into premultiplied pixels and handed to Windows whole (a layered window).
/// Clicks go through it, it never takes the keyboard, and it stays over ordinary windows. The resize preview and the
/// corner palette are made of it — WinUI draws no window with see-through parts.
/// </summary>
internal sealed unsafe partial class LayeredWindow : IDisposable
{
    private const uint WsPopup = 0x80000000;
    private const uint WsExLayered = 0x00080000;
    private const uint WsExTransparent = 0x00000020;
    private const uint WsExToolWindow = 0x00000080;
    private const uint WsExNoActivate = 0x08000000;
    private const uint WsExTopmost = 0x00000008;
    private const uint UlwAlpha = 0x2;
    private const int SwHide = 0;
    private const uint SwpNoMove = 0x0002;
    private const uint SwpNoSize = 0x0001;
    private const uint SwpNoActivate = 0x0010;
    private const uint SwpShowWindow = 0x0040;

    private readonly nint window;
    private nint context;
    private nint bitmap;
    private nint previous;
    private uint* bits;
    private int width;
    private int height;

    public LayeredWindow(string className)
    {
        var module = GetModuleHandleW(null);
        fixed (char* name = className)
        {
            // A class Windows has already — this app made it before — stays as it is: registering it again just fails.
            var windowClass = new WNDCLASSEXW
            {
                Size = sizeof(WNDCLASSEXW),
                WindowProc = &WindowProc,
                Instance = module,
                ClassName = name,
            };
            _ = RegisterClassExW(&windowClass);
            window = CreateWindowExW(
                WsExLayered | WsExTransparent | WsExToolWindow | WsExNoActivate | WsExTopmost, name, name, WsPopup,
                0, 0, 0, 0, 0, 0, module, 0);
        }
    }

    public nint Handle => window;

    /// <summary>
    /// Paints a fresh picture of the size, and shows it at the position, right under <paramref name="below"/> (or at
    /// the top of the always-on-top windows, with none).
    /// </summary>
    public void Show(int x, int y, int newWidth, int newHeight, Action<PixelCanvas> paint, nint below = 0)
    {
        newWidth = Math.Max(1, newWidth);
        newHeight = Math.Max(1, newHeight);
        if (newWidth != width || newHeight != height || bits == null)
        {
            Release();
            if (!Allocate(newWidth, newHeight))
            {
                return;
            }
        }
        var canvas = new PixelCanvas(bits, width, height);
        canvas.Clear();
        paint(canvas);
        var position = new POINT { X = x, Y = y };
        var size = new SIZE { Width = width, Height = height };
        var origin = default(POINT);
        var blend = new BLENDFUNCTION { SourceConstantAlpha = 255, AlphaFormat = 1 };
        _ = UpdateLayeredWindow(window, 0, &position, &size, context, &origin, 0, &blend, UlwAlpha);
        _ = SetWindowPos(window, below == 0 ? -1 : below, 0, 0, 0, 0, SwpNoMove | SwpNoSize | SwpNoActivate | SwpShowWindow);
    }

    public void Hide() => _ = ShowWindow(window, SwHide);

    public void Dispose()
    {
        Release();
        _ = DestroyWindow(window);
    }

    private bool Allocate(int newWidth, int newHeight)
    {
        context = CreateCompatibleDC(0);
        var header = new BITMAPINFOHEADER
        {
            Size = sizeof(BITMAPINFOHEADER),
            Width = newWidth,
            Height = -newHeight,
            Planes = 1,
            BitCount = 32,
        };
        void* pixels;
        bitmap = CreateDIBSection(context, &header, 0, &pixels, 0, 0);
        if (context == 0 || bitmap == 0)
        {
            Release();
            return false;
        }
        previous = SelectObject(context, bitmap);
        bits = (uint*)pixels;
        width = newWidth;
        height = newHeight;
        return true;
    }

    private void Release()
    {
        if (context != 0 && previous != 0)
        {
            _ = SelectObject(context, previous);
        }
        if (bitmap != 0)
        {
            _ = DeleteObject(bitmap);
        }
        if (context != 0)
        {
            _ = DeleteDC(context);
        }
        context = bitmap = previous = 0;
        bits = null;
        width = height = 0;
    }

    [UnmanagedCallersOnly]
    private static nint WindowProc(nint window, uint message, nint wParam, nint lParam) =>
        DefWindowProcW(window, message, wParam, lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SIZE
    {
        public int Width;
        public int Height;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BLENDFUNCTION
    {
        public byte Operation;
        public byte Flags;
        public byte SourceConstantAlpha;
        public byte AlphaFormat;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFOHEADER
    {
        public int Size;
        public int Width;
        public int Height;
        public ushort Planes;
        public ushort BitCount;
        public uint Compression;
        public uint SizeImage;
        public int XPelsPerMeter;
        public int YPelsPerMeter;
        public uint ClrUsed;
        public uint ClrImportant;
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
    private static partial bool UpdateLayeredWindow(
        nint window, nint screen, POINT* position, SIZE* size, nint source, POINT* origin, uint key,
        BLENDFUNCTION* blend, uint flags);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetWindowPos(nint window, nint insertAfter, int x, int y, int width, int height, uint flags);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ShowWindow(nint window, int command);

    [LibraryImport("gdi32.dll")]
    private static partial nint CreateCompatibleDC(nint deviceContext);

    [LibraryImport("gdi32.dll")]
    private static partial nint CreateDIBSection(
        nint deviceContext, BITMAPINFOHEADER* info, uint usage, void** bits, nint section, uint offset);

    [LibraryImport("gdi32.dll")]
    private static partial nint SelectObject(nint deviceContext, nint gdiObject);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DeleteObject(nint gdiObject);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DeleteDC(nint deviceContext);
}

/// <summary>
/// Premultiplied BGRA pixels to paint shapes into, each by its distance field — every edge smooth at any scale. Shapes
/// are laid over what is there.
/// </summary>
internal sealed unsafe class PixelCanvas(uint* bits, int width, int height)
{
    public int Width => width;

    public int Height => height;

    public void Clear() => new Span<uint>(bits, width * height).Clear();

    /// <summary>A rounded rectangle filled with <paramref name="color"/> at <paramref name="alpha"/>.</summary>
    public void Fill(Waffle.Geometry.Rect rect, double radius, Color color, double alpha) =>
        Paint(rect, radius, 1, 1, distance => Coverage(distance) * alpha, color);

    /// <summary>An outline inside the rectangle's edge, <paramref name="thickness"/> wide.</summary>
    public void Stroke(Waffle.Geometry.Rect rect, double radius, double thickness, Color color, double alpha) =>
        Paint(rect, radius, 1, thickness + 1, distance => (Coverage(distance) - Coverage(distance + thickness)) * alpha, color);

    /// <summary>A soft shadow: full inside the rectangle, fading out over <paramref name="blur"/>.</summary>
    public void Shadow(Waffle.Geometry.Rect rect, double radius, double blur, Color color, double alpha) =>
        Paint(rect, radius, blur + 1, 1, distance =>
        {
            if (distance <= 0)
            {
                return alpha;
            }
            var t = Math.Clamp(1 - (distance / blur), 0, 1);
            return alpha * t * t * (3 - (2 * t));
        }, color);

    /// <summary>How much of a pixel a shape covers, from the pixel centre's distance to its edge.</summary>
    private static double Coverage(double distance) => Math.Clamp(0.5 - distance, 0, 1);

    /// <param name="reach">How far outside the rectangle the shape still shows.</param>
    /// <param name="edge">How far inside its edge the shape still changes; past it, it is one alpha all over.</param>
    private void Paint(
        Waffle.Geometry.Rect rect, double radius, double reach, double edge, Func<double, double> alphaAt, Color color)
    {
        radius = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
        var halfWidth = rect.Width / 2;
        var halfHeight = rect.Height / 2;
        var centreX = rect.X + halfWidth;
        var centreY = rect.Y + halfHeight;
        var left = Math.Max(0, (int)Math.Floor(rect.MinX - reach));
        var top = Math.Max(0, (int)Math.Floor(rect.MinY - reach));
        var right = Math.Min(width, (int)Math.Ceiling(rect.MaxX + reach));
        var bottom = Math.Min(height, (int)Math.Ceiling(rect.MaxY + reach));
        // The inside, away from the edge and the corners, is one alpha: worked out once, not pixel by pixel.
        var depth = radius + edge + 1;
        var insideLeft = (int)Math.Ceiling(rect.MinX + depth);
        var insideRight = (int)Math.Floor(rect.MaxX - depth);
        var insideTop = (int)Math.Ceiling(rect.MinY + depth);
        var insideBottom = (int)Math.Floor(rect.MaxY - depth);
        var insideAlpha = Math.Min(alphaAt(-depth) * color.A / 255.0, 1);
        for (var y = top; y < bottom; y++)
        {
            var row = bits + (y * width);
            var qy = Math.Abs(y + 0.5 - centreY) - (halfHeight - radius);
            var rowInside = y >= insideTop && y < insideBottom;
            for (var x = left; x < right; x++)
            {
                if (rowInside && x >= insideLeft && x < insideRight)
                {
                    if (insideAlpha > 0)
                    {
                        row[x] = Over(row[x], color, insideAlpha);
                        continue;
                    }
                    x = insideRight - 1;
                    continue;
                }
                var qx = Math.Abs(x + 0.5 - centreX) - (halfWidth - radius);
                var outsideX = Math.Max(qx, 0);
                var outsideY = Math.Max(qy, 0);
                var distance = Math.Sqrt((outsideX * outsideX) + (outsideY * outsideY))
                    + Math.Min(Math.Max(qx, qy), 0) - radius;
                var alpha = alphaAt(distance) * color.A / 255.0;
                if (alpha <= 0)
                {
                    continue;
                }
                row[x] = Over(row[x], color, Math.Min(alpha, 1));
            }
        }
    }

    /// <summary><paramref name="color"/> at <paramref name="alpha"/> laid over a premultiplied pixel.</summary>
    private static uint Over(uint under, Color color, double alpha)
    {
        var keep = 1 - alpha;
        var a = (alpha * 255) + (((under >> 24) & 0xFF) * keep);
        var r = (color.R * alpha) + (((under >> 16) & 0xFF) * keep);
        var g = (color.G * alpha) + (((under >> 8) & 0xFF) * keep);
        var b = (color.B * alpha) + ((under & 0xFF) * keep);
        return ((uint)Math.Round(a) << 24) | ((uint)Math.Round(r) << 16) | ((uint)Math.Round(g) << 8) | (uint)Math.Round(b);
    }
}

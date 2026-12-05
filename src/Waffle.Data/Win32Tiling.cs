using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// Windows' own snapping, as far as it can be read. Windows doesn't say where its snap preview is, so the corner palette
/// goes by the pointer: it opens after a hold at a spot, and letting go right against the edge is left to Windows. The
/// top edge is Windows' alone — a window dragged there gets Windows 11's snap layouts. The Snap switches in Settings ▸
/// System ▸ Multitasking aren't read: the answer is the same whatever they are.
/// </summary>
public sealed class Win32Tiling : ISystemTilingGateway
{
    public bool KeepsToItself(ScreenSpot spot) => spot == ScreenSpot.Top;

    public void BeginWatching()
    {
    }

    public Rect? Preview() => null;
}

using Waffle.Geometry;
using Windows.UI;

namespace Waffle.Views;

/// <summary>
/// Where the window will land, while an area is being chosen: a rounded rectangle in the accent colour, faintly filled,
/// right under the window that asked for it.
/// </summary>
public sealed class ResizePreviewWindow : IDisposable
{
    /// <summary>The outline sits this far inside the frame, as thick as this, with corners this round — in device-independent pixels.</summary>
    private const double Inset = 2;
    private const double Thickness = 2;
    private const double Radius = 8;
    private const double FillAlpha = 0.2;

    private readonly LayeredWindow window = new("Waffle.ResizePreview");

    /// <param name="frame">Where the window will land, in the screen's pixels.</param>
    /// <param name="scale">That screen's pixels per device-independent pixel.</param>
    /// <param name="below">The window the preview goes right under.</param>
    public void Show(Rect frame, Color color, double scale, nint below)
    {
        var width = (int)Math.Round(frame.Width);
        var height = (int)Math.Round(frame.Height);
        window.Show((int)Math.Round(frame.MinX), (int)Math.Round(frame.MinY), width, height, canvas =>
        {
            var inset = Inset * scale;
            var shape = new Rect(inset, inset, width - (2 * inset), height - (2 * inset));
            canvas.Fill(shape, Radius * scale, color, FillAlpha);
            canvas.Stroke(shape, Radius * scale, Math.Max(1, Thickness * scale), color, 1);
        }, below);
    }

    public void Hide() => window.Hide();

    public void Dispose() => window.Dispose();
}

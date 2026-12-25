using Microsoft.UI.Dispatching;
using Waffle.Geometry;
using Waffle.Presentation;
using Windows.UI;

namespace Waffle.Views;

/// <summary>
/// What opens at a spot: large tiles along the screen edge, one per place, each a picture of where it puts the window.
/// The pointer never touches it — the drag belongs to the window being moved — so the model says which tile it is over.
/// Drawn by hand into one layered window over everything, the dragged window included.
/// </summary>
public sealed class CornerPaletteWindow : ICornerPaletteView, IDisposable
{
    private const double Radius = 14;
    private const double Padding = 14;
    private const double Grow = 1.06;

    private readonly LayeredWindow window = new("Waffle.CornerPalette");
    private readonly ResizePreviewWindow preview = new();
    private readonly DispatcherQueue queue = DispatcherQueue.GetForCurrentThread();
    private readonly DispatcherQueueTimer looker;
    private readonly HashSet<DispatcherQueueTimer> pending = [];
    private readonly InterfaceSettingsViewModel appearance;
    private CornerPaletteShown? shown;
    private int? hovered;
    private Action? look;

    /// <param name="appearance">Light or dark, as Settings ▸ UI says — read as each picture is drawn.</param>
    public CornerPaletteWindow(InterfaceSettingsViewModel appearance)
    {
        this.appearance = appearance;
        looker = queue.CreateTimer();
        looker.Interval = CornerPaletteModel.LookInterval;
        looker.Tick += (_, _) => look?.Invoke();
    }

    public void Show(CornerPaletteShown palette)
    {
        shown = palette;
        hovered = null;
        Paint();
    }

    public void Hover(int? index)
    {
        hovered = index;
        Paint();
    }

    public void Hide()
    {
        shown = null;
        window.Hide();
    }

    public void ShowPreview(Rect frame, double scale) =>
        preview.Show(frame, Themes.Accent(Themes.IsDark(appearance.Appearance)), scale, window.Handle);

    public void HidePreview() => preview.Hide();

    public void StartLooking(Action look)
    {
        this.look = look;
        looker.Start();
    }

    public void StopLooking() => looker.Stop();

    public void After(TimeSpan delay, Action action)
    {
        var timer = queue.CreateTimer();
        timer.Interval = delay;
        timer.IsRepeating = false;
        // Kept until it fires: nothing else holds a one-shot timer.
        pending.Add(timer);
        // Taken off as it fires: a handler that holds its own timer keeps both for good.
        void Fired(DispatcherQueueTimer sender, object args)
        {
            timer.Tick -= Fired;
            pending.Remove(timer);
            action();
        }
        timer.Tick += Fired;
        timer.Start();
    }

    public void Dispose()
    {
        looker.Stop();
        window.Dispose();
        preview.Dispose();
    }

    private void Paint()
    {
        if (shown is not { } palette)
        {
            return;
        }
        var frame = palette.WindowFrame;
        var dark = Themes.IsDark(appearance.Appearance);
        var accent = Themes.Accent(dark);
        var plate = dark ? Color.FromArgb(255, 0x2C, 0x2C, 0x2C) : Color.FromArgb(255, 0xF9, 0xF9, 0xF9);
        var primary = dark ? Color.FromArgb(255, 255, 255, 255) : Color.FromArgb(255, 0, 0, 0);
        var black = Color.FromArgb(255, 0, 0, 0);
        var scale = palette.Scale;
        window.Show(
            (int)Math.Round(frame.MinX), (int)Math.Round(frame.MinY),
            (int)Math.Round(frame.Width), (int)Math.Round(frame.Height), canvas =>
            {
                for (var index = 0; index < palette.Tiles.Count && index < palette.Places.Count; index++)
                {
                    var isHovered = index == hovered;
                    var tile = palette.Tiles[index].Offset(-frame.MinX, -frame.MinY);
                    if (isHovered)
                    {
                        tile = tile.Inset(-tile.Width * (Grow - 1) / 2, -tile.Height * (Grow - 1) / 2);
                    }
                    var radius = Radius * scale;
                    canvas.Shadow(tile.Offset(0, 2 * scale), radius, 6 * scale, black, 0.25);
                    canvas.Fill(tile, radius, plate, 0.94);
                    if (isHovered)
                    {
                        canvas.Fill(tile, radius, accent, 0.18);
                        canvas.Stroke(tile, radius, 2 * scale, accent, 1);
                    }
                    else
                    {
                        canvas.Stroke(tile, radius, Math.Max(1, scale), primary, 0.12);
                    }
                    Thumbnail(canvas, palette.Places[index], tile.Inset(Padding * scale, Padding * scale), palette.WorkArea, scale, accent, primary);
                }
            });
    }

    /// <summary>The place's grid in the tile, in the work area's shape: its cells, the place's in the accent colour.</summary>
    private static void Thumbnail(
        PixelCanvas canvas, PalettePlace item, Rect room, Rect workArea, double scale, Color accent, Color primary)
    {
        var aspect = workArea.Width / Math.Max(workArea.Height, 1);
        var width = Math.Min(room.Width, room.Height * aspect);
        var height = width / aspect;
        var left = room.MinX + ((room.Width - width) / 2);
        var top = room.MinY + ((room.Height - height) / 2);
        var spacing = 1.5 * scale;
        var columns = item.Grid.Columns;
        var rows = item.Grid.Rows;
        var cellWidth = (width - (spacing * (columns - 1))) / columns;
        var cellHeight = (height - (spacing * (rows - 1))) / rows;
        var area = item.Area.Within(item.Grid);
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var cell = new Rect(left + (column * (cellWidth + spacing)), top + (row * (cellHeight + spacing)), cellWidth, cellHeight);
                if (area.Contains(new CellPosition(column, row)))
                {
                    canvas.Fill(cell, scale, accent, 1);
                }
                else
                {
                    canvas.Fill(cell, scale, primary, 0.15);
                }
            }
        }
    }
}

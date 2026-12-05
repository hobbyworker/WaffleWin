#if DEBUG
using Microsoft.UI.Xaml;
using Waffle.Presentation;

namespace Waffle.Views;

/// <summary>The app's windows, as a debug screenshot run opens and takes them — the calls passed on.</summary>
public sealed class ScreenshotWindows(
    GridPanelModel panel, GridPanelWindow panelWindow, SettingsWindowOpener settings, LogWindowOpener log) : IScreenshotWindows
{
    public Func<Task<byte[]>>? ShowPanel(bool unfolded)
    {
        panel.Show();
        if (unfolded)
        {
            panel.ToggleGridControls();
        }
        return Take(panelWindow);
    }

    public void FoldPanel() => panel.ToggleGridControls();

    public Func<Task<byte[]>>? OpenLog()
    {
        log.Open();
        return Take(log.Window);
    }

    public Func<Task<byte[]>>? OpenSettings(string? pane)
    {
        settings.Open(pane);
        return Take(settings.Window);
    }

    public void OpenDialog(string dialog) => settings.Window?.OpenDialog(dialog);

    private static Func<Task<byte[]>>? Take(Window? window) => window is null ? null : () => WindowCapture.PngAsync(window);
}
#endif

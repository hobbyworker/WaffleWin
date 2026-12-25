using Microsoft.UI.Xaml;

namespace Waffle.Views;

internal static class WindowEnd
{
    /// <summary>
    /// Runs <paramref name="action"/> once, when the window closes. The handler takes itself off as it runs: one that
    /// holds its window and stays on keeps the closed window alive, since the collector cannot see through a circle that
    /// passes between .NET and WinUI.
    /// </summary>
    public static void WhenClosed(this Window window, Action action)
    {
        void Ended(object sender, WindowEventArgs args)
        {
            window.Closed -= Ended;
            action();
        }

        window.Closed += Ended;
    }
}

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Waffle.Views;

/// <summary>
/// Settings ▸ Developer: the Developer mode switch, with what the log is and what it is for under it, and — with it on —
/// the Log: Always on top (the log window's own, the same value its bar shows) and Open Log Window. Turning developer
/// mode off closes the log window and deletes the log.
/// </summary>
internal sealed class DeveloperPane
{
    public DeveloperPane(SettingsContext context)
    {
        var words = context.Words;
        var log = context.DeveloperLog;
        var logWindow = context.LogWindow;
        var (root, column) = Ui.Page(words.T("Developer"));
        Root = root;

        var mode = new ToggleSwitch { IsOn = log.IsRecording, MinWidth = 0 };
        column.Children.Add(Ui.Card(Glyphs.Developer, words.T("Developer mode"), null, mode));
        column.Children.Add(Ui.Footer(words.T("While on, the app keeps a log of what it does, on this PC only. To report a problem, you can save it from the log window and send it; turning this off deletes the log.")));

        var logSection = new StackPanel { Spacing = 4, Visibility = Visible(log.IsRecording) };
        logSection.Children.Add(Ui.SectionHeader(words.T("Log")));
        var onTop = new ToggleSwitch { IsOn = logWindow.AlwaysOnTop, MinWidth = 0 };
        onTop.Toggled += (_, _) => logWindow.AlwaysOnTop = onTop.IsOn;
        logSection.Children.Add(Ui.Card(
            Glyphs.Pin, words.T("Always on top"), words.T("Keeps the log window above other apps' windows so nothing covers it."), onTop));
        var open = new Button { Content = words.T("Open Log Window") };
        open.Click += (_, _) => logWindow.Open();
        logSection.Children.Add(Ui.Card(Glyphs.Document, words.T("Log"), null, open));
        column.Children.Add(logSection);

        mode.Toggled += (_, _) =>
        {
            log.IsRecording = mode.IsOn;
            logSection.Visibility = Visible(mode.IsOn);
            // The log window opens only from here, so with the mode off it would be left with no way back.
            if (!mode.IsOn)
            {
                logWindow.Close();
            }
        };
    }

    public ScrollViewer Root { get; }

    private static Visibility Visible(bool on) => on ? Visibility.Visible : Visibility.Collapsed;
}

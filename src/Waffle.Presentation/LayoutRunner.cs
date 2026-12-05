using Waffle.Domain;
using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>Saying no — a placement that didn't happen, a key that can't be a shortcut. The windows make the sound.</summary>
public interface IFailureFeedback
{
    void SayNo();
}

/// <summary>
/// A window went where it was asked — whichever way: the panel, a layout shortcut, the corner palette. A feature from outside
/// the repository may want to hear of it; nothing else does.
/// </summary>
public interface IPlacementNotice
{
    void Placed();
}

/// <summary>Runs a layout shortcut — a global hotkey, or a key pressed in the panel — and says no when nothing moved.</summary>
public sealed class LayoutRunner(ApplyLayoutShortcutUseCase apply, IFailureFeedback feedback, IPlacementNotice placements)
{
    /// <summary>Where each run is written. Set by the composition root.</summary>
    public DeveloperLogWriter? DeveloperLog { get; set; }

    public void Run(LayoutShortcut layout)
    {
        var report = apply.Execute(layout);
        DeveloperLog?.Invoke(() => [DeveloperLogLine.Placement(PlacementSource.LayoutShortcut, report)]);
        if (report.Outcome is PlacementOutcome.Placed)
        {
            placements.Placed();
        }
        else
        {
            feedback.SayNo();
        }
    }
}

/// <summary>The hotkeys that work anywhere, wired to what they do: the panel's opens and closes the panel, a layout's runs it.</summary>
public sealed class HotkeyCoordinator(GridPanelModel panel, LayoutRunner runner, GlobalHotkeys hotkeys)
{
    /// <summary>Registers them, and keeps them in line with the layouts from now on.</summary>
    public void Install() => hotkeys.Install(panel.Toggle, runner.Run);
}

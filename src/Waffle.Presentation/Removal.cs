using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>What the app does when an installer is about to remove it — the installer's hook calls it, before any window.</summary>
public static class Removal
{
    /// <summary>
    /// Starting at sign-in goes with the app: an entry left behind would point at a program that is no longer there. The
    /// settings stay, for a later install.
    /// </summary>
    /// <param name="launchAtLogin">Starting at sign-in, when the build has it.</param>
    public static Task BeforeAsync(LaunchAtLogin? launchAtLogin) => launchAtLogin?.SetAsync(false) ?? Task.CompletedTask;
}

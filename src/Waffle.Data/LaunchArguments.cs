namespace Waffle.Data;

/// <summary>How this copy was started, as its command line says.</summary>
public sealed class LaunchArguments(IReadOnlyCollection<string> arguments)
{
    /// <summary>Windows started it at sign-in (<see cref="RunKeyStartup.BackgroundArgument"/>) — it goes straight to the tray.</summary>
    public bool AtSignIn => arguments.Contains(RunKeyStartup.BackgroundArgument);

    /// <summary>A relaunch started it (<see cref="ProcessRelaunch.RelaunchArgument"/>) — it waits for the copy it replaces.</summary>
    public bool Relaunched => arguments.Contains(ProcessRelaunch.RelaunchArgument);
}

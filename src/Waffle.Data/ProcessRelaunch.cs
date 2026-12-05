using System.Diagnostics;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// Relaunching: a new copy of this program starts first, told to wait for this one's single-instance lock; only once it
/// has started does this copy step aside — its tray icon, hotkeys and hooks gone, the lock let go — and end. A copy that
/// can't be started leaves this one as it was.
/// </summary>
/// <param name="stepAside">Puts away everything this copy holds — the app's own lifetime, which the app knows.</param>
/// <param name="exit">Ends this copy.</param>
public sealed class ProcessRelaunch(Action stepAside, Action exit) : IAppSystem
{
    /// <summary>A copy a relaunch starts waits for the one it replaces to let go of the lock (<see cref="SingleInstance.Take"/>).</summary>
    public const string RelaunchArgument = "--relaunch";

    /// <summary>The error as Windows names it — its kind and code — when the new copy couldn't be started.</summary>
    public RelaunchFailure? Relaunch()
    {
        if (Environment.ProcessPath is not { } executable)
        {
            return new RelaunchFailure("Path", 0);
        }
        try
        {
            if (Process.Start(new ProcessStartInfo(executable, RelaunchArgument) { UseShellExecute = false }) is null)
            {
                return new RelaunchFailure("Process", 0);
            }
        }
        catch (System.ComponentModel.Win32Exception exception)
        {
            return new RelaunchFailure("Win32", exception.NativeErrorCode);
        }
        catch (IOException exception)
        {
            return new RelaunchFailure("IO", exception.HResult);
        }
        stepAside();
        exit();
        return null;
    }
}

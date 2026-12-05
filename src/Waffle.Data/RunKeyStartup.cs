using Microsoft.Win32;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// Starting at sign-in: a value in the user's Run key — unless a build brings a way of its own. Task Manager can turn it
/// off without removing it (StartupApproved); turning it on here turns that back on, and turning it off here removes both
/// values, so nothing is left behind once the app is gone.
/// </summary>
public sealed class RunKeyStartup : IStartupRegistration
{
    /// <summary>Started by Windows at sign-in, the app goes straight to the tray.</summary>
    public const string BackgroundArgument = "--background";

    /// <summary>The user's Run key — where Windows looks for what to start at sign-in.</summary>
    public const string UserRunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    /// <summary>Where Task Manager keeps an entry of the Run key turned off.</summary>
    public const string UserApprovedKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";

    private readonly string runKey;
    private readonly string approvedKey;
    private readonly string name;
    private readonly string executable;

    /// <param name="runKey">The Run key under the current user's hive — <see cref="UserRunKey"/>, a test's own.</param>
    /// <param name="approvedKey">Task Manager's switch for it — <see cref="UserApprovedKey"/>, a test's own.</param>
    /// <param name="name">The value's name — the app's.</param>
    /// <param name="executable">The program the value starts.</param>
    public RunKeyStartup(string runKey, string approvedKey, string name, string executable)
    {
        this.runKey = runKey;
        this.approvedKey = approvedKey;
        this.name = name;
        this.executable = executable;
        // The path in the Run key follows the app: an update or a move keeps it starting.
        if (IsEnabled)
        {
            _ = SetEnabledAsync(true);
        }
    }

    /// <summary>Off when the registry can't be read: then nothing is written until it is turned on.</summary>
    public bool IsEnabled
    {
        get
        {
            try
            {
                using var run = Registry.CurrentUser.OpenSubKey(runKey);
                if (run?.GetValue(name) is not string)
                {
                    return false;
                }
                // An odd first byte is Task Manager's "Disabled".
                using var approved = Registry.CurrentUser.OpenSubKey(approvedKey);
                return approved?.GetValue(name) is not byte[] { Length: > 0 } state || (state[0] & 1) == 0;
            }
            catch (Exception exception) when (exception is UnauthorizedAccessException or System.Security.SecurityException or IOException)
            {
                return false;
            }
        }
    }

    private string Command => $"\"{executable}\" {BackgroundArgument}";

    /// <summary>Starting this program at sign-in, under <paramref name="name"/> in these keys; none when it can't tell where it is.</summary>
    public static RunKeyStartup? ForThisProgram(string runKey, string approvedKey, string name) =>
        Environment.ProcessPath is { } executable ? new RunKeyStartup(runKey, approvedKey, name, executable) : null;

    public Task<bool> SetEnabledAsync(bool enabled)
    {
        try
        {
            using var run = Registry.CurrentUser.CreateSubKey(runKey);
            using var approved = Registry.CurrentUser.CreateSubKey(approvedKey);
            if (enabled)
            {
                run.SetValue(name, Command);
                approved.DeleteValue(name, throwOnMissingValue: false);
            }
            else
            {
                run.DeleteValue(name, throwOnMissingValue: false);
                approved.DeleteValue(name, throwOnMissingValue: false);
            }
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or System.Security.SecurityException or IOException)
        {
        }
        return Task.FromResult(IsEnabled);
    }
}

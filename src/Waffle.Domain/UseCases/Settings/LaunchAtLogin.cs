namespace Waffle.Domain.UseCases;

/// <summary>Starting the app at sign-in. Windows is the one that knows — it is asked each time, and it may say no.</summary>
public sealed class LaunchAtLogin(IStartupRegistration startup)
{
    public bool IsOn => startup.IsEnabled;

    /// <summary>Asks Windows; returns what it is afterwards — a refusal, or a switch turned off in Task Manager, stays.</summary>
    public Task<bool> SetAsync(bool on) => startup.SetEnabledAsync(on);
}

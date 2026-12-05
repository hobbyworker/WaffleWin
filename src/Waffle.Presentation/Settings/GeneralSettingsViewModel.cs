using System.Globalization;
using Waffle.Domain;
using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>Settings ▸ General's app section and its whole-settings actions: starting at sign-in, and export, import and reset.</summary>
public sealed class GeneralSettingsViewModel
{
    private readonly LaunchAtLogin? launchAtLogin;
    private readonly SettingsTransfer transfer;
    private readonly string fileName;
    private readonly Func<DateTime> now;
    private readonly Func<TimeSpan, CancellationToken, Task> wait;

    /// <param name="launchAtLogin">None in a build that can't start at sign-in — no such switch.</param>
    /// <param name="fileName">What an exported file's name starts with — the same in every language, as the app's file name is.</param>
    /// <param name="now">The clock, in local time — the composition root's, or the tests'.</param>
    /// <param name="wait">Time passing, for the reset's hold — the composition root's, or the tests'.</param>
    public GeneralSettingsViewModel(
        LaunchAtLogin? launchAtLogin, SettingsTransfer transfer, string fileName, Func<DateTime> now,
        Func<TimeSpan, CancellationToken, Task> wait)
    {
        this.launchAtLogin = launchAtLogin;
        this.transfer = transfer;
        this.fileName = fileName;
        this.now = now;
        this.wait = wait;
    }

    public bool HasLaunchAtLogin => launchAtLogin is not null;

    /// <summary>What Windows says — asked each time.</summary>
    public bool LaunchesAtLogin => launchAtLogin?.IsOn ?? false;

    /// <summary>Asks Windows; returns what it is afterwards — a refusal, or a switch turned off in Task Manager, snaps it back.</summary>
    public Task<bool> SetLaunchesAtLoginAsync(bool on) => launchAtLogin?.SetAsync(on) ?? Task.FromResult(false);

    /// <summary>
    /// The name Export Settings… offers: timestamped, so exports don't overwrite each other and sort by date — the
    /// Gregorian date in Western digits whatever the user's calendar, as on the other editions.
    /// </summary>
    public string ExportFileName() =>
        $"{fileName}-settings-{now().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)}";

    /// <summary>The settings file's extension ("json"), without its dot — for the file pickers.</summary>
    public string FileExtension => transfer.FileExtension;

    /// <summary>Where exports, imports and resets are written. Set by the composition root.</summary>
    public DeveloperLogWriter? DeveloperLog { get; set; }

    /// <summary>Why the file couldn't be written, for the window to put into words; else null.</summary>
    public async Task<SaveFailure?> ExportAsync(string path)
    {
        var failure = (await transfer.ExportAsync(path))?.Shown();
        DeveloperLog?.Invoke(() => [new DeveloperLogLine.SettingsExported(failure)]);
        return failure;
    }

    /// <summary>
    /// The file's settings in place of these, then a relaunch. A file that isn't this app's changes nothing; nor does one
    /// whose settings couldn't be written — the windows say which. An import the new copy couldn't follow says so too.
    /// </summary>
    public async Task<SettingsImport> ImportAsync(string path)
    {
        var (imported, notRelaunched) = await transfer.ImportAsync(path);
        var outcome = imported.Shown();
        // The imported settings decide whether these are kept: developer mode is one of them.
        DeveloperLog?.Invoke(() => (outcome, notRelaunched) switch
        {
            (SettingsImport.Imported, { } failure) =>
                [new DeveloperLogLine.SettingsImported(outcome), new DeveloperLogLine.Relaunching(RelaunchReason.ImportedSettings),
                 RelaunchFailed(failure)],
            (SettingsImport.Imported, null) =>
                [new DeveloperLogLine.SettingsImported(outcome), new DeveloperLogLine.Relaunching(RelaunchReason.ImportedSettings)],
            _ => [new DeveloperLogLine.SettingsImported(outcome)],
        });
        return notRelaunched is null ? outcome : SettingsImport.NotRelaunched;
    }

    /// <summary>
    /// Every setting back to its default — the layouts and their keys too — then a relaunch. Nothing changed when the
    /// settings couldn't be written, and the windows say so; nor do they stay quiet when the new copy couldn't start.
    /// </summary>
    public SettingsResetResult ResetAll()
    {
        // Written first: the reset turns developer mode off — nothing after it is kept. A reset that couldn't be written
        // is told by the settings file.
        DeveloperLog?.Invoke(() => [new DeveloperLogLine.SettingsReset()]);
        return transfer.ResetAll() switch
        {
            (false, _) => SettingsResetResult.CouldNotSave,
            (true, null) => SettingsResetResult.Reset,
            (true, not null) => SettingsResetResult.NotRelaunched,
        };
    }

    /// <summary>The new copy that couldn't start, as the log tells it.</summary>
    internal static DeveloperLogLine RelaunchFailed(RelaunchFailure failure) =>
        new DeveloperLogLine.RelaunchFailed(failure.Kind, failure.Code);

    /// <summary>The hold that confirms Reset All Settings; <paramref name="confirmed"/> runs once it lasted.</summary>
    public ResetHold ResetHold(Action confirmed) => new(wait, confirmed);
}

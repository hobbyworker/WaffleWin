namespace Waffle.Domain.UseCases;

/// <summary>
/// Export Settings…, Import Settings… and Reset All Settings…. An import and a reset relaunch the app: the settings, the
/// layouts and the registered hotkeys are read once per run, and a relaunch is the one way everything sees the change.
/// When the new copy can't start, this one goes on — it reads the layouts again first, so that the list it holds never
/// writes over the one just imported or cleared. Starting at sign-in lives with Windows, not among the settings, and stays.
/// </summary>
/// <param name="layouts">The layouts this run holds — read again when a relaunch fails.</param>
public sealed class SettingsTransfer(ISettingsArchive archive, IUserFiles files, IAppSystem system, LayoutShortcuts layouts)
{
    /// <summary>
    /// What a settings file carries: everything the user set. What this computer keeps for itself — the Settings pane
    /// open last — isn't a part.
    /// </summary>
    public static IReadOnlyList<SettingsPart> Carried { get; } = [.. Enum.GetValues<SettingsPart>()];

    /// <summary>The extension of the settings file ("json"), without its dot.</summary>
    public string FileExtension => archive.FileExtension;

    /// <summary>
    /// Writes every setting that can go to another computer to <paramref name="path"/>. Why it couldn't, else null.
    /// </summary>
    public Task<FileWriteFailure?> ExportAsync(string path) => files.WriteAsync(path, archive.Export(Carried));

    /// <summary>
    /// Replaces the settings with the file's, then relaunches. A file that isn't this app's — or can't be read — changes
    /// nothing, and says which it was; so does a settings file that couldn't be written. An import the new copy couldn't
    /// follow says why (<c>NotRelaunched</c>); this copy then holds the imported layouts.
    /// </summary>
    public async Task<(ImportOutcome Outcome, RelaunchFailure? NotRelaunched)> ImportAsync(string path)
    {
        if (await files.ReadAsync(path) is not { } text)
        {
            return (ImportOutcome.CouldNotRead, null);
        }
        // The file takes the place of what was set, not a part of it: what it leaves out goes back to its default.
        var outcome = archive.Import(text, taking: Carried, clearing: Carried);
        return outcome == ImportOutcome.Imported ? (outcome, Relaunch()) : (outcome, null);
    }

    /// <summary>
    /// Every setting back to its default — the layouts and their keys too — then a relaunch. <c>Reset</c> is false, and
    /// there's no relaunch, when the settings file couldn't be written: nothing changed. A reset the new copy couldn't
    /// follow says why (<c>NotRelaunched</c>); this copy then holds the empty list.
    /// </summary>
    public (bool Reset, RelaunchFailure? NotRelaunched) ResetAll() =>
        archive.ResetAll() ? (true, Relaunch()) : (false, null);

    /// <summary>A new copy; when none starts, this one reads the layouts again — they changed under it.</summary>
    private RelaunchFailure? Relaunch()
    {
        var failure = system.Relaunch();
        if (failure is not null)
        {
            layouts.Reload();
        }
        return failure;
    }
}

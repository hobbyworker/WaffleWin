namespace Waffle.Domain.UseCases;

/// <summary>
/// The developer log's lines, kept between launches while developer mode is on, and a copy saved where the user chose.
/// The log names the apps whose windows were moved, so it exists only while the user wants it: nothing is kept with
/// developer mode off, turning it off deletes what was kept, and only the latest <see cref="Capacity"/> lines stay. It
/// leaves the computer only as a copy the user saves.
/// </summary>
/// <param name="capacity">How many of the latest lines are kept — ten thousand, a test's handful.</param>
public sealed class DeveloperLogBook(IDeveloperLogStore store, ISettingsRepository settings, int capacity = 10_000)
{
    /// <summary>How many of the latest lines are kept.</summary>
    public int Capacity { get; } = capacity;

    /// <summary>Developer mode — off until the user turns it on.</summary>
    public bool IsRecording => settings.GetBool(Setting.DeveloperMode) ?? false;

    /// <summary>What became of reading the settings at launch — the log tells of anything but a read.</summary>
    public SettingsFileRead SettingsRead => settings.HowRead;

    /// <summary>The name unreadable settings were moved aside to — null unless they were.</summary>
    public string? SettingsMovedAsideAs => settings.MovedAsideAs;

    /// <summary>A write of the settings failed — the log tells of it.</summary>
    public event Action? SettingsNotWritten
    {
        add => settings.WriteFailed += value;
        remove => settings.WriteFailed -= value;
    }

    /// <summary>The filename extension a saved copy takes.</summary>
    public string CopyFileExtension => store.CopyFileExtension;

    /// <summary>Keeps the choice. Turning it off deletes every line kept.</summary>
    public void SetRecording(bool on)
    {
        settings.SetBool(Setting.DeveloperMode, on);
        if (!on)
        {
            store.Clear();
        }
    }

    /// <summary>
    /// The latest lines kept, oldest first. With developer mode off there are none — a log left from while it was on (an
    /// import or a reset turned it off, which a relaunch reads) is deleted here.
    /// </summary>
    public IReadOnlyList<DeveloperLogEntry> Load()
    {
        if (!IsRecording)
        {
            store.Clear();
            return [];
        }
        var kept = store.Load();
        return kept.Count <= Capacity ? kept : [.. kept.Skip(kept.Count - Capacity)];
    }

    /// <summary>Keeps <paramref name="entries"/> while developer mode is on; with it off they are dropped.</summary>
    public void Append(IReadOnlyList<DeveloperLogEntry> entries)
    {
        if (!IsRecording || entries.Count == 0)
        {
            return;
        }
        store.Append(entries, Capacity);
    }

    public void Clear() => store.Clear();

    /// <summary>Saves <paramref name="entries"/> to a file the user chose, in the copy's form. Why it couldn't, else null.</summary>
    public FileWriteFailure? SaveCopy(IReadOnlyList<DeveloperLogEntry> entries, string path) => store.SaveCopy(entries, path);
}

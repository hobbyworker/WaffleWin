namespace Waffle.Domain.Repositories;

/// <summary>Where the developer log is kept between launches, and the form of a copy saved where the user chose.</summary>
public interface IDeveloperLogStore
{
    /// <summary>The filename extension a saved copy takes, without the dot.</summary>
    string CopyFileExtension { get; }

    /// <summary>Every line kept so far, oldest first. Lines that can't be read are skipped.</summary>
    IReadOnlyList<DeveloperLogEntry> Load();

    /// <summary>
    /// Keeps <paramref name="entries"/> after the lines kept so far, then no more than the latest <paramref name="limit"/>
    /// lines: the oldest go first.
    /// </summary>
    void Append(IReadOnlyList<DeveloperLogEntry> entries, int limit);

    void Clear();

    /// <summary>
    /// Saves <paramref name="entries"/> to <paramref name="path"/>, a file the user chose — a copy for a person to read, in
    /// a form of its own. Why it couldn't be written, else null.
    /// </summary>
    FileWriteFailure? SaveCopy(IReadOnlyList<DeveloperLogEntry> entries, string path);
}

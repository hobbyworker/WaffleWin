namespace Waffle.Domain;

/// <summary>Light, dark or the system's, for the app's own windows.</summary>
public enum Appearance
{
    System,
    Light,
    Dark,
}

/// <summary>What became of an import.</summary>
public enum ImportOutcome
{
    Imported,

    /// <summary>Not a settings file, or not one of this app's.</summary>
    NotASettingsFile,

    /// <summary>The file couldn't be read — no permission, or another program holding it. Nothing changed.</summary>
    CouldNotRead,

    /// <summary>Written by a newer version, in a form this one may not read right.</summary>
    NewerFormat,

    /// <summary>The settings file couldn't be written — a full disk, no permission, another program holding it. Nothing changed.</summary>
    CouldNotSave,
}

/// <summary>What became of reading the settings file at launch — the developer log tells of anything but a read.</summary>
public enum SettingsFileRead
{
    /// <summary>Read — or there was none yet.</summary>
    Read,

    /// <summary>It wasn't a settings file: moved aside, and the defaults stand.</summary>
    MovedAside,

    /// <summary>It wasn't a settings file and couldn't be moved aside: it isn't written this run.</summary>
    NotMovedAside,

    /// <summary>It couldn't be opened — another program held it, or no permission: it isn't written this run.</summary>
    NotOpened,
}

/// <summary>Why a new copy of the app couldn't be started — the error as the system names it, its kind and code.</summary>
public sealed record RelaunchFailure(string Kind, int Code);

/// <summary>
/// A list as it was kept: what of it could be read, and whether something kept couldn't be — the whole list, or some of
/// its elements (a form this version doesn't know, or one changed by hand). What couldn't be read is kept aside before
/// the list is written again, so it is never lost to the write.
/// </summary>
public sealed record KeptList<T>(IReadOnlyList<T> Elements, bool HasUnreadable);

/// <summary>Why a file the user picked couldn't be written.</summary>
public enum FileWriteFailure
{
    /// <summary>The place can't be written to: no permission, or it is read-only.</summary>
    NoPermission,

    /// <summary>The disk is full.</summary>
    OutOfSpace,

    /// <summary>Anything else.</summary>
    Other,
}

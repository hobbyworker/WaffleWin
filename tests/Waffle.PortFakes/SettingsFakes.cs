namespace Waffle.PortFakes;

/// <summary>The settings in memory, announcing each change as the settings file does — only a real one.</summary>
public sealed class FakeSettings : ISettingsRepository
{
    private readonly Dictionary<Setting, object> values = [];
    private Appearance? appearance;
    private string? language;

    public event Action? Changed;

    public event Action? WriteFailed;

    /// <summary>How many times <see cref="Changed"/> was raised.</summary>
    public int Changes { get; private set; }

    public SettingsFileRead HowRead { get; set; } = SettingsFileRead.Read;

    public string? MovedAsideAs { get; set; }

    /// <summary>A write that failed, as the settings file tells of one.</summary>
    public void FailAWrite() => WriteFailed?.Invoke();

    public bool? GetBool(Setting setting) => values.TryGetValue(setting, out var value) && value is bool on ? on : null;

    public int? GetInt(Setting setting) => values.TryGetValue(setting, out var value)
        ? value switch { int number => number, double number => (int)Math.Round(number), _ => null }
        : null;

    public double? GetDouble(Setting setting) => values.TryGetValue(setting, out var value)
        ? value switch { double number => number, int number => number, _ => null }
        : null;

    public void SetBool(Setting setting, bool value) => Set(setting, value);

    public void SetInt(Setting setting, int value) => Set(setting, value);

    public void SetDouble(Setting setting, double value) => Set(setting, value);

    public Appearance? GetAppearance() => appearance;

    public void SetAppearance(Appearance value)
    {
        var kept = value == Appearance.System ? (Appearance?)null : value;
        if (kept != appearance)
        {
            appearance = kept;
            Announce();
        }
    }

    public string? GetLanguage() => language;

    public void SetLanguage(string? value)
    {
        if (value != language)
        {
            language = value;
            Announce();
        }
    }

    /// <summary>A value of any kind, as a hand-edited file could hold it.</summary>
    public void Put(Setting setting, object value)
    {
        values[setting] = value;
        Announce();
    }

    /// <summary>Something else in the same file changed — the places, the layouts, a pane from outside.</summary>
    public void Announce()
    {
        Changes++;
        Changed?.Invoke();
    }

    private void Set(Setting setting, object value)
    {
        if (values.TryGetValue(setting, out var old) && old.Equals(value))
        {
            return;
        }
        values[setting] = value;
        Announce();
    }
}

/// <summary>What a fake of a list written whole was asked to do, in the order it was asked.</summary>
public enum ListStep
{
    KeepAside,
    Save,
    Remove,
}

/// <summary>
/// The corner palette's places in memory — written into the same settings, so a change is announced there. A spot in
/// <see cref="Unreadable"/> keeps something that can't be read besides what it holds, until a save or a removal writes
/// over it.
/// </summary>
public sealed class FakeCornerPlaces(FakeSettings? settings = null) : ICornerPaletteRepository
{
    private readonly Dictionary<ScreenSpot, IReadOnlyList<CornerPaletteItem>> kept = [];

    public HashSet<ScreenSpot> Unreadable { get; } = [];

    public Dictionary<ScreenSpot, List<ListStep>> Steps { get; } = [];

    public KeptList<CornerPaletteItem>? Items(ScreenSpot spot) =>
        Unreadable.Contains(spot) ? new(kept.GetValueOrDefault(spot) ?? [], HasUnreadable: true)
        : kept.TryGetValue(spot, out var items) ? new(items, HasUnreadable: false)
        : null;

    public void Save(IReadOnlyList<CornerPaletteItem> items, ScreenSpot spot)
    {
        Unreadable.Remove(spot);
        kept[spot] = [.. items];
        Step(spot, ListStep.Save);
        settings?.Announce();
    }

    public void Remove(ScreenSpot spot)
    {
        var unreadable = Unreadable.Remove(spot);
        Step(spot, ListStep.Remove);
        if (kept.Remove(spot) || unreadable)
        {
            settings?.Announce();
        }
    }

    public void KeepAside(ScreenSpot spot) => Step(spot, ListStep.KeepAside);

    private void Step(ScreenSpot spot, ListStep step)
    {
        if (!Steps.TryGetValue(spot, out var steps))
        {
            Steps[spot] = steps = [];
        }
        steps.Add(step);
    }
}

/// <summary>
/// The saved layouts in memory — written into the same settings, so a change is announced there. When
/// <see cref="Unreadable"/>, the list keeps something that can't be read besides <see cref="Saved"/>, until a save
/// writes over it.
/// </summary>
public sealed class FakeLayouts(FakeSettings? settings = null) : ILayoutShortcutRepository
{
    public List<LayoutShortcut> Saved { get; set; } = [];

    public bool Unreadable { get; set; }

    public List<ListStep> Steps { get; } = [];

    public KeptList<LayoutShortcut> Load() => new(Saved, Unreadable);

    public void Save(IReadOnlyList<LayoutShortcut> layouts)
    {
        Saved = [.. layouts];
        Unreadable = false;
        Steps.Add(ListStep.Save);
        settings?.Announce();
    }

    public void KeepAside() => Steps.Add(ListStep.KeepAside);
}

/// <summary>The recorded key combinations in memory — written into the same settings, so a change is announced there.</summary>
public sealed class FakeShortcutKeys(FakeSettings? settings = null) : IShortcutKeysRepository
{
    public Dictionary<ShortcutSlot, Hotkey> Kept { get; } = [];

    public Hotkey? Keys(ShortcutSlot slot) => Kept.TryGetValue(slot, out var keys) ? keys : null;

    public void SetKeys(ShortcutSlot slot, Hotkey? keys)
    {
        if (keys is { } recorded)
        {
            Kept[slot] = recorded;
        }
        else
        {
            Kept.Remove(slot);
        }
        settings?.Announce();
    }
}

/// <summary>Every setting at once: an export's text, an import's outcome, the parts each was asked for, and resets counted.</summary>
public sealed class FakeArchive : ISettingsArchive
{
    public string Exported { get; set; } = "{}";

    public ImportOutcome Outcome { get; set; } = ImportOutcome.Imported;

    /// <summary>Whether a reset can be kept; false, it changes nothing.</summary>
    public bool ResetWorks { get; set; } = true;

    public string? Imported { get; private set; }

    public IReadOnlyCollection<SettingsPart>? ExportedParts { get; private set; }

    public IReadOnlyCollection<SettingsPart>? TakenParts { get; private set; }

    public IReadOnlyCollection<SettingsPart>? ClearedParts { get; private set; }

    public int Resets { get; private set; }

    public string Export(IReadOnlyCollection<SettingsPart> parts)
    {
        ExportedParts = parts;
        return Exported;
    }

    public ImportOutcome Import(string text, IReadOnlyCollection<SettingsPart> taking, IReadOnlyCollection<SettingsPart> clearing)
    {
        Imported = text;
        TakenParts = taking;
        ClearedParts = clearing;
        return Outcome;
    }

    public bool ResetAll()
    {
        if (ResetWorks)
        {
            Resets++;
        }
        return ResetWorks;
    }

    public string FileExtension => "json";
}

/// <summary>Files the user picked, in memory; one can be made to fail.</summary>
public sealed class FakeFiles : IUserFiles
{
    public Dictionary<string, string> Files { get; } = [];

    /// <summary>Why a write fails; null, it works.</summary>
    public FileWriteFailure? WriteFails { get; set; }

    public Task<FileWriteFailure?> WriteAsync(string path, string text)
    {
        if (WriteFails is null)
        {
            Files[path] = text;
        }
        return Task.FromResult(WriteFails);
    }

    public Task<string?> ReadAsync(string path) => Task.FromResult(Files.TryGetValue(path, out var text) ? text : null);
}

/// <summary>Starting at sign-in, as Windows answers — it can refuse.</summary>
public sealed class FakeStartup : IStartupRegistration
{
    public bool IsEnabled { get; set; }

    /// <summary>Windows says no — the switch was turned off in Task Manager.</summary>
    public bool Refuses { get; set; }

    public Task<bool> SetEnabledAsync(bool enabled)
    {
        if (!Refuses)
        {
            IsEnabled = enabled;
        }
        return Task.FromResult(IsEnabled);
    }
}

/// <summary>Relaunches counted — a new copy that starts, unless <see cref="Fails"/> says why none could.</summary>
public sealed class FakeAppSystem : IAppSystem
{
    public int Relaunches { get; private set; }

    public RelaunchFailure? Fails { get; set; }

    public RelaunchFailure? Relaunch()
    {
        Relaunches++;
        return Fails;
    }
}

/// <summary>The developer log in memory — the lines it holds, and the "latest so many" it was last given.</summary>
public sealed class FakeDeveloperLogStore(IEnumerable<DeveloperLogEntry>? kept = null) : IDeveloperLogStore
{
    public List<DeveloperLogEntry> Stored { get; private set; } = [.. kept ?? []];

    public int? LastLimit { get; private set; }

    /// <summary>What <see cref="SaveCopy"/> was handed, and where; set <see cref="CopyFailure"/> to make it fail.</summary>
    public List<(IReadOnlyList<DeveloperLogEntry> Entries, string Path)> Copies { get; } = [];

    public FileWriteFailure? CopyFailure { get; set; }

    public string CopyFileExtension => "txt";

    public IReadOnlyList<DeveloperLogEntry> Load() => Stored;

    public void Append(IReadOnlyList<DeveloperLogEntry> entries, int limit)
    {
        Stored = [.. Stored.Concat(entries).TakeLast(limit)];
        LastLimit = limit;
    }

    public void Clear() => Stored = [];

    public FileWriteFailure? SaveCopy(IReadOnlyList<DeveloperLogEntry> entries, string path)
    {
        if (CopyFailure is { } failure)
        {
            return failure;
        }
        Copies.Add((entries, path));
        return null;
    }
}

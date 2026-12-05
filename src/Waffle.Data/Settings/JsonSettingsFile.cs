using System.Text.Json;
using System.Text.Json.Nodes;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// The settings file: one JSON object (<c>%LOCALAPPDATA%\&lt;app&gt;\settings.json</c>) with one value under each key — what
/// UserDefaults is on macOS, with the same keys. Lists and records are kept as JSON text. Written whole on every change,
/// through a temporary file, so a crash mid-write leaves the old one. A file that can't be read is the defaults, and is
/// never written over: one that isn't a JSON object is moved aside first (<c>settings.unreadable.json</c>), and one that
/// can't be opened — another program holding it, no permission — is read again a few times and, if it still can't be,
/// isn't written at all for this run. A file that can't be written — a full disk, no permission, another program holding
/// it — throws nothing: as UserDefaults does, a value set keeps for this run, and the next write that works carries it
/// too. <see cref="Replace"/> and <see cref="Clear"/>, which change many at once, are kept whole or not at all.
/// <see cref="Changed"/> tells which key changed, whoever changed it. Used on the UI thread only.
/// </summary>
/// <remarks>
/// The repositories here read and write it under the app's own names (<see cref="SettingKeys"/>); a pane from outside the
/// repository keeps its own values in it too, under keys of its own.
/// </remarks>
public sealed class JsonSettingsFile
{
    /// <summary>How many times a file that can't be opened is read before it is given up on for this run.</summary>
    private const int ReadAttempts = 5;

    /// <summary>How long to wait before reading it again — a virus scan or a backup lets go of a file soon.</summary>
    private const int ReadAgainAfterMilliseconds = 50;

    private readonly string path;

    private readonly JsonObject values;

    /// <summary>False when the file couldn't be read and stays where it is: nothing is written over it this run.</summary>
    private readonly bool writable;

    private readonly JsonSerializerOptions json = JsonText.Indented();

    public JsonSettingsFile(string path)
    {
        this.path = path;
        Existed = File.Exists(path);
        (values, writable, HowRead, MovedAsideAs) = Load(path);
    }

    public event Action<string>? Changed;

    /// <summary>A write failed — a full disk, no permission, another program holding the file. The values stay in memory.</summary>
    public event Action? WriteFailed;

    /// <summary>What became of reading the file at launch.</summary>
    public SettingsFileRead HowRead { get; }

    /// <summary>The name an unreadable file was moved aside to — null unless it was.</summary>
    public string? MovedAsideAs { get; }

    /// <summary>Whether there was a file to read — false the first time the app runs, and after the file was deleted.</summary>
    public bool Existed { get; }

    /// <summary>The app's settings file in <paramref name="folder"/>.</summary>
    public static JsonSettingsFile InFolder(string folder) => new(Path.Combine(folder, "settings.json"));

    /// <summary>Where an app named <paramref name="name"/> keeps its settings: <c>%LOCALAPPDATA%\&lt;name&gt;</c>.</summary>
    public static string FolderFor(string name) =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), name);

    /// <summary>Every key that holds a value — what has been set and not removed.</summary>
    public IReadOnlyCollection<string> Keys => [.. values.Select(pair => pair.Key)];

    /// <summary>A switch: true or false, or written as 1 or 0 — as the macOS edition reads one. Anything else isn't one.</summary>
    public bool? GetBool(string key)
    {
        if (Value(key) is { } value && value.TryGetValue<bool>(out var on))
        {
            return on;
        }
        return Number(key) switch
        {
            1.0 => true,
            0.0 => false,
            _ => null,
        };
    }

    /// <summary>A whole number; one written with a fraction rounds to the nearest, a tie to the even one.</summary>
    public int? GetInt(string key) =>
        Number(key) is { } number && Math.Round(number) is var whole && whole >= int.MinValue && whole <= int.MaxValue
            ? (int)whole
            : null;

    public double? GetDouble(string key) => Number(key);

    public string? GetString(string key) => Value(key) is { } value && value.TryGetValue<string>(out var s) ? s : null;

    public void SetBool(string key, bool value) => Set(key, JsonValue.Create(value));

    public void SetInt(string key, int value) => Set(key, JsonValue.Create(value));

    public void SetDouble(string key, double value) => Set(key, JsonValue.Create(value));

    public void SetString(string key, string value) => Set(key, JsonValue.Create(value));

    public void Remove(string key)
    {
        if (values.Remove(key))
        {
            // Kept for this run whether or not the file could be written.
            _ = Save();
            Changed?.Invoke(key);
        }
    }

    /// <summary>
    /// <paramref name="removing"/> gone and <paramref name="writing"/> set, in one write of the file. False when it can't be
    /// written: then every value is as it was, and nothing is announced.
    /// </summary>
    public bool Replace(IEnumerable<string> removing, IEnumerable<KeyValuePair<string, JsonNode>> writing)
    {
        var before = values.DeepClone().AsObject();
        foreach (var key in removing)
        {
            values.Remove(key);
        }
        foreach (var (key, node) in writing)
        {
            values[key] = node;
        }
        return Keep(before);
    }

    /// <summary>
    /// Removes every value: each key reads as its default again. False when the file can't be written: then every value
    /// is as it was.
    /// </summary>
    public bool Clear()
    {
        var before = values.DeepClone().AsObject();
        values.Clear();
        return Keep(before);
    }

    /// <summary>The value under <paramref name="key"/> as it is kept, whatever it is — a copy; null when there is none.</summary>
    internal JsonNode? Node(string key) => values.TryGetPropertyValue(key, out var node) ? node?.DeepClone() : null;

    /// <summary>Sets a value as it was read with <see cref="Node"/>, whatever it is.</summary>
    internal void SetNode(string key, JsonNode node) => Set(key, node.DeepClone());

    private JsonValue? Value(string key) => values.TryGetPropertyValue(key, out var node) ? node as JsonValue : null;

    /// <summary>A number however it is held — read from the file it is any number, set in this run it is the type it was set as.</summary>
    private double? Number(string key) => Value(key) switch
    {
        { } value when value.TryGetValue<double>(out var d) => d,
        { } value when value.TryGetValue<int>(out var i) => i,
        { } value when value.TryGetValue<long>(out var l) => l,
        _ => null,
    };

    private void Set(string key, JsonNode node)
    {
        if (values.TryGetPropertyValue(key, out var old) && JsonNode.DeepEquals(old, node))
        {
            return;
        }
        values[key] = node;
        // Kept for this run whether or not the file could be written.
        _ = Save();
        Changed?.Invoke(key);
    }

    /// <summary>
    /// Writes the values changed since <paramref name="before"/> and announces each key that changed — or, when the file
    /// can't be written, puts <paramref name="before"/> back, announces nothing and says false.
    /// </summary>
    private bool Keep(JsonObject before)
    {
        if (!Save())
        {
            var kept = before.ToList();
            before.Clear();
            values.Clear();
            foreach (var (key, node) in kept)
            {
                values[key] = node;
            }
            return false;
        }
        var changed = before.Select(pair => pair.Key).Union(values.Select(pair => pair.Key))
            .Where(key => !(before.TryGetPropertyValue(key, out var old) && values.TryGetPropertyValue(key, out var now)
                && JsonNode.DeepEquals(old, now)))
            .ToList();
        foreach (var key in changed)
        {
            Changed?.Invoke(key);
        }
        return true;
    }

    /// <summary>
    /// Writes the whole file. False when it can't be — a full disk, no permission, another program holding it, or a file
    /// that couldn't be read at launch: the values stay as they are in memory.
    /// </summary>
    private bool Save()
    {
        if (!writable)
        {
            return false;
        }
        var temporary = path + ".tmp";
        try
        {
            if (Path.GetDirectoryName(path) is { Length: > 0 } folder)
            {
                Directory.CreateDirectory(folder);
            }
            File.WriteAllText(temporary, values.ToJsonString(json));
            File.Move(temporary, path, overwrite: true);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            WriteFailed?.Invoke();
            return false;
        }
    }

    /// <summary>
    /// The file's values, and whether it may be written. No file: none, and it may. A file that isn't a JSON object —
    /// broken by hand, or written by something else — is moved aside before anything could replace it, then none. A file
    /// that can't be opened is read again a few times; if it still can't be, none, and it isn't written this run.
    /// </summary>
    private static (JsonObject Values, bool Writable, SettingsFileRead Read, string? Aside) Load(string path)
    {
        if (!File.Exists(path))
        {
            return ([], true, SettingsFileRead.Read, null);
        }
        for (var attempt = 1; ; attempt++)
        {
            string text;
            try
            {
                text = File.ReadAllText(path);
            }
            catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
            {
                // Gone since it was looked for: no file.
                return ([], true, SettingsFileRead.Read, null);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                if (attempt == ReadAttempts)
                {
                    return ([], false, SettingsFileRead.NotOpened, null);
                }
                Thread.Sleep(ReadAgainAfterMilliseconds);
                continue;
            }
            try
            {
                if (JsonNode.Parse(text) is JsonObject read)
                {
                    return (read, true, SettingsFileRead.Read, null);
                }
            }
            catch (JsonException)
            {
                // Not JSON at all: as unreadable as JSON that isn't an object.
            }
            return MoveAside(path) is { } aside
                ? ([], true, SettingsFileRead.MovedAside, aside)
                : ([], false, SettingsFileRead.NotMovedAside, null);
        }
    }

    /// <summary>
    /// Moves a file that can't be read out of the way — to <c>settings.unreadable.json</c> beside it, or
    /// <c>settings.unreadable-2.json</c> and on when that is taken — so the next write doesn't replace it. The name it was
    /// moved to; null when it couldn't be moved: then it isn't written over either.
    /// </summary>
    private static string? MoveAside(string path)
    {
        var folder = Path.GetDirectoryName(path) ?? "";
        var name = Path.GetFileNameWithoutExtension(path);
        var extension = Path.GetExtension(path);
        for (var number = 1; number <= 100; number++)
        {
            var suffix = number == 1 ? ".unreadable" : $".unreadable-{number}";
            var aside = Path.Combine(folder, name + suffix + extension);
            if (File.Exists(aside))
            {
                continue;
            }
            try
            {
                File.Move(path, aside);
                return Path.GetFileName(aside);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }
        return null;
    }
}

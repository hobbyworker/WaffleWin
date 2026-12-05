using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// The settings file Export Settings… writes and Import Settings… reads: JSON, marked as this app's. What goes in it is
/// asked for by part (<see cref="SettingsPart"/>) — which parts, and whether an import replaces what was set or adds to
/// it, is the domain's (<c>SettingsTransfer</c>). Here is only what each part is kept under and as what kind of value:
/// the keys below, every recorded shortcut, and the settings the panes and the feature from outside the repository
/// list. A new
/// <see cref="Setting"/> doesn't build until it has its kind below (IDE0072 is an error). Reset clears every setting; it
/// isn't driven by a list, so it can't go stale.
/// </summary>
/// <param name="extraTextKeys">Text settings from outside the repository that travel too.</param>
/// <param name="extraBoolKeys">Switches from outside the repository that travel too.</param>
public sealed class JsonSettingsArchive(
    JsonSettingsFile file, IReadOnlyCollection<string> extraTextKeys, IReadOnlyCollection<string> extraBoolKeys) : ISettingsArchive
{
    /// <summary>
    /// Marks a file as this app's: without it, a JSON file of some other app picked by mistake would wipe the grid and
    /// bring in its choices.
    /// </summary>
    public const string FormatKey = "WaffleSettingsFormat";

    public const int FormatVersion = 1;

    private enum Kind
    {
        Bool,
        Number,
        Text,
    }

    /// <summary>Every key a part is kept under, and its kind. One list for export, import and checking alike.</summary>
    private static readonly IReadOnlyDictionary<string, (SettingsPart Part, Kind Kind)> Kinds = Portable();

    private readonly JsonSerializerOptions json = JsonText.Indented();

    public string Export(IReadOnlyCollection<SettingsPart> parts)
    {
        var exported = new JsonObject { [FormatKey] = FormatVersion };
        foreach (var key in file.Keys.Order(StringComparer.Ordinal))
        {
            if (KindOf(key, parts) is not { } kind)
            {
                continue;
            }
            JsonNode? value = kind switch
            {
                Kind.Bool => file.GetBool(key) is { } on ? JsonValue.Create(on) : null,
                Kind.Number => file.GetDouble(key) is { } number ? Number(number) : null,
                Kind.Text => file.GetString(key) is { } text ? JsonValue.Create(text) : null,
                _ => throw new UnreachableException(),
            };
            if (value is not null)
            {
                exported[key] = value;
            }
        }
        return exported.ToJsonString(json);
    }

    /// <summary>A value of the wrong kind is skipped; the file is written once, with every change or none.</summary>
    public ImportOutcome Import(string text, IReadOnlyCollection<SettingsPart> taking, IReadOnlyCollection<SettingsPart> clearing)
    {
        JsonObject imported;
        try
        {
            if (JsonNode.Parse(text) is not JsonObject read)
            {
                return ImportOutcome.NotASettingsFile;
            }
            imported = read;
        }
        catch (JsonException)
        {
            return ImportOutcome.NotASettingsFile;
        }
        if (imported[FormatKey] is not JsonValue mark || !mark.TryGetValue<int>(out var version))
        {
            return ImportOutcome.NotASettingsFile;
        }
        if (version > FormatVersion)
        {
            return ImportOutcome.NewerFormat;
        }

        var removing = file.Keys.Where(key => KindOf(key, clearing) is not null).ToList();
        var writing = new List<KeyValuePair<string, JsonNode>>();
        foreach (var (key, node) in imported)
        {
            if (node is not JsonValue value || KindOf(key, taking) is not { } kind)
            {
                continue;
            }
            JsonNode? kept = kind switch
            {
                // A switch as reading takes one: true or false, or 1 or 0.
                Kind.Bool => value.TryGetValue<bool>(out var on) ? JsonValue.Create(on)
                    : value.TryGetValue<double>(out var flag) && flag is 1.0 or 0.0 ? JsonValue.Create(flag == 1.0)
                    : null,
                Kind.Number => value.TryGetValue<double>(out var number) && double.IsFinite(number) ? Number(number) : null,
                Kind.Text => value.TryGetValue<string>(out var words) ? JsonValue.Create(words) : null,
                _ => throw new UnreachableException(),
            };
            if (kept is not null)
            {
                writing.Add(new(key, kept));
            }
        }
        return file.Replace(removing, writing) ? ImportOutcome.Imported : ImportOutcome.CouldNotSave;
    }

    public bool ResetAll() => file.Clear();

    public string FileExtension => "json";

    private static Dictionary<string, (SettingsPart Part, Kind Kind)> Portable()
    {
        var kinds = new Dictionary<string, (SettingsPart Part, Kind Kind)>();
        foreach (var setting in Enum.GetValues<Setting>())
        {
            kinds[SettingKeys.Of(setting)] = (SettingsPart.Settings, setting switch
            {
                Setting.Columns or Setting.Rows or Setting.LastColumns or Setting.LastRows
                    or Setting.MarginTop or Setting.MarginLeft or Setting.MarginBottom or Setting.MarginRight
                    or Setting.GapHorizontal or Setting.GapVertical or Setting.BackgroundOpacity or Setting.GridOpacity
                    or Setting.LastLayoutColumns or Setting.LastLayoutRows => Kind.Number,
                Setting.StartsWithDefaultGrid or Setting.EdgeMarginsEnabled or Setting.GapsEnabled
                    or Setting.KeepsPanelOpen or Setting.ShowsResizePreview or Setting.ShowsGridControls
                    or Setting.CyclesScreens or Setting.CornerPaletteEnabled or Setting.DeveloperMode => Kind.Bool,
                _ => throw new ArgumentOutOfRangeException(nameof(setting), setting, null),
            });
        }
        foreach (var spot in Enum.GetValues<ScreenSpot>())
        {
            kinds[SettingKeys.Of(spot)] = (SettingsPart.CornerPlaces, Kind.Text);
        }
        kinds[SettingKeys.LayoutShortcuts] = (SettingsPart.Layouts, Kind.Text);
        kinds[SettingKeys.Language] = (SettingsPart.Language, Kind.Text);
        kinds[SettingKeys.Appearance] = (SettingsPart.Appearance, Kind.Text);
        // The Settings pane open last is the window's own key, not one of these.
        return kinds;
    }

    /// <summary>The kind of value <paramref name="key"/> holds, when it is kept for one of <paramref name="parts"/>.</summary>
    private Kind? KindOf(string key, IReadOnlyCollection<SettingsPart> parts)
    {
        (SettingsPart Part, Kind Kind)? found =
            Kinds.TryGetValue(key, out var listed) ? listed
            : key.StartsWith(SettingKeys.ShortcutPrefix, StringComparison.Ordinal) ? (SettingsPart.ShortcutKeys, Kind.Text)
            // The app's own that no part carries — a list kept aside — stay on this computer, whatever the panes list.
            : SettingKeys.IsTheApps(key) ? null
            : extraTextKeys.Contains(key) ? (SettingsPart.Outside, Kind.Text)
            : extraBoolKeys.Contains(key) ? (SettingsPart.Outside, Kind.Bool)
            : null;
        return found is { } part && parts.Contains(part.Part) ? part.Kind : null;
    }

    /// <summary>A whole number as one — "6", not "6.0".</summary>
    private static JsonValue Number(double number) =>
        number == Math.Round(number) && Math.Abs(number) < int.MaxValue ? JsonValue.Create((int)number) : JsonValue.Create(number);
}

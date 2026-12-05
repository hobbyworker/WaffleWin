using System.Text.Json.Nodes;

namespace Waffle.Data;

/// <summary>
/// A list written whole that holds something the app can't read — a form a newer version wrote, one changed by hand — is
/// copied as it is under a name of its own (<see cref="SettingKeys.Aside"/>) before the app writes the list again, so the
/// write never takes it. The copy stays on this PC: the settings file doesn't carry it, and only resetting all settings
/// removes it.
/// </summary>
internal static class KeptAside
{
    /// <summary>
    /// Copies what <paramref name="key"/> holds under the first of its aside names that is free — or does nothing when one
    /// of them holds the same already, or the key holds nothing.
    /// </summary>
    public static void KeepAside(this JsonSettingsFile file, string key)
    {
        if (file.Node(key) is not { } value)
        {
            return;
        }
        var number = 1;
        while (file.Node(SettingKeys.Aside(key, number)) is { } kept)
        {
            if (JsonNode.DeepEquals(kept, value))
            {
                return;
            }
            number++;
        }
        file.SetNode(SettingKeys.Aside(key, number), value);
    }
}

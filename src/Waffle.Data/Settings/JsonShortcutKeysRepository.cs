using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// The recorded key combinations in the settings file, each under its slot's key (<c>hotkeys.showGridPanel</c>,
/// <c>hotkeys.layout-&lt;id&gt;</c>) as text — <see cref="HotkeyText"/>.
/// </summary>
public sealed class JsonShortcutKeysRepository(JsonSettingsFile file) : IShortcutKeysRepository
{
    public Hotkey? Keys(ShortcutSlot slot) => HotkeyText.Parse(file.GetString(SettingKeys.Of(slot)));

    public void SetKeys(ShortcutSlot slot, Hotkey? keys)
    {
        if (keys is { } recorded)
        {
            file.SetString(SettingKeys.Of(slot), HotkeyText.Format(recorded));
        }
        else
        {
            file.Remove(SettingKeys.Of(slot));
        }
    }
}

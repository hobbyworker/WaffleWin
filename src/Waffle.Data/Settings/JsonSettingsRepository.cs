using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// The app's settings in the settings file, under the macOS edition's names. Light and dark are kept as
/// <c>"light"</c> and <c>"dark"</c>, the system's as nothing; the language as its code, the system's as nothing.
/// </summary>
public sealed class JsonSettingsRepository : ISettingsRepository
{
    private readonly JsonSettingsFile file;

    public JsonSettingsRepository(JsonSettingsFile file)
    {
        this.file = file;
        // Any key: the places, the layouts and the keys are settings too, and whatever shows them reads them again.
        file.Changed += _ => Changed?.Invoke();
    }

    public event Action? Changed;

    /// <summary>Any write of the file — the places, the layouts and the keys are written to it too.</summary>
    public event Action? WriteFailed
    {
        add => file.WriteFailed += value;
        remove => file.WriteFailed -= value;
    }

    public SettingsFileRead HowRead => file.HowRead;

    public string? MovedAsideAs => file.MovedAsideAs;

    public bool? GetBool(Setting setting) => file.GetBool(SettingKeys.Of(setting));

    public int? GetInt(Setting setting) => file.GetInt(SettingKeys.Of(setting));

    public double? GetDouble(Setting setting) => file.GetDouble(SettingKeys.Of(setting));

    public void SetBool(Setting setting, bool value) => file.SetBool(SettingKeys.Of(setting), value);

    public void SetInt(Setting setting, int value) => file.SetInt(SettingKeys.Of(setting), value);

    public void SetDouble(Setting setting, double value) => file.SetDouble(SettingKeys.Of(setting), value);

    public Appearance? GetAppearance() => file.GetString(SettingKeys.Appearance) switch
    {
        "light" => Appearance.Light,
        "dark" => Appearance.Dark,
        _ => null,
    };

    public void SetAppearance(Appearance appearance)
    {
        switch (appearance)
        {
            case Appearance.Light:
                file.SetString(SettingKeys.Appearance, "light");
                break;
            case Appearance.Dark:
                file.SetString(SettingKeys.Appearance, "dark");
                break;
            default:
                file.Remove(SettingKeys.Appearance);
                break;
        }
    }

    public string? GetLanguage() => file.GetString(SettingKeys.Language);

    public void SetLanguage(string? language)
    {
        if (language is null)
        {
            file.Remove(SettingKeys.Language);
        }
        else
        {
            file.SetString(SettingKeys.Language, language);
        }
    }
}

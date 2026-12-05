namespace Waffle.Data;

/// <summary>
/// The settings file as the windows or the panes from outside the repository see it: their own values, under the keys
/// they list. Only those open — any other key reads as missing here and can't be changed from here — and the app's
/// settings (<see cref="SettingKeys.IsTheApps"/>) stay shut even when listed.
/// </summary>
/// <param name="keys">The keys the windows or the panes keep their values under.</param>
public sealed class OutsideSettings(JsonSettingsFile file, IEnumerable<string> keys)
{
    private readonly HashSet<string> listed = [.. keys];

    public string? GetString(string key) => Opens(key) ? file.GetString(key) : null;

    public bool? GetBool(string key) => Opens(key) ? file.GetBool(key) : null;

    public int? GetInt(string key) => Opens(key) ? file.GetInt(key) : null;

    public void SetString(string key, string value)
    {
        if (Opens(key))
        {
            file.SetString(key, value);
        }
    }

    public void SetBool(string key, bool value)
    {
        if (Opens(key))
        {
            file.SetBool(key, value);
        }
    }

    public void SetInt(string key, int value)
    {
        if (Opens(key))
        {
            file.SetInt(key, value);
        }
    }

    public void Remove(string key)
    {
        if (Opens(key))
        {
            file.Remove(key);
        }
    }

    /// <summary>One they listed, and not one the app keeps itself.</summary>
    private bool Opens(string key) => listed.Contains(key) && !SettingKeys.IsTheApps(key);
}

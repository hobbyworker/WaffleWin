using System.Text.Json;
using System.Text.Json.Nodes;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// The saved layouts as JSON text under one key, in the macOS edition's shape — one object per layout, with its grid
/// and area. A layout in it that can't be read is left out, and a list that can't be read at all is none of them: the
/// list says so, and is kept aside before the next save writes over it (<see cref="KeepAside"/>).
/// </summary>
public sealed class JsonLayoutShortcutRepository(JsonSettingsFile file) : ILayoutShortcutRepository
{
    private readonly JsonSerializerOptions json = JsonText.Compact();

    public KeptList<LayoutShortcut> Load()
    {
        if (file.Node(SettingKeys.LayoutShortcuts) is null)
        {
            return new([], HasUnreadable: false);
        }
        if (GridJson.List(file.GetString(SettingKeys.LayoutShortcuts)) is not { } nodes)
        {
            return new([], HasUnreadable: true);
        }
        LayoutShortcut[] layouts = [.. nodes.Select(GridJson.Layout).OfType<LayoutShortcut>()];
        return new(layouts, HasUnreadable: layouts.Length < nodes.Count);
    }

    public void Save(IReadOnlyList<LayoutShortcut> layouts) =>
        file.SetString(SettingKeys.LayoutShortcuts, new JsonArray([.. layouts.Select(GridJson.Node)]).ToJsonString(json));

    public void KeepAside() => file.KeepAside(SettingKeys.LayoutShortcuts);
}

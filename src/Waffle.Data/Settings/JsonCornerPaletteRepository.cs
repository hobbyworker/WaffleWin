using System.Text.Json;
using System.Text.Json.Nodes;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>
/// What each spot of the corner palette offers: a list kept as JSON text under the spot's key, in the macOS edition's
/// shape, so an export carries it whole. A place in it that can't be read is left out, and a list that can't be read at
/// all is none of them: the list says so, and is kept aside before the next change writes over it
/// (<see cref="KeepAside"/>).
/// </summary>
public sealed class JsonCornerPaletteRepository(JsonSettingsFile file) : ICornerPaletteRepository
{
    private readonly JsonSerializerOptions json = JsonText.Compact();

    public KeptList<CornerPaletteItem>? Items(ScreenSpot spot)
    {
        var key = SettingKeys.Of(spot);
        if (file.Node(key) is null)
        {
            return null;
        }
        if (GridJson.List(file.GetString(key)) is not { } nodes)
        {
            return new([], HasUnreadable: true);
        }
        var places = new List<(Guid? Id, GridSize Grid, GridArea Area)>();
        foreach (var node in nodes)
        {
            if (GridJson.Place(node) is { } place)
            {
                places.Add(place);
            }
        }
        return new(spot.KeptItems(places), HasUnreadable: places.Count < nodes.Count);
    }

    public void Save(IReadOnlyList<CornerPaletteItem> items, ScreenSpot spot) =>
        file.SetString(SettingKeys.Of(spot), new JsonArray([.. items.Select(GridJson.Node)]).ToJsonString(json));

    public void Remove(ScreenSpot spot) => file.Remove(SettingKeys.Of(spot));

    public void KeepAside(ScreenSpot spot) => file.KeepAside(SettingKeys.Of(spot));
}

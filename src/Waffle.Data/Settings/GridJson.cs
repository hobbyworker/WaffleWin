using System.Text.Json;
using System.Text.Json.Nodes;
using Waffle.Domain;

namespace Waffle.Data;

/// <summary>Grids, areas, places and layouts as JSON, in the macOS edition's shape.</summary>
internal static class GridJson
{
    public static JsonObject Node(GridSize grid) => new() { ["columns"] = grid.Columns, ["rows"] = grid.Rows };

    public static JsonObject Node(GridArea area) => new()
    {
        ["column"] = area.Column,
        ["row"] = area.Row,
        ["columnSpan"] = area.ColumnSpan,
        ["rowSpan"] = area.RowSpan,
    };

    public static JsonNode Node(CornerPaletteItem item) => new JsonObject
    {
        ["id"] = item.Id.ToString("D").ToUpperInvariant(),
        ["grid"] = Node(item.Grid),
        ["area"] = Node(item.Area),
    };

    public static JsonNode Node(LayoutShortcut layout) => new JsonObject
    {
        ["id"] = layout.Id.ToString("D").ToUpperInvariant(),
        ["name"] = layout.Name,
        ["grid"] = Node(layout.Grid),
        ["area"] = Node(layout.Area),
        ["isEnabled"] = layout.IsEnabled,
        ["isGlobal"] = layout.IsGlobal,
    };

    /// <summary>The elements of a list kept as JSON text; null when there is no text, or it isn't a list.</summary>
    public static JsonArray? List(string? text)
    {
        if (text is null)
        {
            return null;
        }
        try
        {
            return JsonNode.Parse(text) as JsonArray;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static GridSize? Grid(JsonNode? node) =>
        Int(node, "columns") is { } columns && Int(node, "rows") is { } rows ? new GridSize(columns, rows) : null;

    /// <summary>A member of an object; null for anything else, so a file of the wrong shape reads as nothing.</summary>
    public static JsonNode? Member(JsonNode? node, string key) => node is JsonObject item ? item[key] : null;

    public static GridArea? Area(JsonNode? node) =>
        Int(node, "column") is { } column && Int(node, "row") is { } row
        && Int(node, "columnSpan") is { } columnSpan && Int(node, "rowSpan") is { } rowSpan
            ? new GridArea(column, row, columnSpan, rowSpan)
            : null;

    /// <summary>
    /// A place with a grid and an area, and its id when it has one. What a missing id means is the Domain's
    /// (<see cref="ScreenSpots.KeptItems"/>).
    /// </summary>
    public static (Guid? Id, GridSize Grid, GridArea Area)? Place(JsonNode? node) =>
        Grid(Member(node, "grid")) is { } grid && Area(Member(node, "area")) is { } area
            ? (Id(Member(node, "id")), grid, area)
            : null;

    /// <summary>A layout with an id, a grid and an area. What a missing name or switch means is the Domain's (<see cref="LayoutShortcut.Kept"/>).</summary>
    public static LayoutShortcut? Layout(JsonNode? node)
    {
        if (node is not JsonObject item || Id(item["id"]) is not { } id
            || Grid(item["grid"]) is not { } grid || Area(item["area"]) is not { } area)
        {
            return null;
        }
        return LayoutShortcut.Kept(id, Text(item["name"]), grid, area, Bool(item["isEnabled"]), Bool(item["isGlobal"]));
    }

    public static Guid? Id(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) && Guid.TryParse(text, out var id) ? id : null;

    private static string? Text(JsonNode? node) => node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    private static bool? Bool(JsonNode? node) => node is JsonValue value && value.TryGetValue<bool>(out var on) ? on : null;

    private static int? Int(JsonNode? node, string key) =>
        Member(node, key) is JsonValue value
            ? value.TryGetValue<int>(out var number) ? number
            : value.TryGetValue<double>(out var real) ? (int)Math.Round(real) : null
            : null;
}

using Waffle.Domain;
using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>
/// Settings ▸ Corner: the switch, which spots there are, and the places each offers in the order they open out — read
/// again whenever they changed, and changed one at a time here: added while there is room, changed where they are,
/// deleted, put in a new order. Which spot is picked is the pane's own.
/// </summary>
public sealed class CornerPaletteSettingsViewModel : ViewModel
{
    /// <summary>Two rows of eight, the last cell always the one that adds.</summary>
    public const int MaxPlaces = CornerPaletteSettings.MaxPlaces;

    private readonly CornerPaletteSettings settings;
    private readonly CornerPaletteUseCase palette;
    private readonly Dictionary<PaletteSpot, IReadOnlyList<PalettePlace>> shown = [];
    private bool isEnabled;

    public CornerPaletteSettingsViewModel(CornerPaletteSettings settings, CornerPaletteUseCase palette)
    {
        this.settings = settings;
        this.palette = palette;
        Read();
        settings.Changed += Read;
    }

    /// <summary>Some spot's places changed — by this pane, or anywhere else.</summary>
    public event Action? PlacesChanged;

    public bool IsEnabled
    {
        get => isEnabled;
        set
        {
            if (Set(ref isEnabled, value))
            {
                settings.IsEnabled = value;
            }
        }
    }

    /// <summary>The spots the palette can open at, as Settings ▸ Corner shows them — every one but those Windows keeps for itself.</summary>
    public bool Offers(PaletteSpot spot) => palette.Offers(spot.Spot());

    /// <summary>What <paramref name="spot"/> offers, in the order it opens out.</summary>
    public IReadOnlyList<PalettePlace> Places(PaletteSpot spot) => shown.TryGetValue(spot, out var places) ? places : [];

    /// <summary>Whether holding at <paramref name="spot"/> opens anything — not when it offers nothing, nor when all it offers is what Windows' snapping gives there anyway.</summary>
    public bool Opens(PaletteSpot spot) => CornerPalette.Opens([.. Places(spot).Select(place => place.Item)], spot.Spot());

    /// <summary>Whether <paramref name="spot"/> has room for another place.</summary>
    public bool CanAddPlace(PaletteSpot spot) => Places(spot).Count < MaxPlaces;

    /// <summary>
    /// The editor of a place to add to <paramref name="spot"/>, not kept yet: an id of its own, on the last place's grid —
    /// the quarters with none — its area still to be drawn. Null when the spot has no room.
    /// </summary>
    public PlaceEditor? NewPlace(PaletteSpot spot) => CanAddPlace(spot)
        ? new PlaceEditor(new PalettePlace(settings.NewItem([.. Places(spot).Select(place => place.Item)])), isNew: true)
        : null;

    /// <summary>The editor of <paramref name="spot"/>'s place <paramref name="id"/>; null when it has none such.</summary>
    public PlaceEditor? EditPlace(PaletteSpot spot, Guid id) =>
        Places(spot).FirstOrDefault(place => place.Id == id) is { } place ? new PlaceEditor(place, isNew: false) : null;

    /// <summary><paramref name="place"/> in <paramref name="spot"/>'s list — where it was, or last when it is new and there is room.</summary>
    public void Save(PalettePlace place, PaletteSpot spot)
    {
        var places = Places(spot).ToList();
        var index = places.FindIndex(each => each.Id == place.Id);
        if (index >= 0)
        {
            places[index] = place;
        }
        else if (places.Count < MaxPlaces)
        {
            places.Add(place);
        }
        else
        {
            return;
        }
        Keep(places, spot);
    }

    public void Delete(Guid id, PaletteSpot spot) => Keep([.. Places(spot).Where(place => place.Id != id)], spot);

    /// <summary>
    /// <paramref name="spot"/>'s places in the order of <paramref name="order"/> — the ids as the pane lists them once a
    /// place was dragged. One the order leaves out keeps its turn after the rest: a new order never deletes.
    /// </summary>
    public void Reorder(PaletteSpot spot, IReadOnlyList<Guid> order)
    {
        var places = Places(spot);
        var reordered = new List<PalettePlace>();
        foreach (var id in order)
        {
            if (places.FirstOrDefault(place => place.Id == id) is { } place && !reordered.Contains(place))
            {
                reordered.Add(place);
            }
        }
        reordered.AddRange(places.Where(place => !reordered.Contains(place)));
        if (!reordered.SequenceEqual(places))
        {
            Keep(reordered, spot);
        }
    }

    /// <summary>The spot back to what it offered at first.</summary>
    public void RestoreDefaults(PaletteSpot spot) => settings.RestoreDefaultItems(spot.Spot());

    /// <summary>Kept — and read back from the settings, which announce it.</summary>
    private void Keep(IReadOnlyList<PalettePlace> places, PaletteSpot spot) =>
        settings.SetItems([.. places.Select(place => place.Item)], spot.Spot());

    private void Read()
    {
        Set(ref isEnabled, settings.IsEnabled, nameof(IsEnabled));
        var changed = false;
        foreach (var spot in PaletteSpots.All)
        {
            IReadOnlyList<PalettePlace> places = [.. settings.Items(spot.Spot()).Select(item => new PalettePlace(item))];
            if (!shown.TryGetValue(spot, out var before) || !before.SequenceEqual(places))
            {
                shown[spot] = places;
                changed = true;
            }
        }
        if (changed)
        {
            PlacesChanged?.Invoke();
        }
    }
}

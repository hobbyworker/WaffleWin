namespace Waffle.Domain.UseCases;

/// <summary>
/// Settings ▸ Corner: on or off, and what each spot offers in which order. A spot whose kept list holds something that
/// can't be read offers what can be, and the list is kept aside before a change writes over it.
/// </summary>
/// <param name="newId">Gives each new place its id. The defaults have ids of their own that never change.</param>
public sealed class CornerPaletteSettings(ISettingsRepository store, ICornerPaletteRepository places, Func<Guid> newId)
{
    /// <summary>Two rows of eight in Settings ▸ Corner, the last cell always the one that adds.</summary>
    public const int MaxPlaces = 15;

    /// <summary>Letting go at once still snaps as Windows does, so being on costs nothing.</summary>
    public const bool DefaultIsEnabled = true;

    /// <summary>What a spot kept, holding something that couldn't be read, went aside — the developer log tells of it.</summary>
    public event Action<ScreenSpot>? KeptAside;

    /// <summary>A setting may have changed — whatever shows one reads it again.</summary>
    public event Action? Changed
    {
        add => store.Changed += value;
        remove => store.Changed -= value;
    }

    public bool IsEnabled
    {
        get => store.GetBool(Setting.CornerPaletteEnabled) ?? DefaultIsEnabled;
        set => store.SetBool(Setting.CornerPaletteEnabled, value);
    }

    /// <summary>
    /// What <paramref name="spot"/> offers, in the order it opens out. Nothing kept, or nothing in it that can be read, is
    /// the default list; a list kept empty is none.
    /// </summary>
    public IReadOnlyList<CornerPaletteItem> Items(ScreenSpot spot) =>
        places.Items(spot) is { } kept && !(kept.HasUnreadable && kept.Elements.Count == 0)
            ? [.. kept.Elements.Take(MaxPlaces)]
            : spot.DefaultItems();

    public void SetItems(IReadOnlyList<CornerPaletteItem> items, ScreenSpot spot)
    {
        KeepUnreadableAside(spot);
        places.Save([.. items.Take(MaxPlaces)], spot);
    }

    /// <summary>The spot back to what it offered at first.</summary>
    public void RestoreDefaultItems(ScreenSpot spot)
    {
        KeepUnreadableAside(spot);
        places.Remove(spot);
    }

    /// <summary>A new place to follow <paramref name="items"/>: on the last place's grid — the quarters with none — covering the whole of it. It has a new id.</summary>
    public CornerPaletteItem NewItem(IReadOnlyList<CornerPaletteItem> items)
    {
        var grid = items.Count > 0 ? items[^1].Grid : new GridSize(2, 2);
        return new CornerPaletteItem(newId(), grid, grid.Everything);
    }

    /// <summary>What the spot keeps that can't be read isn't written over: the list goes aside first.</summary>
    private void KeepUnreadableAside(ScreenSpot spot)
    {
        if (places.Items(spot) is { HasUnreadable: true })
        {
            places.KeepAside(spot);
            KeptAside?.Invoke(spot);
        }
    }
}

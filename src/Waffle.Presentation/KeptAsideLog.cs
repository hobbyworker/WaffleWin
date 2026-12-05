using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>A kept list that couldn't be read whole goes aside before it is written over — the developer log tells of it.</summary>
public static class KeptAsideLog
{
    /// <summary>Writes a line to <paramref name="log"/> whenever the layouts or a spot's places went aside.</summary>
    public static void Watch(LayoutShortcuts layouts, CornerPaletteSettings places, DeveloperLogWriter log)
    {
        layouts.KeptAside += () => log(() => [new DeveloperLogLine.KeptAside(new KeptList.Layouts())]);
        places.KeptAside += spot => log(() => [new DeveloperLogLine.KeptAside(new KeptList.CornerPlaces(spot.Shown()))]);
    }
}

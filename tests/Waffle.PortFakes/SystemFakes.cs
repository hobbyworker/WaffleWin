namespace Waffle.PortFakes;

/// <summary>The displays, and a pointer a test moves.</summary>
public sealed class FakeScreens(params DisplayScreen[] screens) : IScreenGateway
{
    public Point Pointer { get; set; } = new(10, 10);

    public IReadOnlyList<DisplayScreen> Screens() => screens;

    public Point PointerLocation() => Pointer;
}

/// <summary>The system's snapping: the spots it keeps to itself, and where its preview is now.</summary>
public sealed class FakeTiling : ISystemTilingGateway
{
    /// <summary>Spots the system leaves to the palette. None, at first — it keeps every one.</summary>
    public HashSet<ScreenSpot> Untiled { get; set; } = [];

    public Rect? PreviewFrame { get; set; }

    public int Watched { get; private set; }

    public bool KeepsToItself(ScreenSpot spot) => !Untiled.Contains(spot);

    public void BeginWatching() => Watched++;

    public Rect? Preview() => PreviewFrame;
}

/// <summary>Another app's window moved with the mouse, when a test says so.</summary>
public sealed class FakeMoves : IWindowMoveWatcher
{
    public event Action? Started;

    public event Action? Ended;

    public void Start() => Started?.Invoke();

    public void End() => Ended?.Invoke();
}

/// <summary>Hotkeys taken from Windows — some combinations Windows or another app has already — and pressed by a test.</summary>
public sealed class FakeHotkeys : IHotkeyGateway
{
    public Dictionary<ShortcutSlot, (Hotkey Keys, Action Pressed)> Watched { get; } = [];

    /// <summary>Combinations Windows or another app has.</summary>
    public HashSet<Hotkey> TakenElsewhere { get; } = [];

    public bool Watch(ShortcutSlot slot, Hotkey keys, Action pressed)
    {
        StopWatching(slot);
        if (TakenElsewhere.Contains(keys))
        {
            return false;
        }
        Watched[slot] = (keys, pressed);
        return true;
    }

    public void StopWatching(ShortcutSlot slot) => Watched.Remove(slot);

    public void StopWatchingAll() => Watched.Clear();

    public bool IsAvailable(Hotkey keys) =>
        !TakenElsewhere.Contains(keys) && !Watched.Values.Any(watched => watched.Keys == keys);

    /// <summary>The keys of <paramref name="slot"/> go down; false when nothing is watching them.</summary>
    public bool Press(ShortcutSlot slot)
    {
        if (!Watched.TryGetValue(slot, out var watched))
        {
            return false;
        }
        watched.Pressed();
        return true;
    }
}

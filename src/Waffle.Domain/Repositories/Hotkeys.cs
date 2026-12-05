namespace Waffle.Domain.Repositories;

/// <summary>The key combinations the user recorded, each in a slot of its own — not among the layouts.</summary>
public interface IShortcutKeysRepository
{
    /// <summary>The combination in <paramref name="slot"/>; null when there is none, or none that can be read.</summary>
    Hotkey? Keys(ShortcutSlot slot);

    /// <summary>Puts <paramref name="keys"/> in <paramref name="slot"/> — none empties it.</summary>
    void SetKeys(ShortcutSlot slot, Hotkey? keys);
}

/// <summary>Key combinations that work anywhere — taken from Windows for as long as they are watched.</summary>
public interface IHotkeyGateway
{
    /// <summary>
    /// Calls <paramref name="pressed"/> whenever <paramref name="keys"/> go down, in any app, until
    /// <see cref="StopWatching"/> — after the key's own message, on the thread that asked. False when Windows or another
    /// app has them.
    /// </summary>
    bool Watch(ShortcutSlot slot, Hotkey keys, Action pressed);

    void StopWatching(ShortcutSlot slot);

    void StopWatchingAll();

    /// <summary>Whether <paramref name="keys"/> are free — not taken by Windows or another app. This app's own count as taken.</summary>
    bool IsAvailable(Hotkey keys);
}

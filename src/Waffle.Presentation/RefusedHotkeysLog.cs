using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>Windows refused a combination — another app holds it — and the developer log tells of it.</summary>
public static class RefusedHotkeysLog
{
    /// <summary>Writes a line to <paramref name="log"/> whenever <paramref name="hotkeys"/> couldn't register one.</summary>
    public static void Watch(GlobalHotkeys hotkeys, DeveloperLogWriter log) =>
        hotkeys.Refused += (keys, layout) => log(() => [DeveloperLogLine.Refused(keys, layout)]);
}

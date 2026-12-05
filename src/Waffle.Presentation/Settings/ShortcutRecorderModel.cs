using Waffle.Domain;
using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>
/// A field that records a key combination: click it and press one. Esc stops without a change, Backspace or Delete
/// clears it, and so does the × beside it. A combination that can't be one is refused with a sound; one that someone
/// else has is refused with the reason (<see cref="Problem"/>). While it records, the app's own hotkeys stand aside, so
/// pressing one records it rather than running it.
/// </summary>
public sealed class ShortcutRecorderModel : ViewModel
{
    /// <summary>After recording stops, a key still held must not start it again (Enter clicks a button on the way down).</summary>
    public static readonly TimeSpan Settle = TimeSpan.FromMilliseconds(400);

    private readonly ShortcutSlot owner;
    private readonly LayoutShortcuts layouts;
    private readonly GlobalHotkeys hotkeys;
    private readonly IFailureFeedback feedback;
    private readonly Func<DateTimeOffset> now;
    private ShortcutKeys? value;
    private bool isRecording;
    private ShortcutProblem? problem;
    private DateTimeOffset stoppedAt = DateTimeOffset.MinValue;

    internal ShortcutRecorderModel(
        ShortcutSlot owner, Hotkey? initial, LayoutShortcuts layouts, GlobalHotkeys hotkeys, IFailureFeedback feedback,
        Func<DateTimeOffset> now)
    {
        this.owner = owner;
        this.layouts = layouts;
        this.hotkeys = hotkeys;
        this.feedback = feedback;
        this.now = now;
        value = initial is { } keys ? new ShortcutKeys(keys) : null;
    }

    /// <summary>A combination was recorded, or cleared — not one Esc let go of.</summary>
    public event Action<ShortcutKeys?>? Recorded;

    /// <summary>The combination, or null for none.</summary>
    public ShortcutKeys? Value => value;

    public bool IsRecording => isRecording;

    /// <summary>Whether the × beside the field is there: a combination to clear, and no recording under way.</summary>
    public bool CanClear => value is not null && !isRecording;

    /// <summary>Why the last combination pressed wasn't taken; null once one is.</summary>
    public ShortcutProblem? Problem => problem;

    /// <summary>The field was clicked: recording starts — unless it is under way, or has only just stopped.</summary>
    public void Click()
    {
        if (!isRecording && now() - stoppedAt > Settle)
        {
            Set(ref isRecording, true, nameof(IsRecording));
            Announce(nameof(CanClear));
            Set(ref problem, null, nameof(Problem));
            hotkeys.Pause(true);
        }
    }

    public void StopRecording()
    {
        if (!isRecording)
        {
            return;
        }
        stoppedAt = now();
        Set(ref isRecording, false, nameof(IsRecording));
        Announce(nameof(CanClear));
        hotkeys.Pause(false);
    }

    /// <summary>The × beside the field.</summary>
    public void Clear()
    {
        StopRecording();
        Record(null);
    }

    /// <summary>A key went down while the field has the keyboard. True when the field took it — every key, while it records.</summary>
    public bool KeyDown(ModifierKeys modifiers, int key)
    {
        if (!isRecording)
        {
            return false;
        }
        if (modifiers == ModifierKeys.None && key == Hotkey.Escape)
        {
            StopRecording();
            return true;
        }
        if (modifiers == ModifierKeys.None && key is Hotkey.Backspace or Hotkey.Delete)
        {
            StopRecording();
            Record(null);
            return true;
        }
        if (!Hotkey.CanEnd(key))
        {
            // A modifier on its way down: the combination isn't finished.
            return true;
        }
        var keys = new ShortcutKeys(modifiers, key).Hotkey;
        if (!keys.IsUsable)
        {
            feedback.SayNo();
            return true;
        }
        if (layouts.ConflictFor(keys, owner) is { } conflict)
        {
            Set(ref problem, ShortcutProblem.Of(conflict), nameof(Problem));
            feedback.SayNo();
            StopRecording();
            return true;
        }
        Set(ref problem, null, nameof(Problem));
        StopRecording();
        Record(new ShortcutKeys(keys));
        return true;
    }

    private void Record(ShortcutKeys? keys)
    {
        value = keys;
        Announce(nameof(Value));
        Announce(nameof(CanClear));
        Recorded?.Invoke(keys);
    }
}

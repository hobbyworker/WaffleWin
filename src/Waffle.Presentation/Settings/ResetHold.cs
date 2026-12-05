namespace Waffle.Presentation;

/// <summary>
/// Reset All Settings is confirmed by holding: only a press that lasts until the count runs out resets anything, so a slip
/// of the mouse can't reach something that can't be undone. The wait is handed in; the window says when the press starts
/// and ends, and shows the count.
/// </summary>
/// <param name="wait">A second passing — the composition root's, or the tests'.</param>
/// <param name="confirmed">What the hold confirms, once it lasted.</param>
public sealed class ResetHold(Func<TimeSpan, CancellationToken, Task> wait, Action confirmed)
{
    /// <summary>How long the press has to last.</summary>
    public int Seconds => 5;

    /// <summary>Seconds left while the press lasts; null while there is none.</summary>
    public int? Remaining { get; private set; }

    /// <summary><see cref="Remaining"/> changed.</summary>
    public event Action? Changed;

    /// <summary>
    /// The press started: counts down a second at a time and confirms when the count runs out. Ends early, confirming
    /// nothing, when <paramref name="pressEnded"/> is cancelled.
    /// </summary>
    public async Task HoldAsync(CancellationToken pressEnded)
    {
        Show(Seconds);
        while (Remaining is { } left)
        {
            try
            {
                await wait(TimeSpan.FromSeconds(1), pressEnded);
            }
            catch (OperationCanceledException)
            {
                Show(null);
                return;
            }
            if (pressEnded.IsCancellationRequested)
            {
                Show(null);
                return;
            }
            if (left > 1)
            {
                Show(left - 1);
                continue;
            }
            Show(null);
            confirmed();
        }
    }

    private void Show(int? remaining)
    {
        Remaining = remaining;
        Changed?.Invoke();
    }
}

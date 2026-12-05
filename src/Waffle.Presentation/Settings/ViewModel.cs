using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Waffle.Presentation;

/// <summary>
/// What a window shows, kept in step with the settings: a property changes when it is set here, and when the setting
/// behind it changed anywhere else — the panel's own controls, another pane — and says so (<see cref="PropertyChanged"/>).
/// </summary>
public abstract class ViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Sets <paramref name="field"/> and says so; false when it was that already.</summary>
    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? property = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        return true;
    }

    /// <summary>Says that <paramref name="property"/> — or, with none, everything — may have changed.</summary>
    protected void Announce(string? property = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}

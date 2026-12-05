using Microsoft.UI.Xaml;

namespace Waffle;

/// <summary>
/// The app as WinUI runs it. The composition root made it and hands it what to do once WinUI has started — this file
/// knows nothing else of the app.
/// </summary>
public partial class App : Application
{
    private readonly Func<Application, object?> start;

    /// <param name="start">What the composition root does with the running app; what it gives back is held for the app's life.</param>
    public App(Func<Application, object?> start)
    {
        this.start = start;
        InitializeComponent();
    }

    /// <summary>What the app runs on, held for as long as it runs; none in a copy that stepped aside for one already running.</summary>
    private object? Root { get; set; }

    protected override void OnLaunched(LaunchActivatedEventArgs args) => Root = start(this);
}

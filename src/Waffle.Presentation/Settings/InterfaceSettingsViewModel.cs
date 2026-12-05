using Waffle.Domain.UseCases;

namespace Waffle.Presentation;

/// <summary>
/// Settings ▸ UI — the language, read at launch, so a change offers to relaunch; and light or dark, which every window
/// follows at once.
/// </summary>
public sealed class InterfaceSettingsViewModel : ViewModel
{
    private readonly InterfaceSettings settings;
    private AppearanceMode appearance;
    private string? language;
    private bool asksToRelaunch;

    public InterfaceSettingsViewModel(InterfaceSettings settings)
    {
        this.settings = settings;
        Read();
        settings.Changed += Read;
    }

    /// <summary>The codes of the languages the app speaks, in the order Settings ▸ UI lists them — after "Follow System".</summary>
    public static IReadOnlyList<string> Languages => InterfaceSettings.Languages;

    /// <summary>Whether a language ("ar", "ko") is written right to left — the windows lay themselves out that way.</summary>
    public static bool ReadsRightToLeft(string language) => InterfaceSettings.ReadsRightToLeft(language);

    public AppearanceMode Appearance
    {
        get => appearance;
        set
        {
            if (Set(ref appearance, value))
            {
                settings.Appearance = value.ToAppearance();
            }
        }
    }

    /// <summary>The language chosen in the app — a code of <see cref="Languages"/> — or null to follow the system. It takes a relaunch.</summary>
    public string? Language
    {
        get => language;
        set
        {
            if (Set(ref language, value))
            {
                settings.Language = value;
                Set(ref asksToRelaunch, true, nameof(AsksToRelaunch));
            }
        }
    }

    /// <summary>The language was changed here: it takes a relaunch, so the pane offers one.</summary>
    public bool AsksToRelaunch => asksToRelaunch;

    /// <summary>Where a relaunch is written. Set by the composition root.</summary>
    public DeveloperLogWriter? DeveloperLog { get; set; }

    /// <summary>A new copy of the app, in the language chosen. False when none could start — the windows say so.</summary>
    public bool Relaunch()
    {
        DeveloperLog?.Invoke(() => [new DeveloperLogLine.Relaunching(RelaunchReason.Language)]);
        if (settings.Relaunch() is not { } failure)
        {
            return true;
        }
        DeveloperLog?.Invoke(() => [GeneralSettingsViewModel.RelaunchFailed(failure)]);
        return false;
    }

    private void Read()
    {
        Set(ref appearance, settings.Appearance.ToMode(), nameof(Appearance));
        Set(ref language, settings.Language, nameof(Language));
    }
}

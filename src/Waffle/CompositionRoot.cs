using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Waffle.Data;
using Waffle.Domain;
using Waffle.Domain.Repositories;
using Waffle.Domain.UseCases;
using Waffle.Presentation;
using Waffle.Views;

namespace Waffle;

/// <summary>
/// The composition root: the one place that knows the gateways, the use cases, the view models and the windows, and puts
/// them together — the only file that names the domain and the data layer. With it, what only the app's start can do:
/// one copy at a time, the language before any window, the app's facts from its own assembly and launch, and putting
/// everything away for a relaunch. The entry point (<see cref="Program"/>) calls it once, and it starts WinUI with the app
/// (<see cref="App"/>). A tray app — no main window: the tray icon opens the grid panel, its menu Settings, and only Quit
/// ends it.
/// </summary>
internal sealed class CompositionRoot
{
    private static readonly Assembly Self = typeof(CompositionRoot).Assembly;

    /// <summary>The app's name — the brand's (Brand.props), which the build puts in the assembly as its product.</summary>
    private static readonly string Name =
        Self.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? Self.GetName().Name ?? "";

    private readonly Application app;
    private readonly LaunchArguments launch;
    private SingleInstance? running;
    // What Shutdown puts away, the last made first.
    private Win32Windows? windows;
    private GridPanelWindow? panelWindow;
    private Win32Hotkeys? hotkeys;
    private CornerPaletteWindow? paletteWindow;
    private Win32WindowMoves? moves;
    private TrayIcon? tray;
    private IExtraFeature? extraFeature;
    private GridPanelModel? panel;
    private SettingsWindowOpener? settings;

    private CompositionRoot(Application app, string[] arguments)
    {
        this.app = app;
        launch = new LaunchArguments(arguments);
    }

    /// <summary>
    /// The app's run, from its entry point. First what a build's own installer asks of the app — it may do that and end
    /// the process; the public build has none — then WinUI, and in it the app, as WinUI's own entry point starts it.
    /// </summary>
    public static void Run(string[] arguments)
    {
        BrandComposition.Enter(arguments, BeforeRemoval);
        WinRT.ComWrappersSupport.InitializeComWrappers();
        Application.Start(started =>
        {
            SynchronizationContext.SetSynchronizationContext(
                new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread()));
            _ = new App(app => Start(app, arguments));
        });
    }

    /// <summary>
    /// Starts the app once WinUI runs. A copy already running is asked to come forward — Settings — and this one ends:
    /// then there is nothing to keep, and the result is null.
    /// </summary>
    private static CompositionRoot? Start(Application app, string[] arguments)
    {
        var root = new CompositionRoot(app, arguments);
        return root.Begin() ? root : null;
    }

    /// <summary>
    /// Before an installer removes the app — a build's own installer calls this, so the build starts at sign-in the
    /// Run key's way. What it does then is <see cref="Removal"/>'s; the hook waits for it.
    /// </summary>
    private static void BeforeRemoval() =>
        Removal.BeforeAsync(StartupRegistration(null) is { } startup ? new LaunchAtLogin(startup) : null).GetAwaiter().GetResult();

    private bool Begin()
    {
        // One copy: a second asks the first to come forward and goes.
        running = new SingleInstance(Name);
        if (!running.Take(replacing: launch.Relaunched))
        {
            _ = SingleInstance.AskRunningToComeForward(TrayIcon.ClassName, TrayIcon.ActivateMessage);
            app.Exit();
            return false;
        }
        // Putting the panel away doesn't end the app; Quit does.
        app.DispatcherShutdownMode = DispatcherShutdownMode.OnExplicitShutdown;
        app.Resources.MergedDictionaries.Add(new Styles());

        var file = JsonSettingsFile.InFolder(DataFolder());
        var firstLaunch = !file.Existed;
        var store = new JsonSettingsRepository(file);
        var system = new ProcessRelaunch(Shutdown, app.Exit);
        var grid = new GridSettings(store);
        var corner = new CornerPaletteSettings(store, new JsonCornerPaletteRepository(file), Guid.NewGuid);
        var interfaceSettings = new InterfaceSettings(store, system);
        var appearance = new InterfaceSettingsViewModel(interfaceSettings);
        // The language is read once, at launch, before any window.
        var words = Strings.Start(
            Launch.Language(AskedLanguage(), appearance.Language, CultureInfo.CurrentUICulture.Name),
            InterfaceSettingsViewModel.ReadsRightToLeft);
        var info = Info(words);

        var extraProvider = BrandComposition.ExtraPanes();
        // A feature from outside the repository, if the build has one — made once, before the models that tell it of each
        // window placed; it sees the settings file under its own keys only, and opens Settings through the opener made below.
        var maker = BrandComposition.ExtraFeature();
        var extraFeature = this.extraFeature = maker?.Make(new ExtraFeatureContext(
            Name, info.Name, info.Version, words.Current, new FileSettings(new OutsideSettings(file, maker.KeptKeys)),
            pane => this.settings?.Open(pane), () => this.settings?.Handle ?? 0, () => this.panel?.Dismiss()));
        var feedback = new SystemBeep();
        // Each window placed is told to the feature, and what it brings for the grid panel waits for the panel to open.
        var placements = new PanelNotice(new ExtraFeaturePlacements(extraFeature));
        var windows = this.windows = new Win32Windows();
        var screens = new Win32Screens();
        var panelWindow = this.panelWindow = new GridPanelWindow(words, appearance, info.Name, extraFeature);
        var hotkeys = this.hotkeys = new Win32Hotkeys();
        var layouts = new LayoutShortcuts(
            new JsonLayoutShortcutRepository(file), new JsonShortcutKeysRepository(file), hotkeys, grid, Guid.NewGuid);
        var globalHotkeys = new GlobalHotkeys(hotkeys, layouts);
        var runner = new LayoutRunner(new ApplyLayoutShortcutUseCase(windows, screens, grid), feedback, placements);

        var panel = new GridPanelModel(
            new PlaceWindowUseCase(windows, screens, grid), grid, layouts, runner, panelWindow, feedback, placements,
            GridPanelWindow.IconSide, () => DateTimeOffset.UtcNow);
        this.panel = panel;
        new HotkeyCoordinator(panel, runner, globalHotkeys).Install();

        var paletteWindow = this.paletteWindow = new CornerPaletteWindow(appearance);
        var moves = this.moves = new Win32WindowMoves();
        var palette = new CornerPaletteUseCase(windows, screens, new Win32Tiling(), moves, corner, grid);
        var clock = Stopwatch.StartNew();
        // Held by the moves it watches, for as long as they are watched.
        var cornerModel = new CornerPaletteModel(palette, paletteWindow, feedback, placements, () => clock.Elapsed);

        // What the panes write, the feature hears of — it may show something that reads it.
        var paneSettings = new FileSettings(
            new OutsideSettings(file, extraProvider?.KeptKeys ?? []), key => extraFeature?.PaneValueChanged(key));
        var general = new GeneralSettingsViewModel(
            StartupRegistration(extraFeature?.Startup) is { } startup ? new LaunchAtLogin(startup) : null,
            new SettingsTransfer(
                new JsonSettingsArchive(file, extraProvider?.ArchivedTextKeys ?? [], maker?.ArchivedBoolKeys ?? []),
                new UserFiles(), system, layouts),
            info.Identifier, () => DateTime.Now, (delay, pressEnded) => Task.Delay(delay, pressEnded));
        var windowSettings = new FileSettings(new OutsideSettings(file, SettingsWindow.KeptKeys));

        // The developer log: beside the settings file, kept while developer mode is on. A saved copy starts with the
        // build — the edition the brand names — and the system. The windows word the lines; whoever has something to say
        // writes.
        var developerLog = new DeveloperLog(
            new DeveloperLogBook(
                new DeveloperLogFile(
                    Path.Combine(DataFolder(), "developer-log.jsonl"), TimeZoneInfo.Local,
                    new DeveloperLogCopyHeading(
                        info.Identifier, info.Version, AppBundle.Metadata(Self, "Edition") ?? "", Environment.OSVersion.Version)),
                store),
            () => DateTimeOffset.UtcNow, TimeZoneInfo.Local, Guid.NewGuid, CultureInfo.GetCultureInfo(words.Current),
            DeveloperLogWords.For(words, info.Name));
        void Write(Func<IReadOnlyList<DeveloperLogLine>> lines) => developerLog.Append(lines);
        developerLog.Started(LaunchKinds.Of(launch.Relaunched, StartedAtLogin(extraFeature?.Startup)), info.Version);
        KeptAsideLog.Watch(layouts, corner, Write);
        RefusedHotkeysLog.Watch(globalHotkeys, Write);
        runner.DeveloperLog = Write;
        panel.DeveloperLog = Write;
        cornerModel.DeveloperLog = Write;
        general.DeveloperLog = Write;
        appearance.DeveloperLog = Write;

        var logWindow = new LogWindowOpener(
            developerLog, words, info.Name, info.Identifier, info.WindowIconPath,
            () => Themes.Element(appearance.Appearance), windowSettings);
        var settings = new SettingsWindowOpener(new SettingsContext
        {
            Words = words,
            Info = info,
            General = general,
            Interface = appearance,
            Grid = new GridSettingsViewModel(grid),
            Corner = new CornerPaletteSettingsViewModel(corner, palette),
            Layouts = new LayoutShortcutsViewModel(layouts, globalHotkeys, feedback, () => DateTimeOffset.UtcNow),
            ExtraFeature = extraFeature,
            ExtraPanes = extraProvider?.Panes(new ExtraPaneContext(
                Name, info.Name, info.Version, info.SharedHomePage, words.Current, paneSettings, () => this.settings?.Handle ?? 0)) ?? [],
            WindowSettings = windowSettings,
            DeveloperLog = developerLog,
            LogWindow = logWindow,
        });
        this.settings = settings;
        panel.SettingsRequested += pane => settings.Open(pane);

        tray = new TrayIcon(
            new TrayMenu(words, info.Name, new TrayMenuModel(), extraFeature, panel.Open, settings.Open, Quit),
            AppBundle.Asset("AppIcon.ico"), panel.Toggle, () => settings.Open());

#if DEBUG
        if (Environment.GetEnvironmentVariable("WAFFLE_SCREENSHOT") is { } path)
        {
            var request = ScreenshotRequest.Asked(
                path, Environment.GetEnvironmentVariable("WAFFLE_SCREENSHOT_WINDOW"),
                Environment.GetEnvironmentVariable("WAFFLE_SCREENSHOT_DELAY"));
            _ = ScreenshotRun.RunAsync(
                request, new ScreenshotWindows(panel, panelWindow, settings, logWindow), delay => Task.Delay(delay),
                Screenshots.SaveAsync, Screenshots.KeepDisplayOn, Quit);
            return true;
        }
#endif
        if (Launch.OpensSettings(firstLaunch, StartedAtLogin(extraFeature?.Startup)))
        {
            settings.Open();
        }
        return true;
    }

    /// <summary>
    /// Everything off — a feature from outside the repository, the tray icon, the hotkeys, the hooks — and the lock let
    /// go, so a new copy can start at once.
    /// </summary>
    private void Shutdown()
    {
        extraFeature?.Dispose();
        extraFeature = null;
        panel?.Dismiss();
        settings?.Close();
        tray?.Dispose();
        tray = null;
        moves?.Dispose();
        moves = null;
        paletteWindow?.Dispose();
        paletteWindow = null;
        hotkeys?.Dispose();
        hotkeys = null;
        panelWindow?.Dispose();
        panelWindow = null;
        windows?.Dispose();
        windows = null;
        running?.Dispose();
        running = null;
    }

    private void Quit()
    {
        Shutdown();
        app.Exit();
    }

    /// <summary>
    /// Where the settings file goes: the data layer's place for the app. Debug builds take <c>WAFFLE_DATA_DIR</c> instead,
    /// so a try never touches the user's own.
    /// </summary>
    private static string DataFolder()
    {
#if DEBUG
        if (Environment.GetEnvironmentVariable("WAFFLE_DATA_DIR") is { Length: > 0 } custom)
        {
            return custom;
        }
#endif
        return JsonSettingsFile.FolderFor(Name);
    }

    /// <summary>
    /// The app's name, version, copyright, links and icon — the brand's, from the assembly and next to the exe, read
    /// here; what the windows show of them is <see cref="AppInfo.Read"/>'s.
    /// </summary>
    private static AppInfo Info(Strings words) => AppInfo.Read(
        Name, AppBundle.Metadata(Self, $"Name.{words.Current}"),
        Self.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion,
        Self.GetName().Version?.ToString(3), Self.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright,
        AppBundle.Metadata(Self, "Website"), words.Current, AppBundle.Asset("AppIcon.png"), AppBundle.Asset("AppIcon.ico"),
        AppBundle.Licenses((name, url, text) => new LicenseNotice(name, url, text)));

    /// <summary>
    /// The language a Debug build was started in (<c>WAFFLE_LANGUAGE</c>) — for trying one without changing Settings. A
    /// Release build follows Settings ▸ UI only.
    /// </summary>
    private static string? AskedLanguage() =>
#if DEBUG
        Environment.GetEnvironmentVariable("WAFFLE_LANGUAGE");
#else
        null;
#endif

    /// <summary>Whether Windows started the app at sign-in — then it goes straight to the tray.</summary>
    /// <param name="startup">The build's own way of starting at sign-in, when it has one.</param>
    private bool StartedAtLogin(IExtraStartup? startup) =>
        startup?.StartedAtSignIn ?? launch.AtSignIn;

    /// <summary>Starting at sign-in: the build's own way when it has one, the user's Run key otherwise.</summary>
    private static IStartupRegistration? StartupRegistration(IExtraStartup? startup) =>
        startup is not null
            ? new ExtraStartupRegistration(startup)
            : RunKeyStartup.ForThisProgram(RunKeyStartup.UserRunKey, RunKeyStartup.UserApprovedKey, Name);

    /// <summary>
    /// A build's own way of starting at sign-in, as the domain's port asks for it — the windows' contract and the domain
    /// meet only here. The calls passed on.
    /// </summary>
    private sealed class ExtraStartupRegistration(IExtraStartup startup) : IStartupRegistration
    {
        public bool IsEnabled => startup.IsEnabled;

        public Task<bool> SetEnabledAsync(bool on) => startup.SetEnabledAsync(on);
    }

    /// <summary>
    /// The settings file, as the windows and the panes and the feature from outside the repository keep their own values
    /// in it — under the keys each lists; the app's settings aren't theirs (<see cref="OutsideSettings"/>). The two meet
    /// only here: the windows don't know the data layer, nor it them, so neither can hold this.
    /// </summary>
    /// <param name="written">Told the key after each write; none — nobody to tell.</param>
    private sealed class FileSettings(OutsideSettings file, Action<string>? written = null) : IExtraPaneSettings, IWindowSettings
    {
        public string? GetString(string key) => file.GetString(key);

        public void SetString(string key, string value)
        {
            file.SetString(key, value);
            written?.Invoke(key);
        }

        public bool? GetBool(string key) => file.GetBool(key);

        public void SetBool(string key, bool value)
        {
            file.SetBool(key, value);
            written?.Invoke(key);
        }

        public int? GetInt(string key) => file.GetInt(key);

        public void SetInt(string key, int value)
        {
            file.SetInt(key, value);
            written?.Invoke(key);
        }

        public void Remove(string key)
        {
            file.Remove(key);
            written?.Invoke(key);
        }
    }
}

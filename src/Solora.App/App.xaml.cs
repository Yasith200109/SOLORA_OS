using Microsoft.UI.Xaml;
using Solora.App.Services;
using Solora.Core.Models;
using Solora.Core.Storage;

namespace Solora.App;

public partial class App : Application
{
    private Window? _window;

    private readonly JsonPreferencesStore _preferencesStore = new(
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SOLORA",
            "settings.json"));

    public static AppPreferences CurrentPreferences { get; private set; } =
        AppPreferences.Default;

    public App()
    {
        AppLogger.Initialize();

        AppDomain.CurrentDomain.UnhandledException += (_, eventArgs) =>
        {
            var message = eventArgs.IsTerminating
                ? "A fatal unhandled exception is terminating SOLORA."
                : "An unhandled application-domain exception occurred.";

            AppLogger.Error(message, eventArgs.ExceptionObject as Exception);
        };

        TaskScheduler.UnobservedTaskException += (_, eventArgs) =>
            AppLogger.Warning("An unobserved task exception occurred.", eventArgs.Exception);

        UnhandledException += (_, eventArgs) =>
            AppLogger.Error("An unhandled WinUI exception occurred.", eventArgs.Exception);

        InitializeComponent();
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        try
        {
            CurrentPreferences = await _preferencesStore.LoadAsync();
            AppLogger.Info("Local preferences loaded.");
        }
        catch (Exception exception)
        {
            CurrentPreferences = AppPreferences.Default;
            AppLogger.Error("Could not load local preferences. Defaults will be used.", exception);
        }

        _window = new MainWindow();
        _window.Activate();
        AppLogger.Info("Main window activated.");
    }
}

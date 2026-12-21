using System.Globalization;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Solora.App.Services;

namespace Solora.App;

public sealed partial class MainWindow : Window
{
    private DispatcherQueueTimer? _clockTimer;

    public MainWindow()
    {
        InitializeComponent();

        ExtendsContentIntoTitleBar = false;
        Title = "SOLORA";

        UpdateClock();

        var dispatcherQueue = DispatcherQueue.GetForCurrentThread();
        _clockTimer = dispatcherQueue?.CreateTimer();

        if (_clockTimer is not null)
        {
            _clockTimer.Interval = TimeSpan.FromSeconds(15);
            _clockTimer.Tick += (_, _) => UpdateClock();
            _clockTimer.Start();
        }

        Closed += (_, _) =>
        {
            _clockTimer?.Stop();
            AppLogger.Info("Main window closed.");
        };
    }

    private void UpdateClock()
    {
        ClockText.Text = DateTime.Now.ToString(
            "ddd, dd MMM  •  h:mm tt",
            CultureInfo.CurrentCulture);
    }
}

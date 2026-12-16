using Microsoft.UI.Xaml;

namespace Solora.App;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = false;
        Title = "SOLORA";
    }
}

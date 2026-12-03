using Microsoft.UI.Xaml;
using DayList.Core;

namespace DayList;

public partial class App : Application
{
    public static Window Window { get; private set; } = null!;

    public App()
    {
        InitializeComponent();
        // The palettes tune the light workspace independently of the OS theme.
        RequestedTheme = ApplicationTheme.Light;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MorandiPalette.Apply(SettingsStore.Load().Appearance);
        Window = new MainWindow();
        Window.Activate();
    }
}

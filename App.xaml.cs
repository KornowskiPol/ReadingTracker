using Microsoft.Extensions.DependencyInjection;
using ReadingTracker.Services;
namespace ReadingTracker
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            SettingsService.ApplyTheme();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
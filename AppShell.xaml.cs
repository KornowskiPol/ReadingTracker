using ReadingTracker.Services;
using ReadingTracker.ViewModels;
using ReadingTracker.Views;

namespace ReadingTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {

            InitializeComponent();
            //registers routes for nav
            Routing.RegisterRoute(nameof(SearchPage), typeof(SearchPage));
            Routing.RegisterRoute(nameof(WantToRead), typeof(WantToRead));
            Routing.RegisterRoute(nameof(Challenge), typeof(Challenge));
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(BookDetailsPage), typeof(BookDetailsPage));
            Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
            Routing.RegisterRoute(nameof(SearchDetailsPage), typeof(SearchDetailsPage));
        }
    }
    
}

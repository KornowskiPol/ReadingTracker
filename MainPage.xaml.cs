using ReadingTracker.Models;
using ReadingTracker.Services;
using ReadingTracker.ViewModels;
using ReadingTracker.Views;


namespace ReadingTracker
{
    public partial class MainPage : ContentPage
    {
        private MainPageViewModel viewModel = new();
        public MainPage()
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
        //main 4 nav buttons logic
        private async void SettingsClicked(object sender, EventArgs e)
        {
            if (Shell.Current.CurrentPage is not SettingsPage)
            {
                await Shell.Current.GoToAsync("SettingsPage");
            }
        }
        private async void WantToReadClicked(object sender, EventArgs e)
        {
            if (Shell.Current.CurrentPage is not WantToRead)
            {
                await Shell.Current.GoToAsync("WantToRead");
            }
        }
        private async void SearchClicked(object sender, EventArgs e)
        {
            if (Shell.Current.CurrentPage is not SearchPage)
            {
                await Shell.Current.GoToAsync("SearchPage");
            }
        }
        private async void ChallengeClicked(object sender, EventArgs e)
        {
            if (Shell.Current.CurrentPage is not Challenge)
            {
                await Shell.Current.GoToAsync("Challenge");
            }
        }
        //other nav buttons logic
        private async void LibraryClicked(object sender, EventArgs e)
        {
            if (Shell.Current.CurrentPage is not MainPage)
            {
                await Shell.Current.GoToAsync("//MainPage");
            }
        }
        private async void BookSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Book selectedBook)
            {
                var parameters = new ShellNavigationQueryParameters
        {
            { "SelectedBook", selectedBook }
        };

                ((CollectionView)sender).SelectedItem = null;

                await Shell.Current.GoToAsync("BookDetailsPage", parameters);
            }
        }
        //prevents saved library from being loaded again 
        private bool _isLoaded = false;
        //loads saved library first time and refreshes sorting preferences and filters whene page appears
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!_isLoaded)
            {
                _isLoaded = true;

                bool loaded = await LibraryService.LoadAsync();

                if (!loaded)
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Unable to load your saved library.",
                        "OK");
                }
            }
            //apply userssorting method and refresh library
            SortPicker.SelectedItem = SettingsService.DefaultSort;
            ApplyFilters();
        }
        //when user changes filter applies new filter and refreshes library
        private void FilterChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
        //filters and sorts library based on the users search input and selected preference
        private void ApplyFilters()
        {
            if (LibrarySearchBar == null ||
                StatusPicker == null ||
                SortPicker == null)
            {
                return;
            }

            string search = LibrarySearchBar.Text ?? "";

            string status = StatusPicker.SelectedItem?.ToString() ?? "All";

            string sort = SortPicker.SelectedItem?.ToString() ?? "Default";

            viewModel.FilterBooks(search, status, sort);
        }
        //adjust number of columns in grid to fit screen size
        private void PageSizeChanged(object sender, EventArgs e)
        {
            if (LibraryLayout == null)
                return;

            if (Width >= 1200)
            {
                LibraryLayout.Span = 3;
            }
            else if (Width >= 800)
            {
                LibraryLayout.Span = 2;
            }
            else
            {
                LibraryLayout.Span = 1;
            }
        }

    }
}

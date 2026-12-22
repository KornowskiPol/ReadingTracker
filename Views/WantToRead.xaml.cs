using ReadingTracker.ViewModels;
using ReadingTracker.Models;
namespace ReadingTracker.Views;

public partial class WantToRead : ContentPage
{
    private WantToReadViewModel viewModel = new();
    public WantToRead()
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        viewModel.LoadBooks();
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

            await Shell.Current.GoToAsync(
                "BookDetailsPage", parameters);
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
    private async void LibraryClicked(object sender, EventArgs e)
    {
        if (Shell.Current.CurrentPage is not MainPage)
        {
            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}
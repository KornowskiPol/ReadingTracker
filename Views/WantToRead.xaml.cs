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
    //loads books when opened
    protected override void OnAppearing()
    {
        base.OnAppearing();

        viewModel.LoadBooks();
    }
    //navigates to book details page and passes the selected book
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
    //main 4 nav buttons logic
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
    //adjust number of columns in grid to fit screen size
    private void PageSizeChanged(object sender, EventArgs e)
    {
        if (WantToReadLayout == null)
            return;

        if (Width >= 1200)
        {
            WantToReadLayout.Span = 3;
        }
        else if (Width >= 800)
        {
            WantToReadLayout.Span = 2;
        }
        else
        {
            WantToReadLayout.Span = 1;
        }
    }

}
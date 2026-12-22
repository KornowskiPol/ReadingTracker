namespace ReadingTracker.Views;
using ReadingTracker.Services;
using ReadingTracker.ViewModels;
using ReadingTracker.Models;
using System.Linq;

public partial class SearchPage : ContentPage
{
    private SearchPageViewModel viewModel = new();
    public SearchPage()
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
    //validates search input, retrieves books and manages the loading indicator and handles errors and empty results
    private async void SearchingClicked(object sender, EventArgs e)
    {
        string search = BookSearchBar.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(search))
        {
            await DisplayAlertAsync(
                "Search", "Enter a book title.", "OK");

            return;
        }

        SearchButton.IsEnabled = false;
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;

        try
        {
            await viewModel.SearchAsync(search);

            if (viewModel.SearchResults.Count == 0)
            {
                await DisplayAlertAsync(
                    "Search", "No books found.", "OK");
            }
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Error", "Unable to retrieve books.", "OK");
        }
        finally
        {
            SearchButton.IsEnabled = true;
            LoadingIndicator.IsVisible = false;
            LoadingIndicator.IsRunning = false;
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
    //navigates to search details page and passes selected book from search results
    private async void BookSelected(
     object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault()
            is OpenLibraryBook selectedBook)
        {
            var parameters = new ShellNavigationQueryParameters
        {
            { "SelectedBook", selectedBook }
        };

            ((CollectionView)sender).SelectedItem = null;

            await Shell.Current.GoToAsync(
                "SearchDetailsPage", parameters);
        }
    }
    //adjusts the number of columns in the search results based on the page width
    private void PageSizeChanged(object sender, EventArgs e)
    {
        if (SearchLayout == null)
            return;

        if (Width >= 1200)
        {
            SearchLayout.Span = 3;
        }
        else if (Width >= 800)
        {
            SearchLayout.Span = 2;
        }
        else
        {
            SearchLayout.Span = 1;
        }
    }
}
using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker.Views;

public partial class SearchDetailsPage : ContentPage, IQueryAttributable
{
    public SearchDetailsPage()
    {
        InitializeComponent();
    }
    //retrieves book from navigation parameters and sets it as the pages binding context
    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        BindingContext = query["SelectedBook"];
    }
    //adds selected book to library, prevents duplicates and removes book if saving fails
    private async void AddClicked(object sender, EventArgs e)
    {
        if (BindingContext is not OpenLibraryBook selectedBook)
        {
            return;
        }

        bool exists = LibraryService.Books.Any(
            b => b.Key == selectedBook.Key);

        if (exists)
        {
            await DisplayAlertAsync(
                "Duplicate",
                "This book is already in your library.",
                "OK");

            return;
        }

        Book book = new Book
        {
            Key = selectedBook.Key,
            Title = selectedBook.Title,
            Author = selectedBook.Author,
            Year = selectedBook.Year ?? 0,
            CoverImage = selectedBook.CoverImage,
            Status = "Want to Read"
        };

        LibraryService.Books.Add(book);

        bool saved = await LibraryService.SaveAsync();

        if (!saved)
        {
            LibraryService.Books.Remove(book);

            await DisplayAlertAsync(
                "Error",
                "Unable to save book.",
                "OK");

            return;
        }

        await DisplayAlertAsync(
            "Success",
            "Book added to your library.",
            "OK");

        await Shell.Current.GoToAsync("..");
    }
}
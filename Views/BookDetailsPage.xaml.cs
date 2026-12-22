using ReadingTracker.Models;
using ReadingTracker.Services;
namespace ReadingTracker.Views;

public partial class BookDetailsPage : ContentPage, IQueryAttributable
{
    public BookDetailsPage()
    {
        InitializeComponent();
    }
    //retrieves book from navigation parameters and binds it to the page
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        Book book = (Book)query["SelectedBook"];

        BindingContext = book;
    }
    //validates reading progress, updates book completion date and saves changes to library
    private async void SaveClicked(object sender, EventArgs e)
    {
        if (BindingContext is Book book)
        {
            if (!int.TryParse(CurrentPageEntry.Text, out int currentPage)
      || !int.TryParse(TotalPagesEntry.Text, out int totalPages)
      || currentPage < 0
      || totalPages < 0
      || currentPage > totalPages)
            {
                await DisplayAlertAsync(
                    "Invalid Progress",
                    "Enter valid page numbers.",
                    "OK");

                return;
            }

            book.CurrentPage = currentPage;
            book.TotalPages = totalPages;
            if (book.Status == "Completed" && book.TotalPages > 0)
            {
                book.CurrentPage = book.TotalPages;
            }
            if (book.Status == "Completed")
            {
                book.CompletionDate ??= DateTime.Now;
            }
            else
            {
                book.CompletionDate = null;
            }
            bool saved = await LibraryService.SaveAsync();

            if (!saved)
            {
                await DisplayAlertAsync(
                    "Error",
                    "Unable to save your library.",
                    "OK");

                return;
            }
            await Shell.Current.GoToAsync("..");
        }
    }
    //handles the delete button click event, confirms deletion and removes book from library
    private async void DeleteClicked(object sender, EventArgs e)
    {
        if (BindingContext is not Book book)
        {
            return;
        }

        bool confirm = await DisplayAlertAsync(
            "Delete Book",
            $"Are you sure you want to delete {book.Title}?",
            "Delete",
            "Cancel");

        if (!confirm)
        {
            return;
        }

        int index = LibraryService.Books.IndexOf(book);

        if (index == -1)
        {
            return;
        }

        LibraryService.Books.Remove(book);

        bool saved = await LibraryService.SaveAsync();

        if (!saved)
        {
            LibraryService.Books.Insert(index, book);

            await DisplayAlertAsync(
                "Error",
                "Unable to delete book.",
                "OK");

            return;
        }

        await Shell.Current.GoToAsync("..");
    }
    //handles the change cover button click event, allows user to select a new cover image
    private async void ChangeCoverClicked(object sender, EventArgs e)
    {
        if (BindingContext is not Book book)
        {
            return;
        }

        try
        {
            var result = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    PickerTitle = "Select a book cover",
                    FileTypes = FilePickerFileType.Images
                });

            if (result == null)
            {
                return;
            }

            string extension = Path.GetExtension(result.FileName);

            string destination = Path.Combine(
                FileSystem.AppDataDirectory,
                $"cover_{Guid.NewGuid()}{extension}");

            using (var source = await result.OpenReadAsync())
            using (var target = File.Create(destination))
            {
                await source.CopyToAsync(target);
            }

            if (string.IsNullOrEmpty(book.OriginalCoverImage))
            {
                book.OriginalCoverImage = book.CoverImage;
            }

            book.CoverImage = destination;
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Error",
                "Unable to change book cover.",
                "OK");
        }
    }
    //handles the restore cover button click event, reverts to the original cover image
    private async void RestoreCoverClicked(object sender, EventArgs e)
    {
        if (BindingContext is not Book book)
        {
            return;
        }

        if (string.IsNullOrEmpty(book.OriginalCoverImage))
        {
            await DisplayAlertAsync(
                "Book Cover",
                "You haven't changed this book's cover.",
                "OK");
            
            return;
        }

        book.CoverImage = book.OriginalCoverImage;
        book.OriginalCoverImage = "";
    }
}
using ReadingTracker.Models;
using ReadingTracker.Services;
using System.Collections.ObjectModel;
using System.Linq;

namespace ReadingTracker.ViewModels
{
    public class MainPageViewModel
    {
        //stores the collection of books and automatically notifies the UI when books are added or removed.
        public ObservableCollection<Book> Books { get; } = new();
        //filters the books based on search, status, and sort criteria, and updates the Books collection accordingly.
        public void FilterBooks(string search, string status, string sort)
        {
            IEnumerable<Book> results = LibraryService.Books;
            
            if (!string.IsNullOrWhiteSpace(search))
            {
                results = results.Where(b =>
                    b.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || b.Author.Contains(search, StringComparison.OrdinalIgnoreCase));
            }
            
            if (status != "All")
            {
                results = results.Where(b => b.Status == status);
            }

            switch (sort)
            {
                case "Title":
                    results = results.OrderBy(b => b.Title);
                    break;

                case "Rating":
                    results = results.OrderByDescending(b => b.Rating);
                    break;

                case "Year":
                    results = results.OrderByDescending(b => b.Year);
                    break;
            }

            Books.Clear();

            foreach (Book book in results)
            {
                Books.Add(book);
            }
        }
    }
}
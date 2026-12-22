using ReadingTracker.Models;
using ReadingTracker.Services;
using System.Collections.ObjectModel;

namespace ReadingTracker.ViewModels
{
    public class SearchPageViewModel
    {
        public ObservableCollection<OpenLibraryBook> SearchResults
        {
            get;
        } = new();

        public async Task SearchAsync(string search)
        {
            var books = await OpenLibraryService.SearchAsync(search);

            SearchResults.Clear();

            foreach (var book in books)
            {
                SearchResults.Add(book);
            }
        }
    }
}
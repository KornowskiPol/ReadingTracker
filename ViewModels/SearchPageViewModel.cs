using ReadingTracker.Models;
using ReadingTracker.Services;
using System.Collections.ObjectModel;

namespace ReadingTracker.ViewModels
{
    public class SearchPageViewModel
    {
        //stores the collection of search results and automatically notifies the UI when results are added or removed
        public ObservableCollection<OpenLibraryBook> SearchResults {get;} = new();
        //performs a search using the OpenLibraryService and updates the SearchResults collection with the results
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
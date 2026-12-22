using System;
using System.Collections.Generic;
using System.Text;
using ReadingTracker.Models;
using ReadingTracker.Services;
using System.Collections.ObjectModel;
using System.Linq;
using ReadingTracker.ViewModels;

namespace ReadingTracker.ViewModels
{
    public class WantToReadViewModel
    {
        public ObservableCollection<Book> Books { get; } = new();
        //filters the books in the library to only include those with a status of "Want to Read" and updates the Books collection accordingly
        public void LoadBooks()
        {
            Books.Clear();

            foreach (Book book in LibraryService.Books)
            {
                if (book.Status == "Want to Read")
                {
                    Books.Add(book);
                }
            }
        }

    }

}
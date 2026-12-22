using ReadingTracker.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace ReadingTracker.Services
{
    public static class LibraryService
    {
        public static ObservableCollection<Book> Books { get; } = new();
        private static readonly string FilePath = Path.Combine(FileSystem.AppDataDirectory, "books.json");
        static LibraryService()
        {
            Books.Add(new Book
            {
                Title = "The Hobbit",
                Author = "J.R.R. Tolkien",
                Year = 1937,
                Rating = 5,
                CoverImage = "dotnet_bot.png"
            });

            Books.Add(new Book
            {
                Title = "1984",
                Author = "George Orwell",
                Year = 1949,
                Rating = 4,
                CoverImage = "dotnet_bot.png"
            });
        }
        public static async Task<bool> SaveAsync()
        {
            try
            {
                string json = JsonSerializer.Serialize(Books);

                await File.WriteAllTextAsync(FilePath, json);

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);

                return false;
            }
        }
        public static async Task<bool> LoadAsync()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    return true;
                }

                string json = await File.ReadAllTextAsync(FilePath);

                var savedBooks = JsonSerializer.Deserialize<List<Book>>(json);

                if (savedBooks == null)
                {
                    return false;
                }

                Books.Clear();

                foreach (Book book in savedBooks)
                {
                    Books.Add(book);
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);

                return false;
            }
        }

    }
}
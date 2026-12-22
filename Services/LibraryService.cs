using ReadingTracker.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace ReadingTracker.Services
{
    public static class LibraryService
    {
        
        public static ObservableCollection<Book> Books { get; } = new();
        //defines the path for the file used to store the library data in JSON
        private static readonly string FilePath = Path.Combine(FileSystem.AppDataDirectory, "books.json");
        //saves the current state of the library to JSON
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
        //loads the library data from JSON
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
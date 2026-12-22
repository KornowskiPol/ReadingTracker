using ReadingTracker.Models;
using System.Text.Json;

namespace ReadingTracker.Services
{
    public static class OpenLibraryService
    {
        private static readonly HttpClient client = new();
        private static readonly Dictionary<string, List<OpenLibraryBook>> cache = new();
        static OpenLibraryService()
        {
            client.DefaultRequestHeaders.UserAgent
                .ParseAdd("ReadingTracker/1.0");

            client.Timeout = TimeSpan.FromSeconds(15);
        }

        public static async Task<List<OpenLibraryBook>> SearchAsync(string search)
        {
            await LoadCacheAsync();
            search = search.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(search))
            {
                return new List<OpenLibraryBook>();
            }

            if (cache.ContainsKey(search))
            {
                System.Diagnostics.Debug.WriteLine("Using cache");

                return cache[search];
            }

            string url = "https://openlibrary.org/search.json?q="
    + Uri.EscapeDataString(search)
    + "&fields=key,title,author_name,first_publish_year,cover_i,edition_count"
    + "&limit=20";

            string json = await client.GetStringAsync(url);

            var response = JsonSerializer
                .Deserialize<OpenLibraryResponse>(json);

            var books = response?.Books ?? new List<OpenLibraryBook>();

            cache[search] = books;
            await SaveCacheAsync();

            System.Diagnostics.Debug.WriteLine("Using API");

            return books;
        }
        private static readonly string CachePath =
    Path.Combine(FileSystem.AppDataDirectory, "searchcache.json");

        private static bool cacheLoaded = false;
        private static async Task SaveCacheAsync()
        {
            try
            {
                string json = JsonSerializer.Serialize(cache);

                await File.WriteAllTextAsync(CachePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }
        private static async Task LoadCacheAsync()
        {
            if (cacheLoaded)
            {
                return;
            }

            cacheLoaded = true;

            try
            {
                if (!File.Exists(CachePath))
                {
                    return;
                }

                string json = await File.ReadAllTextAsync(CachePath);

                var savedCache = JsonSerializer.Deserialize
                    <Dictionary<string, List<OpenLibraryBook>>>(json);

                if (savedCache != null)
                {
                    foreach (var item in savedCache)
                    {
                        cache[item.Key] = item.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }
    }
}
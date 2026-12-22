using System.Text.Json.Serialization;

namespace ReadingTracker.Models
{
    public class OpenLibraryBook
    {
        [JsonPropertyName("edition_count")]
        public int? EditionCount { get; set; }
        [JsonPropertyName("key")]
        public string Key { get; set; } = "";

        [JsonPropertyName("title")]
        public string Title { get; set; } = "";

        [JsonPropertyName("author_name")]
        public List<string>? Authors { get; set; }

        [JsonPropertyName("first_publish_year")]
        public int? Year { get; set; }

        [JsonPropertyName("cover_i")]
        public int? CoverId { get; set; }

        public string Author
        {
            get
            {
                return Authors?.Count > 0
                    ? string.Join(", ", Authors)
                    : "Unknown Author";
            }
        }

        public string CoverImage
        {
            get
            {
                return CoverId > 0
                    ? $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg"
                    : "dotnet_bot.png";
            }
        }
    }
}
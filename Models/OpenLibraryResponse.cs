using System.Text.Json.Serialization;

namespace ReadingTracker.Models
{
    public class OpenLibraryResponse
    {
        [JsonPropertyName("docs")]
        public List<OpenLibraryBook> Books { get; set; } = new();
    }
}
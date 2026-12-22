using ReadingTracker.Services;
using System.Linq;

namespace ReadingTracker.ViewModels
{
    public class ChallengeViewModel
    {
        public int Goal { get; set; } = SettingsService.ReadingGoal;

        public int CompletedBooks { get; set; }

        public int TotalBooks { get; set; }

        public int CurrentlyReading { get; set; }

        public double AverageRating { get; set; }

        public double Progress { get; set; }
        //calculates reading statistics, average book rating and progress towards the annual reading goal
        public void CalculateStatistics()
        {
            TotalBooks = LibraryService.Books.Count;

            CompletedBooks = LibraryService.Books.Count(b =>
                b.Status == "Completed" &&
                b.CompletionDate?.Year == DateTime.Now.Year);

            CurrentlyReading = LibraryService.Books.Count(b =>
                b.Status == "Currently Reading");

            AverageRating = LibraryService.Books
                .Where(b => b.Rating > 0)
                .Select(b => b.Rating)
                .DefaultIfEmpty(0)
                .Average();

            Progress = Math.Clamp(
                (double)CompletedBooks / Goal, 0, 1);
        }
    }
}
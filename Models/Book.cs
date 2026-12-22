using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ReadingTracker.Models
{
    public class Book : INotifyPropertyChanged
    {
        private int _rating;
        private DateTime? _completionDate;
        public int Rating
        {
            get { return _rating; }

            set
            {
                _rating = value;
                OnPropertyChanged();
            }
        }
        public DateTime? CompletionDate
        {
            get { return _completionDate; }

            set
            {
                _completionDate = value;
                OnPropertyChanged();
            }
        }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int Year { get; set; }
        private string _coverImage = "";

        public string CoverImage
        {
            get { return _coverImage; }

            set
            {
                _coverImage = value;
                OnPropertyChanged();
            }
        }
        public string OriginalCoverImage { get; set; } = "";
        private string _status = "Want to Read";

        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ShowProgress));
            }
        }
        private int _currentPage;

        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ReadingProgress));
                OnPropertyChanged(nameof(ProgressText));
            }
        }
        private int _totalPages;

        public int TotalPages
        {
            get => _totalPages;
            set
            {
                _totalPages = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ReadingProgress));
                OnPropertyChanged(nameof(ProgressText));
                OnPropertyChanged(nameof(ShowProgress));
            }
        }
        public string Review { get; set; } = "";
        public string Key { get; set; } = "";
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
        public double ReadingProgress =>
    TotalPages > 0
        ? Math.Clamp((double)CurrentPage / TotalPages, 0, 1)
        : 0;

        public string ProgressText =>
            $"{CurrentPage} / {TotalPages} pages";
        public bool ShowProgress =>
    Status != "Want to Read" && TotalPages > 0;
    }

}
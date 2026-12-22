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
        public string Status { get; set; } = "Want to Read";
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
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
    }
}
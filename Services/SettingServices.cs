namespace ReadingTracker.Services
{
    public static class SettingsService
    {
        public static int ReadingGoal
        {
            get => Preferences.Default.Get("ReadingGoal", 12);
            set => Preferences.Default.Set("ReadingGoal", value);
        }

        public static string Theme
        {
            get => Preferences.Default.Get("Theme", "System");
            set => Preferences.Default.Set("Theme", value);
        }

        public static string DefaultSort
        {
            get => Preferences.Default.Get("DefaultSort", "Default");
            set => Preferences.Default.Set("DefaultSort", value);
        }

        public static void ApplyTheme()
        {
            Application.Current!.UserAppTheme = Theme switch
            {
                "Light" => AppTheme.Light,
                "Dark" => AppTheme.Dark,
                _ => AppTheme.Unspecified
            };
        }
    }
}
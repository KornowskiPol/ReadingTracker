namespace ReadingTracker.Services
{
    public static class SettingsService
    {
        //stores and retrieves user preferences for reading goal
        public static int ReadingGoal
        {
            get => Preferences.Default.Get("ReadingGoal", 12);
            set => Preferences.Default.Set("ReadingGoal", value);
        }
        //stores and retrieves user preferences for theme
        public static string Theme
        {
            get => Preferences.Default.Get("Theme", "System");
            set => Preferences.Default.Set("Theme", value);
        }
        //stores and retrieves user preferences for default sort order
        public static string DefaultSort
        {
            get => Preferences.Default.Get("DefaultSort", "Default");
            set => Preferences.Default.Set("DefaultSort", value);
        }
        //applies the selected theme to the application based on user preference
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
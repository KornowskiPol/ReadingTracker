namespace ReadingTracker.Views;

using ReadingTracker.Services;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();

        GoalEntry.Text = SettingsService.ReadingGoal.ToString();

        ThemePicker.SelectedItem = SettingsService.Theme;

        SortPicker.SelectedItem = SettingsService.DefaultSort;
    }
    private async void SaveClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(GoalEntry.Text, out int goal)
            || goal < 1 || goal > 1000)
        {
            await DisplayAlertAsync(
                "Invalid Goal",
                "Enter a number between 1 and 1000.",
                "OK");

            return;
        }

        SettingsService.ReadingGoal = goal;

        SettingsService.Theme =
            ThemePicker.SelectedItem?.ToString() ?? "System";

        SettingsService.DefaultSort =
            SortPicker.SelectedItem?.ToString() ?? "Default";

        SettingsService.ApplyTheme();

        await DisplayAlertAsync(
            "Settings",
            "Settings saved successfully.",
            "OK");

        await Shell.Current.GoToAsync("..");
    }
}
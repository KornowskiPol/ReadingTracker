namespace ReadingTracker.Views;

using ReadingTracker.Services;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        //displays users saved reading goal in the input field
        GoalEntry.Text = SettingsService.ReadingGoal.ToString();
        //sets theme picker to users preference
        ThemePicker.SelectedItem = SettingsService.Theme;
        //sets sort picker to users preference
        SortPicker.SelectedItem = SettingsService.DefaultSort;
    }
    //validates reading goal, saves preferences, applies selected theme and returns to previous page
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
namespace ReadingTracker.Views;

using ReadingTracker.ViewModels;
public partial class Challenge : ContentPage
{
	public Challenge()
	{
		InitializeComponent();
	}
    //recalculates and displays statistics when page loads
    protected override void OnAppearing()
    {
        base.OnAppearing();

        ChallengeViewModel viewModel = new();

        viewModel.CalculateStatistics();

        BindingContext = viewModel;
    }
    //main 4 nav buttons logic
    private async void WantToReadClicked(object sender, EventArgs e)
    {
        if (Shell.Current.CurrentPage is not WantToRead)
        {
            await Shell.Current.GoToAsync("WantToRead");
        }
    }
    private async void SearchClicked(object sender, EventArgs e)
    {
        if (Shell.Current.CurrentPage is not SearchPage)
        {
            await Shell.Current.GoToAsync("SearchPage");
        }
    }
    private async void ChallengeClicked(object sender, EventArgs e)
    {
        if (Shell.Current.CurrentPage is not Challenge)
        {
            await Shell.Current.GoToAsync("Challenge");
        }
    }
    private async void LibraryClicked(object sender, EventArgs e)
    {
        if (Shell.Current.CurrentPage is not MainPage)
        {
            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}
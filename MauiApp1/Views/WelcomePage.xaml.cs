namespace MauiApp1.Views;

public partial class WelcomePage : ContentPage
{
	public WelcomePage()
	{
		InitializeComponent();
	}
    private async void OnItemsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Items"); // Matches the route of your FlyoutItem
    }

    private async void OnInvoicesClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Invoices");
    }
}
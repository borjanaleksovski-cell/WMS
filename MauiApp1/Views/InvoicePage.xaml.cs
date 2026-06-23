using MauiApp1.Models;
using MauiApp1.ViewModels;

namespace MauiApp1.Views;

public partial class InvoicePage : ContentPage
{
    private readonly InvoiceViewModel _viewModel;

    public InvoicePage(InvoiceViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadInvoicesAsync();
    }

    private async void OnAddInvoiceClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(InvoiceDetailPage));
    }
}
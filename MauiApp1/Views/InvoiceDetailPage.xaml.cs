using MauiApp1.ViewModels;

namespace MauiApp1.Views;

public partial class InvoiceDetailPage : ContentPage
{
    public InvoiceDetailPage(InvoiceDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
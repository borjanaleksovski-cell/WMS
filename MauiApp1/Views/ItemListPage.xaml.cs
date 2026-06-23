using MauiApp1.Models;
using MauiApp1.ViewModels;
using WMSLogic.Interfaces;

namespace MauiApp1.Views;

public partial class ItemListPage : ContentPage
{
    private readonly ItemListViewModel _viewModel;

    public ItemListPage(ItemListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.OnNavigatedBack(); // ?? Refresh the item list every time this page appears
    }
}
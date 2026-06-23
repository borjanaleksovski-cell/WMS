using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Helpers;
using MauiApp1.Models;
using MauiApp1.Services;
using MauiApp1.Views;
using WMSLogic.Interfaces;

namespace MauiApp1.ViewModels;


public class ItemListViewModel : BaseViewModel
{
    private readonly ItemService _itemService;

    public ObservableCollection<ItemModel> Items { get; } = new();

    public ICommand AddItemCommand { get; }

    public ItemListViewModel(ItemService itemService)
    {
        _itemService = itemService;
        AddItemCommand = new Command(async () => await GoToAddItemAsync());
    }

    public async Task LoadItemsAsync()
    {
        Items.Clear();
        var items = await _itemService.GetItemsAsync();
        foreach (var item in items)
            Items.Add(item);
    }

    public async void OnNavigatedBack()
    {
        await LoadItemsAsync(); //  Reload list when page appears
    }

    private async Task GoToAddItemAsync()
    {
        await Shell.Current.GoToAsync(nameof(ItemDetailPage));
    }
}




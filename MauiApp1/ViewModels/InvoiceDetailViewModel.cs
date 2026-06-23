using MauiApp1.Helpers;
using MauiApp1.Models;
using MauiApp1.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MauiApp1.ViewModels
{
    public class InvoiceDetailViewModel : BaseViewModel
    {
        private readonly InvoiceService _invoiceService;
        private readonly ItemService _itemService;

        public ObservableCollection<ItemModel> AvailableItems { get; } = new();

        public string TransactorName { get; set; }
        public string Type { get; set; }
        public int Quantity { get; set; }

        private ItemModel _selectedItem;
        public ItemModel SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; }

        public InvoiceDetailViewModel(InvoiceService invoiceService, ItemService itemService)
        {
            _invoiceService = invoiceService;
            _itemService = itemService;

            SaveCommand = new Command(async () => await OnSaveClicked());

            LoadItemsAsync();
        }

        private async Task LoadItemsAsync()
        {
            var items = await _itemService.GetItemsAsync();
            AvailableItems.Clear();
            foreach (var item in items)
                AvailableItems.Add(item);
        }

        private async Task OnSaveClicked()
        {
            if (SelectedItem == null || Quantity <= 0)
                return;

            var invoice = new InvoiceModel
            {
                TransactorName = this.TransactorName,
                Type = this.Type,
                Quantity = this.Quantity,
                ItemId = SelectedItem.ItemId,
                ItemName = SelectedItem.Name,
                InvoiceDate = DateTime.Now
            };

            await _invoiceService.AddInvoiceAsync(invoice);

            
            await _itemService.SubtractQuantityAsync(SelectedItem.ItemId, Quantity);

            await Shell.Current.GoToAsync("..");
        }
    }
}

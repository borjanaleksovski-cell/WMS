using MauiApp1.Helpers;
using MauiApp1.Models;
using MauiApp1.Services;
using System.Windows.Input;
using WMSLogic.Interfaces;

namespace MauiApp1.ViewModels
{
    public class ItemDetailViewModel : BaseViewModel
    {
        private readonly ItemService _itemService;
        private readonly IBarcodeDetectorService _barcodeDetectorService;
        private readonly HttpClient _httpClient = new();

        public string Name { get; set; }
        public string Description { get; set; }
        public string Barcode { get; set; }
        public ImageSource BarcodeImage { get; set; }

        public ICommand PickImageCommand { get; }
        public ICommand SaveCommand { get; }

        public ItemDetailViewModel(ItemService itemService, IBarcodeDetectorService barcodeDetector)
        {
            _itemService = itemService;
            _barcodeDetectorService = barcodeDetector;

            PickImageCommand = new Command(async () => await OnPickImageClicked());
            SaveCommand = new Command(async () => await OnSaveClicked());
        }

        private async Task OnPickImageClicked()
        {
            var file = await FilePicker.PickAsync(new PickOptions { PickerTitle = "Select barcode image" });
            if (file == null) return;

            var result = await _barcodeDetectorService.DetectBarcodeAsync(file.FullPath);
            Barcode = result.barcode_text;
            BarcodeImage = ImageSource.FromStream(() => new MemoryStream(Convert.FromBase64String(result.barcode_image)));
            OnPropertyChanged(nameof(Barcode));
            OnPropertyChanged(nameof(BarcodeImage));
        }

        private async Task OnSaveClicked()
        {
            await _itemService.AddItemAsync(new ItemModel
            {
                Name = this.Name,
                Description = this.Description,
                Barcode = this.Barcode
            });

            await Shell.Current.GoToAsync("..");
        }
    }
}

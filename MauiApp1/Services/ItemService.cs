using MauiApp1.Models;
using WMSData.Entities;
using WMSLogic.Interfaces;

namespace MauiApp1.Services
{
    public class ItemService
    {
        private readonly List<ItemModel> _items = new();

        public Task<List<ItemModel>> GetItemsAsync()
        {
            return Task.FromResult(_items);
        }

        public Task AddItemAsync(ItemModel item)
        {
            item.ItemId = _items.Count + 1;
            _items.Add(item);
            return Task.CompletedTask;
        }
        public Task<ItemModel?> GetByIdAsync(int id)
        {
            var item = _items.FirstOrDefault(i => i.ItemId == id);
            return Task.FromResult(item);
        }

        public Task SubtractQuantityAsync(int itemId, int quantity)
        {
            var item = _items.FirstOrDefault(i => i.ItemId == itemId);
            if (item != null)
            {
                item.Quantity = Math.Max(item.Quantity - quantity, 0);
            }
            return Task.CompletedTask;
        }
    }
}

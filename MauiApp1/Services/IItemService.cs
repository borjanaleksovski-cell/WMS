using MauiApp1.Models;

namespace MauiApp1.Services
{
    public interface IItemService
    {

        Task<List<ItemModel>> GetAllAsync();
        Task<ItemModel> GetByIdAsync(int id);
        Task AddAsync(ItemModel item);
        Task UpdateAsync(ItemModel item);
        Task DeleteAsync(int id);

    }
}

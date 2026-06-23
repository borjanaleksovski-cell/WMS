using WMSData.Entities;

namespace WMSLogic.Interfaces
{
    public interface IStorePosRepository
    {
        Task<List<StorePos>> GetAllAsync();
        Task<StorePos?> GetByIdAsync(int id);
        Task AddAsync(StorePos pos);
        Task UpdateAsync(StorePos pos);
        Task DeleteAsync(int id);
    }
}

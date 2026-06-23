using WMSData.Entities;

namespace WMSLogic.Interfaces
{
    public interface ITransactorRepository
    {
        Task<List<Transactor>> GetAllAsync();
        Task<Transactor?> GetByIdAsync(int id);
        Task AddAsync(Transactor transactor);
        Task UpdateAsync(Transactor transactor);
        Task DeleteAsync(int id);
    }
}

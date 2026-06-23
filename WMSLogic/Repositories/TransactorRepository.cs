using Microsoft.EntityFrameworkCore;
using WMSData;
using WMSData.Entities;
using WMSLogic.Interfaces;

namespace WMSLogic.Repositories
{
    public class TransactorRepository : ITransactorRepository
    {
        private readonly WarehouseDbContext _context;

        public TransactorRepository(WarehouseDbContext context) => _context = context;

        public async Task<List<Transactor>> GetAllAsync() => await _context.Transactors.ToListAsync();
        public async Task<Transactor> GetByIdAsync(int id) => await _context.Transactors.FindAsync(id);
        public async Task AddAsync(Transactor transactor) { _context.Transactors.Add(transactor); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Transactor transactor) { _context.Transactors.Update(transactor); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Transactors.FindAsync(id);
            if (entity != null) { _context.Transactors.Remove(entity); await _context.SaveChangesAsync(); }
        }
    }

}

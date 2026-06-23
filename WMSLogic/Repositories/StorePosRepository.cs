using Microsoft.EntityFrameworkCore;
using WMSData;
using WMSData.Entities;
using WMSLogic.Interfaces;

namespace WMSLogic.Repositories
{
    public class StorePosRepository : IStorePosRepository
    {
        private readonly WarehouseDbContext _context;

        public StorePosRepository(WarehouseDbContext context) => _context = context;

        public async Task<List<StorePos>> GetAllAsync() => await _context.StorePositions.ToListAsync();
        public async Task<StorePos> GetByIdAsync(int id) => await _context.StorePositions.FindAsync(id);
        public async Task AddAsync(StorePos storePos) { _context.StorePositions.Add(storePos); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(StorePos storePos) { _context.StorePositions.Update(storePos); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.StorePositions.FindAsync(id);
            if (entity != null) { _context.StorePositions.Remove(entity); await _context.SaveChangesAsync(); }
        }
    }

}

using Microsoft.EntityFrameworkCore;
using WMSData;
using WMSData.Entities;
using WMSLogic.Interfaces;

namespace WMSLogic.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly WarehouseDbContext _context;

        public ItemRepository(WarehouseDbContext context)
        {
            _context = context;
        }

        public async Task<List<Item>> GetAllAsync() => await _context.Items.ToListAsync();
        public async Task<Item> GetByIdAsync(int id) => await _context.Items.FindAsync(id);

        public async Task AddAsync(Item item) { _context.Items.Add(item); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Item item) { _context.Items.Update(item); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Items.FindAsync(id);
            if (entity != null) { _context.Items.Remove(entity); await _context.SaveChangesAsync(); }
        }
    }
}
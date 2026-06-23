using Microsoft.EntityFrameworkCore;


using WMSData.Entities;
using WMSData;
using WMSLogic.Interfaces;


namespace WMSLogic.Repositories;

public class WarehouseRepository : IWarehouseRepository
{
    private readonly WarehouseDbContext _context;

    public WarehouseRepository(WarehouseDbContext context) => _context = context;

    public async Task<List<Warehouse>> GetAllAsync() => await _context.Warehouses.ToListAsync();
    public async Task<Warehouse> GetByIdAsync(int id) => await _context.Warehouses.FindAsync(id);
    public async Task AddAsync(Warehouse warehouse) { _context.Warehouses.Add(warehouse); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(Warehouse warehouse) { _context.Warehouses.Update(warehouse); await _context.SaveChangesAsync(); }
    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Warehouses.FindAsync(id);
        if (entity != null) { _context.Warehouses.Remove(entity); await _context.SaveChangesAsync(); }
    }
}

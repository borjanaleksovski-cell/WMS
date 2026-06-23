using Microsoft.EntityFrameworkCore;
using WMSLogic.Interfaces;
using WMSData;
using WMSLogic.Interfaces;
using WMSData.Entities;

namespace WMSLogic.Repositories
{
    public class BarcodeRepository : IBarcodeRepository
    {
        private readonly WarehouseDbContext _context;

        public BarcodeRepository(WarehouseDbContext context) => _context = context;

        public async Task<List<Barcode>> GetAllAsync() => await _context.Barcodes.ToListAsync();
        public async Task<Barcode> GetByIdAsync(int id) => await _context.Barcodes.FindAsync(id);
        public async Task AddAsync(Barcode barcode) { _context.Barcodes.Add(barcode); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Barcode barcode) { _context.Barcodes.Update(barcode); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Barcodes.FindAsync(id);
            if (entity != null) { _context.Barcodes.Remove(entity); await _context.SaveChangesAsync(); }
        }
    }

}

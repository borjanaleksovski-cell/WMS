using Microsoft.EntityFrameworkCore;
using WMSData;
using WMSData.Entities;
using WMSLogic.Interfaces;

namespace WMSLogic.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly WarehouseDbContext _context;

        public InvoiceRepository(WarehouseDbContext context) => _context = context;

        public async Task<List<Invoice>> GetAllAsync() => await _context.Invoices.ToListAsync();
        public async Task<Invoice> GetByIdAsync(int id) => await _context.Invoices.FindAsync(id);
        public async Task AddAsync(Invoice invoice) { _context.Invoices.Add(invoice); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Invoice invoice) { _context.Invoices.Update(invoice); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Invoices.FindAsync(id);
            if (entity != null) { _context.Invoices.Remove(entity); await _context.SaveChangesAsync(); }
        }
    }

}

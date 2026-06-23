using Microsoft.EntityFrameworkCore;
using WMSData;
using WMSData.Entities;
using WMSLogic.Interfaces;

namespace WMSLogic.Repositories
{
    public class InvoiceTransRepository : IInvoiceTransRepository
    {
        private readonly WarehouseDbContext _context;

        public InvoiceTransRepository(WarehouseDbContext context) => _context = context;

        public async Task<List<InvoiceTrans>> GetAllAsync() => await _context.InvoiceTransactions.ToListAsync();
        public async Task<InvoiceTrans> GetByIdAsync(int id) => await _context.InvoiceTransactions.FindAsync(id);
        public async Task AddAsync(InvoiceTrans invoiceTrans) { _context.InvoiceTransactions.Add(invoiceTrans); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(InvoiceTrans invoiceTrans) { _context.InvoiceTransactions.Update(invoiceTrans); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.InvoiceTransactions.FindAsync(id);
            if (entity != null) { _context.InvoiceTransactions.Remove(entity); await _context.SaveChangesAsync(); }
        }
    }
}
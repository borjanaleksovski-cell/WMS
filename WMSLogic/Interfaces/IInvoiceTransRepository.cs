
using WMSData.Entities;

namespace WMSLogic.Interfaces;

public interface IInvoiceTransRepository
{
    Task<List<InvoiceTrans>> GetAllAsync();
    Task<InvoiceTrans?> GetByIdAsync(int id);
    Task AddAsync(InvoiceTrans trans);
    Task UpdateAsync(InvoiceTrans trans);
    Task DeleteAsync(int id);
}

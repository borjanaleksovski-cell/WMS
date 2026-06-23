using MauiApp1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMSData.Entities;

namespace MauiApp1.Services
{
    public interface IInvoiceService
    {
        Task<List<InvoiceModel>> GetAllAsync();
        Task<InvoiceModel> GetByIdAsync(int id);
        Task AddAsync(InvoiceModel model);
        Task UpdateAsync(InvoiceModel model);
        Task DeleteAsync(int id);
    }

}

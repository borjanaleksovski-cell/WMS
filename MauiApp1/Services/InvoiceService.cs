using MauiApp1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMSData.Entities;
using WMSLogic.Interfaces;

namespace MauiApp1.Services
{
    public class InvoiceService
    {
        private readonly List<InvoiceModel> _invoices = new();

        public Task<List<InvoiceModel>> GetInvoicesAsync() => Task.FromResult(_invoices);

        public Task AddInvoiceAsync(InvoiceModel invoice)
        {
            invoice.InvoiceId = _invoices.Count + 1;
            _invoices.Add(invoice);
            return Task.CompletedTask;
        }
    }
}

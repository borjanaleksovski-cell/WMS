using Microsoft.EntityFrameworkCore;
using WMSData.Entities;
using WMSData.Entities;


namespace WMSData
{
    public class CData(DbContextOptions<CData> options) : DbContext(options)
    {
        public DbSet<Item> Items { get; set; }
        public DbSet<Barcode> Barcodes { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<StorePos> StorePositions { get; set; }
        public DbSet<Transactor> Transactors { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceTrans> InvoiceTransactions { get; set; }
    }
}

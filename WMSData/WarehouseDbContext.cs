using Microsoft.EntityFrameworkCore;
using WMSData.Entities;
using WMSData.Entities;

namespace WMSData;

public class WarehouseDbContext : DbContext
{
    public WarehouseDbContext(DbContextOptions<WarehouseDbContext> options) : base(options) { }

    public DbSet<Item> Items => Set<Item>();
    public DbSet<Barcode> Barcodes => Set<Barcode>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<StorePos> StorePositions => Set<StorePos>();
    public DbSet<Transactor> Transactors => Set<Transactor>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceTrans> InvoiceTransactions => Set<InvoiceTrans>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>().ToTable("Items");
        modelBuilder.Entity<Barcode>().ToTable("Barcodes");
        modelBuilder.Entity<Warehouse>().ToTable("Warehouses");
        modelBuilder.Entity<StorePos>().ToTable("StorePositions");
        modelBuilder.Entity<Transactor>().ToTable("Transactors");
        modelBuilder.Entity<Invoice>().ToTable("Invoices");
        modelBuilder.Entity<InvoiceTrans>().ToTable("InvoiceTransactions");
    }
}

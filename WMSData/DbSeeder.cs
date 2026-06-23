using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMSData.Entities;
using WMSData.Entities;

namespace WMSData
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(WarehouseDbContext context)
        {
            await context.Database.MigrateAsync();

            // Items + Barcodes
            if (!context.Items.Any())
            {
                var hammer = new Item { Name = "Hammer", Description = "Heavy-duty hammer" };
                var screwdriver = new Item { Name = "Screwdriver", Description = "Flathead screwdriver" };
                var wrench = new Item { Name = "Wrench", Description = "Adjustable wrench" };

                context.Items.AddRange(hammer, screwdriver, wrench);
                await context.SaveChangesAsync();

                context.Barcodes.AddRange(
                    new Barcode { ItemId = hammer.ItemId, Code = "HAM123" },
                    new Barcode { ItemId = screwdriver.ItemId, Code = "SCR456" },
                    new Barcode { ItemId = wrench.ItemId, Code = "WRN789" }
                );

                await context.SaveChangesAsync();
            }

            // Warehouses + StorePos
            if (!context.Warehouses.Any())
            {
                var main = new Warehouse { Name = "Main Warehouse", Location = "Thessaloniki" };
                var backup = new Warehouse { Name = "Backup Warehouse", Location = "Athens" };

                context.Warehouses.AddRange(main, backup);
                await context.SaveChangesAsync();

                context.StorePositions.AddRange(
                    new StorePos { WarehouseId = main.WarehouseId, Label = "A1" },
                    new StorePos { WarehouseId = main.WarehouseId, Label = "A2" },
                    new StorePos { WarehouseId = backup.WarehouseId, Label = "B1" }
                );

                await context.SaveChangesAsync();
            }

            // Transactors
            if (!context.Transactors.Any())
            {
                context.Transactors.AddRange(
                    new Transactor { Name = "Tool Supplier Ltd", Type = "Supplier" },
                    new Transactor { Name = "Retail Customer", Type = "Customer" },
                    new Transactor { Name = "Alpha Bank", Type = "Bank" }
                );

                await context.SaveChangesAsync();
            }

            // Invoice + InvoiceTrans
            if (!context.Invoices.Any())
            {
                var supplier = await context.Transactors.FirstAsync(t => t.Type == "Supplier");
                var invoice = new Invoice
                {
                    TransactorId = supplier.TransactorId,
                    InvoiceDate = DateTime.Now,
                    Type = "Receive"
                };

                context.Invoices.Add(invoice);
                await context.SaveChangesAsync();

                var barcode = await context.Barcodes.FirstAsync();
                var item = await context.Items.FirstAsync();
                var storePos = await context.StorePositions.FirstAsync();

                var invoiceTrans = new InvoiceTrans
                {
                    InvoiceId = invoice.InvoiceId,
                    BarcodeId = barcode.BarcodeId,
                    ItemId = item.ItemId,
                    Quantity = 10,
                    StorePosId = storePos.StorePosId
                };

                context.InvoiceTransactions.Add(invoiceTrans);
                await context.SaveChangesAsync();
            }
        }
    }
}

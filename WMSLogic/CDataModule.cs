using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WMSData;
using WMSData.Entities;
using WMSLogic.Interfaces;
using WMSLogic.Repositories;


namespace WMSLogic
{
    public static class CDataModule
    {
        public static IServiceCollection AddWmsLogic(this IServiceCollection services)
        {
            services.AddScoped<IItemRepository, ItemRepository>();
            services.AddScoped<IBarcodeRepository, BarcodeRepository>();
            services.AddScoped<IWarehouseRepository, WarehouseRepository>();
            services.AddScoped<IStorePosRepository, StorePosRepository>();
            services.AddScoped<ITransactorRepository, TransactorRepository>();
            services.AddScoped<IInvoiceRepository, InvoiceRepository>();
            services.AddScoped<IInvoiceTransRepository, InvoiceTransRepository>();

            return services;
        }
    }
}

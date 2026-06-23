using MauiApp1.ViewModels;
using Microsoft.Extensions.Logging;
using WMSData;
using WMSLogic.Interfaces;
using WMSLogic.Repositories;
using MauiApp1.Views;
using Microsoft.EntityFrameworkCore;
using MauiApp1.Services;


namespace MauiApp1
{
    public partial class MauiProgram
    {

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-SemiBold.ttf", "OpenSansSemiBold");
                });

            // Register DbContext
            builder.Services.AddSingleton<ItemService>();
            builder.Services.AddSingleton<InvoiceService>();
            builder.Services.AddSingleton<IBarcodeDetectorService, BarcodeDetectorService>();

            // Register repositories
            builder.Services.AddScoped<IItemRepository, ItemRepository>();
            builder.Services.AddScoped<IBarcodeRepository, BarcodeRepository>();
            builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
            builder.Services.AddScoped<IStorePosRepository, StorePosRepository>();
            builder.Services.AddScoped<ITransactorRepository, TransactorRepository>();
            builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
            builder.Services.AddScoped<IInvoiceTransRepository, InvoiceTransRepository>();

          

            // Register view models
            builder.Services.AddTransient<ItemListViewModel>();
            builder.Services.AddTransient<ItemDetailViewModel>();
            builder.Services.AddTransient<InvoiceViewModel>();
            builder.Services.AddTransient<InvoiceDetailViewModel>();

            // Register views
            builder.Services.AddTransient<ItemListPage>();
            builder.Services.AddTransient<ItemDetailPage>();
            builder.Services.AddTransient<InvoicePage>();
            builder.Services.AddTransient<InvoiceDetailPage>();
            builder.Services.AddTransient<WelcomePage>();

            var app = builder.Build();

            //using var scope = app.Services.CreateScope();
            //var db = scope.ServiceProvider.GetRequiredService<WarehouseDbContext>();
            //DbSeeder.SeedAsync(db).GetAwaiter().GetResult();

            return app;
        }
    }
}

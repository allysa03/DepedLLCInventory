using DepEdLLC.Data;
using DepEdLLC.Models;
using DepEdLLC.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DepEdLLC
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            // Added PDF Generator Service
            //builder.Services.AddSingleton<RisPdfGenerator>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif
            // --- PostgreSQL configuration ---
            builder.Configuration
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            var connectionString = builder.Configuration
                .GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            builder.Services.AddScoped<RoleServices>();
            builder.Services.AddScoped<UserService>();
            //builder.Services.AddScoped<OfficeServices>();
            builder.Services.AddTransient<OfficeServices>();
            builder.Services.AddScoped<PersonnelServices>(); // NEW ADDED
            builder.Services.AddSingleton<SettingsService>(); // Settings Service
            builder.Services.AddScoped<DocumentNumberService>(); // Document Number Generation
            builder.Services.AddScoped<AccountingService>(); // Accounting Service
            builder.Services.AddScoped<PurchaseRequestService>(); // Purchase Request Service
            builder.Services.AddScoped<PurchaseOrderService>(); // Purchase Order Service
            builder.Services.AddScoped<NotificationService>(); // Notification Service
            builder.Services.AddTransient<RisPdfGenerator>(); // Ris Pdf Generator Service
            builder.Services.AddScoped<IcsPdfGenerator>(); // Ics pdf Generator Service
            builder.Services.AddScoped<IarService>(); // for iar
            builder.Services.AddScoped<SupplierService>();
            builder.Services.AddScoped<PropertyReturnService>();
            builder.Services.AddScoped<PurchaseRequestListView>();
            builder.Services.AddScoped<PurchaseRequestItem>();
            builder.Services.AddScoped<PropertyTransferService>();
            builder.Services.AddScoped<SettingsService>(); // settings service
            builder.Services.AddScoped<UACSServices>();
            builder.Services.AddScoped<MaterialRequestService>(); // Material Request Service
            builder.Services.AddScoped <PropertyStickerService>();
            return builder.Build();
        }
    }
}

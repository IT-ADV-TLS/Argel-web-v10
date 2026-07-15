using Microsoft.EntityFrameworkCore;
using WebArgel_v9.Caching;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;
using WebArgel_v9.Scheduling;
using WebArgel_v9.Services;

namespace WebArgel_v9.DI
{
    public class DIConfig
    {
        public static void ConfigureServices(IServiceCollection services)
        {
            // Register interfaces with their implementations
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IRechercheService, RechercheService>();
            services.AddScoped<IEditService, EditService>();
            services.AddScoped<IArgelUpdateService, ArgelUpdateService>();
            services.AddScoped<IAddBncService, AddBncService>();
            services.AddScoped<IHorsContraintes, HorsContraintes>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IStatisticsService, StatisticsService>();
            services.AddScoped<IExportService, ExportService>();
            services.AddScoped<ICommandService, CommandService>();
            services.AddScoped<IProspectionsImportService, ProspectionsImportService>();
            services.AddScoped<IExtractClientService, ExtractClientService>();
            services.AddScoped<DatabaseService>();
            services.AddControllersWithViews();
            services.AddSingleton<ICacheService, CacheService>();
            services.AddSingleton<IExtractionCounterService, ExtractionCounterService>();
            services.AddSingleton<INumExtractionService, NumExtractionService>();
            services.AddScoped<IFileSaveNetworkService, FileSaveNetworkService>();
            services.AddQuartzScheduling();

        }
    }
}

using BaseApplication.Interface;
using BaseInfrastructure.Data;
using BaseInfrastructure.Files;
using Microsoft.Extensions.DependencyInjection;

namespace BaseInfrastructure
{
    public static class ConfigurationServices
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            // Add infrastructure services here in the future
            services.AddScoped<AuditableEntitySaveChangesInterceptor>();
            services.AddScoped<ICsvBuilder, CsvBuilder>();
            return services;
        }
    }
}

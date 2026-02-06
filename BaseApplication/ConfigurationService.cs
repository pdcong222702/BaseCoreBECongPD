using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BaseApplication
{
    public static class ConfigurationService
    {
        public static IServiceCollection AddBaseApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            return services;
        }
    }
}

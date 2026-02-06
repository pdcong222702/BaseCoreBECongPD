using BaseApi.Services;
using BaseApplication.Interface;
using Microsoft.Extensions.DependencyInjection;

namespace BaseApi
{
    public static class ConfigurationServices
    {
        public static IServiceCollection AddBaseApiServices(this IServiceCollection services)
        {
            services.AddSingleton<IIdentityService, IdentityService>();
            services.AddHttpContextAccessor();
            return services;
        }
    }
}

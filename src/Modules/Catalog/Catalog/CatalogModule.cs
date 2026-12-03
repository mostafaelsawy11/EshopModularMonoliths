using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog
{
    public static class CatalogModule
    {
        public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration)
        {
            // Register your catalog module services here
            // For example:
            // services.AddScoped<ICatalogService, CatalogService>();
            return services;
        }
    }
}

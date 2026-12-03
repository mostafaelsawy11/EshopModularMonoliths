using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Ordering
{
    public static class OrderingModule
    {
        public static IServiceCollection AddOrderingModule(this IServiceCollection services, IConfiguration configuration)
        {
            // Register your ordering module services here
            // For example:
            // services.AddScoped<IOrderingService, OrderingService>();
            return services;
        }
    }
}

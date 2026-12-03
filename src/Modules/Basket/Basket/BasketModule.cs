using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Basket
{
    public static class BasketModule
    {
        public static IServiceCollection AddBasketModule(this IServiceCollection services, IConfiguration configuration)
        {
            // Register your basket module services here
            // For example:
            // services.AddScoped<IBasketService, BasketService>();
            return services;
        }
    }
}

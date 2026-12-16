using Basket.Data;
using Basket.Data.Processors;
using Basket.Data.Repository;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Data;
using Shared.Data.Interceptors;


namespace Basket
{
    public static class BasketModule
    {
        public static IServiceCollection AddBasketModule(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Database");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string 'Database' is not configured.");
            }

            var normalizedConnectionString = connectionString.Replace(
                "Include Error Details=",
                "Include Error Detail=",
                StringComparison.OrdinalIgnoreCase);
            var connectionStringBuilder = new Npgsql.NpgsqlConnectionStringBuilder(normalizedConnectionString)
            {
                IncludeErrorDetail = true

            };
            services.AddScoped<IBasketRepository, BasketRepository>();
            services.Decorate<IBasketRepository, CachedBasketRepository>();


            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
            services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();
            services.AddDbContext<BasketDbContext>((sp, options) =>
            {
                options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
                options.UseNpgsql(connectionStringBuilder.ConnectionString);
            });
            services.AddHostedService<OutboxProcessor>();
            return services;
        }
        public static IApplicationBuilder UseBasketModule(this IApplicationBuilder app)
        {
            // Configure your basket module middleware here
            // For example:
            // app.UseMiddleware<BasketMiddleware>();
            app.UseMigrtion<BasketDbContext>();
            return app;
        }
    }
}

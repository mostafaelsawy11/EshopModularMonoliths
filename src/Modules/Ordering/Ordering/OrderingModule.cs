using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ordering.Data;
using Shared.Data;
using Shared.Data.Interceptors;

namespace Ordering
{
    public static class OrderingModule
    {
        public static IServiceCollection AddOrderingModule(this IServiceCollection services, IConfiguration configuration)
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

            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
            services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();
            services.AddDbContext<OrderingDbContext>((sp, options) =>
            {
                options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
                options.UseNpgsql(connectionStringBuilder.ConnectionString);
            });

            return services;
        }
        public static IApplicationBuilder UseOrderingModule(this IApplicationBuilder app)
        {
            // Configure your ordering module middleware here
            // For example:
            // app.UseMiddleware<OrderingMiddleware>();
            app.UseMigrtion<OrderingDbContext>();
            return app;
        }
    }
}

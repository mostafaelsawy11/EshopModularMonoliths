using Catalog.Data;
using Catalog.Data.Seed;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Bevahiors;
using Shared.Data;
using Shared.Data.Interceptors;
using Shared.Data.Seed;

namespace Catalog
{
    public static class CatalogModule
    {
        public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration)
        {


            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                config.AddOpenBehavior(typeof(ValidationBehavior<,>));
                config.AddOpenBehavior(typeof(LoggingBevahior<,>));
            });
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            //add data infrastructure services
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
            services.AddDbContext<CatalogDbContext>((sp,options)=>
            {
                options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
                options.UseNpgsql(connectionStringBuilder.ConnectionString);
            });
            services.AddScoped<IDataSeeder, CatalogDataSeeder>();

            return services;
        }
        public static IApplicationBuilder UseCatalogModule(this IApplicationBuilder app)
        {
            // Configure your catalog module middleware here
            // For example:
            // app.UseMiddleware<CatalogMiddleware>();
            app.UseMigrtion<CatalogDbContext>();
            return app;
        }

       
    }
}

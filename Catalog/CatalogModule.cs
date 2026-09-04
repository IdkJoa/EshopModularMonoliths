using Catalog.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Data;

namespace Catalog;

public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Add services to the container
        
        // Api endpoint services
        
        //Application use case services
        
        // Data - infrastructure services
        var connectionString = configuration.GetConnectionString("Database");
        
        services.AddDbContext<CatalogDbContext>(options =>
            options.UseNpgsql(connectionString));
        
        return services;
    }

    public static IApplicationBuilder UseCatalogModule(this IApplicationBuilder app)
    {
        // Configure HTTP request pipeline
        
        // Api endpoint services
        
        //Application use case services
        
        // Data - infrastructure services
        app.UseMigration<CatalogDbContext>();
        
        return app;
    }
}
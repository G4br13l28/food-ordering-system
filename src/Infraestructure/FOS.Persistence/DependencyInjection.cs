using FOS.Application.Interface.Persistence;
using FOS.Persistence.Context;
using FOS.Persistence.Interceptors;
using FOS.Persistence.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FOS.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistenceService(this IServiceCollection services, IConfiguration configuration)
    {
        
        var connectionString = configuration.GetConnectionString("FosConnection")
            ?? throw new InvalidOperationException("Connection string 'FosConnection' not found.");

        services.AddScoped<AuditableEntitySaveChangesInterceptor>();

        services.AddDbContext<FoodOrderingDbContext>(options =>
            options.UseSqlServer(connectionString, builder =>
            builder.MigrationsAssembly(typeof(FoodOrderingDbContext).Assembly.FullName)));

        services.AddScoped<IFoodOrderingDbContext>(provider => provider.GetRequiredService<FoodOrderingDbContext>());
        services.AddScoped<DatabaseSeeder>();

        return services;
    }
}
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FOS.Application.UseCases.Commons.Mappings;

namespace FOS.Application.UseCases;

public static class DependencyInjection
{
    /// <summary>
    /// Adds Application layer services to the DI container
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Add MediatR for CQRS pattern
        services.AddMediatR(cfg => {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
        });

        // Add AutoMapper - OPTION 1: From ExecutingAssembly (RECOMMENDED)
        services.AddAutoMapper(cfg => { },Assembly.GetExecutingAssembly());

        // Add AutoMapper - OPTION 2: From specific Profile (ALTERNATIVE)
        // services.AddAutoMapper(typeof(MappingsProfile));

        // Add FluentValidation (when implemented)
        // services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        return services;
    }
}
using System.Reflection;

namespace FOS.Services.gRPC;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
        services.AddGrpc();
        return services;
    }
}

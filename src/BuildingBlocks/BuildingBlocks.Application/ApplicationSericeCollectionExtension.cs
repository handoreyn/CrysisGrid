using System.Reflection;
using BuildingBlocks.Application.CQRS;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Application;

public static class ApplicationServiceCollectionExtension
{
    public static IServiceCollection AddApplicationCore(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.Scan(scan => scan
            .FromAssemblies(assemblies)
            .AddClasses(classes => classes.AssignableTo(typeof(IRequestHandler<,>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.Scan(scan => scan
            .FromAssemblies(assemblies)
            .AddClasses(classes => classes.AssignableTo(typeof(IPipelineBehavior<,>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        return services;
    }
}

using FluentValidation;
using LibraryERP.Application.Common.Cqrs;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryERP.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddLibraryErpApplication(
        this IServiceCollection services,
        params Assembly[] additionalAssemblies)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<ISender, Sender>();
        var assemblies = new[] { typeof(ApplicationServiceCollectionExtensions).Assembly }
            .Concat(additionalAssemblies)
            .Distinct();
        var registeredInterfaces = new HashSet<Type>();

        foreach (var assembly in assemblies)
        {
            services.AddValidatorsFromAssembly(assembly);
            RegisterHandlers(services, assembly, registeredInterfaces);
        }

        return services;
    }

    private static void RegisterHandlers(
        IServiceCollection services,
        Assembly assembly,
        ISet<Type> registeredInterfaces)
    {
        foreach (var implementationType in assembly.GetTypes().Where(type =>
                     type is { IsClass: true, IsAbstract: false } && !type.ContainsGenericParameters))
        {
            foreach (var interfaceType in implementationType.GetInterfaces())
            {
                if (!interfaceType.IsGenericType)
                {
                    continue;
                }

                var genericDefinition = interfaceType.GetGenericTypeDefinition();
                if (genericDefinition != typeof(ICommandHandler<>) &&
                    genericDefinition != typeof(ICommandHandler<,>) &&
                    genericDefinition != typeof(IQueryHandler<,>))
                {
                    continue;
                }

                if (!registeredInterfaces.Add(interfaceType))
                {
                    throw new InvalidOperationException(
                        $"Multiple handlers are registered for '{interfaceType.Name}', including '{implementationType.FullName}'.");
                }

                services.AddScoped(interfaceType, implementationType);
            }
        }
    }
}

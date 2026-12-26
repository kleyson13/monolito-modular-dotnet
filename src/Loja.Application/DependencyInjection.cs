using FluentValidation;
using Loja.Application.Cqrs;
using Microsoft.Extensions.DependencyInjection;

namespace Loja.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, ServiceLifetime.Scoped, includeInternalTypes: true);
        AddCommandHandlers(services);
        return services;
    }

    private static void AddCommandHandlers(IServiceCollection services)
    {
        var handlers = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false })
            .SelectMany(type => type.GetInterfaces()
                .Where(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(ICommandHandler<,>))
                .Select(contract => (Implementation: type, Contract: contract)));

        foreach (var (implementation, contract) in handlers)
        {
            var validacao = typeof(ValidacaoDeComando<,>).MakeGenericType(contract.GetGenericArguments());
            services.AddScoped(implementation);
            services.AddScoped(contract, provider =>
                ActivatorUtilities.CreateInstance(provider, validacao, provider.GetRequiredService(implementation)));
        }
    }
}

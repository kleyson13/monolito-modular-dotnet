using Loja.Domain.SharedKernel.Interfaces;
using Loja.Infrastructure.Modules;
using Loja.Infrastructure.Persistence;
using Loja.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Loja.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Loja");
        var inMemoryDatabase = configuration["BancoEmMemoria"] ?? "loja";

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IInterceptor, PhysicalDeleteGuardInterceptor>();
        services.AddDbContext<LojaDbContext>((provider, options) =>
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                options.UseInMemoryDatabase(inMemoryDatabase);
            }
            else
            {
                options.UseNpgsql(connectionString);
            }

            options.UseSnakeCaseNamingConvention();
            options.AddInterceptors(provider.GetServices<IInterceptor>());
        });
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<LojaDbContext>());

        services.AddModules(configuration);
        return services;
    }
}

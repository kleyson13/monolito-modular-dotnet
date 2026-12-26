using Loja.Application.Pedidos.Queries;
using Loja.Domain.Pedidos.Repositories;
using Loja.Infrastructure.Modules;
using Loja.Infrastructure.Pedidos.Queries;
using Loja.Infrastructure.Pedidos.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Loja.Infrastructure.Pedidos;

internal sealed class PedidosModule : IModule
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPedidoRepository, PedidoRepository>();
        services.AddScoped<IConsultaDePedidos, ConsultaDePedidos>();
    }
}

using Loja.Application.Catalogo.Contracts;
using Loja.Application.Catalogo.Queries;
using Loja.Domain.Catalogo.Repositories;
using Loja.Infrastructure.Catalogo.Queries;
using Loja.Infrastructure.Catalogo.Repositories;
using Loja.Infrastructure.Modules;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Loja.Infrastructure.Catalogo;

internal sealed class CatalogoModule : IModule
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IProdutoRepository, ProdutoRepository>();
        services.AddScoped<ICatalogoDeProdutos, CatalogoDeProdutos>();
        services.AddScoped<IConsultaDeProdutos, ConsultaDeProdutos>();
    }
}

using Loja.Api.Http;
using Loja.Api.Modules;
using Loja.Application.Catalogo.CriarProduto;
using Loja.Application.Catalogo.ExcluirProduto;
using Loja.Application.Catalogo.Queries;
using Loja.Application.Cqrs;
using Loja.Domain.Catalogo;

namespace Loja.Api.Endpoints.Catalogo;

public sealed record CriarProdutoRequest(string? Nome, decimal Preco);

internal sealed class ProdutoEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/produtos").WithTags("Catálogo");

        group.MapGet("", async (IConsultaDeProdutos consulta, CancellationToken cancellationToken) =>
            Results.Ok(await consulta.ListAsync(cancellationToken)));

        group.MapGet("/{id:guid}", async (Guid id, IConsultaDeProdutos consulta, CancellationToken cancellationToken) =>
            await consulta.FindAsync(id, cancellationToken) is { } produto
                ? Results.Ok(produto)
                : CatalogoErrors.NaoEncontrado.ToHttpResult());

        group.MapPost("", async (
            CriarProdutoRequest body,
            ICommandHandler<CriarProdutoCommand, ProdutoCriado> handler,
            CancellationToken cancellationToken) =>
            (await handler.HandleAsync(new CriarProdutoCommand(body.Nome ?? string.Empty, body.Preco), cancellationToken))
            .ToHttpResult(produto => Results.Created($"/api/produtos/{produto.Id}", produto)));

        group.MapDelete("/{id:guid}", async (
            Guid id,
            ICommandHandler<ExcluirProdutoCommand, Sucesso> handler,
            CancellationToken cancellationToken) =>
            (await handler.HandleAsync(new ExcluirProdutoCommand(id), cancellationToken)).ToNoContent());
    }
}

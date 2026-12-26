using Loja.Api.Http;
using Loja.Api.Modules;
using Loja.Application.Cqrs;
using Loja.Application.Pedidos.ConfirmarPedido;
using Loja.Application.Pedidos.CriarPedido;
using Loja.Application.Pedidos.Queries;
using Loja.Domain.Pedidos;

namespace Loja.Api.Endpoints.Pedidos;

public sealed record CriarPedidoRequest(IReadOnlyList<ItemSolicitado>? Itens);

internal sealed class PedidoEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/pedidos").WithTags("Pedidos");

        group.MapGet("/{id:guid}", async (Guid id, IConsultaDePedidos consulta, CancellationToken cancellationToken) =>
            await consulta.FindAsync(id, cancellationToken) is { } pedido
                ? Results.Ok(pedido)
                : PedidosErrors.NaoEncontrado.ToHttpResult());

        group.MapPost("", async (
            CriarPedidoRequest body,
            ICommandHandler<CriarPedidoCommand, PedidoCriado> handler,
            CancellationToken cancellationToken) =>
            (await handler.HandleAsync(new CriarPedidoCommand(body.Itens ?? []), cancellationToken))
            .ToHttpResult(pedido => Results.Created($"/api/pedidos/{pedido.Id}", pedido)));

        group.MapPost("/{id:guid}/confirmar", async (
            Guid id,
            ICommandHandler<ConfirmarPedidoCommand, Sucesso> handler,
            CancellationToken cancellationToken) =>
            (await handler.HandleAsync(new ConfirmarPedidoCommand(id), cancellationToken)).ToNoContent());
    }
}

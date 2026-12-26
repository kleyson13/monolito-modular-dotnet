using Loja.Application.Catalogo.Contracts;
using Loja.Application.Cqrs;
using Loja.Domain.Pedidos;
using Loja.Domain.Pedidos.Entities;
using Loja.Domain.Pedidos.Repositories;
using Loja.Domain.SharedKernel.Interfaces;
using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Application.Pedidos.CriarPedido;

internal sealed class CriarPedidoCommandHandler(
    ICatalogoDeProdutos catalogo,
    IPedidoRepository pedidos,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : ICommandHandler<CriarPedidoCommand, PedidoCriado>
{
    public async Task<Result<PedidoCriado>> HandleAsync(CriarPedidoCommand command, CancellationToken cancellationToken = default)
    {
        var precos = await catalogo.FindPrecosAsync(command.Itens.Select(item => item.ProdutoId), cancellationToken);
        var pedido = Pedido.Create(clock.GetUtcNow());

        foreach (var item in command.Itens)
        {
            if (!precos.TryGetValue(item.ProdutoId, out var produto))
            {
                return PedidosErrors.ProdutoIndisponivel;
            }

            var result = pedido.AddItem(produto.ProdutoId, produto.Preco, item.Quantidade);
            if (result.IsFailure)
            {
                return result.Error!;
            }
        }

        pedidos.Add(pedido);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new PedidoCriado(pedido.Id, pedido.Total);
    }
}

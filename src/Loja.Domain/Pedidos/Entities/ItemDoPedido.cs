using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Domain.Pedidos.Entities;

public sealed class ItemDoPedido : Entity
{
    private ItemDoPedido(Guid id, Guid pedidoId, Guid produtoId, decimal precoUnitario, int quantidade)
        : base(id)
    {
        PedidoId = pedidoId;
        ProdutoId = produtoId;
        PrecoUnitario = precoUnitario;
        Quantidade = quantidade;
    }

    public Guid PedidoId { get; private set; }

    public Guid ProdutoId { get; private set; }

    public decimal PrecoUnitario { get; private set; }

    public int Quantidade { get; private set; }

    public decimal Total => PrecoUnitario * Quantidade;

    internal static ItemDoPedido Create(Guid pedidoId, Guid produtoId, decimal precoUnitario, int quantidade, DateTimeOffset now) =>
        new(Guid.CreateVersion7(now), pedidoId, produtoId, precoUnitario, quantidade);
}

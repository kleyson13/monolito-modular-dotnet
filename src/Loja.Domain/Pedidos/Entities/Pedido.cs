using Loja.Domain.Pedidos.Enums;
using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Domain.Pedidos.Entities;

public sealed class Pedido : Entity
{
    private readonly List<ItemDoPedido> _itens = [];

    private Pedido(Guid id, DateTimeOffset criadoEm)
        : base(id)
    {
        CriadoEm = criadoEm;
        Status = StatusDoPedido.Aberto;
    }

    public StatusDoPedido Status { get; private set; }

    public DateTimeOffset CriadoEm { get; private set; }

    public DateTimeOffset? ConfirmadoEm { get; private set; }

    public IReadOnlyCollection<ItemDoPedido> Itens => _itens.ToList();

    public bool IsConfirmado => Status == StatusDoPedido.Confirmado;

    public decimal Total => _itens.Sum(item => item.Total);

    public static Pedido Create(DateTimeOffset now) => new(Guid.CreateVersion7(now), now);

    public Result AddItem(Guid produtoId, decimal precoUnitario, int quantidade)
    {
        if (IsConfirmado)
        {
            return Result.Failure(PedidosErrors.JaConfirmado);
        }

        if (quantidade <= 0)
        {
            return Result.Failure(PedidosErrors.QuantidadeInvalida);
        }

        _itens.Add(ItemDoPedido.Create(Id, produtoId, precoUnitario, quantidade, CriadoEm));
        return Result.Success();
    }

    public Result Confirm(DateTimeOffset now)
    {
        if (IsConfirmado)
        {
            return Result.Failure(PedidosErrors.JaConfirmado);
        }

        if (_itens.Count == 0)
        {
            return Result.Failure(PedidosErrors.SemItens);
        }

        Status = StatusDoPedido.Confirmado;
        ConfirmadoEm = now;
        return Result.Success();
    }
}

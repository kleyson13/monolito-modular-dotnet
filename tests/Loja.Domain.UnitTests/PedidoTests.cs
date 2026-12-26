using Loja.Domain.Pedidos;
using Loja.Domain.Pedidos.Entities;
using Loja.Domain.Pedidos.Enums;

namespace Loja.Domain.UnitTests;

public class PedidoTests
{
    private static readonly DateTimeOffset Agora = new(2026, 12, 26, 12, 0, 0, TimeSpan.Zero);

    private static Pedido NovoPedido()
    {
        var pedido = Pedido.Create(Agora);
        pedido.AddItem(Guid.NewGuid(), 25m, 2);
        return pedido;
    }

    [Fact]
    public void AddItem_ShouldSumThePriceByTheQuantity() =>
        Assert.Equal(50m, NovoPedido().Total);

    [Fact]
    public void AddItem_WhenQuantityIsNotPositive_ShouldFail()
    {
        var pedido = NovoPedido();

        var result = pedido.AddItem(Guid.NewGuid(), 10m, 0);

        Assert.Equal(PedidosErrors.QuantidadeInvalida, result.Error);
        Assert.Single(pedido.Itens);
    }

    [Fact]
    public void Confirm_ShouldRecordTheMoment()
    {
        var pedido = NovoPedido();

        var result = pedido.Confirm(Agora.AddHours(1));

        Assert.True(result.IsSuccess);
        Assert.Equal(StatusDoPedido.Confirmado, pedido.Status);
        Assert.Equal(Agora.AddHours(1), pedido.ConfirmadoEm);
    }

    [Fact]
    public void Confirm_WhenThereAreNoItems_ShouldFail() =>
        Assert.Equal(PedidosErrors.SemItens, Pedido.Create(Agora).Confirm(Agora).Error);

    [Fact]
    public void Confirm_WhenAlreadyConfirmed_ShouldFail()
    {
        var pedido = NovoPedido();
        pedido.Confirm(Agora);

        Assert.Equal(PedidosErrors.JaConfirmado, pedido.Confirm(Agora).Error);
        Assert.Equal(PedidosErrors.JaConfirmado, pedido.AddItem(Guid.NewGuid(), 10m, 1).Error);
    }
}

namespace Violacoes.Infrastructure.Pedidos
{
    public sealed class PedidoRepository
    {
        public Task SaveAsync(object pedido) => Task.FromResult(pedido);
    }

    public sealed class PedidoConfiguration
    {
        public Api.Endpoints.PedidoEndpoints? Endpoints { get; private set; }
    }
}

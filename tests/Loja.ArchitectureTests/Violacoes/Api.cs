namespace Violacoes.Api.Endpoints
{
    public sealed class PedidoEndpoints(Infrastructure.Pedidos.PedidoRepository pedidos)
    {
        public object Pedidos => pedidos;
    }
}

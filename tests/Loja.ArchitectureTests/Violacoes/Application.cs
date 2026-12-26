namespace Violacoes.Application.Catalogo
{
    public sealed class PrecosInternos;
}

namespace Violacoes.Application.Pedidos.ConfirmarPedido
{
    public class ConfirmarPedidoCommandHandler(Infrastructure.Pedidos.PedidoRepository pedidos, Catalogo.PrecosInternos precos)
    {
        public Task Handle() => pedidos.SaveAsync(precos);
    }
}

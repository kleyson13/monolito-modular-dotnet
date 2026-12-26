using Loja.Domain.Pedidos.Entities;

namespace Loja.Domain.Pedidos.Repositories;

public interface IPedidoRepository
{
    Task<Pedido?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    void Add(Pedido pedido);
}

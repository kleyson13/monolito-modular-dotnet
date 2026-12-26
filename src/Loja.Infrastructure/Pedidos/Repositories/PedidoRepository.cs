using Loja.Domain.Pedidos.Entities;
using Loja.Domain.Pedidos.Repositories;
using Loja.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Loja.Infrastructure.Pedidos.Repositories;

internal sealed class PedidoRepository(LojaDbContext db) : IPedidoRepository
{
    public Task<Pedido?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Pedidos.FirstOrDefaultAsync(pedido => pedido.Id == id, cancellationToken);

    public void Add(Pedido pedido) => db.Pedidos.Add(pedido);
}

using Loja.Application.Pedidos.Queries;
using Loja.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Loja.Infrastructure.Pedidos.Queries;

internal sealed class ConsultaDePedidos(LojaDbContext db) : IConsultaDePedidos
{
    public Task<PedidoDto?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Pedidos.AsNoTracking()
            .Where(pedido => pedido.Id == id)
            .Select(pedido => new PedidoDto(
                pedido.Id,
                pedido.Status,
                pedido.Itens.Sum(item => item.PrecoUnitario * item.Quantidade),
                pedido.ConfirmadoEm))
            .FirstOrDefaultAsync(cancellationToken);
}

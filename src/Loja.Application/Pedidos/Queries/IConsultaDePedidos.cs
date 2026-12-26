using Loja.Domain.Pedidos.Enums;

namespace Loja.Application.Pedidos.Queries;

public sealed record PedidoDto(Guid Id, StatusDoPedido Status, decimal Total, DateTimeOffset? ConfirmadoEm);

public interface IConsultaDePedidos
{
    Task<PedidoDto?> FindAsync(Guid id, CancellationToken cancellationToken = default);
}

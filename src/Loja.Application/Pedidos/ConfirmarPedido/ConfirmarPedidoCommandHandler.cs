using Loja.Application.Cqrs;
using Loja.Domain.Pedidos;
using Loja.Domain.Pedidos.Repositories;
using Loja.Domain.SharedKernel.Interfaces;
using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Application.Pedidos.ConfirmarPedido;

internal sealed class ConfirmarPedidoCommandHandler(
    IPedidoRepository pedidos,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : ICommandHandler<ConfirmarPedidoCommand, Sucesso>
{
    public async Task<Result<Sucesso>> HandleAsync(ConfirmarPedidoCommand command, CancellationToken cancellationToken = default)
    {
        var pedido = await pedidos.FindAsync(command.PedidoId, cancellationToken);
        if (pedido is null)
        {
            return PedidosErrors.NaoEncontrado;
        }

        var result = pedido.Confirm(clock.GetUtcNow());
        if (result.IsFailure)
        {
            return result.Error!;
        }

        return await unitOfWork.TrySaveChangesAsync(cancellationToken)
            ? Sucesso.Value
            : PedidosErrors.JaConfirmado;
    }
}

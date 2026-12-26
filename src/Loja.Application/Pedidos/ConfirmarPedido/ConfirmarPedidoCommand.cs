using Loja.Application.Cqrs;

namespace Loja.Application.Pedidos.ConfirmarPedido;

public sealed record ConfirmarPedidoCommand(Guid PedidoId) : ICommand<Sucesso>;

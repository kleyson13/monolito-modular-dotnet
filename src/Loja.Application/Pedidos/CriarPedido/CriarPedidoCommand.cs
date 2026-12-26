using Loja.Application.Cqrs;

namespace Loja.Application.Pedidos.CriarPedido;

public sealed record CriarPedidoCommand(IReadOnlyList<ItemSolicitado> Itens) : ICommand<PedidoCriado>;

public sealed record ItemSolicitado(Guid ProdutoId, int Quantidade);

public sealed record PedidoCriado(Guid Id, decimal Total);

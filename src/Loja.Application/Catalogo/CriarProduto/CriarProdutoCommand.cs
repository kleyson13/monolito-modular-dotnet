using Loja.Application.Cqrs;

namespace Loja.Application.Catalogo.CriarProduto;

public sealed record CriarProdutoCommand(string Nome, decimal Preco) : ICommand<ProdutoCriado>;

public sealed record ProdutoCriado(Guid Id);

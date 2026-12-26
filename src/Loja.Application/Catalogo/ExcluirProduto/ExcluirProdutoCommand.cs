using Loja.Application.Cqrs;

namespace Loja.Application.Catalogo.ExcluirProduto;

public sealed record ExcluirProdutoCommand(Guid ProdutoId) : ICommand<Sucesso>;

namespace Loja.Application.Catalogo.Contracts;

public sealed record PrecoDoProduto(Guid ProdutoId, decimal Preco);

public interface ICatalogoDeProdutos
{
    Task<IReadOnlyDictionary<Guid, PrecoDoProduto>> FindPrecosAsync(IEnumerable<Guid> produtoIds, CancellationToken cancellationToken = default);
}

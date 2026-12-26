using Loja.Application.Catalogo.Contracts;
using Loja.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Loja.Infrastructure.Catalogo.Queries;

internal sealed class CatalogoDeProdutos(LojaDbContext db) : ICatalogoDeProdutos
{
    public async Task<IReadOnlyDictionary<Guid, PrecoDoProduto>> FindPrecosAsync(IEnumerable<Guid> produtoIds, CancellationToken cancellationToken = default)
    {
        var ids = produtoIds.Distinct().ToList();
        return await db.Produtos.AsNoTracking()
            .Where(produto => ids.Contains(produto.Id))
            .Select(produto => new PrecoDoProduto(produto.Id, produto.Preco))
            .ToDictionaryAsync(produto => produto.ProdutoId, cancellationToken);
    }
}

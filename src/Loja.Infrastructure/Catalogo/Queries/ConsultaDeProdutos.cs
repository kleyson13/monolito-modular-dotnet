using Loja.Application.Catalogo.Queries;
using Loja.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Loja.Infrastructure.Catalogo.Queries;

internal sealed class ConsultaDeProdutos(LojaDbContext db) : IConsultaDeProdutos
{
    public Task<ProdutoDto?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Produtos.AsNoTracking()
            .Where(produto => produto.Id == id)
            .Select(produto => new ProdutoDto(produto.Id, produto.Nome, produto.Preco))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<ProdutoDto>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.Produtos.AsNoTracking()
            .OrderBy(produto => produto.Nome)
            .Select(produto => new ProdutoDto(produto.Id, produto.Nome, produto.Preco))
            .ToListAsync(cancellationToken);
}

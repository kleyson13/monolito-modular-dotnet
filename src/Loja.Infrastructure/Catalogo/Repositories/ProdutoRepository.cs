using Loja.Domain.Catalogo.Entities;
using Loja.Domain.Catalogo.Repositories;
using Loja.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Loja.Infrastructure.Catalogo.Repositories;

internal sealed class ProdutoRepository(LojaDbContext db) : IProdutoRepository
{
    public Task<Produto?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Produtos.FirstOrDefaultAsync(produto => produto.Id == id, cancellationToken);

    public Task<bool> ExistsNomeAsync(string nome, CancellationToken cancellationToken = default)
    {
        var normalizado = nome.ToLower();
        return db.Produtos.AnyAsync(produto => produto.Nome.ToLower() == normalizado, cancellationToken);
    }

    public void Add(Produto produto) => db.Produtos.Add(produto);
}

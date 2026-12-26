using Loja.Domain.Catalogo.Entities;

namespace Loja.Domain.Catalogo.Repositories;

public interface IProdutoRepository
{
    Task<Produto?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsNomeAsync(string nome, CancellationToken cancellationToken = default);

    void Add(Produto produto);
}

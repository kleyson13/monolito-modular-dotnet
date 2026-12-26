namespace Loja.Application.Catalogo.Queries;

public sealed record ProdutoDto(Guid Id, string Nome, decimal Preco);

public interface IConsultaDeProdutos
{
    Task<ProdutoDto?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProdutoDto>> ListAsync(CancellationToken cancellationToken = default);
}

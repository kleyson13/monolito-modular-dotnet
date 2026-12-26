using Loja.Application.Cqrs;
using Loja.Domain.Catalogo;
using Loja.Domain.Catalogo.Entities;
using Loja.Domain.Catalogo.Repositories;
using Loja.Domain.SharedKernel.Interfaces;
using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Application.Catalogo.CriarProduto;

internal sealed class CriarProdutoCommandHandler(
    IProdutoRepository produtos,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : ICommandHandler<CriarProdutoCommand, ProdutoCriado>
{
    public async Task<Result<ProdutoCriado>> HandleAsync(CriarProdutoCommand command, CancellationToken cancellationToken = default)
    {
        var produto = Produto.Create(command.Nome, command.Preco, clock.GetUtcNow());
        if (produto.IsFailure)
        {
            return produto.Error!;
        }

        if (await produtos.ExistsNomeAsync(produto.Value.Nome, cancellationToken))
        {
            return CatalogoErrors.NomeEmUso;
        }

        produtos.Add(produto.Value);
        return await unitOfWork.TrySaveChangesAsync(cancellationToken)
            ? new ProdutoCriado(produto.Value.Id)
            : CatalogoErrors.NomeEmUso;
    }
}

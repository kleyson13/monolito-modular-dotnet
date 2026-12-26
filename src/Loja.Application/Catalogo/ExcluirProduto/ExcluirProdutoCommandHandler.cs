using Loja.Application.Cqrs;
using Loja.Domain.Catalogo;
using Loja.Domain.Catalogo.Repositories;
using Loja.Domain.SharedKernel.Interfaces;
using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Application.Catalogo.ExcluirProduto;

internal sealed class ExcluirProdutoCommandHandler(
    IProdutoRepository produtos,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : ICommandHandler<ExcluirProdutoCommand, Sucesso>
{
    public async Task<Result<Sucesso>> HandleAsync(ExcluirProdutoCommand command, CancellationToken cancellationToken = default)
    {
        var produto = await produtos.FindAsync(command.ProdutoId, cancellationToken);
        if (produto is null)
        {
            return CatalogoErrors.NaoEncontrado;
        }

        produto.Delete(clock.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Sucesso.Value;
    }
}

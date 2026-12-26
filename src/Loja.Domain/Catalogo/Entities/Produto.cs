using Loja.Domain.SharedKernel.Interfaces;
using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Domain.Catalogo.Entities;

public sealed class Produto : Entity, ISoftDeletable
{
    public const int NomeMaximo = 120;
    public const decimal PrecoMaximo = 999_999.99m;

    private Produto(Guid id, string nome, decimal preco, DateTimeOffset criadoEm)
        : base(id)
    {
        Nome = nome;
        Preco = preco;
        CriadoEm = criadoEm;
    }

    public string Nome { get; private set; }

    public decimal Preco { get; private set; }

    public DateTimeOffset CriadoEm { get; private set; }

    public bool IsExcluido { get; private set; }

    public DateTimeOffset? ExcluidoEm { get; private set; }

    public static Result<Produto> Create(string nome, decimal preco, DateTimeOffset now)
    {
        var nomeLimpo = nome.Trim();
        if (nomeLimpo.Length is 0 or > NomeMaximo)
        {
            return CatalogoErrors.NomeInvalido;
        }

        return preco is <= 0 or > PrecoMaximo || decimal.Round(preco, 2) != preco
            ? CatalogoErrors.PrecoInvalido
            : new Produto(Guid.CreateVersion7(now), nomeLimpo, preco, now);
    }

    public void Delete(DateTimeOffset now)
    {
        if (IsExcluido)
        {
            return;
        }

        IsExcluido = true;
        ExcluidoEm = now;
    }
}

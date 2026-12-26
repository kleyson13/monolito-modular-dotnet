using Loja.Domain.Catalogo.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loja.Infrastructure.Catalogo.Persistence;

internal sealed class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    private const string NomeNormalizado = "NomeNormalizado";

    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("produto");
        builder.HasKey(produto => produto.Id);
        builder.Property(produto => produto.Id).ValueGeneratedNever();
        builder.Property(produto => produto.Nome).HasMaxLength(Produto.NomeMaximo);
        builder.Property(produto => produto.Preco).HasPrecision(18, 2);
        builder.Property<string>(NomeNormalizado).HasMaxLength(Produto.NomeMaximo).HasComputedColumnSql("lower(nome)", stored: true);
        builder.HasIndex(NomeNormalizado).IsUnique().HasFilter("not is_excluido");
        builder.HasQueryFilter(produto => !produto.IsExcluido);
    }
}

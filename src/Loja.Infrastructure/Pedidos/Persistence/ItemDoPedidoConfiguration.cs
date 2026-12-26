using Loja.Domain.Catalogo.Entities;
using Loja.Domain.Pedidos.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loja.Infrastructure.Pedidos.Persistence;

internal sealed class ItemDoPedidoConfiguration : IEntityTypeConfiguration<ItemDoPedido>
{
    public void Configure(EntityTypeBuilder<ItemDoPedido> builder)
    {
        builder.ToTable("item_do_pedido");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id).ValueGeneratedNever();
        builder.Property(item => item.PrecoUnitario).HasPrecision(18, 2);
        builder.HasOne<Produto>().WithMany().HasForeignKey(item => item.ProdutoId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);
    }
}

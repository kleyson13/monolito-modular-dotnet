using Loja.Domain.Pedidos.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loja.Infrastructure.Pedidos.Persistence;

internal sealed class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("pedido");
        builder.HasKey(pedido => pedido.Id);
        builder.Property(pedido => pedido.Id).ValueGeneratedNever();
        builder.Property(pedido => pedido.Status).HasConversion<string>().HasMaxLength(16).IsConcurrencyToken();
        builder.HasMany(pedido => pedido.Itens).WithOne().HasForeignKey(item => item.PedidoId).OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(pedido => pedido.Itens).HasField("_itens").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}

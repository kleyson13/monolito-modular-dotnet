using Loja.Domain.Catalogo.Entities;
using Loja.Domain.Pedidos.Entities;
using Loja.Domain.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Loja.Infrastructure.Persistence;

public sealed class LojaDbContext(DbContextOptions<LojaDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Produto> Produtos => Set<Produto>();

    public DbSet<Pedido> Pedidos => Set<Pedido>();

    async Task IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken) =>
        await SaveChangesAsync(cancellationToken);

    async Task<bool> IUnitOfWork.TrySaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (IsConflito(exception))
        {
            ChangeTracker.Clear();
            return false;
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LojaDbContext).Assembly);

    private static bool IsConflito(DbUpdateException exception) =>
        exception is DbUpdateConcurrencyException
        || exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}

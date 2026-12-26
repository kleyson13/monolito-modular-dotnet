using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Loja.Infrastructure.Persistence;

internal sealed class LojaDbContextFactory : IDesignTimeDbContextFactory<LojaDbContext>
{
    public LojaDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<LojaDbContext>()
            .UseNpgsql("Host=localhost;Database=loja")
            .UseSnakeCaseNamingConvention()
            .Options);
}

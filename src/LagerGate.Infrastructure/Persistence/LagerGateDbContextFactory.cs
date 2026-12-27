using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LagerGate.Infrastructure.Persistence;

public sealed class LagerGateDbContextFactory : IDesignTimeDbContextFactory<LagerGateDbContext>
{
    public LagerGateDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<LagerGateDbContext>()
            .UseSqlite("Data Source=lagergate.db")
            .AddInterceptors(new SqliteForeignKeysInterceptor())
            .Options;

        return new LagerGateDbContext(options);
    }
}

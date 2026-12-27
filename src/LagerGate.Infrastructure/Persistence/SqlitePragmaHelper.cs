using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace LagerGate.Infrastructure.Persistence;

// SQLite disables foreign key checks by default and resets the flag on every new connection.
public sealed class SqliteForeignKeysInterceptor : DbConnectionInterceptor
{
    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys=ON;";
        command.ExecuteNonQuery();
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys=ON;";
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}

public static class SqlitePragmaHelper
{
    // WAL mode persists in the database file header, so run once on initialization rather than per connection open.
    public static void EnableWalMode(LagerGateDbContext dbContext)
        => dbContext.Database.ExecuteSqlRaw("PRAGMA journal_mode=WAL;");

    public static Task EnableWalModeAsync(
        LagerGateDbContext dbContext,
        CancellationToken cancellationToken = default)
        => dbContext.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;", cancellationToken);
}

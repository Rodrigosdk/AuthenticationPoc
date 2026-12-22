using CommonTestUtilities.Database;
using Microsoft.EntityFrameworkCore;
using AuthenticationPoc.Infrastructure.DataAccess;

namespace AuthenticationPoc.Infrastructure.Tests;

public sealed class DatabaseFixture : IAsyncLifetime
{
    private const string CleanTablesSql = "TRUNCATE TABLE users CASCADE;";

    private readonly TestDatabase _database = new("authenticationpoc_infrastructure_tests");

    public async Task InitializeAsync()
    {
        await TestDatabase.StartServerAsync();
        await using var dbContext = CreateDbContext();
        await dbContext.Database.MigrateAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    internal AuthenticationPocDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AuthenticationPocDbContext>();
        options.UseDatabase(_database.ConnectionString);

        return new AuthenticationPocDbContext(options.Options);
    }

    internal async Task<AuthenticationPocDbContext> CreateCleanDbContextAsync()
    {
        var dbContext = CreateDbContext();
        await dbContext.Database.ExecuteSqlRawAsync(CleanTablesSql);

        return dbContext;
    }
}

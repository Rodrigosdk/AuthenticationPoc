using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AuthenticationPoc.Infrastructure.DataAccess.Migrations;

public static class DatabaseMigration
{
    public static async Task ExecuteMigrationsAsync(IServiceProvider serviceProvider)
    {
        var dbContext = serviceProvider.GetRequiredService<AuthenticationPocDbContext>();
        await dbContext.Database.MigrateAsync();
    }
}

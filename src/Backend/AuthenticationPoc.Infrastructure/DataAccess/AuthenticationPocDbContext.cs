using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using AuthenticationPoc.Domain.Entities;
using AuthenticationPoc.Infrastructure.DataAccess.Mappings;

[assembly: InternalsVisibleTo("AuthenticationPoc.Infrastructure.Tests")]
[assembly: InternalsVisibleTo("AuthenticationPoc.Api.IntegrationTests")]

namespace AuthenticationPoc.Infrastructure.DataAccess;

internal class AuthenticationPocDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserMap());
    }
}

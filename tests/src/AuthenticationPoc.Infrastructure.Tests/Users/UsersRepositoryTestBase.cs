using AuthenticationPoc.Infrastructure.DataAccess;
using AuthenticationPoc.Infrastructure.DataAccess.Repositories;

namespace AuthenticationPoc.Infrastructure.Tests.Users;

public abstract class UsersRepositoryTestBase(DatabaseFixture fixture)
    : IClassFixture<DatabaseFixture>
{
    protected DatabaseFixture Fixture { get; } = fixture;

    internal static UsersRepository CreateRepository(AuthenticationPocDbContext dbContext) => new(dbContext);
}

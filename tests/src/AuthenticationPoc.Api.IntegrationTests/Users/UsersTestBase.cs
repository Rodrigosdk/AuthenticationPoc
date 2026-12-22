using Microsoft.EntityFrameworkCore;
using AuthenticationPoc.Domain.Entities;

namespace AuthenticationPoc.Api.IntegrationTests.Users;

public abstract class UsersTestBase(AuthenticationPocApplicationFactory factory) : BaseIntegrationTest(factory)
{
    protected const string RegisterUri = "/api/auth/register";
    protected const string LoginUri = "/api/auth/login";

    protected Task<User> FindById(Guid id) =>
        DbContext.Users.IgnoreQueryFilters().AsNoTracking().SingleAsync(user => user.Id == id);

    protected Task<User> FindActiveByEmail(string email) =>
        DbContext.Users.AsNoTracking().SingleAsync(user => user.Email == email);

    protected Task<int> CountByEmail(string email) =>
        DbContext.Users.IgnoreQueryFilters().CountAsync(user => user.Email == email);
}

using AuthenticationPoc.Domain.Entities;

namespace AuthenticationPoc.Domain.Repositories.Users;

public interface IUsersWriteOnlyRepository
{
    Task AddAsync(User user);
}

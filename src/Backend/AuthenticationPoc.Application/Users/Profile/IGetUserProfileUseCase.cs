using AuthenticationPoc.Communication.Responses;

namespace AuthenticationPoc.Application.Users.Profile;

public interface IGetUserProfileUseCase
{
    public Task<ResponseUserProfileJson> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default);
}

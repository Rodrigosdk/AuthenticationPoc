using AuthenticationPoc.Communication.Requests;
using AuthenticationPoc.Communication.Responses;

namespace AuthenticationPoc.Application.Users.Login;

public interface ILoginUseCase
{
    public Task<ResponseLoginJson>
        ExecuteAsync(RequestLoginJson request, CancellationToken cancellationToken = default);
}

using AuthenticationPoc.Communication.Requests;
using AuthenticationPoc.Communication.Responses;

namespace AuthenticationPoc.Application.Users.Register;

public interface IRegisterUserUseCase
{
    public Task<ResponseRegisteredUserJson> ExecuteAsync(RequestUserJson request,
        CancellationToken cancellationToken = default);
}

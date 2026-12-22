using AuthenticationPoc.Communication.Requests;
using AuthenticationPoc.Communication.Responses;
using AuthenticationPoc.Domain.Repositories.Users;
using AuthenticationPoc.Domain.Security.PasswordHashing;
using AuthenticationPoc.Domain.Security.Tokens;
using AuthenticationPoc.Domain.Validations;
using AuthenticationPoc.Exception;
using AuthenticationPoc.Exception.Exception;

namespace AuthenticationPoc.Application.Users.Login;

internal class LoginUseCase(
    IUsersReadOnlyRepository usersReadOnlyRepository,
    IPasswordHashing passwordHashing,
    IAccessTokenGenerator accessTokenGenerator) : ILoginUseCase
{
    public async Task<ResponseLoginJson> ExecuteAsync(RequestLoginJson request,
        CancellationToken cancellationToken = default)
    {
        Validate(request);

        var user = await usersReadOnlyRepository.GetByEmailAsync(EmailValidator.Normalize(request.Email),
            cancellationToken);
        if (user is null)
        {
            passwordHashing.HashPassword(request.Senha);
            throw InvalidCredentials();
        }

        if (!passwordHashing.VerifyPassword(request.Senha, user.Password))
        {
            throw InvalidCredentials();
        }

        var accessToken = accessTokenGenerator.Generate(user.Id);

        return new ResponseLoginJson
        {
            Nome = user.Name,
            Token = accessToken.Token,
            ExpiraEm = accessToken.ExpiresAt
        };
    }

    private static UnauthorizedException InvalidCredentials()
    {
        return new UnauthorizedException(ResourcesMessageException.USER_INVALID_CREDENTIALS);
    }

    private static void Validate(RequestLoginJson request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Email))
            errors.Add(ResourcesMessageException.INVALID_EMAIL);

        if (string.IsNullOrWhiteSpace(request.Senha))
            errors.Add(ResourcesMessageException.USER_PASSWORD_REQUIRED);

        if (errors.Count > 0)
            throw new ErrorOnValidationException(errors);
    }
}

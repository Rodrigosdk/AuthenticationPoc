using AuthenticationPoc.Communication.Requests;
using AuthenticationPoc.Communication.Responses;
using AuthenticationPoc.Domain.Entities;
using AuthenticationPoc.Domain.Repositories;
using AuthenticationPoc.Domain.Repositories.Users;
using AuthenticationPoc.Domain.Security.PasswordHashing;
using AuthenticationPoc.Domain.Security.Tokens;
using AuthenticationPoc.Domain.Validations;
using AuthenticationPoc.Exception;
using AuthenticationPoc.Exception.Exception;

namespace AuthenticationPoc.Application.Users.Register;

internal class RegisterUserUseCase(
    IUsersWriteOnlyRepository usersWriteOnlyRepository,
    IUsersReadOnlyRepository usersReadOnlyRepository,
    IPasswordHashing passwordHashing,
    IAccessTokenGenerator accessTokenGenerator,
    IUnitOfWork unitOfWork) : IRegisterUserUseCase
{
    public async Task<ResponseRegisteredUserJson> ExecuteAsync(RequestUserJson request,
        CancellationToken cancellationToken = default)
    {
        Validate(request);

        var email = EmailValidator.Normalize(request.Email);
        if (await usersReadOnlyRepository.ExistActiveUserWithEmailAsync(email, cancellationToken: cancellationToken))
        {
            throw new ErrorOnValidationException(ResourcesMessageException.USER_ACTIVE_EMAIL_EXISTS);
        }

        var user = User.Create(request.Nome, email, passwordHashing.HashPassword(request.Senha));

        await usersWriteOnlyRepository.AddAsync(user);
        await unitOfWork.CommitAsync(cancellationToken);
        
        var accessToken = accessTokenGenerator.Generate(user.Id);
        
        return new ResponseRegisteredUserJson
        {
            Nome = request.Nome,
            Tokens = new ResponseTokenJson()
            {
                AccessToken = accessToken.Token
            }
        };
    }

    private static void Validate(RequestUserJson request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Nome))
            errors.Add(ResourcesMessageException.USER_NAME_REQUIRED);
        else if (FieldLimits.Exceeds(request.Nome, FieldLimits.UserName))
            errors.Add(FieldLimits.UserNameTooLong);

        if (!EmailValidator.IsValid(request.Email))
            errors.Add(ResourcesMessageException.INVALID_EMAIL);

        if (string.IsNullOrWhiteSpace(request.Senha))
            errors.Add(ResourcesMessageException.USER_PASSWORD_REQUIRED);
        else if (request.Senha.Length < FieldLimits.UserPasswordMinLength)
            errors.Add(FieldLimits.UserPasswordTooShort);

        if (errors.Count > 0)
            throw new ErrorOnValidationException(errors);
    }
}

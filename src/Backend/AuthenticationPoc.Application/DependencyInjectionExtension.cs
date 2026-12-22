using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using AuthenticationPoc.Application.Users.Login;
using AuthenticationPoc.Application.Users.Profile;
using AuthenticationPoc.Application.Users.Register;

[assembly: InternalsVisibleTo("AuthenticationPoc.Application.Tests")]

namespace AuthenticationPoc.Application;

public static class DependencyInjectionExtension
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
        services.AddScoped<ILoginUseCase, LoginUseCase>();
        services.AddScoped<IGetUserProfileUseCase, GetUserProfileUseCase>();
    }
}

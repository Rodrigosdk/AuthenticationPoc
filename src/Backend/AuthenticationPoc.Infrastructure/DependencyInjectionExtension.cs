using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using AuthenticationPoc.Domain.Repositories;
using AuthenticationPoc.Domain.Repositories.Users;
using AuthenticationPoc.Domain.Security.PasswordHashing;
using AuthenticationPoc.Domain.Security.Tokens;
using AuthenticationPoc.Exception;
using AuthenticationPoc.Infrastructure.Configuration;
using AuthenticationPoc.Infrastructure.DataAccess;
using AuthenticationPoc.Infrastructure.DataAccess.Repositories;
using AuthenticationPoc.Infrastructure.Security.PasswordHashing;
using AuthenticationPoc.Infrastructure.Security.Tokens;

namespace AuthenticationPoc.Infrastructure;

public static class DependencyInjectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton(TimeProvider.System);
        AddDatabase(services, configuration);
        AddRepositories(services);
        AddSecurity(services, configuration);
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IUsersWriteOnlyRepository, UsersRepository>();
        services.AddScoped<IUsersReadOnlyRepository, UsersRepository>();
        services.AddScoped<IUsersUpdateOnlyRepository, UsersRepository>();
    }

    private static void AddDatabase(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.DbConnection),
                ResourcesMessageException.MISSING_CONNECTION_STRING)
            .ValidateOnStart();

        services.AddDbContext<AuthenticationPocDbContext>((serviceProvider, config) =>
            config.UseDatabase(serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value.DbConnection));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddHealthChecks().AddDbContextCheck<AuthenticationPocDbContext>("database");
    }

    private static void AddSecurity(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPasswordHashing, Argon2PasswordHasher>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(options => options.IsValid(), ResourcesMessageException.INVALID_JWT_CONFIGURATION)
            .ValidateOnStart();

        services.AddSingleton<IAccessTokenGenerator, JwtAccessTokenGenerator>();
    }
}

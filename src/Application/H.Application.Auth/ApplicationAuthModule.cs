using FluentValidation;
using Haversack.Application.Auth.Common.Policies;
using Haversack.Application.Auth.Features.Sessions.UseCases.Commands.Login;
using Haversack.Application.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Haversack.Application.Auth;

public static class ApplicationAuthModule
{
    public static IServiceCollection AddAuthApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddValidatorsFromAssemblyContaining<LoginCommandValidator>(
            lifetime: ServiceLifetime.Scoped,
            includeInternalTypes: true);

        services.AddScoped<ReAuthenticationPolicy>();
        services.AddScoped<CredentialInvalidationPolicy>();
        services.AddScoped<AccountDeletionPolicy>();
        services.AddScoped<AccountEnrolmentPolicy>();
        services.AddScoped<SignInCompletionPolicy>();

        return services.AddUseCasePipeline();
    }
}

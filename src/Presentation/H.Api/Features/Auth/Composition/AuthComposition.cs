using Haversack.Api.Common.Hosting;
using Haversack.Api.Features.Auth.Configuration.Options;
using Haversack.Application.Auth;
using Haversack.Infrastructure.Auth;
using Haversack.Infrastructure.Auth.Common.Contexts;
using Haversack.Infrastructure.Auth.Features.Accounts.Configuration.Seeding;
using Haversack.Infrastructure.Auth.Features.SecurityEvents.Adapters.Providers;
using Haversack.Presentation.Core.Common.Email;
using Haversack.Presentation.Core.Common.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Haversack.Api.Features.Auth.Composition;

internal static class AuthComposition
{
    internal static IServiceCollection AddAuthFeature(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddAuthApplication();

        services.AddScoped<ISecurityEventOriginProvider, HttpContextSecurityEventOriginProvider>();

        services.AddAccountsCore(configuration);
        services.AddSessionTokens(configuration);
        services.AddSessionBearer();
        services.AddBackgroundEmailSender();
        services.AddApiCurrentSession();

        services.AddBrowserSessionDocumentation();

        services.AddHealthChecks()
            .AddDbContextCheck<AuthDbContext>(name: "auth-database", tags: [HealthEndpoints.ReadyTag]);

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthorizationPolicies.Administrator, policy => policy.RequireRole(IdentityRoles.Administrator));

        services.AddDevelopmentDatabaseStep("identity", async (provider, cancellationToken) =>
        {
            await provider.GetRequiredService<AuthDbContext>().Database.MigrateAsync(cancellationToken);
            await provider.GetRequiredService<IIdentitySeeder>().SeedAsync(cancellationToken);
        });

        return services;
    }

    private static void AddSessionBearer(this IServiceCollection services)
    {
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer();

        services.AddSingleton<IConfigureOptions<JwtBearerOptions>, ConfigureJwtBearerOptions>();
    }
}

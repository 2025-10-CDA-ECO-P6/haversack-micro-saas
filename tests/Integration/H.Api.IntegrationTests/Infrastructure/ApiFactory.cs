using System.Globalization;
using Haversack.Api.Common.Jobs;
using Haversack.Api.IntegrationTests.Auth;
using Haversack.Infrastructure.Auth.Common.Identity;
using Haversack.Infrastructure.Auth.Common.Options;
using Haversack.Infrastructure.Auth.Features.Accounts.Configuration.Options;
using Haversack.Infrastructure.Auth.Features.Accounts.Configuration.Seeding;
using Haversack.Infrastructure.Auth.Features.Passkeys.Configuration.Options;
using Haversack.Infrastructure.Auth.Features.Sessions.Configuration.Options;
using Haversack.Infrastructure.Core.Common.Contexts;
using Haversack.Infrastructure.Email.Common.Options;
using Haversack.Infrastructure.InMemory;
using Haversack.Presentation.Core.Http.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Haversack.Api.IntegrationTests.Infrastructure;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    internal const string SigningKey = "integration-tests-signing-key-0123456789abcdef0123456789abcdef";

    public const int LockoutMaxFailedAccessAttempts = 3;

    public const int PasswordRequiredLength = 12;

    public ApiFactory(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        ApplyConfiguration(connectionString);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ConfigureAppConfiguration((_, configuration) => ForgetTheDevelopersUserSecrets(configuration));
        builder.ConfigureTestServices(services =>
        {
            services.AddInMemoryModule();

            services.RemoveAll<ILoggerProvider>();
            services.AddSingleton<CapturedLogs>();
            services.AddSingleton<ILoggerProvider>(serviceProvider =>
                new CapturingLoggerProvider(serviceProvider.GetRequiredService<CapturedLogs>()));

            services.AddRecordedDomainEvents();

            services.AddSingleton<IStartupFilter, TestClientAddressStartupFilter>();

            services.PostConfigure<RateLimitingOptions>(options => options.Window = TimeSpan.FromHours(1));

            ExposeTheReasonATokenWasRefused(services);
            MailSettlement.InterceptTheMarker(services);

            services.AddSingleton<PasskeyCeremonyFailures>();
            services.Replace(ServiceDescriptor.Scoped<IPasskeyHandler<AppUser>, RecordingPasskeyHandler>());
        });
    }

    internal const string AuthFailureHeader = "X-Test-Auth-Failure";

    private static void ExposeTheReasonATokenWasRefused(IServiceCollection services) =>
        services.PostConfigure<JwtBearerOptions>(
            JwtBearerDefaults.AuthenticationScheme,
            options =>
            {
                var writeProblem = options.Events.OnChallenge;

                options.Events.OnChallenge = context =>
                {
                    if (context.AuthenticateFailure is { } failure)
                    {
                        context.Response.Headers[AuthFailureHeader] =
                            failure.Message.ReplaceLineEndings(" ");
                    }

                    return writeProblem(context);
                };
            });

    private static void ForgetTheDevelopersUserSecrets(IConfigurationBuilder configuration)
    {
        foreach (var secrets in configuration.Sources.OfType<JsonConfigurationSource>().Where(source => source.Path == "secrets.json").ToList())
        {
            configuration.Sources.Remove(secrets);
        }
    }

    private static void ApplyConfiguration(string connectionString)
    {
        var settings = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ConnectionStrings__" + DefaultConnectionString.Name] = connectionString,

            [$"{JwtOptions.SectionName}__Key"] = SigningKey,
            [$"{JwtOptions.SectionName}__Issuer"] = "Haversack.Api.IntegrationTests",
            [$"{JwtOptions.SectionName}__Audience"] = "Haversack.Client.IntegrationTests",
            [$"{JwtOptions.SectionName}__AccessTokenLifetimeInMinutes"] = "15",

            [$"{RefreshTokenOptions.SectionName}__LifetimeInDays"] = "7",

            [$"{IdentityPolicyOptions.SectionName}__PasswordRequiredLength"] =
                PasswordRequiredLength.ToString(CultureInfo.InvariantCulture),
            [$"{IdentityPolicyOptions.SectionName}__PasswordRequiredUniqueChars"] = "4",
            [$"{IdentityPolicyOptions.SectionName}__PasswordRequireDigit"] = "true",
            [$"{IdentityPolicyOptions.SectionName}__PasswordRequireLowercase"] = "true",
            [$"{IdentityPolicyOptions.SectionName}__PasswordRequireUppercase"] = "true",
            [$"{IdentityPolicyOptions.SectionName}__PasswordRequireNonAlphanumeric"] = "true",
            [$"{IdentityPolicyOptions.SectionName}__LockoutEnabled"] = "true",
            [$"{IdentityPolicyOptions.SectionName}__LockoutMaxFailedAccessAttempts"] =
                LockoutMaxFailedAccessAttempts.ToString(CultureInfo.InvariantCulture),
            [$"{IdentityPolicyOptions.SectionName}__LockoutDurationInMinutes"] = "15",
            [$"{IdentityPolicyOptions.SectionName}__RequireConfirmedEmail"] = "true",
            [$"{IdentityPolicyOptions.SectionName}__RequireUniqueEmail"] = "true",

            ["Email__Smtp__Host"] = "localhost",
            ["Email__Smtp__Port"] = "1025",
            ["Email__Smtp__Security"] = "None",
            ["Email__Smtp__AllowInsecureTransport"] = "false",
            [$"{EmailOptions.SectionName}__FromAddress"] = "no-reply@integration.test",
            [$"{EmailOptions.SectionName}__FromName"] = "Haversack (integration tests)",

            [$"{PasswordResetOptions.SectionName}__ResetPasswordUrl"] =
                "https://client.integration.test/reset-password",
            [$"{PasswordResetOptions.SectionName}__Subject"] = "Reset your password",

            [$"{EmailChangeOptions.SectionName}__ConfirmEmailChangeUrl"] =
                "https://client.integration.test/confirm-email-change",
            [$"{EmailChangeOptions.SectionName}__Subject"] = "Confirm your new email address",

            [$"{IdentitySeedOptions.SectionName}__Enabled"] = "false",

            [$"{PasskeyOptions.SectionName}__ServerDomain"] = PasskeyTestSupport.RpId,

            [$"{JobsOptions.SectionName}__Enabled"] = "false",

            ["Files__Storage__S3__BucketName"] = "haversack-integration-tests",

            ["Logging__LogLevel__Default"] = "Information",
            ["Logging__LogLevel__Microsoft.AspNetCore"] = "Warning",
            ["Logging__LogLevel__Microsoft.EntityFrameworkCore.Database.Command"] = "Warning",
        };

        foreach (var setting in settings)
        {
            Environment.SetEnvironmentVariable(setting.Key, setting.Value);
        }
    }
}

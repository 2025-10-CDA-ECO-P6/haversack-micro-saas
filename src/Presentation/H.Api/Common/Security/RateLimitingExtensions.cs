using Haversack.Presentation.Core.Http.Security;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace Haversack.Api.Common.Security;

public static class RateLimitingExtensions
{
    public const string Authentication = "authentication";

    internal static IServiceCollection AddApiRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddPerAddressRateLimiting(configuration);

        services.AddOptions<RateLimiterOptions>().Configure<IOptions<RateLimitingOptions>>(
            static (options, limits) => options.AddPolicy(
                Authentication,
                RateLimitingRegistration.FixedWindowPerAddress(limits.Value.AuthenticationPermitLimit, limits.Value.Window)));

        return services;
    }
}

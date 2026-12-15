using System.Security.Claims;
using Haversack.Application.Core.Common.Ports;
using Haversack.Domain.Core.Common.Primitives;
using Haversack.Infrastructure.Core.Common.Saving.Auditing;
using Haversack.Infrastructure.Core.Common.Saving.DomainEvents;
using Haversack.Presentation.Core.Common.Jobs;
using Haversack.Presentation.Core.Common.Security;

namespace Haversack.Api.Common.Security;

internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public UserId? UserId
    {
        get
        {
            string? subject = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(subject, out var claimed)
                ? Haversack.Domain.Core.Common.Primitives.UserId.CreateOptional(claimed)
                : null;
        }
    }
}

internal static class CurrentUserExtensions
{
    internal static IServiceCollection AddApiCallerIdentity(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddHttpContextAccessor();
        services.AddBackgroundScope();

        services.AddScoped<ICurrentUser>(static provider =>
            provider.GetRequiredService<BackgroundScope>().IsActive
                ? new NoCallerCurrentUser()
                : new CurrentUser(provider.GetRequiredService<IHttpContextAccessor>()));

        services.AddScoped<IAuditActor>(static provider =>
            provider.GetRequiredService<BackgroundScope>().IsActive
                ? new BackgroundAuditActor()
                : new CurrentUserAuditActor(provider.GetRequiredService<ICurrentUser>()));

        services.AddScoped<IChildScopeFactory, ApiChildScopeFactory>();

        return services;
    }
}

using System.Security.Claims;

namespace Haversack.Infrastructure.Auth.Common.Identity;

internal interface IAppUserDirectory
{
    Task<AppUser?> FindByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> DiscardPendingChangesAsync(AppUser user, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Claim>> GenerateClaimsAsync(AppUser user, CancellationToken cancellationToken = default);
}

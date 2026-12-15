using Haversack.Application.Auth.Features.Sessions.Ports.Sessions;
using Haversack.Infrastructure.Auth.Common.Contexts;
using Haversack.Infrastructure.Auth.Features.Sessions.Access.Tables;
using Haversack.Infrastructure.Core.Common.Saving;

namespace Haversack.Infrastructure.Auth.Features.Sessions.Adapters.Services;

internal sealed class SessionsService(
    IRefreshTokenFamilyTable families,
    IContextUnitOfWork<AuthDbContext> unitOfWork,
    TimeProvider timeProvider) : ISessionsService
{
    public async Task<IReadOnlyList<ActiveSession>> ListActiveAsync(
        Guid userId,
        CancellationToken cancellationToken = default) => await families.ListLiveAsync(userId, timeProvider.GetUtcNow(), cancellationToken);

    public async Task<bool> RevokeAsync(
        Guid userId,
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        bool ended = await families.EndAsync(userId, sessionId, timeProvider.GetUtcNow(), cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ended;
    }
}

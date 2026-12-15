using Haversack.Application.Auth.Features.Sessions.Ports.AccessTokens;

namespace Haversack.Infrastructure.Auth.Features.Sessions.Adapters.Services;

internal interface IFirstAccessTokenIssuer
{
    Task<IssuedAccessToken> IssueFirstAsync(
        Guid userId,
        Guid sessionId,
        DateTimeOffset signedInAt,
        CancellationToken cancellationToken = default);
}

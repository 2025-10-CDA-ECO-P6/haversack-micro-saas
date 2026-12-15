using Haversack.Application.Auth.Features.Accounts.Ports.Accounts;
using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventLog;
using Haversack.Application.Auth.Features.Sessions.Model.Errors;
using Haversack.Application.Auth.Features.Sessions.Ports.AccessTokens;
using Haversack.Application.Auth.Features.Sessions.Ports.CurrentSession;
using Haversack.Application.Auth.Features.Sessions.Ports.SessionTokens;
using Haversack.Application.Core.Common.Redaction;
using Haversack.Application.Core.Common.Results;
using Mediator;

namespace Haversack.Application.Auth.Features.Sessions.UseCases.Commands.RefreshAccessToken;

public sealed record RefreshAccessTokenCommand(string RefreshToken) : ICommand<Result<RefreshAccessTokenOutcome>>
{
    public override string ToString() =>
        RedactedMembers.Describe(
            nameof(RefreshAccessTokenCommand),
            (nameof(RefreshToken), RedactedMembers.Mark));
}

public sealed class RefreshAccessTokenCommandHandler(
    IAccountsService accounts,
    ISessionTokensService sessionTokens,
    IAccessTokenIssuer accessTokens,
    ISecurityEventLog securityEventLog,
    ICurrentSession currentSession) : ICommandHandler<RefreshAccessTokenCommand, Result<RefreshAccessTokenOutcome>>
{
    public async ValueTask<Result<RefreshAccessTokenOutcome>> Handle(
        RefreshAccessTokenCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var rotation = await sessionTokens.RotateRefreshTokenAsync(
            request.RefreshToken,
            currentSession.Client,
            cancellationToken);

        if (rotation is { IsReplay: true, UserId: { } replayedBy })
        {
            return await EndEverySessionAsync(replayedBy, SecurityEvent.RefreshTokenReplayDetected(replayedBy), cancellationToken);
        }

        if (rotation is not { Succeeded: true, UserId: { } userId, Token: { } refreshToken })
        {
            return Result.Failure<RefreshAccessTokenOutcome>(SessionsErrors.InvalidRefreshToken);
        }

        if (!await accounts.CanSignInAsync(userId, cancellationToken))
        {
            return await EndEverySessionAsync(userId, SecurityEvent.RefreshTokenRevoked(userId), cancellationToken);
        }

        var accessToken = await accessTokens.IssueAsync(userId, refreshToken.SessionId, cancellationToken);

        return Result.Success(new RefreshAccessTokenOutcome(
            accessToken.Value,
            accessToken.ExpiresAt,
            refreshToken.Value,
            refreshToken.ExpiresAt));
    }

    private async Task<Result<RefreshAccessTokenOutcome>> EndEverySessionAsync(
        Guid userId,
        SecurityEvent reason,
        CancellationToken cancellationToken)
    {
        await sessionTokens.RevokeAllRefreshTokensAsync(userId, cancellationToken: cancellationToken);
        await securityEventLog.RecordAsync(reason);

        return Result.Failure<RefreshAccessTokenOutcome>(SessionsErrors.InvalidRefreshToken);
    }
}

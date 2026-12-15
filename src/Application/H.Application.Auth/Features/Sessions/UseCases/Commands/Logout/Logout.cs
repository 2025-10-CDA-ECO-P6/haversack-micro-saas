using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventLog;
using Haversack.Application.Auth.Features.Sessions.Ports.SessionTokens;
using Haversack.Application.Core.Common.Redaction;
using Haversack.Application.Core.Common.Results;
using Mediator;

namespace Haversack.Application.Auth.Features.Sessions.UseCases.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken) : ICommand<Result>
{
    public override string ToString() =>
        RedactedMembers.Describe(
            nameof(LogoutCommand),
            (nameof(RefreshToken), RedactedMembers.Mark));
}

public sealed class LogoutCommandHandler(
    ISessionTokensService sessionTokens,
    ISecurityEventLog securityEventLog) : ICommandHandler<LogoutCommand, Result>
{
    public async ValueTask<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var userId = await sessionTokens.RevokeRefreshTokenAsync(request.RefreshToken, cancellationToken);

        if (userId is { } id)
        {
            await securityEventLog.RecordAsync(SecurityEvent.LoggedOut(id));
        }

        return Result.Success();
    }
}

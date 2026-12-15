using Haversack.Application.Auth.Common.Policies;
using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventLog;
using Haversack.Application.Auth.Features.Sessions.Ports.CurrentSession;
using Haversack.Application.Auth.Features.TwoFactor.Model.Errors;
using Haversack.Application.Auth.Features.TwoFactor.Ports.TwoFactor;
using Haversack.Application.Core.Common.Ports;
using Haversack.Application.Core.Common.Redaction;
using Haversack.Application.Core.Common.Results;
using Mediator;

namespace Haversack.Application.Auth.Features.TwoFactor.UseCases.Commands.DisableTwoFactor;

public sealed record DisableTwoFactorCommand(string? CurrentPassword, string? TwoFactorCode) : ICommand<Result>
{
    public override string ToString() =>
        RedactedMembers.Describe(
            nameof(DisableTwoFactorCommand),
            (nameof(CurrentPassword), RedactedMembers.Mark),
            (nameof(TwoFactorCode), RedactedMembers.Mark));
}

public sealed class DisableTwoFactorCommandHandler(
    ITwoFactorService twoFactor,
    ReAuthenticationPolicy reAuthentication,
    CredentialInvalidationPolicy credentialInvalidation,
    ISecurityEventLog securityEventLog,
    ICurrentUser currentUser,
    ICurrentSession currentSession) : ICommandHandler<DisableTwoFactorCommand, Result>
{
    public async ValueTask<Result> Handle(DisableTwoFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var callerId = currentUser.RequireUserId();

        if (callerId.IsFailure)
        {
            return callerId;
        }

        var userId = callerId.Value.Value;

        var proof = await reAuthentication.VerifyAsync(
            userId,
            request.CurrentPassword,
            request.TwoFactorCode,
            cancellationToken);

        return proof.IsFailure ? proof : await DisableAsync(userId, cancellationToken);
    }

    private async Task<Result> DisableAsync(Guid userId, CancellationToken cancellationToken)
    {
        var disabled = await twoFactor.DisableAsync(userId, cancellationToken);

        if (disabled is TwoFactorDisableStatus.NoSuchAccount)
        {
            return Result.Failure(CommonErrors.NotAuthenticated);
        }

        if (disabled is TwoFactorDisableStatus.Rejected)
        {
            return Result.Failure(TwoFactorErrors.TwoFactorDisableRejected);
        }

        await securityEventLog.RecordAsync(SecurityEvent.TwoFactorDisabled(userId));

        await credentialInvalidation.InvalidateOtherSessionsAsync(
            userId,
            currentSession.SessionId,
            cancellationToken);

        return Result.Success();
    }
}

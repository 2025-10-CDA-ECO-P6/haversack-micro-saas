using Haversack.Application.Auth.Common.Policies;
using Haversack.Application.Auth.Features.Passkeys.Model.Errors;
using Haversack.Application.Auth.Features.Passkeys.Ports.Passkeys;
using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventLog;
using Haversack.Application.Auth.Features.Sessions.Ports.CurrentSession;
using Haversack.Application.Core.Common.Ports;
using Haversack.Application.Core.Common.Redaction;
using Haversack.Application.Core.Common.Results;
using Mediator;

namespace Haversack.Application.Auth.Features.Passkeys.UseCases.Commands.RemovePasskey;

public sealed record RemovePasskeyCommand(
    byte[] CredentialId,
    string? CurrentPassword,
    string? TwoFactorCode) : ICommand<Result>
{
    public override string ToString() =>
        RedactedMembers.Describe(
            nameof(RemovePasskeyCommand),
            (nameof(CredentialId), CredentialId),
            (nameof(CurrentPassword), RedactedMembers.Mark),
            (nameof(TwoFactorCode), RedactedMembers.Mark));
}

public sealed class RemovePasskeyCommandHandler(
    IPasskeyService passkeys,
    ReAuthenticationPolicy reAuthentication,
    CredentialInvalidationPolicy credentialInvalidation,
    ISecurityEventLog securityEventLog,
    ICurrentUser currentUser,
    ICurrentSession currentSession) : ICommandHandler<RemovePasskeyCommand, Result>
{
    public async ValueTask<Result> Handle(RemovePasskeyCommand request, CancellationToken cancellationToken)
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

        return proof.IsFailure ? proof : await RemoveAsync(userId, request.CredentialId, cancellationToken);
    }

    private async Task<Result> RemoveAsync(Guid userId, byte[] credentialId, CancellationToken cancellationToken)
    {
        if (!await passkeys.RemoveAsync(userId, credentialId, cancellationToken))
        {
            return Result.Failure(PasskeysErrors.NoSuchPasskey);
        }

        await securityEventLog.RecordAsync(SecurityEvent.PasskeyRemoved(userId));

        await credentialInvalidation.InvalidateOtherSessionsAsync(
            userId,
            currentSession.SessionId,
            cancellationToken);

        return Result.Success();
    }
}

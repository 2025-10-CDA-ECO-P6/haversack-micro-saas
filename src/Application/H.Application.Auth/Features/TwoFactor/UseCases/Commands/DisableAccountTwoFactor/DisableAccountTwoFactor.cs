using Haversack.Application.Auth.Common.Policies;
using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventLog;
using Haversack.Application.Auth.Features.TwoFactor.Model.Errors;
using Haversack.Application.Auth.Features.TwoFactor.Ports.TwoFactor;
using Haversack.Application.Core.Common.Ports;
using Haversack.Application.Core.Common.Results;
using Mediator;

namespace Haversack.Application.Auth.Features.TwoFactor.UseCases.Commands.DisableAccountTwoFactor;

public sealed record DisableAccountTwoFactorCommand(Guid UserId) : ICommand<Result>;

public sealed class DisableAccountTwoFactorCommandHandler(
    ITwoFactorService twoFactor,
    CredentialInvalidationPolicy credentialInvalidation,
    ISecurityEventLog securityEventLog,
    ICurrentUser currentUser) : ICommandHandler<DisableAccountTwoFactorCommand, Result>
{
    public async ValueTask<Result> Handle(
        DisableAccountTwoFactorCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var callerId = currentUser.RequireUserId();

        if (callerId.IsFailure)
        {
            return callerId;
        }

        var guard = SelfAdministrationPolicy.EnsureNotSelf(
            callerId.Value.Value,
            request.UserId,
            TwoFactorErrors.CannotDisableOwnTwoFactor);

        if (guard.IsFailure)
        {
            return guard;
        }

        var disabled = await twoFactor.DisableAsync(request.UserId, cancellationToken);

        if (disabled is not TwoFactorDisableStatus.Disabled)
        {
            return Result.Failure(ToError(disabled));
        }

        await credentialInvalidation.InvalidateAsync(request.UserId, cancellationToken);
        await securityEventLog.RecordAsync(SecurityEvent.TwoFactorDisabledByAdministrator(request.UserId));

        return Result.Success();
    }

    private static Error ToError(TwoFactorDisableStatus status) => status switch
    {
        TwoFactorDisableStatus.NoSuchAccount => TwoFactorErrors.NoSuchAccount,
        _ => TwoFactorErrors.TwoFactorAdministrativeDisableRejected,
    };
}

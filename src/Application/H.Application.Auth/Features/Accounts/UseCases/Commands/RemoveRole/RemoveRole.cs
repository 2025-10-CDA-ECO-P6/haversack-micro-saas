using Haversack.Application.Auth.Common.Policies;
using Haversack.Application.Auth.Features.Accounts.Model.Errors;
using Haversack.Application.Auth.Features.Accounts.Ports.AccountAdministration;
using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventLog;
using Haversack.Application.Core.Common.Ports;
using Haversack.Application.Core.Common.Results;
using Mediator;

namespace Haversack.Application.Auth.Features.Accounts.UseCases.Commands.RemoveRole;

public sealed record RemoveRoleCommand(Guid UserId, string Role) : ICommand<Result>;

public sealed class RemoveRoleCommandHandler(
    IAccountAdministrationService administration,
    CredentialInvalidationPolicy credentialInvalidation,
    ISecurityEventLog securityEventLog,
    ICurrentUser currentUser) : ICommandHandler<RemoveRoleCommand, Result>
{
    public async ValueTask<Result> Handle(RemoveRoleCommand request, CancellationToken cancellationToken)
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
            AccountsErrors.CannotRemoveOwnRole);

        if (guard.IsFailure)
        {
            return guard;
        }

        var change = await administration.RevokeRoleAsync(request.UserId, request.Role, cancellationToken);

        if (change.Status is not AccountAdministrationStatus.Applied)
        {
            return Result.Failure(ToError(change));
        }

        await credentialInvalidation.InvalidateAsync(request.UserId, cancellationToken);
        await securityEventLog.RecordAsync(SecurityEvent.RoleRevoked(request.UserId, request.Role));

        return Result.Success();
    }

    private static Error ToError(AccountAdministrationOutcome change) => change.Status switch
    {
        AccountAdministrationStatus.NoSuchAccount => AccountsErrors.NoSuchAccount,
        _ => AccountsErrors.RoleAssignmentRejected(
            change.RejectionMessage ?? "The role could not be revoked."),
    };
}

using Haversack.Application.Auth.Common.Policies;
using Haversack.Application.Auth.Features.Accounts.Model.Errors;
using Haversack.Application.Auth.Features.Accounts.Ports.AccountAdministration;
using Haversack.Application.Core.Common.Ports;
using Haversack.Application.Core.Common.Results;
using Mediator;

namespace Haversack.Application.Auth.Features.Accounts.UseCases.Commands.DeleteAccount;

public sealed record DeleteAccountCommand(Guid UserId) : ICommand<Result>;

public sealed class DeleteAccountCommandHandler(
    IAccountAdministrationService administration,
    AccountDeletionPolicy deletion,
    ICurrentUser currentUser) : ICommandHandler<DeleteAccountCommand, Result>
{
    public async ValueTask<Result> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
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
            AccountsErrors.CannotDeleteOwnAccount);

        if (guard.IsFailure)
        {
            return guard;
        }

        var outcome = await administration.DeleteAsync(request.UserId, cancellationToken);

        if (outcome.Status is not AccountAdministrationStatus.Applied)
        {
            return Result.Failure(ToError(outcome.Status));
        }

        await deletion.AnnounceAsync(request.UserId, cancellationToken);

        return Result.Success();
    }

    private static Error ToError(AccountAdministrationStatus status) => status switch
    {
        AccountAdministrationStatus.NoSuchAccount => AccountsErrors.NoSuchAccount,
        _ => AccountsErrors.AccountDeletionRejected,
    };
}

using Haversack.Application.Auth.Features.Accounts.Ports.Accounts;
using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventLog;
using Haversack.Application.Auth.Features.Sessions.Ports.CurrentSession;
using Haversack.Application.Auth.Features.Sessions.Ports.SessionTokens;
using Haversack.Application.Auth.Features.TwoFactor.Model.Errors;
using Haversack.Application.Auth.Features.TwoFactor.Ports.TwoFactor;
using Haversack.Application.Core.Common.Redaction;
using Haversack.Application.Core.Common.Results;
using Mediator;

namespace Haversack.Application.Auth.Features.TwoFactor.UseCases.Commands.VerifyTwoFactor;

public sealed record VerifyTwoFactorCommand(string ChallengeToken, string Code) : ICommand<Result<LoginOutcome>>
{
    public override string ToString() =>
        RedactedMembers.Describe(
            nameof(VerifyTwoFactorCommand),
            (nameof(ChallengeToken), RedactedMembers.Mark),
            (nameof(Code), RedactedMembers.Mark));
}

public sealed class VerifyTwoFactorCommandHandler(
    ITwoFactorService twoFactor,
    IAccountsService accounts,
    ISessionTokensService sessionTokens,
    ISecurityEventLog securityEventLog,
    ICurrentSession currentSession) : ICommandHandler<VerifyTwoFactorCommand, Result<LoginOutcome>>
{
    public async ValueTask<Result<LoginOutcome>> Handle(
        VerifyTwoFactorCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var redemption = await twoFactor.RedeemChallengeAsync(request.ChallengeToken, request.Code, cancellationToken);

        if (redemption is not { Status: TwoFactorRedemptionStatus.Verified, Account: { } account })
        {
            await RecordRefusalAsync(redemption);

            return Result.Failure<LoginOutcome>(TwoFactorErrors.InvalidTwoFactorChallenge);
        }

        if (!await accounts.CanSignInAsync(account.UserId, cancellationToken))
        {
            return Result.Failure<LoginOutcome>(TwoFactorErrors.InvalidTwoFactorChallenge);
        }

        await securityEventLog.RecordAsync(SecurityEvent.LoginSucceeded(account.UserId));

        if (redemption.UsedRecoveryCode)
        {
            await securityEventLog.RecordAsync(SecurityEvent.RecoveryCodeRedeemed(account.UserId));
        }

        return Result.Success<LoginOutcome>(
            await sessionTokens.StartSessionAsync(account, currentSession.Client, cancellationToken));
    }

    private async Task RecordRefusalAsync(TwoFactorRedemptionOutcome redemption)
    {
        switch (redemption)
        {
            case { Status: TwoFactorRedemptionStatus.LockedOut, Account: { } lockedOut }:
                await securityEventLog.RecordAsync(SecurityEvent.AccountLockedOut(lockedOut.UserId));
                break;

            case { Status: TwoFactorRedemptionStatus.InvalidCode, Account: { } failed }:
                await securityEventLog.RecordAsync(SecurityEvent.TwoFactorChallengeFailed(failed.UserId));
                break;
        }
    }
}

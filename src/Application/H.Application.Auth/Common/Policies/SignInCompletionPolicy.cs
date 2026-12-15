using Haversack.Application.Auth.Features.Accounts.Ports.Accounts;
using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventLog;
using Haversack.Application.Auth.Features.Sessions.Ports.CurrentSession;
using Haversack.Application.Auth.Features.Sessions.Ports.SessionTokens;
using Haversack.Application.Auth.Features.TwoFactor.Ports.TwoFactor;

namespace Haversack.Application.Auth.Common.Policies;

public sealed class SignInCompletionPolicy(
    IAccountsService accounts,
    ITwoFactorService twoFactor,
    ISessionTokensService sessionTokens,
    ISecurityEventLog securityEventLog,
    ICurrentSession currentSession)
{
    public async Task<LoginOutcome?> CompleteAsync(
        AccountIdentity account,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);

        if (!await accounts.CanSignInAsync(account.UserId, cancellationToken))
        {
            await securityEventLog.RecordAsync(
                SecurityEvent.AuthenticationFailed(account.UserId, CredentialCheckStatus.LockedOut));

            return null;
        }

        if (account.TwoFactorEnabled)
        {
            var challenge = await twoFactor.IssueChallengeAsync(account.UserId, cancellationToken);

            return new LoginOutcome.TwoFactorRequired(challenge.ChallengeToken);
        }

        await securityEventLog.RecordAsync(SecurityEvent.LoginSucceeded(account.UserId));

        return await sessionTokens.StartSessionAsync(account, currentSession.Client, cancellationToken);
    }
}

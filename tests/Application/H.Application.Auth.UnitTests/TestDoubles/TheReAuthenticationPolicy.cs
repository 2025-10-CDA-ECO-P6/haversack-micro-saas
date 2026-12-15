using Haversack.Application.Auth.Common.Policies;
using Haversack.Application.Auth.Features.Accounts.Ports.Accounts;
using Haversack.Application.Auth.Features.Accounts.Ports.ReAuthentication;
using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventLog;
using Haversack.Application.Auth.Features.Sessions.Ports.CurrentSession;
using Haversack.Application.Auth.Features.TwoFactor.Ports.TwoFactor;
using NSubstitute;

namespace Haversack.Application.Auth.UnitTests.TestDoubles;

internal static class TheReAuthenticationPolicy
{
    public const string Password = "the password";

    public static ReAuthenticationPolicy OverAPasswordAccount(Guid userId, IAccountsService? accounts = null)
    {
        accounts ??= Substitute.For<IAccountsService>();
        accounts.FindProfileAsync(userId, Arg.Any<CancellationToken>())
            .Returns(new UserProfile(
                userId,
                "someone@example.com",
                EmailConfirmed: true,
                [],
                TheClock.DefaultInstant,
                TwoFactorEnabled: false,
                HasPassword: true));

        var reAuthentication = Substitute.For<IReAuthenticationService>();
        reAuthentication.VerifyPasswordAsync(userId, Password, Arg.Any<CancellationToken>())
            .Returns(ReAuthenticationStatus.Verified);

        return new ReAuthenticationPolicy(
            accounts,
            reAuthentication,
            Substitute.For<ITwoFactorService>(),
            Substitute.For<ISecurityEventLog>(),
            Substitute.For<ICurrentSession>(),
            TheClock.Start());
    }
}

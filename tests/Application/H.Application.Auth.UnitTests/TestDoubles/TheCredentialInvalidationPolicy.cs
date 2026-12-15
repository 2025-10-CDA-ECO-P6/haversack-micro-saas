using Haversack.Application.Auth.Common.Policies;
using Haversack.Application.Auth.Features.Accounts.Ports.SecurityStamps;
using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventLog;
using Haversack.Application.Auth.Features.Sessions.Ports.SessionTokens;
using NSubstitute;

namespace Haversack.Application.Auth.UnitTests.TestDoubles;

internal static class TheCredentialInvalidationPolicy
{
    public static CredentialInvalidationPolicy Over(
        ISessionTokensService sessionTokens,
        ISecurityEventLog securityEventLog,
        ISecurityStampService? securityStamps = null)
    {
        if (securityStamps is null)
        {
            securityStamps = Substitute.For<ISecurityStampService>();
            securityStamps.RotateAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(true);
        }

        return new(securityStamps, sessionTokens, securityEventLog);
    }
}

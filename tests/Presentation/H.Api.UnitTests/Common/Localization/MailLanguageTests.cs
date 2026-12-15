using Haversack.Api.UnitTests.TestSupport;
using Haversack.Application.Auth.Features.Accounts.Ports.AccountEmails;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Haversack.Api.UnitTests.Common.Localization;

public sealed class MailLanguageTests
{
    private static CancellationToken TestToken => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("en", "fr-CA, en;q=0.5", "Vous avez déjà un compte")]
    [InlineData("fr", "en", "You already have an account")]
    [InlineData("fr", null, "Vous avez déjà un compte")]
    [InlineData("fr", "*, fr_CA", "Vous avez déjà un compte")]
    public async Task AnAccountMail_IsWrittenInTheRequestsLanguage_OrTheConfiguredOne(
        string defaultCulture,
        string? acceptLanguage,
        string subject)
    {
        await using var host = LanguageHost.Build(defaultCulture);
        await using var request = host.RequestScope(acceptLanguage);

        var mail = request.ServiceProvider.GetRequiredService<IAccountEmailFactory>()
            .CreateAlreadyRegistered("someone@example.test");

        mail.Subject.ShouldBe(subject);
    }
}

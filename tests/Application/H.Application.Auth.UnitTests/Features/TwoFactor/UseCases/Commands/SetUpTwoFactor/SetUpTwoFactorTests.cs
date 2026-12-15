using Haversack.Application.Auth.Features.TwoFactor.Ports.TwoFactor;
using Haversack.Application.Auth.Features.TwoFactor.UseCases.Commands.SetUpTwoFactor;
using Haversack.Application.Auth.UnitTests.TestDoubles;
using Haversack.Application.Core.Common.Ports;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Haversack.Application.Auth.UnitTests.Features.TwoFactor.UseCases.Commands.SetUpTwoFactor;

public sealed class SetUpTwoFactorTests
{
    private static readonly Guid _callerId = Guid.CreateVersion7();

    private readonly ITwoFactorService _twoFactor = Substitute.For<ITwoFactorService>();

    private static CancellationToken TestToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task AnAnonymousCaller_IsRefused()
    {
        var result = await UseCaseFor(StubCurrentUser.Anonymous).Handle(new SetUpTwoFactorCommand(), TestToken);

        result.IsFailure.ShouldBeTrue();
        result.Error!.Code.ShouldBe("auth.required");
        _twoFactor.ReceivedCalls().ShouldBeEmpty();
    }

    [Fact]
    public async Task AFreshEnrollment_AnswersWithTheSharedKeyAndTheAuthenticatorUri()
    {
        _twoFactor.BeginSetupAsync(_callerId, Arg.Any<CancellationToken>())
            .Returns(TwoFactorSetupOutcome.Started(
                "ABCDEFGH",
                "otpauth://totp/Haversack:someone@example.com?secret=ABCDEFGH&issuer=Haversack&digits=6"));

        var result = await UseCase().Handle(new SetUpTwoFactorCommand(), TestToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.SharedKey.ShouldBe("ABCDEFGH");
        result.Value.AuthenticatorUri.ShouldBe(
            "otpauth://totp/Haversack:someone@example.com?secret=ABCDEFGH&issuer=Haversack&digits=6");
    }

    [Fact]
    public async Task AnAlreadyEnabledAccount_IsRefused()
    {
        _twoFactor.BeginSetupAsync(_callerId, Arg.Any<CancellationToken>()).Returns(TwoFactorSetupOutcome.AlreadyEnabled);

        var result = await UseCase().Handle(new SetUpTwoFactorCommand(), TestToken);

        result.IsFailure.ShouldBeTrue();
        result.Error!.Code.ShouldBe("auth.twoFactor.alreadyEnabled");
    }

    [Fact]
    public async Task AnAccountThatNoLongerExists_IsAnsweredAsUnauthenticated()
    {
        _twoFactor.BeginSetupAsync(_callerId, Arg.Any<CancellationToken>()).Returns(TwoFactorSetupOutcome.NoSuchAccount);

        var result = await UseCase().Handle(new SetUpTwoFactorCommand(), TestToken);

        result.IsFailure.ShouldBeTrue();
        result.Error!.Code.ShouldBe("auth.required");
    }

    [Fact]
    public async Task AStoreRefusal_IsReportedAsSuch()
    {
        _twoFactor.BeginSetupAsync(_callerId, Arg.Any<CancellationToken>()).Returns(TwoFactorSetupOutcome.Rejected);

        var result = await UseCase().Handle(new SetUpTwoFactorCommand(), TestToken);

        result.IsFailure.ShouldBeTrue();
        result.Error!.Code.ShouldBe("auth.twoFactor.setupRejected");
    }

    private SetUpTwoFactorCommandHandler UseCaseFor(ICurrentUser currentUser) => new(_twoFactor, currentUser);

    private SetUpTwoFactorCommandHandler UseCase() => UseCaseFor(StubCurrentUser.WithId(_callerId));
}

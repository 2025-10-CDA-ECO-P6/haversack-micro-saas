using Haversack.Application.Core.Common.Redaction;

namespace Haversack.Application.Auth.Features.TwoFactor.UseCases.Commands.ConfirmTwoFactorSetup;

public sealed record ConfirmTwoFactorSetupOutcome(IReadOnlyList<string> RecoveryCodes)
{
    public override string ToString() =>
        RedactedMembers.Describe(
            nameof(ConfirmTwoFactorSetupOutcome),
            (nameof(RecoveryCodes), RedactedMembers.Mark));
}

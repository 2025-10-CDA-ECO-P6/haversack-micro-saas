using FluentValidation;
using Haversack.Application.Auth.Common.Policies;

namespace Haversack.Application.Auth.Features.TwoFactor.UseCases.Commands.DisableTwoFactor;

public sealed class DisableTwoFactorCommandValidator : AbstractValidator<DisableTwoFactorCommand>
{
    public DisableTwoFactorCommandValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .MaximumLength(PasswordInputPolicy.MaximumLength)
            .When(x => x.CurrentPassword is not null);

        RuleFor(x => x.TwoFactorCode)
            .MaximumLength(ReAuthenticationPolicy.TwoFactorCodeMaximumLength)
            .When(x => x.TwoFactorCode is not null);
    }
}

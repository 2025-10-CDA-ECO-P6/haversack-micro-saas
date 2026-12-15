using FluentValidation;
using Haversack.Application.Auth.Common.Policies;

namespace Haversack.Application.Auth.Features.Passkeys.UseCases.Commands.RemovePasskey;

public sealed class RemovePasskeyCommandValidator : AbstractValidator<RemovePasskeyCommand>
{
    public RemovePasskeyCommandValidator()
    {
        RuleFor(x => x.CredentialId).NotEmpty();

        RuleFor(x => x.CurrentPassword)
            .MaximumLength(PasswordInputPolicy.MaximumLength)
            .When(x => x.CurrentPassword is not null);

        RuleFor(x => x.TwoFactorCode)
            .MaximumLength(ReAuthenticationPolicy.TwoFactorCodeMaximumLength)
            .When(x => x.TwoFactorCode is not null);
    }
}

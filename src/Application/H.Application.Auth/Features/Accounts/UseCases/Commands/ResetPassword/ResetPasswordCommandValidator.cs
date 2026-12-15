using FluentValidation;
using Haversack.Application.Auth.Common.Policies;

namespace Haversack.Application.Auth.Features.Accounts.UseCases.Commands.ResetPassword;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required.");
        RuleFor(x => x.Token).NotEmpty().WithMessage("Reset token is required.");
        RuleFor(x => x.NewPassword).WithinPasswordInputPolicy();
    }
}

using FluentValidation;
using Haversack.Application.Auth.Common.Policies;

namespace Haversack.Application.Auth.Features.Accounts.UseCases.Commands.ChangePassword;

public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("Current password is required.");
        RuleFor(x => x.NewPassword).WithinPasswordInputPolicy();
    }
}

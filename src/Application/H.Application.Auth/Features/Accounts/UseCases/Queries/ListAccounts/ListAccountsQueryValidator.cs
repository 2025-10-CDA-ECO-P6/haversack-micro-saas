using FluentValidation;
using Haversack.Application.Auth.Features.Accounts.Model.Policies;

namespace Haversack.Application.Auth.Features.Accounts.UseCases.Queries.ListAccounts;

public sealed class ListAccountsQueryValidator : AbstractValidator<ListAccountsQuery>
{
    public ListAccountsQueryValidator() =>
        RuleFor(x => x.Email).MaximumLength(AccountCollectionPolicy.MaxEmailPrefixLength);
}

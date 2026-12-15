using Haversack.Application.Auth.Features.Accounts.Ports.Accounts;

namespace Haversack.Application.Auth.Features.ExternalLogins.Ports.ExternalLogins;

public sealed record LocalAccountMatch(AccountIdentity Account, bool EmailConfirmed);

using Haversack.Application.Core.Common.Ports;

namespace Haversack.Application.Auth.Features.Accounts.Ports.AccountEmails;

public interface IAccountEmailFactory
{
    EmailMessage CreateRegistrationCode(string code, string? language = null);

    EmailMessage CreatePasswordReset(string email, string token);

    EmailMessage CreateEmailChange(string newEmail, string token);

    EmailMessage CreateAlreadyRegistered(string email, string? language = null);

    EmailMessage CreateAddressChanged(DateTimeOffset changedAt);
}

using Haversack.Application.Core.Common.Redaction;

namespace Haversack.Api.Features.Auth.Contracts.Requests;

public sealed record LoginRequest(string Email, string Password)
{
    public override string ToString() =>
        RedactedMembers.Describe(
            nameof(LoginRequest),
            (nameof(Email), Email),
            (nameof(Password), RedactedMembers.Mark));
}

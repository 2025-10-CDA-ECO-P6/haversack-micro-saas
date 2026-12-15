using Haversack.Application.Core.Common.Redaction;

namespace Haversack.Application.Auth.Features.Sessions.Ports.AccessTokens;

public sealed record IssuedAccessToken(string Value, DateTimeOffset ExpiresAt)
{
    public override string ToString() =>
        RedactedMembers.Describe(
            nameof(IssuedAccessToken),
            (nameof(Value), RedactedMembers.Mark),
            (nameof(ExpiresAt), ExpiresAt));
}

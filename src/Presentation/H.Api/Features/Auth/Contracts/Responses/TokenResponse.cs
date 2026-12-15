using System.Text.Json.Serialization;
using Haversack.Application.Core.Common.Redaction;

namespace Haversack.Api.Features.Auth.Contracts.Responses;

/// <summary>One token pair, in the same shape from sign-in and from refresh.</summary>
/// <param name="RefreshToken">The raw secret, returned once and never persisted in this form.</param>
public sealed record TokenResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt)
{
    public override string ToString() =>
        RedactedMembers.Describe(
            nameof(TokenResponse),
            (nameof(AccessToken), RedactedMembers.Mark),
            (nameof(AccessTokenExpiresAt), AccessTokenExpiresAt),
            (nameof(RefreshToken), RedactedMembers.Mark),
            (nameof(RefreshTokenExpiresAt), RefreshTokenExpiresAt));
}

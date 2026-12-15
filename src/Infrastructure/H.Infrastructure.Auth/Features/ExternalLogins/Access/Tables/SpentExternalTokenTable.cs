using Haversack.Infrastructure.Auth.Common.Contexts;
using Haversack.Infrastructure.Auth.Features.ExternalLogins.Rows.Models;
using Microsoft.EntityFrameworkCore;

namespace Haversack.Infrastructure.Auth.Features.ExternalLogins.Access.Tables;

internal sealed class SpentExternalTokenTable(AuthDbContext context, DbContextOptions<AuthDbContext> options)
    : ISpentExternalTokenTable
{
    public Task<bool> TrySpendAsync(
        string tokenHash,
        DateTimeOffset expiresAt,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

        return SingleUseLedger.TryRecordAsync(
            options,
            new SpentExternalTokenRecord { TokenHash = tokenHash, ExpiresAt = expiresAt },
            cancellationToken);
    }

    public async Task<int> PurgeExpiredAsync(DateTimeOffset cutoff, CancellationToken cancellationToken = default) =>
        await context.Set<SpentExternalTokenRecord>()
            .Where(token => token.ExpiresAt <= cutoff)
            .ExecuteDeleteAsync(cancellationToken);
}

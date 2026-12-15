using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventQueries;
using Haversack.Application.Core.Common.Collections;
using Haversack.Application.Core.Common.Results;
using Haversack.Infrastructure.Auth.Common.Contexts;
using Haversack.Infrastructure.Auth.Features.SecurityEvents.Rows.Models;
using Microsoft.EntityFrameworkCore;

namespace Haversack.Infrastructure.Auth.Features.SecurityEvents.Access.Queries;

internal sealed class SecurityEventQueries(AuthDbContext context) : ISecurityEventQueries
{
    public async Task<PagedResult<SecurityEventEntry>> GetForUserAsync(
        Guid userId,
        PageRequest paging,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(paging);

        var owned = context.Set<SecurityEventRecord>().AsNoTracking().Where(securityEvent => securityEvent.UserId == userId);

        int totalCount = await owned.CountAsync(cancellationToken);
        int page = paging.Page ?? 1;

        var items = await owned
            .OrderByDescending(securityEvent => securityEvent.OccurredAt)
            .ThenByDescending(securityEvent => securityEvent.Id)
            .Skip((page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .Select(securityEvent => new SecurityEventEntry(
                securityEvent.Id,
                securityEvent.Kind,
                securityEvent.OccurredAt,
                securityEvent.IpAddress,
                securityEvent.UserAgent,
                securityEvent.Detail))
            .ToListAsync(cancellationToken);

        return PagedResult.Offset(items, page, paging.PageSize, totalCount);
    }
}

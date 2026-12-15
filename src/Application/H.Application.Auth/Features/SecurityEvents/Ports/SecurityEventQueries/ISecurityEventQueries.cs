using Haversack.Application.Core.Common.Collections;
using Haversack.Application.Core.Common.Results;

namespace Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventQueries;

public interface ISecurityEventQueries
{
    Task<PagedResult<SecurityEventEntry>> GetForUserAsync(
        Guid userId,
        PageRequest paging,
        CancellationToken cancellationToken = default);
}

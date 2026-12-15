using Haversack.Application.Core.Common.Collections;
using Haversack.Application.Core.Common.Results;

namespace Haversack.Application.Auth.Features.Accounts.Ports.AccountQueries;

public interface IAccountQueries
{
    Task<PagedResult<AccountSummary>> ListAsync(
        string? emailPrefix,
        PageRequest paging,
        CancellationToken cancellationToken = default);
}

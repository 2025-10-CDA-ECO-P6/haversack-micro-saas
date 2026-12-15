using Haversack.Application.Core.Common.Collections;
using Haversack.Application.Core.Common.Concurrency;
using Haversack.Application.Core.Common.Results;
using Haversack.Application.Features.Files.Model.Dtos;
using Haversack.Domain.Core.Common.Primitives;
using Haversack.Domain.Features.Files.Model.ValueObjects;

namespace Haversack.Application.Features.Files.Ports.StoredFileQueries;

public interface IStoredFileQueries
{
    Task<PagedResult<StoredFileDto>> GetForOwnerAsync(
        UserId ownerId,
        FeaturePageRequest<StoredFileFilter> request,
        CancellationToken cancellationToken = default);

    Task<Versioned<StoredFileDto>?> GetDetailAsync(
        Guid id,
        UserId ownerId,
        CancellationToken cancellationToken = default);

    Task<OwnerStorageUsage> GetUsageForOwnerAsync(
        UserId ownerId,
        FileCategory category,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetLiveObjectKeysAsync(
        IReadOnlyList<string> candidateObjectKeys,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserId>> ListDataOwnerIdsAsync(
        UserId? after,
        int limit,
        CancellationToken cancellationToken = default);
}

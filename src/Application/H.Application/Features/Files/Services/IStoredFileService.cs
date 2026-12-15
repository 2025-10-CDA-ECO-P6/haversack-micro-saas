using Haversack.Application.Core.Common.Concurrency;
using Haversack.Application.Core.Common.Results;
using Haversack.Domain.Features.Files.Model.Entities;

namespace Haversack.Application.Features.Files.Services;

public interface IStoredFileService
{
    Task<Result<StoredFile>> LoadOwnedAsync(
        Guid storedFileId,
        VersionPrecondition? precondition,
        CancellationToken cancellationToken = default);

    Task<Result<StoredFile>> LoadReadableAsync(Guid storedFileId, CancellationToken cancellationToken = default);
}

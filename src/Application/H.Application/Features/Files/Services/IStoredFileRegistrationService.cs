using Haversack.Application.Core.Common.Results;
using Haversack.Domain.Core.Common.Primitives;
using Haversack.Domain.Features.Files.Model.Entities;
using Haversack.Domain.Features.Files.Model.ValueObjects;

namespace Haversack.Application.Features.Files.Services;

public interface IStoredFileRegistrationService
{
    Task<Result<StoredFile>> RegisterAsync(
        UserId owner,
        FileCategory category,
        string name,
        string mediaType,
        long sizeInBytes,
        string checksum,
        CancellationToken cancellationToken = default);

    Task WithdrawAsync(StoredFile storedFile, CancellationToken cancellationToken = default);
}

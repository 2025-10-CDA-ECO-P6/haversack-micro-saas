using Haversack.Application.Core.Common.Results;
using Haversack.Domain.Features.Files.Model.Entities;

namespace Haversack.Application.Features.Files.Services;

public interface IStoredFileDepositService
{
    Task<Result> ConfirmAsync(StoredFile storedFile, CancellationToken cancellationToken = default);
}

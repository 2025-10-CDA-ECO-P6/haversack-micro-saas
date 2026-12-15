using Haversack.Application.Features.Files.Model.Policies;
using Haversack.Application.Features.Files.Ports.FileContentScanner;
using Haversack.Domain.Features.Files.Model.Entities;

namespace Haversack.Application.Features.Files.Services;

public interface IDepositedFileInspectionService
{
    Task<(ContentDecision Verdict, FileScanOutcome? Scan)> InspectAsync(
        StoredFile storedFile,
        CancellationToken cancellationToken = default);
}

using Haversack.Domain.Core.Common.Primitives;
namespace Haversack.Application.Features.Files.Ports.StoredFileTagQueries;

public interface IStoredFileTagQueries
{
    Task<IReadOnlyList<string>> GetUsedTagsForOwnerAsync(
        UserId ownerId,
        CancellationToken cancellationToken = default);
}

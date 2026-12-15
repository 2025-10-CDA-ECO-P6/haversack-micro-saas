using Haversack.Application.Features.Files.Ports.StoredFileTagQueries;
using Haversack.Domain.Core.Common.Primitives;
using Haversack.Infrastructure.Persistence.Common.Contexts;
using Haversack.Infrastructure.Persistence.Features.Files.Rows.Models;
using Microsoft.EntityFrameworkCore;

namespace Haversack.Infrastructure.Persistence.Features.Files.Access.Queries;

internal sealed class StoredFileTagQueries(AppDbContext context) : IStoredFileTagQueries
{
    public async Task<IReadOnlyList<string>> GetUsedTagsForOwnerAsync(
        UserId ownerId,
        CancellationToken cancellationToken = default) =>
        await context.Set<StoredFileRecord>()
            .AsNoTracking()
            .Where(file => file.OwnerId == ownerId.Value)
            .SelectMany(file => file.Tags)
            .Select(tag => tag.Value)
            .Distinct()
            .OrderBy(value => value)
            .ToListAsync(cancellationToken);
}

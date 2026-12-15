using Haversack.Domain.Features.Files.Model.Entities;
using Haversack.Infrastructure.Core.Common.Saving.Tracking;
using Haversack.Infrastructure.Persistence.Features.Files.Rows.Mapping;
using Haversack.Infrastructure.Persistence.Features.Files.Rows.Models;

namespace Haversack.Infrastructure.Persistence.Features.Files.Rows.Tracking;

internal sealed class StoredFileTracker(IStoredFileMapper mapper)
    : AggregateTracker<StoredFile, StoredFileRecord>(record => record.Version, mapper.WriteTo);

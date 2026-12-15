using Haversack.Domain.Core.Common.Events;
using Haversack.Domain.Core.Common.Primitives;
using Haversack.Domain.Features.Files.Model.ValueObjects;

namespace Haversack.Domain.Features.Files.Model.Events;

public sealed record StoredFileDeletedDomainEvent(
    Guid StoredFileId,
    UserId OwnerId,
    ObjectKey ObjectKey,
    bool OwnerDeleted,
    DateTimeOffset OccurredOn) : IDomainEvent;

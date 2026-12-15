using Haversack.Domain.Core.Common.Events;
using Haversack.Domain.Core.Common.Primitives;
using Haversack.Domain.Features.Files.Model.ValueObjects;

namespace Haversack.Domain.Features.Files.Model.Events;

public sealed record StoredFileQuarantinedDomainEvent(
    Guid StoredFileId,
    UserId OwnerId,
    ObjectKey ObjectKey,
    DateTimeOffset OccurredOn) : IDomainEvent;

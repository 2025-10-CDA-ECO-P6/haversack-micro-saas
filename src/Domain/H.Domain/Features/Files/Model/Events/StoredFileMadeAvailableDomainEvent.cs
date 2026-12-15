using Haversack.Domain.Core.Common.Events;
using Haversack.Domain.Core.Common.Primitives;
using Haversack.Domain.Features.Files.Model.ValueObjects;

namespace Haversack.Domain.Features.Files.Model.Events;

public sealed record StoredFileMadeAvailableDomainEvent(
    Guid StoredFileId,
    UserId OwnerId,
    ObjectKey ObjectKey,
    DeclaredMediaType DeclaredMediaType,
    DateTimeOffset OccurredOn) : IDomainEvent;

using Haversack.Domain.Core.Common.Events;
using Haversack.Domain.Core.Common.Primitives;

namespace Haversack.Application.Core.Common.Events;

public sealed record UserAccountDeleted(UserId UserId, DateTimeOffset OccurredAt) : IDomainEvent
{
    public DateTimeOffset OccurredOn => OccurredAt;
}

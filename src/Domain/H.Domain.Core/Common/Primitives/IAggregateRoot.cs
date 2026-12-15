using Haversack.Domain.Core.Common.Events;

namespace Haversack.Domain.Core.Common.Primitives;

public interface IAggregateRoot
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    void ClearDomainEvents();
}

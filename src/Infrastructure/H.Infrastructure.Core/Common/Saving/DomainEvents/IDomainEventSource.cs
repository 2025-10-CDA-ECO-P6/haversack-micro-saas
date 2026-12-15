using Haversack.Domain.Core.Common.Events;
using Haversack.Infrastructure.Core.Common.Saving.Tracking;

namespace Haversack.Infrastructure.Core.Common.Saving.DomainEvents;

public interface IDomainEventSource : IStagedOnContext
{
    IReadOnlyCollection<IDomainEvent> DrainDomainEvents();

    void Restore(IEnumerable<IDomainEvent> domainEvents);
}

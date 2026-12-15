using Haversack.Domain.Core.Common.Events;

namespace Haversack.Infrastructure.Core.Common.Saving.DomainEvents;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
}

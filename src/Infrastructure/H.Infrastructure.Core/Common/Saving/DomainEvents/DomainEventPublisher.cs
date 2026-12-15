using Haversack.Application.Core.Common.Ports;
using Haversack.Domain.Core.Common.Events;

namespace Haversack.Infrastructure.Core.Common.Saving.DomainEvents;

internal sealed class DomainEventPublisher(IDomainEventDispatcher dispatcher) : IDomainEventPublisher
{
    public Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        return dispatcher.DispatchAsync(domainEvent, cancellationToken);
    }
}

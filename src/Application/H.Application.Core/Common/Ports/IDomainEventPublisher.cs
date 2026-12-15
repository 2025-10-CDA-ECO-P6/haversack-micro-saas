using Haversack.Domain.Core.Common.Events;

namespace Haversack.Application.Core.Common.Ports;

public interface IDomainEventPublisher
{
    Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
}

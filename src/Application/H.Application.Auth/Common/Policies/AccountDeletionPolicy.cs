using Haversack.Application.Auth.Features.SecurityEvents.Ports.SecurityEventLog;
using Haversack.Application.Core.Common.Events;
using Haversack.Application.Core.Common.Ports;
using Haversack.Domain.Core.Common.Primitives;

namespace Haversack.Application.Auth.Common.Policies;

public sealed class AccountDeletionPolicy(
    ISecurityEventLog securityEventLog,
    IDomainEventPublisher domainEvents,
    TimeProvider timeProvider)
{
    public async Task AnnounceAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await securityEventLog.RecordAsync(SecurityEvent.AccountDeleted(userId));

        await domainEvents.PublishAsync(
            new UserAccountDeleted(UserId.Create(userId), timeProvider.GetUtcNow()),
            cancellationToken);
    }
}

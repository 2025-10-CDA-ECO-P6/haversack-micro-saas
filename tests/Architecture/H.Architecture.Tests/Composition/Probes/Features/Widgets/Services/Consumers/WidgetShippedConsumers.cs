using Haversack.Application.Core.Common.Events;
using Haversack.Domain.Core.Common.Events;

namespace Haversack.Architecture.Tests.Composition.Probes.Features.Widgets.Services.Consumers;

internal sealed record WidgetShipped(DateTimeOffset OccurredOn) : IDomainEvent;

internal sealed class CountWidgetsOnWidgetShippedConsumer : IDomainEventConsumer<WidgetShipped>
{
    public Task ConsumeAsync(WidgetShipped domainEvent, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}

internal sealed class NotifyOwnerOnWidgetShippedConsumer : IDomainEventConsumer<WidgetShipped>
{
    public Task ConsumeAsync(WidgetShipped domainEvent, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}

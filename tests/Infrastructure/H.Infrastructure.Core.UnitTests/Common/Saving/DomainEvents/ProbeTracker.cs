using Haversack.Infrastructure.Core.Common.Saving.Tracking;

namespace Haversack.Infrastructure.Core.UnitTests.Common.Saving.DomainEvents;

internal sealed class ProbeTracker(Action<Probe, ProbeRecord> writeTo)
    : AggregateTracker<Probe, ProbeRecord>(record => record.Version, writeTo)
{
    public ProbeTracker()
        : this((_, _) => { })
    {
    }
}

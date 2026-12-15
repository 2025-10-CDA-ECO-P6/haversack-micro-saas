using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using Haversack.Api.Features.Maintenance.Jobs;
using Haversack.Api.UnitTests.Features.BackgroundJobs.Jobs;
using Shouldly;
using Xunit;

namespace Haversack.Api.UnitTests.Features.Maintenance.Jobs;

public sealed class MaintenanceInstrumentsTests
{
    private static readonly TimeSpan _tinyInterval = TimeSpan.FromMilliseconds(20);

    [Fact]
    public async Task RunningTask_RecordsAnIteration_EvenWhenNothingWasPurged()
    {
        var idempotency = new FakeIdempotencyPurge(count: 0);
        var refreshTokens = new FakeRefreshTokenPurge(count: 0);
        var securityEvents = new FakeSecurityEventPurge(count: 0);

        var purgedMeasurements = new ConcurrentQueue<(long Value, string? Task)>();
        var iterationMeasurements = new ConcurrentQueue<(long Value, string? Task, string? Outcome)>();

        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, l) =>
        {
            if (instrument.Meter.Name == "Haversack.Jobs.Maintenance")
            {
                l.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<long>((instrument, measurement, tags, _) =>
        {
            var tagArray = tags.ToArray();
            string? task = tagArray.FirstOrDefault(t => t.Key == "task").Value as string;

            if (instrument.Name == "haversack.jobs.maintenance.purged")
            {
                purgedMeasurements.Enqueue((measurement, task));
            }
            else if (instrument.Name == "haversack.jobs.maintenance.iterations")
            {
                string? outcome = tagArray.FirstOrDefault(t => t.Key == "outcome").Value as string;
                iterationMeasurements.Enqueue((measurement, task, outcome));
            }
        });
        listener.Start();

        var options = new JobsMaintenanceOptions
        {
            Interval = _tinyInterval,
            PurgeExpiredIdempotencyKeysEnabled = true,
        };

        using var service = MaintenanceJobsHarness.Create(idempotency, refreshTokens, securityEvents, options);

        await service.StartAsync(TestContext.Current.CancellationToken);
        await BackgroundServiceProbe.WaitUntilAsync(
            () => idempotency.CallCount >= 1 && refreshTokens.CallCount >= 1 && securityEvents.CallCount >= 1,
            "all three purges to have run once");
        await service.StopAsync(TestContext.Current.CancellationToken);

        purgedMeasurements.ShouldContain(m => m.Value == 0);
        iterationMeasurements.ShouldContain(m => m.Outcome == "success" && m.Value == 1);
    }
}

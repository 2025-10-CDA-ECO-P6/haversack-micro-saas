using Haversack.Api.Common.Jobs;
using Haversack.Api.Features.BackgroundJobs.Jobs;
using Haversack.Api.Features.Files.Jobs;
using Haversack.Api.Features.Maintenance.Jobs;
using Haversack.Presentation.Core.Common.Observability;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Shouldly;
using Xunit;

namespace Haversack.Api.UnitTests.Features.BackgroundJobs.Jobs;

public sealed class BackgroundJobsTelemetryTests
{
    [Fact]
    public void EnabledJobsAndTelemetry_BuildBothPipelines_AndListenToEveryJobSource()
    {
        using ServiceProvider provider = Compose(telemetryEnabled: true, jobsEnabled: true);

        provider.GetRequiredService<TracerProvider>().ShouldNotBeNull();
        provider.GetRequiredService<MeterProvider>().ShouldNotBeNull();

        FileInstruments.ActivitySource.HasListeners().ShouldBeTrue();
        MaintenanceInstruments.ActivitySource.HasListeners().ShouldBeTrue();
    }

    [Fact]
    public void DisabledJobs_LeaveTheirSourcesUnexported_WhileHttpTelemetryStillBuilds()
    {
        using ServiceProvider provider = Compose(telemetryEnabled: true, jobsEnabled: false);

        provider.GetRequiredService<TracerProvider>().ShouldNotBeNull();
        provider.GetRequiredService<MeterProvider>().ShouldNotBeNull();

        FileInstruments.ActivitySource.HasListeners().ShouldBeFalse();
        MaintenanceInstruments.ActivitySource.HasListeners().ShouldBeFalse();
    }

    [Fact]
    public void DisabledTelemetry_RegistersNoPipeline_EvenWhenTheJobsRun()
    {
        using ServiceProvider provider = Compose(telemetryEnabled: false, jobsEnabled: true);

        provider.GetService<TracerProvider>().ShouldBeNull(
            "no collector is configured, so nothing — not even the jobs' callbacks — may build an exporter");
        provider.GetService<MeterProvider>().ShouldBeNull();

        MaintenanceInstruments.ActivitySource.HasListeners().ShouldBeFalse();
    }

    private static ServiceProvider Compose(bool telemetryEnabled, bool jobsEnabled)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{OpenTelemetryOptions.SectionName}:{nameof(OpenTelemetryOptions.Enabled)}"] =
                    telemetryEnabled ? "true" : "false",
                [$"{JobsOptions.SectionName}:{nameof(JobsOptions.Enabled)}"] =
                    jobsEnabled ? "true" : "false",
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddObservability(configuration, typeof(BackgroundJobsTelemetryTests).Assembly);
        services.AddBackgroundJobs(configuration);

        return services.BuildServiceProvider();
    }
}

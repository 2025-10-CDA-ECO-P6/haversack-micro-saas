using Haversack.Api.Features.Files.Jobs;
using Haversack.Api.Features.Maintenance.Jobs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace Haversack.Api.Features.BackgroundJobs.Jobs;

internal static class BackgroundJobsTelemetry
{
    internal static IServiceCollection AddBackgroundJobsTelemetry(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.ConfigureOpenTelemetryTracerProvider((_, tracing) => tracing
            .AddSource(FileInstruments.Name)
            .AddSource(MaintenanceInstruments.Name));

        services.ConfigureOpenTelemetryMeterProvider((_, metrics) => metrics
            .AddMeter(FileInstruments.Name)
            .AddMeter(MaintenanceInstruments.Name));

        return services;
    }
}

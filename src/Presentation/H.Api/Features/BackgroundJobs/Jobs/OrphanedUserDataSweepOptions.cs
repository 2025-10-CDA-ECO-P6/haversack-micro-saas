using Haversack.Api.Features.Maintenance.Jobs;

namespace Haversack.Api.Features.BackgroundJobs.Jobs;

internal sealed class OrphanedUserDataSweepOptions
{
    public const string SectionName = JobsMaintenanceOptions.SectionName;

    public bool SweepOrphanedUserDataEnabled { get; set; } = true;
}

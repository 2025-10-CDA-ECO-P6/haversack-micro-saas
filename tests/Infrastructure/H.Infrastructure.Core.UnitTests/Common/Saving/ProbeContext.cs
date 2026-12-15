using Haversack.Infrastructure.Core.Common.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Haversack.Infrastructure.Core.UnitTests.Common.Saving;

internal sealed class ProbeContext() : DbContext(
    new DbContextOptionsBuilder<ProbeContext>()
        .UseDatabase(DatabaseProvider.DesignTimeConnectionString)
        .Options)
{
    public DbSet<ProbeRecord> Probes => Set<ProbeRecord>();
}

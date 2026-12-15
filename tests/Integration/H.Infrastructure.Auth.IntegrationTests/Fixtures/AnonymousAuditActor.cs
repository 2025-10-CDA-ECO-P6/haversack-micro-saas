using Haversack.Infrastructure.Core.Common.Saving.Auditing;

namespace Haversack.Infrastructure.Auth.IntegrationTests.Fixtures;

internal sealed class AnonymousAuditActor : IAuditActor
{
    public Guid? UserId => null;
}

using Haversack.Application.Core.Common.Ports;

namespace Haversack.Infrastructure.Core.Common.Saving.Auditing;

public sealed class CurrentUserAuditActor(ICurrentUser currentUser) : IAuditActor
{
    public Guid? UserId => currentUser.UserId?.Value;
}

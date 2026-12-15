using Haversack.Application.Core.Common.Ports;
using Haversack.Domain.Core.Common.Primitives;

namespace Haversack.Presentation.Core.Common.Security;

public sealed class NoCallerCurrentUser : ICurrentUser
{
    public UserId? UserId => throw new NotSupportedException(
        "This host has no current user: it runs with no request and no principal. A use case that " +
        $"reads {nameof(ICurrentUser)}.{nameof(UserId)} cannot run unmodified from here.");
}

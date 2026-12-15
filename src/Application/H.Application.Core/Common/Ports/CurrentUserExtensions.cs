using Haversack.Application.Core.Common.Results;
using Haversack.Domain.Core.Common.Primitives;

namespace Haversack.Application.Core.Common.Ports;

public static class CurrentUserExtensions
{
    public static Result<UserId> RequireUserId(this ICurrentUser currentUser)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        return currentUser.UserId is { } userId
            ? userId
            : Result.Failure<UserId>(CommonErrors.NotAuthenticated);
    }
}

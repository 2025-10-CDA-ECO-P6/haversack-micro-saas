using Haversack.Application.Core.Common.Results;

namespace Haversack.Application.Auth.Common.Policies;

public static class SelfAdministrationPolicy
{
    public static Result EnsureNotSelf(Guid callerId, Guid targetId, Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return callerId == targetId ? Result.Failure(error) : Result.Success();
    }
}

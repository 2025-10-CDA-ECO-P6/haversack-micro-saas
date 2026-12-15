using Haversack.Domain.Core.Common.Primitives;
using Haversack.Domain.Features.Files.Model.ValueObjects;

namespace Haversack.Application.Features.Files.Ports.OwnerQuotaLock;

public interface IOwnerQuotaLock
{
    Task<T> RunExclusivelyAsync<T>(
        UserId owner,
        FileCategory category,
        Func<CancellationToken, Task<T>> work,
        CancellationToken cancellationToken = default);
}

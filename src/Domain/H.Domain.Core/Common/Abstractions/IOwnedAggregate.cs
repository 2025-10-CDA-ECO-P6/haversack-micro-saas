using Haversack.Domain.Core.Common.Primitives;

namespace Haversack.Domain.Core.Common.Abstractions;

public interface IOwnedAggregate
{
    UserId OwnerId { get; }
}

using Haversack.Application.Core.Common.Ports;
using Haversack.Domain.Core.Common.Primitives;

namespace Haversack.Application.UnitTests.TestDoubles;

internal sealed class StubCurrentUser(UserId? userId) : ICurrentUser
{
    public static StubCurrentUser Anonymous { get; } = new(null);

    public static StubCurrentUser WithId(UserId userId) => new(userId);

    public UserId? UserId => userId;
}

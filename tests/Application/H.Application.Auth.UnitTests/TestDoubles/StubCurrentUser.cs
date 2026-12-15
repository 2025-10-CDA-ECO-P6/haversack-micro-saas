using Haversack.Application.Core.Common.Ports;
using Haversack.Domain.Core.Common.Primitives;

namespace Haversack.Application.Auth.UnitTests.TestDoubles;

internal sealed class StubCurrentUser(UserId? userId) : ICurrentUser
{
    public static StubCurrentUser Anonymous { get; } = new(null);

    public static StubCurrentUser WithId(Guid userId) =>
        new(Haversack.Domain.Core.Common.Primitives.UserId.Create(userId));

    public UserId? UserId => userId;
}

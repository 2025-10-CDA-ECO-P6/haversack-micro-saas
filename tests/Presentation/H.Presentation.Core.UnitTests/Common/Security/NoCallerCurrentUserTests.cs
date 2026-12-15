using Haversack.Application.Core.Common.Ports;
using Haversack.Presentation.Core.Common.Security;
using Shouldly;
using Xunit;

namespace Haversack.Presentation.Core.UnitTests.Common.Security;

public sealed class NoCallerCurrentUserTests
{
    private readonly NoCallerCurrentUser _sut = new();

    [Fact]
    public void UserId_Throws_RatherThanReturningNull()
    {
        var exception = Should.Throw<NotSupportedException>(() => _sut.UserId);

        exception.Message.ShouldContain(nameof(ICurrentUser));
        exception.Message.ShouldContain(nameof(ICurrentUser.UserId));
    }
}

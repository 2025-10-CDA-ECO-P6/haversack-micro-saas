using System.Globalization;
using Haversack.Presentation.Core.Http.Security;
using Shouldly;
using Xunit;

namespace Haversack.Presentation.Core.UnitTests.Http.Security;

public sealed class RateLimitingOptionsValidatorTests
{
    private readonly RateLimitingOptionsValidator _validator = new();

    [Fact]
    public void Validate_Succeeds_ForTheDefaults() => _validator.Validate(name: null, new RateLimitingOptions()).Succeeded.ShouldBeTrue();

    [Theory]
    [InlineData("00:00:01")]
    [InlineData("1.00:00:00")]
    public void Validate_Succeeds_AtEachWindowBoundary(string window)
    {
        var options = new RateLimitingOptions { Window = TimeSpan.Parse(window, CultureInfo.InvariantCulture) };

        _validator.Validate(name: null, options).Succeeded.ShouldBeTrue();
    }

    [Theory]
    [InlineData("00:00:00")]
    [InlineData("00:00:00.500")]
    [InlineData("1.00:00:01")]
    public void Validate_Fails_WhenTheWindowIsOutOfRange(string window)
    {
        var options = new RateLimitingOptions { Window = TimeSpan.Parse(window, CultureInfo.InvariantCulture) };

        var result = _validator.Validate(name: null, options);

        result.Failed.ShouldBeTrue();
        result.FailureMessage.ShouldContain("RateLimiting:Window");
    }

    [Theory]
    [InlineData(0)]
    public void Validate_Fails_WhenAPermitLimitIsBelowOne(int permits)
    {
        var options = new RateLimitingOptions { AuthenticationPermitLimit = permits, GlobalPermitLimit = permits, ReadinessPermitLimit = permits };

        var result = _validator.Validate(name: null, options);

        result.Failed.ShouldBeTrue();
        result.FailureMessage.ShouldContain("RateLimiting:AuthenticationPermitLimit");
        result.FailureMessage.ShouldContain("RateLimiting:GlobalPermitLimit");
        result.FailureMessage.ShouldContain("RateLimiting:ReadinessPermitLimit");
    }
}

using Haversack.Application.Auth.Features.SecurityEvents.Model.Policies;
using Haversack.Application.Core.Common.Collections;
using Shouldly;
using Xunit;

namespace Haversack.Application.Auth.UnitTests.Features.SecurityEvents.Model.Policies;

public sealed class SecurityEventCollectionPolicyTests
{
    private static readonly SecurityEventCollectionPolicy _policy = SecurityEventCollectionPolicy.Instance;

    [Fact]
    public void DefaultSort_ParsesAgainstItsOwnWhitelist() =>
        SortOrder.Parse(null, _policy).IsSuccess.ShouldBeTrue();

    [Fact]
    public void NoSortableField_PromisesKeysetPaging() =>
        _policy.SortableFields.ShouldAllBe(field => !field.SupportsKeyset);

    [Fact]
    public void TheDefaultPageSize_FitsUnderTheCeiling() =>
        _policy.DefaultPageSize.ShouldBeLessThanOrEqualTo(_policy.MaxPageSize);
}

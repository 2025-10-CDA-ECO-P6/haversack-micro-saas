using Haversack.Api.Features.Maintenance.Contracts.Mapping;
using Haversack.Application.Core.Common.Results;
using Shouldly;
using Xunit;

namespace Haversack.Api.UnitTests.Features.Maintenance.Contracts.Mapping;

public sealed class MaintenanceResponseMappingTests
{
    [Fact]
    public void ToPurgeResponse_CarriesTheDeletedCount()
    {
        var response = MaintenanceResponseMapping.ToPurgeResponse(Result.Success(17));

        response.IsSuccess.ShouldBeTrue();
        response.Value.Deleted.ShouldBe(17);
    }
}

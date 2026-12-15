using Haversack.Api.Features.Maintenance.Contracts.Responses;
using Haversack.Application.Core.Common.Results;

namespace Haversack.Api.Features.Maintenance.Contracts.Mapping;

internal static class MaintenanceResponseMapping
{
    public static Result<PurgeResponse> ToPurgeResponse(Result<int> result) =>
        result.Map(value => new PurgeResponse(value));
}

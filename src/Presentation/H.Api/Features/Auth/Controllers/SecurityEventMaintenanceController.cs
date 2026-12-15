using Haversack.Api.Common.Controllers;
using Haversack.Api.Features.Maintenance.Contracts.Mapping;
using Haversack.Api.Features.Maintenance.Contracts.Responses;
using Haversack.Application.Auth.Features.SecurityEvents.UseCases.Commands.PurgeExpiredSecurityEvents;
using Haversack.Presentation.Core.Common.Security;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Haversack.Api.Features.Auth.Controllers;

[Route("api/v{version:apiVersion}/maintenance")]
[Asp.Versioning.ApiVersion("1.0")]
[Tags("Maintenance")]
[Authorize(Policy = AuthorizationPolicies.Administrator)]
[ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
public sealed class SecurityEventMaintenanceController(
    ISender sender) : ApiControllerBase
{
    /// <summary>Deletes every security event older than the retention period, for every account.</summary>
    [HttpDelete("security-events/expired")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PurgeResponse))]
    public async Task<ActionResult<PurgeResponse>> PurgeExpiredSecurityEvents(CancellationToken cancellationToken) =>
        OkOrProblem(
            MaintenanceResponseMapping.ToPurgeResponse(await sender.Send(new PurgeExpiredSecurityEventsCommand(), cancellationToken)));
}

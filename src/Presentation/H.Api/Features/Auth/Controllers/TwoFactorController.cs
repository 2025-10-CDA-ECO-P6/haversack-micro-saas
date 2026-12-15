using Haversack.Api.Common.Caching;
using Haversack.Api.Common.Controllers;
using Haversack.Api.Common.Errors;
using Haversack.Api.Common.Security;
using Haversack.Api.Features.Auth.Contracts.Mapping;
using Haversack.Api.Features.Auth.Contracts.Requests;
using Haversack.Api.Features.Auth.Contracts.Responses;
using Haversack.Application.Auth.Features.TwoFactor.UseCases.Commands.ConfirmTwoFactorSetup;
using Haversack.Application.Auth.Features.TwoFactor.UseCases.Commands.DisableTwoFactor;
using Haversack.Application.Auth.Features.TwoFactor.UseCases.Commands.SetUpTwoFactor;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Haversack.Api.Features.Auth.Controllers;

[Route("api/v{version:apiVersion}/auth")]
[Asp.Versioning.ApiVersion("1.0")]
public sealed class TwoFactorController(
    ISender sender) : ApiControllerBase
{
    /// <summary>
    /// Begins two-factor enrollment and returns the shared key, raw and as an <c>otpauth://</c>
    /// URI.
    /// </summary>
    [HttpPost("two-factor/setup")]
    [Authorize]
    [EnableRateLimiting(RateLimitingExtensions.Authentication)]
    [NoStore]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SetUpTwoFactorResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<SetUpTwoFactorResponse>> SetUpTwoFactor(CancellationToken cancellationToken) =>
        OkOrProblem(AuthResponseMapping.ToSetUpTwoFactorResponse(await sender.Send(new SetUpTwoFactorCommand(), cancellationToken)));

    /// <summary>Confirms enrollment with a first code and turns two-factor sign-in on.</summary>
    [HttpPost("two-factor/confirm")]
    [Authorize]
    [EnableRateLimiting(RateLimitingExtensions.Authentication)]
    [NoStore]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ConfirmTwoFactorSetupResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<ConfirmTwoFactorSetupResponse>> ConfirmTwoFactorSetup(
        [FromBody] ConfirmTwoFactorSetupRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var command = new ConfirmTwoFactorSetupCommand(request.CurrentPassword, request.Code);

        return OkOrProblem(
            AuthResponseMapping.ToConfirmTwoFactorSetupResponse(await sender.Send(command, cancellationToken)));
    }

    /// <summary>Turns two-factor sign-in back off.</summary>
    [HttpPost("two-factor/disable")]
    [Authorize]
    [EnableRateLimiting(RateLimitingExtensions.Authentication)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesInsufficientUserAuthentication]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
    public async Task<ActionResult> DisableTwoFactor(
        [FromBody] DisableTwoFactorRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var command = new DisableTwoFactorCommand(request.CurrentPassword, request.TwoFactorCode);

        return NoContentOrProblem(await sender.Send(command, cancellationToken));
    }
}

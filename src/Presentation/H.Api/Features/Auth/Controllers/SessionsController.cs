using System.ComponentModel.DataAnnotations;
using Haversack.Api.Common.Caching;
using Haversack.Api.Common.Controllers;
using Haversack.Api.Common.Security;
using Haversack.Api.Features.Auth.Composition;
using Haversack.Api.Features.Auth.Contracts.Mapping;
using Haversack.Api.Features.Auth.Contracts.Requests;
using Haversack.Api.Features.Auth.Contracts.Responses;
using Haversack.Application.Auth.Features.ExternalLogins.UseCases.Commands.SignInWithExternalProvider;
using Haversack.Application.Auth.Features.Sessions.Model.Errors;
using Haversack.Application.Auth.Features.Sessions.UseCases.Commands.Login;
using Haversack.Application.Auth.Features.Sessions.UseCases.Commands.Logout;
using Haversack.Application.Auth.Features.Sessions.UseCases.Commands.LogoutEverywhere;
using Haversack.Application.Auth.Features.Sessions.UseCases.Commands.RefreshAccessToken;
using Haversack.Application.Auth.Features.Sessions.UseCases.Commands.RevokeSession;
using Haversack.Application.Auth.Features.Sessions.UseCases.Queries.ListSessions;
using Haversack.Application.Auth.Features.TwoFactor.UseCases.Commands.VerifyTwoFactor;
using Haversack.Application.Core.Common.Results;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.RateLimiting;

namespace Haversack.Api.Features.Auth.Controllers;

[Route("api/v{version:apiVersion}/auth")]
[Asp.Versioning.ApiVersion("1.0")]
public sealed class SessionsController(
    ISender sender) : ApiControllerBase
{
    /// <summary>Exchanges credentials for an access token and a refresh token.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingExtensions.Authentication)]
    [NoStore]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoginResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        [FromHeader(Name = BrowserSession.ModeHeader), RegularExpression(BrowserSession.ModePattern)]
        string? refreshTokenMode,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var command = new LoginCommand(request.Email, request.Password);
        var response = AuthResponseMapping.ToLoginResponse(await sender.Send(command, cancellationToken));

        response = BrowserSession.Deliver(HttpContext, refreshTokenMode, response);

        return OkOrProblem(response);
    }

    /// <summary>
    /// Exchanges the challenge token of a <c>twoFactorRequired</c> login, plus a code, for a token
    /// pair.
    /// </summary>
    [HttpPost("login/two-factor")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingExtensions.Authentication)]
    [NoStore]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoginResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<LoginResponse>> LoginWithTwoFactor(
        [FromBody] VerifyTwoFactorRequest request,
        [FromHeader(Name = BrowserSession.ModeHeader), RegularExpression(BrowserSession.ModePattern)]
        string? refreshTokenMode,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var command = new VerifyTwoFactorCommand(request.ChallengeToken, request.Code);
        var response = AuthResponseMapping.ToLoginResponse(await sender.Send(command, cancellationToken));

        response = BrowserSession.Deliver(HttpContext, refreshTokenMode, response);

        return OkOrProblem(response);
    }

    /// <summary>
    /// Exchanges an <c>id_token</c> the client obtained from an identity provider for this API's own
    /// token pair, creating or linking a local account on the way.
    /// </summary>
    [HttpPost("login/external")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingExtensions.Authentication)]
    [NoStore]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExternalLoginResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<ExternalLoginResponse>> LoginWithExternalProvider(
        [FromBody] SignInWithExternalProviderRequest request,
        [FromHeader(Name = BrowserSession.ModeHeader), RegularExpression(BrowserSession.ModePattern)]
        string? refreshTokenMode,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var command = new SignInWithExternalProviderCommand(request.Provider, request.IdToken, request.Nonce);
        var response = AuthResponseMapping.ToExternalLoginResponse(
            await sender.Send(command, cancellationToken));

        response = BrowserSession.Deliver(HttpContext, refreshTokenMode, response);

        return OkOrProblem(response);
    }

    /// <summary>Exchanges a refresh token for a new pair.</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingExtensions.Authentication)]
    [NoStore]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TokenResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<TokenResponse>> Refresh(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RefreshAccessTokenRequest? request,
        [FromHeader(Name = BrowserSession.ModeHeader), RegularExpression(BrowserSession.ModePattern)]
        string? refreshTokenMode,
        CancellationToken cancellationToken)
    {
        if (BrowserSession.IsRequested(refreshTokenMode))
        {
            return OkOrProblem(await RefreshFromCookieAsync(cancellationToken));
        }

        var command = new RefreshAccessTokenCommand(request?.RefreshToken ?? string.Empty);

        return OkOrProblem(
            AuthResponseMapping.ToTokenResponse(await sender.Send(command, cancellationToken)));
    }

    /// <summary>Revokes a refresh token, ending the session it belongs to.</summary>
    [HttpPost("logout")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingExtensions.Authentication)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    public async Task<ActionResult> Logout(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] LogoutRequest? request,
        [FromHeader(Name = BrowserSession.ModeHeader), RegularExpression(BrowserSession.ModePattern)]
        string? refreshTokenMode,
        CancellationToken cancellationToken)
    {
        if (BrowserSession.IsRequested(refreshTokenMode))
        {
            return NoContentOrProblem(await LogoutFromCookieAsync(cancellationToken));
        }

        var command = new LogoutCommand(request?.RefreshToken ?? string.Empty);

        return NoContentOrProblem(await sender.Send(command, cancellationToken));
    }

    /// <summary>
    /// Revokes every refresh token grant belonging to the caller, ending all of their sessions.
    /// </summary>
    [HttpPost("logout-all")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    public async Task<ActionResult> LogoutEverywhere(CancellationToken cancellationToken) =>
        NoContentOrProblem(await sender.Send(new LogoutEverywhereCommand(), cancellationToken));

    /// <summary>
    /// Lists the caller's live sessions, most recently used first, marking the one making this
    /// request.
    /// </summary>
    [HttpGet("sessions")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SessionsResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<SessionsResponse>> ListSessions(CancellationToken cancellationToken) =>
        OkOrProblem(AuthResponseMapping.ToSessionsResponse(await sender.Send(new ListSessionsQuery(), cancellationToken)));

    /// <summary>Ends one of the caller's sessions by the id the session list names.</summary>
    [HttpDelete("sessions/{sessionId:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<ActionResult> RevokeSession(Guid sessionId, CancellationToken cancellationToken) =>
        NoContentOrProblem(await sender.Send(new RevokeSessionCommand(sessionId), cancellationToken));

    private async Task<Result<TokenResponse>> RefreshFromCookieAsync(CancellationToken cancellationToken)
    {
        if (BrowserSession.Presented(Request) is not { } presented)
        {
            return Result.Failure<TokenResponse>(SessionsErrors.InvalidRefreshToken);
        }

        var command = new RefreshAccessTokenCommand(presented);

        return BrowserSession.Rotate(
            HttpContext,
            AuthResponseMapping.ToTokenResponse(await sender.Send(command, cancellationToken)));
    }

    private async Task<Result> LogoutFromCookieAsync(CancellationToken cancellationToken)
    {
        string? presented = BrowserSession.Presented(Request);

        BrowserSession.Clear(HttpContext);

        return presented is null
            ? Result.Success()
            : await sender.Send(new LogoutCommand(presented), cancellationToken);
    }
}

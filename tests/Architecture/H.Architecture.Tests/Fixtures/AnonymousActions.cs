namespace Haversack.Architecture.Tests.Fixtures;

internal static class AnonymousActions
{
    internal static readonly string[] Names =
    [
        "ConfirmEmail",
        "Login",
        "LoginWithExternalProvider",
        "LoginWithTwoFactor",
        "Logout",
        "BeginPasskeySignIn",
        "CompletePasskeySignIn",
        "Refresh",
        "Register",
        "RequestPasswordReset",
        "ResendConfirmationEmail",
        "ResendRegistrationCode",
        "ResetPassword",
        "VerifyRegistration",
    ];

    internal static readonly string[] FluentEndpoints =
    [
        "H.Api/Common/Hosting/HealthEndpoints.cs: MapHealthChecks(PathPrefix)",
        "H.Api/Common/Hosting/HealthEndpoints.cs: MapHealthChecks(_readyPath)",
        "H.Api/Program.cs: MapOpenApi()",
        "H.Api/Program.cs: MapScalarApiReference(...)",
    ];
}

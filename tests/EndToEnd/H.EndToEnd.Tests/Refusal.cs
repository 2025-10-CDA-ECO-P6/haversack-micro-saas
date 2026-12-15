using System.Net;

namespace Haversack.EndToEnd.Tests;

internal static class Refusal
{
    internal const string Path = "api/v1/end-to-end-check";

    internal const HttpStatusCode Status = HttpStatusCode.Unauthorized;

    internal const string Code = "auth.required";
}

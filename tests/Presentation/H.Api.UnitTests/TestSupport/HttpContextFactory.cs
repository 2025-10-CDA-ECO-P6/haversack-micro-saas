using Haversack.Api.Common.Concurrency;
using Haversack.Presentation.Core.Http.Errors;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Haversack.Api.UnitTests.TestSupport;

internal static class HttpContextFactory
{
    public static DefaultHttpContext Create(
        string? problemTypeBaseUri = null,
        IfMatchRequirement ifMatchRequirement = IfMatchRequirement.Optional)
    {
        var services = new ServiceCollection();

        var problemTypes = new ProblemTypesOptions();

        if (problemTypeBaseUri is not null)
        {
            problemTypes.BaseUri = problemTypeBaseUri;
        }

        services.AddSingleton(Options.Create(problemTypes));

        services.AddSingleton(Options.Create(new ConcurrencyOptions { IfMatch = ifMatchRequirement }));

        return new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider(),
            TraceIdentifier = $"trace-{Guid.NewGuid():N}",
        };
    }
}

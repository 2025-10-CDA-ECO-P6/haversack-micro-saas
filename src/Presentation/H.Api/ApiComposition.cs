using Haversack.Api.Common.Hosting;
using Haversack.Api.Common.Observability;
using Haversack.Api.Features.Auth.Composition;
using Haversack.Api.Features.BackgroundJobs.Jobs;
using Haversack.Application;
using Haversack.Infrastructure.Core;
using Haversack.Infrastructure.Email;
using Haversack.Infrastructure.Persistence;
using Haversack.Infrastructure.Persistence.Common.Contexts;
using Haversack.Infrastructure.Storage;
using Haversack.Presentation.Core.Common.Outbound;
using Microsoft.AspNetCore.Authorization;

namespace Haversack.Api;

public static class ApiComposition
{
    public static void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddOutboundHttp();

        services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.GenerateTypesAsInternal = true;
        });

        services.AddApplicationModule(configuration);

        services.AddCacheStore();
        services.AddPersistenceModule(configuration);
        services.AddEmailModule(configuration);
        services.AddStorageModule(configuration);

        var controllers = services.AddControllers();

        services.AddHttpPipeline(configuration);
        services.AddApiObservability(configuration);

        services.AddBackgroundJobs(configuration);

        services.AddAuthFeature(configuration);

        services.AddUrlSegmentApiVersioning();

        foreach (string versionGroup in controllers.ApiVersionGroups())
        {
            services.AddOpenApi(versionGroup, options => options.UseApiDocumentConventions(versionGroup));
        }

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build());

        services.AddApiHealthChecks()
            .AddDbContextCheck<AppDbContext>(name: "database", tags: [HealthEndpoints.ReadyTag]);
    }
}

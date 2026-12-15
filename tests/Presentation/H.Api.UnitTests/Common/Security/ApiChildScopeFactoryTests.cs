using System.Security.Claims;
using Haversack.Api.Common.Security;
using Haversack.Api.Features.Auth.Composition;
using Haversack.Application.Auth.Features.Sessions.Ports.CurrentSession;
using Haversack.Application.Core.Common.Events;
using Haversack.Domain.Core.Common.Events;
using Haversack.Infrastructure.Core;
using Haversack.Infrastructure.Core.Common.Saving.Auditing;
using Haversack.Infrastructure.Core.Common.Saving.DomainEvents;
using Haversack.Presentation.Core.Common.Jobs;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Haversack.Api.UnitTests.Common.Security;

public sealed class ApiChildScopeFactoryTests
{
    private static readonly Guid _caller = Guid.CreateVersion7();
    private static readonly Guid _session = Guid.CreateVersion7();
    private static readonly SomethingHappened _happened = new(DateTimeOffset.UnixEpoch);

    [Fact]
    public async Task InARequest_AConsumerSeesTheCaller()
    {
        await using var provider = Compose();
        SignIn(provider);

        await using (var request = provider.CreateAsyncScope())
        {
            await DispatchFromAsync(request);
        }

        var seen = provider.GetRequiredService<WhatTheConsumerSaw>();
        seen.Actor.ShouldBe(_caller, "the consumer's scope reads the request the event was raised in");
        seen.Session!.SessionId.ShouldBe(_session);
    }

    [Fact]
    public async Task InAJob_AConsumerSeesTheBackgroundActorAndSession_WhateverRequestIsAmbient()
    {
        await using var provider = Compose();
        SignIn(provider);

        await using (var job = provider.GetRequiredService<IServiceScopeFactory>().CreateBackgroundScope())
        {
            await DispatchFromAsync(job);
        }

        var seen = provider.GetRequiredService<WhatTheConsumerSaw>();
        seen.Actor.ShouldBeNull("a consumer run from a job writes for nobody, as the job does");
        Should.Throw<NotSupportedException>(() => seen.Session!.SessionId);
    }

    private static ServiceProvider Compose()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApiCallerIdentity();
        services.AddApiCurrentSession();
        services.AddSavingInterceptors();
        services.AddSingleton<WhatTheConsumerSaw>();
        services.AddScoped<IDomainEventConsumer<SomethingHappened>, CallerProbe>();

        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }

    private static void SignIn(ServiceProvider provider)
    {
        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, _caller.ToString()),
            new("sid", _session.ToString()),
        ];

        provider.GetRequiredService<IHttpContextAccessor>().HttpContext =
            new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
    }

    private static Task DispatchFromAsync(AsyncServiceScope scope) =>
        scope.ServiceProvider
            .GetRequiredService<IDomainEventDispatcher>()
            .DispatchAsync(_happened, TestContext.Current.CancellationToken);

    private sealed record SomethingHappened(DateTimeOffset OccurredOn) : IDomainEvent;

    private sealed class WhatTheConsumerSaw
    {
        internal Guid? Actor { get; set; }

        internal ICurrentSession? Session { get; set; }
    }

    private sealed class CallerProbe(
        IAuditActor actor,
        ICurrentSession session,
        WhatTheConsumerSaw seen) : IDomainEventConsumer<SomethingHappened>
    {
        public Task ConsumeAsync(SomethingHappened domainEvent, CancellationToken cancellationToken = default)
        {
            seen.Actor = actor.UserId;
            seen.Session = session;

            return Task.CompletedTask;
        }
    }
}

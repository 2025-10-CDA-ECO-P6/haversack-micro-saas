using Haversack.Application.Core.Common.Ports;
using Haversack.Application.Features.Files.Ports.OwnerQuotaLock;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Haversack.Api.IntegrationTests.Infrastructure;

public sealed class LeaseFixture : IAsyncLifetime
{
    private readonly DatabaseServer _server = new("haversack_lease_tests");

    private readonly List<ServiceProvider> _hosts = [];

    public CapturedLogs Logs { get; } = new();

    public async ValueTask InitializeAsync() =>
        await _server.StartAsync(TestContext.Current.CancellationToken);

    public ILeaderLease CreateLease() => CreateHost().GetRequiredService<ILeaderLease>();

    public IOwnerQuotaLock CreateQuotaLock() => CreateHost().GetRequiredService<IOwnerQuotaLock>();

    private ServiceProvider CreateHost()
    {
        var host = PersistenceHost.Create(
            new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["ConnectionStrings:Default"] = _server.ConnectionString,
            },
            logging => logging.AddProvider(new CapturingLoggerProvider(Logs)));
        _hosts.Add(host);

        return host;
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var host in _hosts)
        {
            await host.DisposeAsync();
        }

        await _server.DisposeAsync();
    }
}

using Haversack.Application.Auth.Features.ExternalLogins.Ports.ExternalIdentity;
using Haversack.Application.Core.Common.Ports;
using Haversack.Application.Features.Files.Ports.FileContentInventory;
using Haversack.Application.Features.Files.Ports.FileContentScanner;
using Haversack.Application.Features.Files.Ports.FileContentStore;
using Haversack.Application.Features.Files.Ports.FileDirectTransfer;
using Haversack.Application.Features.Files.Ports.OrphanSweepCheckpoint;
using Haversack.Application.Features.Files.Ports.OwnerQuotaLock;
using Haversack.Infrastructure.InMemory.Common.Email;
using Haversack.Infrastructure.InMemory.Features.ExternalLogins;
using Haversack.Infrastructure.InMemory.Features.Files;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace Haversack.Infrastructure.InMemory;

public static class InMemoryModule
{
    public static readonly DateTimeOffset ClockStart = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static IServiceCollection AddInMemoryModule(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.RemoveAll<TimeProvider>();
        services.RemoveAll<FakeTimeProvider>();
        services.AddSingleton(new FakeTimeProvider(ClockStart));
        services.AddSingleton<TimeProvider>(
            serviceProvider => serviceProvider.GetRequiredService<FakeTimeProvider>());

        services.RemoveAll<IEmailSender>();
        services.RemoveAll<RecordedEmails>();
        services.AddSingleton<RecordedEmails>();
        services.AddScoped<IEmailSender, InMemoryEmailSender>();

        services.AddInMemoryFileContent();
        services.AddInMemoryExternalIdentities();

        return services;
    }

    public static IServiceCollection AddInMemoryExternalIdentities(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.RemoveAll<IExternalIdentityVerifier>();
        services.RemoveAll<AcceptedExternalIdentities>();
        services.AddSingleton<AcceptedExternalIdentities>();
        services.AddScoped<IExternalIdentityVerifier, InMemoryExternalIdentityVerifier>();

        return services;
    }

    public static IServiceCollection AddInMemoryOwnerQuotaLock(
        this IServiceCollection services,
        TimeSpan? waitLimit = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.RemoveAll<IOwnerQuotaLock>();
        services.AddSingleton<IOwnerQuotaLock>(
            new InMemoryOwnerQuotaLock(waitLimit ?? InMemoryOwnerQuotaLock.DefaultWaitLimit));

        return services;
    }

    public static IServiceCollection AddInMemoryOrphanSweepCheckpoint(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.RemoveAll<IOrphanSweepCheckpoint>();
        services.AddSingleton<IOrphanSweepCheckpoint, InMemoryOrphanSweepCheckpoint>();

        return services;
    }

    public static IServiceCollection AddInMemoryFileContent(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.RemoveAll<IFileContentStore>();
        services.RemoveAll<IFileDirectTransfer>();
        services.RemoveAll<IFileContentInventory>();
        services.RemoveAll<IFileContentScanner>();
        services.RemoveAll<StoredObjects>();
        services.RemoveAll<ArrangedScans>();
        services.AddSingleton<StoredObjects>();
        services.AddSingleton<ArrangedScans>();
        services.AddScoped<IFileContentStore, InMemoryFileContentStore>();
        services.AddScoped<IFileDirectTransfer, InMemoryFileDirectTransfer>();
        services.AddScoped<IFileContentInventory, InMemoryFileContentInventory>();
        services.AddScoped<IFileContentScanner, InMemoryFileContentScanner>();

        return services;
    }
}

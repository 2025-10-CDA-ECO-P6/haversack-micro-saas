using Haversack.Infrastructure.Auth.Common.Contexts;
using Haversack.Infrastructure.Core.Common.Contexts;
using Haversack.Infrastructure.Core.Common.Saving;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Haversack.Infrastructure.Auth.UnitTests;

public sealed class AuthModuleSavingTests
{
    [Fact]
    public void AddAccountsCore_AttachesNoSaveChangesInterceptorToItsContext()
    {
        using var provider = Compose();
        using var scope = provider.CreateScope();

        var options = scope.ServiceProvider.GetRequiredService<DbContextOptions<AuthDbContext>>();
        var interceptors = options.FindExtension<CoreOptionsExtension>()?.Interceptors ?? [];

        interceptors.OfType<ISaveChangesInterceptor>()
            .ShouldBeEmpty();
    }

    [Fact]
    public void AddAccountsCore_ResolvesItsUnitOfWork_WithoutAnAuditActor()
    {
        using var provider = Compose();
        using var scope = provider.CreateScope();

        scope.ServiceProvider.GetRequiredService<IContextUnitOfWork<AuthDbContext>>().ShouldNotBeNull();
    }

    private static ServiceProvider Compose()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["ConnectionStrings:Default"] = DatabaseProvider.DesignTimeConnectionString,
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();

        return services
            .AddAccountsCore(configuration)
            .BuildServiceProvider(validateScopes: true);
    }
}

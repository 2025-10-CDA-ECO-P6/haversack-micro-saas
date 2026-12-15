using Haversack.Infrastructure.Core.Common.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Haversack.Infrastructure.Auth.Common.Contexts;

public sealed class AuthDbContextFactory : IDesignTimeDbContextFactory<AuthDbContext>
{
    public AuthDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AuthDbContext>()
            .UseDatabase(DefaultConnectionString.ResolveForDesignTime(), AuthDbContext.Migrations)
            .Options;

        return new AuthDbContext(options);
    }
}

using Haversack.Infrastructure.Auth.Common.Contexts;
using Haversack.Infrastructure.Auth.Common.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Haversack.Infrastructure.Auth.Features.Accounts.Rows.Configurations;

internal sealed class AppRoleConfiguration : IEntityTypeConfiguration<AppRole>
{
    public void Configure(EntityTypeBuilder<AppRole> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("Role", AuthDbContext.IdentitySchema);
    }
}

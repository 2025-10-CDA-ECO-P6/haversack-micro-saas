using Haversack.Application.Core.Common.Localization;
using Haversack.Infrastructure.Auth.Common.Contexts;
using Haversack.Infrastructure.Auth.Common.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Haversack.Infrastructure.Auth.Features.Accounts.Rows.Configurations;

internal sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("User", AuthDbContext.IdentitySchema);

        builder.HasIndex(user => user.NormalizedEmail)
            .HasDatabaseName("EmailIndex")
            .IsUnique();

        builder.Property(user => user.Language).HasMaxLength(CurrentLanguage.TagMaxLength);
    }
}

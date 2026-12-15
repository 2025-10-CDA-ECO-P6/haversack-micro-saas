using Haversack.Application.Core.Common.Localization;
using Haversack.Infrastructure.Auth.Common.Contexts;
using Haversack.Infrastructure.Auth.Features.Accounts.Rows.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Haversack.Infrastructure.Auth.Features.Accounts.Rows.Configurations;

internal sealed class PendingRegistrationRecordConfiguration : IEntityTypeConfiguration<PendingRegistrationRecord>
{
    internal const string TableName = "PendingRegistrations";

    internal const int HashLength = 43;

    internal const int EmailMaxLength = 256;

    public void Configure(EntityTypeBuilder<PendingRegistrationRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable(TableName, AuthDbContext.IdentitySchema);

        builder.HasKey(registration => registration.Id);

        builder.Property(registration => registration.Id).ValueGeneratedNever();

        builder.Property(registration => registration.SecretHash)
            .HasMaxLength(HashLength)
            .IsFixedLength();

        builder.Property(registration => registration.CodeHash)
            .HasMaxLength(HashLength)
            .IsFixedLength();

        builder.Property(registration => registration.Email).HasMaxLength(EmailMaxLength);

        builder.Property(registration => registration.NormalizedEmail).HasMaxLength(EmailMaxLength);

        builder.Property(registration => registration.Language).HasMaxLength(CurrentLanguage.TagMaxLength);

        builder.HasIndex(registration => new { registration.NormalizedEmail, registration.CodeIssuedAt });
    }
}

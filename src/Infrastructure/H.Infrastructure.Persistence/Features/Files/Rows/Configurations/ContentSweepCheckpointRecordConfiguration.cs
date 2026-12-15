using Haversack.Domain.Features.Files.Model.ValueObjects;
using Haversack.Infrastructure.Persistence.Features.Files.Rows.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Haversack.Infrastructure.Persistence.Features.Files.Rows.Configurations;

internal sealed class ContentSweepCheckpointRecordConfiguration : IEntityTypeConfiguration<ContentSweepCheckpointRecord>
{
    internal const int MaxNameLength = 64;

    public void Configure(EntityTypeBuilder<ContentSweepCheckpointRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("ContentSweepCheckpoints", StoredFileRecordConfiguration.Schema);

        builder.HasKey(checkpoint => checkpoint.Name);

        builder.Property(checkpoint => checkpoint.Name)
            .HasMaxLength(MaxNameLength)
            .ValueGeneratedNever();

        builder.Property(checkpoint => checkpoint.LastKey).HasMaxLength(ObjectKey.MaxLength);
        builder.Property(checkpoint => checkpoint.UpdatedAt).IsRequired();
    }
}

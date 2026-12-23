
using EyeScenceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeScenceApp.Infrastructure.Configurations
{
    public class DigitalContentIndexingCheckpointConfiguration
        : IEntityTypeConfiguration<DigitalContentIndexingCheckpoint>
    {
        public void Configure(EntityTypeBuilder<DigitalContentIndexingCheckpoint> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.TotalIndexed)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired();

            builder.Property(x => x.LastError)
                .HasMaxLength(2000);

            builder.HasData(new DigitalContentIndexingCheckpoint
            {
                Id = 1,
                LastProcessedId = null,
                TotalIndexed = 0,
                Status = IndexingStatus.NotStarted,
                StartedAt = null,
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CompletedAt = null,
                LastError = null
            });
        }
    }
}

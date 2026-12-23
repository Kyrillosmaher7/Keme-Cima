using EyeScenceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeScenceApp.Infrastructure.Configurations
{
    public class CelebirtyAwardsConfiguration : IEntityTypeConfiguration<CelebirtyAwards>
    {
        public void Configure(EntityTypeBuilder<CelebirtyAwards> builder)
        {
            builder.HasKey(ca => new { ca.AwardId, ca.Celebirtyid });
            builder.Property(ca => ca.Year).IsRequired();

            builder.HasOne(x => x.Celebrity)
                .WithMany(c => c.Awards)
                .HasForeignKey(x => x.Celebirtyid)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Award)
                .WithMany(a => a.celebirties)
                .HasForeignKey(x => x.AwardId)
                .OnDelete(DeleteBehavior.NoAction);
                }
    }
} 
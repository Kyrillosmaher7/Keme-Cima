using EyeScenceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeScenceApp.Infrastructure.Configurations
{
    public class WorksOnConfiguration : IEntityTypeConfiguration<WorksOn>
    {
        public void Configure(EntityTypeBuilder<WorksOn> builder)
        {

                    builder.HasKey(w => w.Id);

                    builder.HasOne(w => w.Celebrity)
                        .WithMany(c => c.WorksOn)
                        .HasForeignKey(w => w.CelebrityId)
                        .OnDelete(DeleteBehavior.NoAction);

                    builder.HasOne(w => w.DigitalContent)
                        .WithMany(d => d.WorksOn)
                        .HasForeignKey(w => w.DigitalContentId)
                        .OnDelete(DeleteBehavior.NoAction);

                    builder.HasOne(w => w.Role)
                        .WithMany(r => r.WorksOn)
                        .HasForeignKey(w => w.RoleId)
                        .OnDelete(DeleteBehavior.NoAction);

                    builder.HasIndex(w => new
                    {
                        w.CelebrityId,
                        w.DigitalContentId,
                        w.RoleId
                    }).IsUnique();
           
        }
    }
} 
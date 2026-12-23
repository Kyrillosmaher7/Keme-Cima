using EyeScenceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeScenceApp.Infrastructure.Configurations
{
    public class  WatchedByUserConfiguration : IEntityTypeConfiguration<WatchedByUser>
    {
        public void Configure(EntityTypeBuilder<WatchedByUser> builder)
        {
             builder.HasKey(x => x.Id);

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.DigitalContent)
                .WithMany()
                .HasForeignKey(x => x.DigitalContentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new
            {
                x.UserId,
                x.DigitalContentId
            }).IsUnique();
        }
    }
}
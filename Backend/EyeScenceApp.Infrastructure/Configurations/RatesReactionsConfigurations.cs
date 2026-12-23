using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeScenceApp.Infrastructure.Configurations
{
    public class RateReactionsConfiguration : IEntityTypeConfiguration<RatesReactions>
    {
        public void Configure(EntityTypeBuilder<RatesReactions> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id)
                   .ValueGeneratedOnAdd()
                   .HasDefaultValueSql("NEWSEQUENTIALID()");

            builder.Property(r => r.ReactionType)
                    .HasConversion(
                       r => r.ToString(),
                       r => (ReactionType)Enum.Parse(typeof(ReactionType), r))
                   .HasColumnType("nvarchar(50)")
                   .IsRequired();

            builder.Property(r => r.CreatedAt).IsRequired();

            builder.HasOne(r => r.User)
                   .WithMany(u => u.RatesReactions)
                   .HasForeignKey(r => r.UserId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(r => r.Rate)
                   .WithMany(dc => dc.ratesReactions)
                   .HasForeignKey(r => r.RateId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(r=>new {r.RateId,r.UserId}).IsUnique();
        }
    }
}
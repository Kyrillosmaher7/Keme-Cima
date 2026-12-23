

using EyeScenceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeScenceApp.Infrastructure.Configurations
{
    public class DigitalContentProductionCompanyConfiguration : IEntityTypeConfiguration<DigitalContentProductionCompany>
    {
        public void Configure(EntityTypeBuilder<DigitalContentProductionCompany> builder)
        {
            builder.HasKey(dcc => new { dcc.DigitalContentId, dcc.ProductionCompanyId });
          
            builder.HasOne(dcc => dcc.ProductionCompany)
                   .WithMany(pc => pc.DigitalContents)
                   .HasForeignKey(dcc => dcc.ProductionCompanyId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(dcc => dcc.DigitalContent)
                   .WithMany(dc => dc.ProductionCompanies)
                   .HasForeignKey(dcc => dcc.DigitalContentId);

            // Indexes for better performance
            builder.HasIndex(dcc => new { dcc.DigitalContentId, dcc.ProductionCompanyId }).IsUnique();


        }
    }
} 
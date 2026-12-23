using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Configurations
{
    public class ImageConfiguration : IEntityTypeConfiguration<Image>
    {

        public void Configure(EntityTypeBuilder<Image> builder)
        {

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Url)
                .IsRequired();

            builder.Property(i => i.Source)
                .IsRequired();
            // OwnerType Enums should Saved as readable Enum in Db
            builder.Property(c => c.OwnerType)
                   .HasConversion(
                       v => v.ToString(),
                       v => (ImageOwnerType)Enum.Parse(typeof(ImageOwnerType), v))
                   .HasColumnType("nvarchar(50)")
                   .IsRequired();



            builder.HasIndex(i => new { i.OwnerType, i.OwnerGuid });

            // Only one primary image per owner.
            builder.HasIndex(i => new { i.OwnerType, i.OwnerGuid, i.IsPrimary })
                .IsUnique()
                .HasFilter("[IsPrimary] = 1");
    

        }
    }
}

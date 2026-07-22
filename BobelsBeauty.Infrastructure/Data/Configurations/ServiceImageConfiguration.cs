using BobelsBeauty.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobelsBeauty.Infrastructure.Data.Configurations;

public class ServiceImageConfiguration : IEntityTypeConfiguration<ServiceImage>
{
    public void Configure(EntityTypeBuilder<ServiceImage> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ImageUrl).IsRequired().HasMaxLength(500);
        builder.Property(e => e.IsMain).HasDefaultValue(false);
        builder.Property(e => e.DisplayOrder).HasDefaultValue(0);

        builder.HasOne(e => e.Service)
               .WithMany(s => s.Images)
               .HasForeignKey(e => e.ServiceId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

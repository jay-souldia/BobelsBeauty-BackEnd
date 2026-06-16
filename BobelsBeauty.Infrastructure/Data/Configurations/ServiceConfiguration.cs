using BobelsBeauty.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobelsBeauty.Infrastructure.Data.Configurations;

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(2000);
        builder.Property(e => e.ImageUrl).HasMaxLength(500);
        builder.Property(e => e.Price).HasColumnType("decimal(10,2)");
        builder.Property(e => e.DurationMinutes).IsRequired();
        builder.Property(e => e.DisplayOrder).HasDefaultValue(0);
        builder.Property(e => e.IsActive).HasDefaultValue(true);

        builder.HasMany(e => e.Appointments)
               .WithOne(a => a.Service)
               .HasForeignKey(a => a.ServiceId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

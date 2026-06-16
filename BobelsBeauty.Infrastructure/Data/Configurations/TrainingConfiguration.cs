using BobelsBeauty.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobelsBeauty.Infrastructure.Data.Configurations;

public class TrainingConfiguration : IEntityTypeConfiguration<Training>
{
    public void Configure(EntityTypeBuilder<Training> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(3000);
        builder.Property(e => e.Programme).HasMaxLength(3000);
        builder.Property(e => e.Price).HasColumnType("decimal(10,2)");
        builder.Property(e => e.Prerequisites).HasMaxLength(500);
        builder.Property(e => e.ImageUrl).HasMaxLength(500);
        builder.Property(e => e.IsActive).HasDefaultValue(true);

        builder.HasMany(e => e.TrainingDates)
               .WithOne(d => d.Training)
               .HasForeignKey(d => d.TrainingId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.TrainingRequests)
               .WithOne(r => r.Training)
               .HasForeignKey(r => r.TrainingId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

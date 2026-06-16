using BobelsBeauty.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobelsBeauty.Infrastructure.Data.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.EntityType).IsRequired();
        builder.Property(e => e.EntityId).IsRequired();
        builder.Property(e => e.Rating).IsRequired();
        builder.Property(e => e.Comment).HasMaxLength(1000);
        builder.Property(e => e.Status).IsRequired();
        builder.Property(e => e.AdminResponse).HasMaxLength(500);

        builder.HasIndex(e => new { e.EntityType, e.EntityId });
        builder.HasIndex(e => e.Status);
    }
}

using BobelsBeauty.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobelsBeauty.Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
        builder.Property(e => e.TotalAmount).HasColumnType("decimal(10,2)");
        builder.Property(e => e.ShippingAddress).HasMaxLength(500);
        builder.Property(e => e.DeliveryMethod).HasMaxLength(100);
        builder.Property(e => e.PaymentIntentId).HasMaxLength(200);
        builder.Property(e => e.Notes).HasMaxLength(500);

        builder.HasIndex(e => e.OrderNumber).IsUnique();

        builder.HasMany(e => e.Items)
               .WithOne(i => i.Order)
               .HasForeignKey(i => i.OrderId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

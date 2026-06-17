using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobelsBeauty.Infrastructure.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ItemType).IsRequired().HasDefaultValue(OrderItemType.Product);
        builder.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
        builder.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");
        builder.Property(e => e.Quantity).IsRequired();
        builder.Property(e => e.SubTotal).HasColumnType("decimal(10,2)");

        builder.HasOne(e => e.Product)
               .WithMany()
               .HasForeignKey(e => e.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.GiftCard)
               .WithMany()
               .HasForeignKey(e => e.GiftCardId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

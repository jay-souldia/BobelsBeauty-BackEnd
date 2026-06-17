using BobelsBeauty.Domain.Common;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }
    public OrderItemType ItemType { get; set; } = OrderItemType.Product;
    public Guid? ProductId { get; set; }
    public Guid? GiftCardId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get; set; }

    public Order Order { get; set; } = null!;
    public Product? Product { get; set; }
    public GiftCard? GiftCard { get; set; }
}

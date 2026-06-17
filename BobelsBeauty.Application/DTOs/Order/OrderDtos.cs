using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Application.DTOs.Order;

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal ShippingFee { get; set; }
    public string? ShippingAddress { get; set; }
    public string? DeliveryMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public string? PaymentIntentId { get; set; }
    public string? Notes { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class OrderItemDto
{
    public Guid Id { get; set; }
    public OrderItemType ItemType { get; set; }
    public Guid? ProductId { get; set; }
    public Guid? GiftCardId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get; set; }
}

/// <summary>
/// DTO envoyé par le client après confirmation du paiement Stripe.
/// Le CustomerId est résolu côté serveur via le JWT.
/// </summary>
public class CreateOrderDto
{
    public string? ShippingAddress { get; set; }
    public string? DeliveryMethod { get; set; }
    public string? Notes { get; set; }
    public string? PaymentIntentId { get; set; }
    public decimal ShippingFee { get; set; }
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

public class CreateOrderItemDto
{
    public OrderItemType ItemType { get; set; } = OrderItemType.Product;
    public Guid? ProductId { get; set; }
    public Guid? GiftCardId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateOrderStatusDto
{
    public OrderStatus Status { get; set; }
}

public class CreatePaymentIntentDto
{
    /// <summary>Montant en centimes (ex: 1999 = 19,99 €)</summary>
    public long AmountCents { get; set; }
    public string Currency { get; set; } = "eur";
}

public class PaymentIntentResponseDto
{
    public string ClientSecret { get; set; } = string.Empty;
}

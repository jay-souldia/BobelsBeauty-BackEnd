using BobelsBeauty.Application.DTOs.Order;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Application.DTOs.Payment;

/// <summary>
/// Demande de PaymentIntent pour une commande boutique.
/// Le montant est intégralement recalculé côté serveur à partir des produits et des
/// règles de livraison — aucun montant client n'est accepté.
/// </summary>
public class CreateOrderIntentDto
{
    public List<CreateOrderItemDto> Items { get; set; } = new();
    public string Currency { get; set; } = "eur";
}

/// <summary>
/// Demande de PaymentIntent pour une ou plusieurs réservations (panier de réservation).
/// Le montant est recalculé côté serveur (acompte 30 % ou prix total selon le type).
/// </summary>
public class CreateAppointmentIntentDto
{
    public List<AppointmentIntentItemDto> Items { get; set; } = new();
    public string Currency { get; set; } = "eur";
}

public class AppointmentIntentItemDto
{
    public Guid ServiceId { get; set; }
    public PaymentType PaymentType { get; set; } = PaymentType.Deposit;
}

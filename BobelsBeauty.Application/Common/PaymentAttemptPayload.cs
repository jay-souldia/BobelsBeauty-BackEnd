using System.Text.Json;

namespace BobelsBeauty.Application.Common;

/// <summary>
/// Instantané du panier tel que le serveur l'a validé au moment de créer le PaymentIntent.
/// Sérialisé dans PaymentAttempt.PayloadJson.
///
/// Ce que ce payload contient : les articles, leurs libellés et les montants calculés
/// serveur. Ce qu'il ne contient pas : l'adresse de livraison pour une commande, la date
/// et le créneau pour un rendez-vous — ces données ne sont transmises qu'à l'étape
/// suivante (CreateOrderDto / CreateAppointmentDto) et ne sont donc pas connues ici.
/// Recréer automatiquement une commande depuis ce payload suppose de les capturer aussi :
/// c'est un prérequis de la phase 3, détaillé dans docs/stripe-webhook-implementation.md.
/// </summary>
public record PaymentAttemptPayload
{
    public string Currency { get; init; } = "eur";

    /// <summary>Montant total demandé à Stripe, en centimes (articles + livraison).</summary>
    public long TotalCents { get; init; }

    /// <summary>Frais de port inclus dans le total, en centimes. Toujours 0 pour une réservation.</summary>
    public long ShippingFeeCents { get; init; }

    public List<PaymentAttemptLine> Lines { get; init; } = new();

    public string ToJson() => JsonSerializer.Serialize(this);

    /// <summary>Relit un payload. Retourne <c>null</c> si le JSON est illisible.</summary>
    public static PaymentAttemptPayload? FromJson(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<PaymentAttemptPayload>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

/// <summary>Une ligne du panier payé.</summary>
public record PaymentAttemptLine
{
    /// <summary>Product, GiftCard ou Service.</summary>
    public string ItemType { get; init; } = string.Empty;

    public Guid ItemId { get; init; }

    /// <summary>Libellé figé au moment du paiement, pour rester lisible après renommage ou suppression.</summary>
    public string Name { get; init; } = string.Empty;

    public int Quantity { get; init; } = 1;

    /// <summary>
    /// Montant unitaire réellement facturé, en centimes. Pour une réservation avec acompte,
    /// c'est l'acompte — pas le prix de la prestation.
    /// </summary>
    public long UnitPriceCents { get; init; }

    /// <summary>Deposit ou Full — réservations uniquement, nul pour une commande boutique.</summary>
    public string? PaymentType { get; init; }
}

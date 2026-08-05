using BobelsBeauty.Domain.Common;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Domain.Entities;

/// <summary>
/// Trace serveur d'une tentative de paiement, écrite <b>avant</b> que le client ne paie.
///
/// Sans elle, le seul endroit qui sait ce qui a été commandé est le sessionStorage du
/// navigateur (PaymentPendingService côté Angular) : si le retour 3DS ne se joue pas
/// — onglet fermé, réseau coupé, API indisponible, TTL de 30 min dépassé — la carte est
/// débitée et le panier est définitivement perdu.
///
/// Ici, le panier tel que le serveur l'a validé et le montant attendu survivent au
/// navigateur. C'est la base de la réconciliation par webhook (phases 2 et 3,
/// voir docs/stripe-webhook-implementation.md), mais c'est déjà exploitable seul :
/// une tentative restée <see cref="PaymentAttemptStatus.Pending"/> longtemps après sa
/// création est un paiement potentiellement encaissé sans contrepartie.
/// </summary>
public class PaymentAttempt : BaseEntity
{
    /// <summary>
    /// Identifiant Stripe du PaymentIntent. Nul pendant le court instant entre
    /// l'enregistrement de la tentative et la création de l'intent chez Stripe.
    /// </summary>
    public string? PaymentIntentId { get; set; }

    public PaymentAttemptContext Context { get; set; }

    public PaymentAttemptStatus Status { get; set; } = PaymentAttemptStatus.Pending;

    /// <summary>Montant demandé à Stripe, en centimes — recalculé serveur, jamais client.</summary>
    public long ExpectedAmountCents { get; set; }

    public string Currency { get; set; } = "eur";

    /// <summary>
    /// Version du schéma de <see cref="PayloadJson"/>, pour pouvoir faire évoluer la
    /// structure sans casser la lecture des tentatives déjà enregistrées.
    /// </summary>
    public int PayloadVersion { get; set; } = PaymentAttemptPayloadVersion.Current;

    /// <summary>
    /// Instantané du panier validé, sérialisé (voir PaymentAttemptPayload côté Application).
    /// Contient le libellé des articles au moment du paiement : un produit renommé ou
    /// supprimé plus tard reste identifiable.
    /// </summary>
    public string PayloadJson { get; set; } = string.Empty;

    /// <summary>Utilisateur Identity à l'origine du paiement (le endpoint exige un JWT).</summary>
    public string? UserId { get; set; }

    /// <summary>Date à laquelle la commande ou le rendez-vous a été créé.</summary>
    public DateTime? FulfilledAt { get; set; }

    /// <summary>Passe la tentative à <see cref="PaymentAttemptStatus.Fulfilled"/> si elle est encore en attente.</summary>
    /// <returns><c>true</c> si le statut a changé.</returns>
    public bool MarkFulfilled()
    {
        if (Status != PaymentAttemptStatus.Pending)
            return false;

        Status      = PaymentAttemptStatus.Fulfilled;
        FulfilledAt = DateTime.UtcNow;
        return true;
    }
}

/// <summary>Version courante du schéma de PaymentAttempt.PayloadJson.</summary>
public static class PaymentAttemptPayloadVersion
{
    public const int Current = 1;
}

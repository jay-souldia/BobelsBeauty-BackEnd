namespace BobelsBeauty.Domain.Enums;

/// <summary>
/// Cycle de vie d'une tentative de paiement.
///
/// Seuls <see cref="Pending"/> et <see cref="Fulfilled"/> sont écrits aujourd'hui :
/// <see cref="Orphan"/> et <see cref="Refunded"/> sont posés dès maintenant pour que
/// la réconciliation par webhook (phases 2 et 3, voir docs/stripe-webhook-implementation.md)
/// n'impose pas une nouvelle migration.
/// </summary>
public enum PaymentAttemptStatus
{
    /// <summary>PaymentIntent créé, aucune commande ni rendez-vous encore rattaché.</summary>
    Pending = 0,

    /// <summary>Le paiement a bien produit sa commande ou son rendez-vous.</summary>
    Fulfilled = 1,

    /// <summary>Paiement encaissé sans contrepartie créée — nécessite un arbitrage.</summary>
    Orphan = 2,

    /// <summary>Tentative soldée par un remboursement.</summary>
    Refunded = 3
}

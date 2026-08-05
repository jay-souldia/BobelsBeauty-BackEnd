namespace BobelsBeauty.Domain.Enums;

/// <summary>Nature de ce qu'un paiement était censé produire.</summary>
public enum PaymentAttemptContext
{
    /// <summary>Commande boutique (produits et/ou cartes cadeaux).</summary>
    Order = 0,

    /// <summary>Réservation d'un ou plusieurs rendez-vous.</summary>
    Booking = 1
}

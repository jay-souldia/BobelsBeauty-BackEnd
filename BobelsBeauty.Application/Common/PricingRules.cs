namespace BobelsBeauty.Application.Common;

/// <summary>
/// Règles de tarification partagées entre la création des PaymentIntent et la
/// vérification serveur des paiements, afin de garantir un calcul identique des deux côtés.
/// </summary>
public static class PricingRules
{
    /// <summary>Taux de l'acompte exigé pour une réservation (30 %).</summary>
    public const decimal DepositRate = 0.30m;

    /// <summary>Montant de l'acompte (30 % du prix), arrondi au centime.</summary>
    public static decimal Deposit(decimal price) => Math.Round(price * DepositRate, 2);

    /// <summary>Convertit un montant en euros vers des centimes Stripe (entier).</summary>
    public static long ToCents(decimal amount)
        => (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
}

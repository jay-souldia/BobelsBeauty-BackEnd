namespace BobelsBeauty.Application.Common.Settings;

/// <summary>
/// Paramètres de livraison liés depuis la section "ShippingSettings" de la configuration.
/// Le calcul des frais est toujours fait côté serveur — jamais à partir d'une valeur client.
/// </summary>
public class ShippingSettings
{
    public const string SectionName = "ShippingSettings";

    public decimal StandardFee { get; set; } = 4.99m;
    public decimal FreeShippingThreshold { get; set; } = 50.00m;

    /// <summary>Frais de port pour un sous-total d'articles donné.</summary>
    public decimal CalculateFee(decimal itemsTotal)
        => itemsTotal >= FreeShippingThreshold ? 0m : StandardFee;

    /// <summary>
    /// Frais de port basés uniquement sur le sous-total des articles physiques.
    /// Aucun frais s'il n'y a pas d'article physique (ex : panier composé uniquement
    /// de cartes cadeaux, qui sont dématérialisées).
    /// </summary>
    public decimal CalculateFee(decimal physicalItemsTotal, bool hasPhysicalItems)
        => hasPhysicalItems ? CalculateFee(physicalItemsTotal) : 0m;
}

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
}

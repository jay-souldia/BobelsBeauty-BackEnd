namespace BobelsBeauty.Application.Common.Interfaces;

public interface IPaymentService
{
    /// <summary>Crée un PaymentIntent Stripe.</summary>
    /// <param name="amountCents">Montant en centimes (ex : 1999 = 19,99 €)</param>
    /// <param name="currency">Devise ISO (ex : "eur").</param>
    /// <param name="metadata">
    /// Métadonnées attachées au PaymentIntent. Visibles dans le dashboard Stripe et
    /// renvoyées dans les événements webhook : c'est ce qui permet de rapprocher un
    /// paiement de la tentative enregistrée en base.
    /// </param>
    Task<PaymentIntentCreationResult> CreatePaymentIntentAsync(
        long amountCents,
        string currency = "eur",
        IReadOnlyDictionary<string, string>? metadata = null);

    /// <summary>
    /// Rembourse un paiement Stripe (total ou partiel).
    /// </summary>
    /// <param name="paymentIntentId">ID du PaymentIntent Stripe original.</param>
    /// <param name="amountCents">Montant en centimes à rembourser. Null = remboursement total.</param>
    Task RefundPaymentAsync(string paymentIntentId, long? amountCents = null);

    /// <summary>
    /// Récupère l'état réel d'un PaymentIntent auprès de Stripe (source de vérité serveur).
    /// Ne jamais se fier au statut ou au montant transmis par le client.
    /// </summary>
    Task<PaymentVerificationResult> VerifyPaymentAsync(string paymentIntentId);
}

/// <summary>PaymentIntent fraîchement créé.</summary>
/// <param name="PaymentIntentId">ID Stripe (pi_…), à conserver côté serveur.</param>
/// <param name="ClientSecret">Secret transmis au navigateur pour confirmer le paiement.</param>
public record PaymentIntentCreationResult(string PaymentIntentId, string ClientSecret);

/// <summary>Résultat de la vérification d'un paiement auprès de Stripe.</summary>
/// <param name="Succeeded">Le paiement a réellement été encaissé (statut "succeeded").</param>
/// <param name="AmountReceivedCents">Montant réellement reçu, en centimes.</param>
/// <param name="Currency">Devise du paiement (ex : "eur").</param>
public record PaymentVerificationResult(bool Succeeded, long AmountReceivedCents, string Currency);

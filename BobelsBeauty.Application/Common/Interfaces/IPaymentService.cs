namespace BobelsBeauty.Application.Common.Interfaces;

public interface IPaymentService
{
    /// <summary>Crée un PaymentIntent Stripe et retourne son client_secret.</summary>
    /// <param name="amountCents">Montant en centimes (ex : 1999 = 19,99 €)</param>
    Task<string> CreatePaymentIntentAsync(long amountCents, string currency = "eur");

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

/// <summary>Résultat de la vérification d'un paiement auprès de Stripe.</summary>
/// <param name="Succeeded">Le paiement a réellement été encaissé (statut "succeeded").</param>
/// <param name="AmountReceivedCents">Montant réellement reçu, en centimes.</param>
/// <param name="Currency">Devise du paiement (ex : "eur").</param>
public record PaymentVerificationResult(bool Succeeded, long AmountReceivedCents, string Currency);

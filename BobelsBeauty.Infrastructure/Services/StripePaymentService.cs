using BobelsBeauty.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Stripe;

namespace BobelsBeauty.Infrastructure.Services;

public class StripePaymentService : IPaymentService
{
    public StripePaymentService(IConfiguration configuration)
    {
        StripeConfiguration.ApiKey = configuration["Stripe:SecretKey"]
            ?? throw new InvalidOperationException("Stripe:SecretKey manquant dans la configuration.");
    }

    public async Task<PaymentIntentCreationResult> CreatePaymentIntentAsync(
        long amountCents,
        string currency = "eur",
        IReadOnlyDictionary<string, string>? metadata = null)
    {
        var options = new PaymentIntentCreateOptions
        {
            Amount             = amountCents,
            Currency           = currency,
            // Limiter à "card" pour compatibilité avec confirmCardPayment() côté frontend.
            // automatic_payment_methods et confirmCardPayment() sont incompatibles.
            PaymentMethodTypes = new List<string> { "card" },
            Metadata           = metadata?.ToDictionary(kv => kv.Key, kv => kv.Value)
        };

        var service = new PaymentIntentService();
        var intent  = await service.CreateAsync(options);
        return new PaymentIntentCreationResult(intent.Id, intent.ClientSecret);
    }

    public async Task RefundPaymentAsync(string paymentIntentId, long? amountCents = null)
    {
        var options = new RefundCreateOptions
        {
            PaymentIntent = paymentIntentId,
            Amount        = amountCents  // null = remboursement total
        };

        var service = new RefundService();
        await service.CreateAsync(options);
    }

    public async Task<PaymentVerificationResult> VerifyPaymentAsync(string paymentIntentId)
    {
        if (string.IsNullOrWhiteSpace(paymentIntentId))
            return new PaymentVerificationResult(false, 0, "eur");

        var service = new PaymentIntentService();

        PaymentIntent intent;
        try
        {
            intent = await service.GetAsync(paymentIntentId);
        }
        catch (StripeException)
        {
            // PaymentIntent inexistant / ID falsifié : considéré comme non payé.
            return new PaymentVerificationResult(false, 0, "eur");
        }

        var succeeded = string.Equals(intent.Status, "succeeded", StringComparison.OrdinalIgnoreCase);
        return new PaymentVerificationResult(succeeded, intent.AmountReceived, intent.Currency ?? "eur");
    }
}

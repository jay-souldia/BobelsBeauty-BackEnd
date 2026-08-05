using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.Common.Settings;
using BobelsBeauty.Application.DTOs.Order;
using BobelsBeauty.Application.DTOs.Payment;
using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;
using BobelsBeauty.Domain.Exceptions;
using MediatR;
using Microsoft.Extensions.Options;

namespace BobelsBeauty.Application.Features.Payments.Commands.CreateOrderPaymentIntent;

public record CreateOrderPaymentIntentCommand(CreateOrderIntentDto Dto)
    : ICommand<PaymentIntentResponseDto>;

public class CreateOrderPaymentIntentHandler
    : IRequestHandler<CreateOrderPaymentIntentCommand, PaymentIntentResponseDto>
{
    private readonly IProductRepository _productRepository;
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IPaymentAttemptRepository _paymentAttemptRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IPaymentService _paymentService;
    private readonly ShippingSettings _shippingSettings;

    public CreateOrderPaymentIntentHandler(
        IProductRepository productRepository,
        IGiftCardRepository giftCardRepository,
        IPaymentAttemptRepository paymentAttemptRepository,
        ICurrentUserService currentUserService,
        IPaymentService paymentService,
        IOptions<ShippingSettings> shippingSettings)
    {
        _productRepository        = productRepository;
        _giftCardRepository       = giftCardRepository;
        _paymentAttemptRepository = paymentAttemptRepository;
        _currentUserService       = currentUserService;
        _paymentService           = paymentService;
        _shippingSettings         = shippingSettings.Value;
    }

    public async Task<PaymentIntentResponseDto> Handle(
        CreateOrderPaymentIntentCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        if (dto.Items is null || dto.Items.Count == 0)
            throw new BusinessRuleViolationException("Le panier est vide.");

        decimal itemsTotal    = 0m;
        decimal physicalTotal = 0m;
        bool    hasPhysical   = false;
        var     lines         = new List<PaymentAttemptLine>();
        foreach (var item in dto.Items)
        {
            if (item.Quantity <= 0)
                throw new BusinessRuleViolationException("Quantité invalide.");

            if (item.ItemType == OrderItemType.GiftCard)
            {
                if (item.GiftCardId is null)
                    throw new BusinessRuleViolationException("Identifiant de carte cadeau manquant.");

                var giftCard = await _giftCardRepository.GetByIdAsync(item.GiftCardId.Value)
                    ?? throw new BusinessRuleViolationException($"Carte cadeau introuvable : {item.GiftCardId}.");

                if (!giftCard.IsActive)
                    throw new BusinessRuleViolationException($"La carte cadeau '{giftCard.Name}' n'est plus disponible.");

                itemsTotal += giftCard.Price * item.Quantity;
                lines.Add(new PaymentAttemptLine
                {
                    ItemType       = nameof(OrderItemType.GiftCard),
                    ItemId         = giftCard.Id,
                    Name           = giftCard.Name,
                    Quantity       = item.Quantity,
                    UnitPriceCents = PricingRules.ToCents(giftCard.Price)
                });
                continue;
            }

            if (item.ProductId is null)
                throw new BusinessRuleViolationException("Identifiant de produit manquant.");

            var product = await _productRepository.GetByIdAsync(item.ProductId.Value)
                ?? throw new BusinessRuleViolationException($"Produit introuvable : {item.ProductId}.");

            if (!product.IsActive)
                throw new BusinessRuleViolationException($"Le produit '{product.Name}' n'est plus disponible.");

            var lineTotal  = product.Price * item.Quantity;
            itemsTotal    += lineTotal;
            physicalTotal += lineTotal;
            hasPhysical    = true;

            lines.Add(new PaymentAttemptLine
            {
                ItemType       = nameof(OrderItemType.Product),
                ItemId         = product.Id,
                Name           = product.Name,
                Quantity       = item.Quantity,
                UnitPriceCents = PricingRules.ToCents(product.Price)
            });
        }

        // Frais de port appliqués uniquement aux articles physiques (cartes cadeaux exonérées).
        var shippingFee = _shippingSettings.CalculateFee(physicalTotal, hasPhysical);
        var total       = itemsTotal + shippingFee;
        var totalCents  = PricingRules.ToCents(total);

        // ── Tracer la tentative AVANT que le client ne puisse payer ──────────────
        //    Écrire d'abord en base, créer l'intent ensuite : si Stripe échoue, il reste
        //    une tentative sans PaymentIntentId (inerte, aucun paiement possible). Dans
        //    l'ordre inverse, un échec d'écriture laisserait un paiement encaissable dont
        //    le serveur ne saurait rien — exactement ce que cette table doit empêcher.
        var attempt = new PaymentAttempt
        {
            Context             = PaymentAttemptContext.Order,
            ExpectedAmountCents = totalCents,
            Currency            = dto.Currency,
            UserId              = _currentUserService.UserId,
            PayloadJson         = new PaymentAttemptPayload
            {
                Currency         = dto.Currency,
                TotalCents       = totalCents,
                ShippingFeeCents = PricingRules.ToCents(shippingFee),
                Lines            = lines
            }.ToJson()
        };
        await _paymentAttemptRepository.AddAsync(attempt);

        var intent = await _paymentService.CreatePaymentIntentAsync(
            totalCents, dto.Currency,
            new Dictionary<string, string>
            {
                ["attempt_id"] = attempt.Id.ToString(),
                ["context"]    = nameof(PaymentAttemptContext.Order)
            });

        attempt.PaymentIntentId = intent.PaymentIntentId;
        await _paymentAttemptRepository.UpdateAsync(attempt);

        return new PaymentIntentResponseDto { ClientSecret = intent.ClientSecret };
    }
}

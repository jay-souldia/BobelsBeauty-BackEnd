using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.Common.Settings;
using BobelsBeauty.Application.DTOs.Order;
using BobelsBeauty.Application.DTOs.Payment;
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
    private readonly IPaymentService _paymentService;
    private readonly ShippingSettings _shippingSettings;

    public CreateOrderPaymentIntentHandler(
        IProductRepository productRepository,
        IGiftCardRepository giftCardRepository,
        IPaymentService paymentService,
        IOptions<ShippingSettings> shippingSettings)
    {
        _productRepository = productRepository;
        _giftCardRepository = giftCardRepository;
        _paymentService    = paymentService;
        _shippingSettings  = shippingSettings.Value;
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
        }

        // Frais de port appliqués uniquement aux articles physiques (cartes cadeaux exonérées).
        var total = itemsTotal + _shippingSettings.CalculateFee(physicalTotal, hasPhysical);

        var clientSecret = await _paymentService.CreatePaymentIntentAsync(
            PricingRules.ToCents(total), dto.Currency);

        return new PaymentIntentResponseDto { ClientSecret = clientSecret };
    }
}

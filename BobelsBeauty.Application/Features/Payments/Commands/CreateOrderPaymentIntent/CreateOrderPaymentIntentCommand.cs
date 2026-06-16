using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.Common.Settings;
using BobelsBeauty.Application.DTOs.Order;
using BobelsBeauty.Application.DTOs.Payment;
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
    private readonly IPaymentService _paymentService;
    private readonly ShippingSettings _shippingSettings;

    public CreateOrderPaymentIntentHandler(
        IProductRepository productRepository,
        IPaymentService paymentService,
        IOptions<ShippingSettings> shippingSettings)
    {
        _productRepository = productRepository;
        _paymentService    = paymentService;
        _shippingSettings  = shippingSettings.Value;
    }

    public async Task<PaymentIntentResponseDto> Handle(
        CreateOrderPaymentIntentCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        if (dto.Items is null || dto.Items.Count == 0)
            throw new BusinessRuleViolationException("Le panier est vide.");

        decimal itemsTotal = 0m;
        foreach (var item in dto.Items)
        {
            if (item.Quantity <= 0)
                throw new BusinessRuleViolationException("Quantité invalide.");

            var product = await _productRepository.GetByIdAsync(item.ProductId)
                ?? throw new BusinessRuleViolationException($"Produit introuvable : {item.ProductId}.");

            if (!product.IsActive)
                throw new BusinessRuleViolationException($"Le produit '{product.Name}' n'est plus disponible.");

            itemsTotal += product.Price * item.Quantity;
        }

        var total = itemsTotal + _shippingSettings.CalculateFee(itemsTotal);

        var clientSecret = await _paymentService.CreatePaymentIntentAsync(
            PricingRules.ToCents(total), dto.Currency);

        return new PaymentIntentResponseDto { ClientSecret = clientSecret };
    }
}

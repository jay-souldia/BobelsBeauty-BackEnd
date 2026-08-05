using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Order;
using BobelsBeauty.Application.DTOs.Payment;
using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;
using BobelsBeauty.Domain.Exceptions;
using MediatR;

namespace BobelsBeauty.Application.Features.Payments.Commands.CreateAppointmentPaymentIntent;

public record CreateAppointmentPaymentIntentCommand(CreateAppointmentIntentDto Dto)
    : ICommand<PaymentIntentResponseDto>;

public class CreateAppointmentPaymentIntentHandler
    : IRequestHandler<CreateAppointmentPaymentIntentCommand, PaymentIntentResponseDto>
{
    private readonly IServiceRepository _serviceRepository;
    private readonly IPaymentAttemptRepository _paymentAttemptRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IPaymentService _paymentService;

    public CreateAppointmentPaymentIntentHandler(
        IServiceRepository serviceRepository,
        IPaymentAttemptRepository paymentAttemptRepository,
        ICurrentUserService currentUserService,
        IPaymentService paymentService)
    {
        _serviceRepository        = serviceRepository;
        _paymentAttemptRepository = paymentAttemptRepository;
        _currentUserService       = currentUserService;
        _paymentService           = paymentService;
    }

    public async Task<PaymentIntentResponseDto> Handle(
        CreateAppointmentPaymentIntentCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        if (dto.Items is null || dto.Items.Count == 0)
            throw new BusinessRuleViolationException("Aucune prestation sélectionnée.");

        decimal total = 0m;
        var     lines = new List<PaymentAttemptLine>();
        foreach (var item in dto.Items)
        {
            var service = await _serviceRepository.GetByIdAsync(item.ServiceId)
                ?? throw new BusinessRuleViolationException($"Prestation introuvable : {item.ServiceId}.");

            if (!service.IsActive)
                throw new BusinessRuleViolationException($"La prestation '{service.Name}' n'est plus disponible.");

            var charged = item.PaymentType == PaymentType.Deposit
                ? PricingRules.Deposit(service.Price)
                : service.Price;
            total += charged;

            lines.Add(new PaymentAttemptLine
            {
                ItemType       = "Service",
                ItemId         = service.Id,
                Name           = service.Name,
                Quantity       = 1,
                // Montant réellement facturé pour cette prestation : l'acompte, pas le prix.
                UnitPriceCents = PricingRules.ToCents(charged),
                PaymentType    = item.PaymentType.ToString()
            });
        }

        var totalCents = PricingRules.ToCents(total);

        // ── Tracer la tentative AVANT que le client ne puisse payer ──────────────
        //    Même ordre que pour une commande boutique : base d'abord, Stripe ensuite.
        //    Un seul PaymentIntent couvre tout le panier de réservation ; la tentative
        //    porte donc l'ensemble des prestations.
        var attempt = new PaymentAttempt
        {
            Context             = PaymentAttemptContext.Booking,
            ExpectedAmountCents = totalCents,
            Currency            = dto.Currency,
            UserId              = _currentUserService.UserId,
            PayloadJson         = new PaymentAttemptPayload
            {
                Currency         = dto.Currency,
                TotalCents       = totalCents,
                ShippingFeeCents = 0,
                Lines            = lines
            }.ToJson()
        };
        await _paymentAttemptRepository.AddAsync(attempt);

        var intent = await _paymentService.CreatePaymentIntentAsync(
            totalCents, dto.Currency,
            new Dictionary<string, string>
            {
                ["attempt_id"] = attempt.Id.ToString(),
                ["context"]    = nameof(PaymentAttemptContext.Booking)
            });

        attempt.PaymentIntentId = intent.PaymentIntentId;
        await _paymentAttemptRepository.UpdateAsync(attempt);

        return new PaymentIntentResponseDto { ClientSecret = intent.ClientSecret };
    }
}

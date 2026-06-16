using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Order;
using BobelsBeauty.Application.DTOs.Payment;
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
    private readonly IPaymentService _paymentService;

    public CreateAppointmentPaymentIntentHandler(
        IServiceRepository serviceRepository,
        IPaymentService paymentService)
    {
        _serviceRepository = serviceRepository;
        _paymentService    = paymentService;
    }

    public async Task<PaymentIntentResponseDto> Handle(
        CreateAppointmentPaymentIntentCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        if (dto.Items is null || dto.Items.Count == 0)
            throw new BusinessRuleViolationException("Aucune prestation sélectionnée.");

        decimal total = 0m;
        foreach (var item in dto.Items)
        {
            var service = await _serviceRepository.GetByIdAsync(item.ServiceId)
                ?? throw new BusinessRuleViolationException($"Prestation introuvable : {item.ServiceId}.");

            if (!service.IsActive)
                throw new BusinessRuleViolationException($"La prestation '{service.Name}' n'est plus disponible.");

            total += item.PaymentType == PaymentType.Deposit
                ? PricingRules.Deposit(service.Price)
                : service.Price;
        }

        var clientSecret = await _paymentService.CreatePaymentIntentAsync(
            PricingRules.ToCents(total), dto.Currency);

        return new PaymentIntentResponseDto { ClientSecret = clientSecret };
    }
}

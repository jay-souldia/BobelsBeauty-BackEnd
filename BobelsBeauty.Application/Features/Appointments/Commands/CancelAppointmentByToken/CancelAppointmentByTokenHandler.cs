using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Domain.Enums;
using MediatR;

namespace BobelsBeauty.Application.Features.Appointments.Commands.CancelAppointmentByToken;

public class CancelAppointmentByTokenHandler : IRequestHandler<CancelAppointmentByTokenCommand, CancellationResultDto>
{
    private readonly IAppointmentRepository _repository;
    private readonly IPaymentService _paymentService;

    private const int RefundDeadlineHours = 48;

    public CancelAppointmentByTokenHandler(
        IAppointmentRepository repository,
        IPaymentService paymentService)
    {
        _repository     = repository;
        _paymentService = paymentService;
    }

    public async Task<CancellationResultDto> Handle(
        CancelAppointmentByTokenCommand request,
        CancellationToken cancellationToken)
    {
        var appointment = await _repository.GetByConfirmationTokenAsync(request.ConfirmationToken)
            ?? throw new KeyNotFoundException($"Rendez-vous introuvable.");

        if (appointment.Status == AppointmentStatus.Cancelled)
            throw new InvalidOperationException("Ce rendez-vous est déjà annulé.");

        if (appointment.Status == AppointmentStatus.Completed)
            throw new InvalidOperationException("Un rendez-vous terminé ne peut pas être annulé.");

        // ── Règle de remboursement : 48 h avant le RDV ──────────────────────────
        var appointmentDateTime = appointment.AppointmentDate.ToDateTime(appointment.StartTime);
        var deadline            = appointmentDateTime.AddHours(-RefundDeadlineHours);
        var isRefundEligible    = DateTime.UtcNow <= deadline
                               && appointment.PaymentStatus == PaymentStatus.Paid
                               && !string.IsNullOrWhiteSpace(appointment.PaymentIntentId);

        bool refundProcessed = false;

        if (isRefundEligible)
        {
            // Remboursement automatique du montant payé via Stripe
            var amountCents = (long)Math.Round(appointment.AmountPaid * 100);
            await _paymentService.RefundPaymentAsync(appointment.PaymentIntentId!, amountCents);
            appointment.PaymentStatus = PaymentStatus.Refunded;
            refundProcessed = true;
        }

        appointment.Status           = AppointmentStatus.Cancelled;
        appointment.CancelledAt      = DateTime.UtcNow;
        appointment.UpdatedAt        = DateTime.UtcNow;
        appointment.CancellationReason = request.Reason;

        await _repository.UpdateAsync(appointment);

        return new CancellationResultDto
        {
            Refunded      = refundProcessed,
            AmountRefunded = refundProcessed ? appointment.AmountPaid : 0m,
            Message       = refundProcessed
                ? $"Rendez-vous annulé. Un remboursement de {appointment.AmountPaid:F2} € a été initié sur votre moyen de paiement."
                : "Rendez-vous annulé. Aucun remboursement n'est accordé (délai de 48 h dépassé)."
        };
    }
}

/// <summary>Résultat retourné après l'annulation d'un rendez-vous.</summary>
public class CancellationResultDto
{
    public bool    Refunded       { get; set; }
    public decimal AmountRefunded { get; set; }
    public string  Message        { get; set; } = string.Empty;
}

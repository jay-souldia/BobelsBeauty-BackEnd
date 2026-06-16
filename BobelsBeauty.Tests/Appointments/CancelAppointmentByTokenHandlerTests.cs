using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.Features.Appointments.Commands.CancelAppointmentByToken;
using BobelsBeauty.Domain.Enums;
using BobelsBeauty.Tests.Helpers;
using FluentAssertions;
using Moq;

namespace BobelsBeauty.Tests.Appointments;

public class CancelAppointmentByTokenHandlerTests
{
    private readonly Mock<IAppointmentRepository> _repoMock = new();
    private readonly Mock<IPaymentService> _paymentMock = new();
    private readonly CancelAppointmentByTokenHandler _handler;

    public CancelAppointmentByTokenHandlerTests()
    {
        _handler = new CancelAppointmentByTokenHandler(_repoMock.Object, _paymentMock.Object);
    }

    // ── Cas nominal : remboursement éligible (> 48h avant le RDV) ───────────────

    [Fact]
    public async Task Handle_EligibleForRefund_ProcessesRefund()
    {
        // RDV dans 10 jours → délai 48h largement dépassé
        var appointment = AppointmentFactory.CreateConfirmed(
            amountPaid: 30m,
            paymentIntentId: "pi_test_123",
            date: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)));

        _repoMock.Setup(r => r.GetByConfirmationTokenAsync(appointment.ConfirmationToken))
                 .ReturnsAsync(appointment);
        _paymentMock.Setup(p => p.RefundPaymentAsync(It.IsAny<string>(), It.IsAny<long?>()))
                    .Returns(Task.CompletedTask);

        var result = await _handler.Handle(
            new CancelAppointmentByTokenCommand(appointment.ConfirmationToken),
            CancellationToken.None);

        result.Refunded.Should().BeTrue();
        result.AmountRefunded.Should().Be(30m);
        appointment.PaymentStatus.Should().Be(PaymentStatus.Refunded);
    }

    [Fact]
    public async Task Handle_EligibleForRefund_CallsRefundWithCorrectAmountCents()
    {
        var appointment = AppointmentFactory.CreateConfirmed(
            amountPaid: 30m,
            paymentIntentId: "pi_test_abc",
            date: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)));

        _repoMock.Setup(r => r.GetByConfirmationTokenAsync(appointment.ConfirmationToken))
                 .ReturnsAsync(appointment);

        await _handler.Handle(
            new CancelAppointmentByTokenCommand(appointment.ConfirmationToken),
            CancellationToken.None);

        // 30 € → 3000 centimes
        _paymentMock.Verify(p => p.RefundPaymentAsync("pi_test_abc", 3000L), Times.Once);
    }

    // ── Pas de remboursement : RDV dans moins de 48h ────────────────────────────

    [Fact]
    public async Task Handle_NotEligibleForRefund_DoesNotRefund()
    {
        // RDV dans 10 heures → délai 48h dépassé → pas de remboursement
        var appointment = AppointmentFactory.CreateConfirmed(
            amountPaid: 30m,
            paymentIntentId: "pi_test_123",
            date: DateOnly.FromDateTime(DateTime.UtcNow.AddHours(10)));

        _repoMock.Setup(r => r.GetByConfirmationTokenAsync(appointment.ConfirmationToken))
                 .ReturnsAsync(appointment);

        var result = await _handler.Handle(
            new CancelAppointmentByTokenCommand(appointment.ConfirmationToken),
            CancellationToken.None);

        result.Refunded.Should().BeFalse();
        result.AmountRefunded.Should().Be(0m);
        _paymentMock.Verify(p => p.RefundPaymentAsync(It.IsAny<string>(), It.IsAny<long?>()), Times.Never);
    }

    // ── Statut du rendez-vous après annulation ───────────────────────────────────

    [Fact]
    public async Task Handle_AnyCase_SetsStatusCancelled()
    {
        var appointment = AppointmentFactory.CreateConfirmed(
            date: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)));

        _repoMock.Setup(r => r.GetByConfirmationTokenAsync(appointment.ConfirmationToken))
                 .ReturnsAsync(appointment);

        await _handler.Handle(
            new CancelAppointmentByTokenCommand(appointment.ConfirmationToken, "Empêché"),
            CancellationToken.None);

        appointment.Status.Should().Be(AppointmentStatus.Cancelled);
        appointment.CancellationReason.Should().Be("Empêché");
        appointment.CancelledAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Handle_AnyCase_CallsUpdateAsync()
    {
        var appointment = AppointmentFactory.CreateConfirmed(
            date: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)));

        _repoMock.Setup(r => r.GetByConfirmationTokenAsync(appointment.ConfirmationToken))
                 .ReturnsAsync(appointment);

        await _handler.Handle(
            new CancelAppointmentByTokenCommand(appointment.ConfirmationToken),
            CancellationToken.None);

        _repoMock.Verify(r => r.UpdateAsync(appointment), Times.Once);
    }

    // ── Erreurs métier ────────────────────────────────────────────────────────────

    [Fact]
    public async Task Handle_UnknownToken_ThrowsKeyNotFoundException()
    {
        _repoMock.Setup(r => r.GetByConfirmationTokenAsync(It.IsAny<string>()))
                 .ReturnsAsync((Domain.Entities.Appointment?)null);

        var act = async () => await _handler.Handle(
            new CancelAppointmentByTokenCommand("token_invalide"),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Handle_AlreadyCancelled_ThrowsInvalidOperationException()
    {
        var appointment = AppointmentFactory.CreateCancelled();
        _repoMock.Setup(r => r.GetByConfirmationTokenAsync(appointment.ConfirmationToken))
                 .ReturnsAsync(appointment);

        var act = async () => await _handler.Handle(
            new CancelAppointmentByTokenCommand(appointment.ConfirmationToken),
            CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*déjà annulé*");
    }

    [Fact]
    public async Task Handle_AlreadyCompleted_ThrowsInvalidOperationException()
    {
        var appointment = AppointmentFactory.CreateCompleted();
        _repoMock.Setup(r => r.GetByConfirmationTokenAsync(appointment.ConfirmationToken))
                 .ReturnsAsync(appointment);

        var act = async () => await _handler.Handle(
            new CancelAppointmentByTokenCommand(appointment.ConfirmationToken),
            CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*terminé*");
    }

    // ── Pas de remboursement si PaymentIntentId absent ───────────────────────────

    [Fact]
    public async Task Handle_NoPaymentIntentId_DoesNotRefund()
    {
        var appointment = AppointmentFactory.CreateConfirmed(
            amountPaid: 30m,
            paymentIntentId: "",
            date: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)));

        _repoMock.Setup(r => r.GetByConfirmationTokenAsync(appointment.ConfirmationToken))
                 .ReturnsAsync(appointment);

        var result = await _handler.Handle(
            new CancelAppointmentByTokenCommand(appointment.ConfirmationToken),
            CancellationToken.None);

        result.Refunded.Should().BeFalse();
        _paymentMock.Verify(p => p.RefundPaymentAsync(It.IsAny<string>(), It.IsAny<long?>()), Times.Never);
    }
}

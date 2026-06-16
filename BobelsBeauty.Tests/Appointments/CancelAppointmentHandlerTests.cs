using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.Features.Appointments.Commands.CancelAppointment;
using BobelsBeauty.Domain.Enums;
using BobelsBeauty.Tests.Helpers;
using FluentAssertions;
using Moq;

namespace BobelsBeauty.Tests.Appointments;

public class CancelAppointmentHandlerTests
{
    private readonly Mock<IAppointmentRepository> _repoMock = new();
    private readonly CancelAppointmentHandler _handler;

    public CancelAppointmentHandlerTests()
    {
        _handler = new CancelAppointmentHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingAppointment_SetsStatusCancelled()
    {
        var appointment = AppointmentFactory.CreateConfirmed();
        _repoMock.Setup(r => r.GetByIdAsync(appointment.Id)).ReturnsAsync(appointment);

        await _handler.Handle(
            new CancelAppointmentCommand(appointment.Id, "Test annulation"),
            CancellationToken.None);

        appointment.Status.Should().Be(AppointmentStatus.Cancelled);
    }

    [Fact]
    public async Task Handle_ExistingAppointment_SetsCancellationReason()
    {
        var appointment = AppointmentFactory.CreateConfirmed();
        _repoMock.Setup(r => r.GetByIdAsync(appointment.Id)).ReturnsAsync(appointment);

        await _handler.Handle(
            new CancelAppointmentCommand(appointment.Id, "Motif test"),
            CancellationToken.None);

        appointment.CancellationReason.Should().Be("Motif test");
    }

    [Fact]
    public async Task Handle_ExistingAppointment_SetsUpdatedAt()
    {
        var appointment = AppointmentFactory.CreateConfirmed();
        _repoMock.Setup(r => r.GetByIdAsync(appointment.Id)).ReturnsAsync(appointment);
        var before = DateTime.UtcNow;

        await _handler.Handle(
            new CancelAppointmentCommand(appointment.Id, null),
            CancellationToken.None);

        appointment.UpdatedAt.Should().BeOnOrAfter(before);
    }

    [Fact]
    public async Task Handle_ExistingAppointment_CallsUpdateAsync()
    {
        var appointment = AppointmentFactory.CreateConfirmed();
        _repoMock.Setup(r => r.GetByIdAsync(appointment.Id)).ReturnsAsync(appointment);

        await _handler.Handle(
            new CancelAppointmentCommand(appointment.Id, null),
            CancellationToken.None);

        _repoMock.Verify(r => r.UpdateAsync(appointment), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownId_ThrowsKeyNotFoundException()
    {
        var unknownId = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(unknownId)).ReturnsAsync((Domain.Entities.Appointment?)null);

        var act = async () => await _handler.Handle(
            new CancelAppointmentCommand(unknownId, null),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}

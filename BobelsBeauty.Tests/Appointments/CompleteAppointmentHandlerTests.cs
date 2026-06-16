using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.Features.Appointments.Commands.CompleteAppointment;
using BobelsBeauty.Domain.Enums;
using BobelsBeauty.Tests.Helpers;
using FluentAssertions;
using Moq;

namespace BobelsBeauty.Tests.Appointments;

public class CompleteAppointmentHandlerTests
{
    private readonly Mock<IAppointmentRepository> _repoMock = new();
    private readonly CompleteAppointmentHandler _handler;

    public CompleteAppointmentHandlerTests()
    {
        _handler = new CompleteAppointmentHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingAppointment_SetsStatusCompleted()
    {
        var appointment = AppointmentFactory.CreateConfirmed();
        _repoMock.Setup(r => r.GetByIdAsync(appointment.Id)).ReturnsAsync(appointment);

        await _handler.Handle(new CompleteAppointmentCommand(appointment.Id), CancellationToken.None);

        appointment.Status.Should().Be(AppointmentStatus.Completed);
    }

    [Fact]
    public async Task Handle_ExistingAppointment_SetsUpdatedAt()
    {
        var appointment = AppointmentFactory.CreateConfirmed();
        _repoMock.Setup(r => r.GetByIdAsync(appointment.Id)).ReturnsAsync(appointment);
        var before = DateTime.UtcNow;

        await _handler.Handle(new CompleteAppointmentCommand(appointment.Id), CancellationToken.None);

        appointment.UpdatedAt.Should().BeOnOrAfter(before);
    }

    [Fact]
    public async Task Handle_ExistingAppointment_CallsUpdateAsync()
    {
        var appointment = AppointmentFactory.CreateConfirmed();
        _repoMock.Setup(r => r.GetByIdAsync(appointment.Id)).ReturnsAsync(appointment);

        await _handler.Handle(new CompleteAppointmentCommand(appointment.Id), CancellationToken.None);

        _repoMock.Verify(r => r.UpdateAsync(appointment), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownId_ThrowsKeyNotFoundException()
    {
        var unknownId = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(unknownId)).ReturnsAsync((Domain.Entities.Appointment?)null);

        var act = async () => await _handler.Handle(
            new CompleteAppointmentCommand(unknownId),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}

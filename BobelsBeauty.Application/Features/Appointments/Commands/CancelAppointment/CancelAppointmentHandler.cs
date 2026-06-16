using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Domain.Enums;
using MediatR;

namespace BobelsBeauty.Application.Features.Appointments.Commands.CancelAppointment;

public class CancelAppointmentHandler : IRequestHandler<CancelAppointmentCommand>
{
    private readonly IAppointmentRepository _repository;

    public CancelAppointmentHandler(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Rendez-vous avec l'ID {request.Id} introuvable.");

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancellationReason = request.CancellationReason;
        appointment.CancelledAt = DateTime.UtcNow;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(appointment);
    }
}

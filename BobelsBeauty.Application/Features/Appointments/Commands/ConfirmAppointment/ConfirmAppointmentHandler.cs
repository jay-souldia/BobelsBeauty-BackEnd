using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Domain.Enums;
using MediatR;

namespace BobelsBeauty.Application.Features.Appointments.Commands.ConfirmAppointment;

public class ConfirmAppointmentHandler : IRequestHandler<ConfirmAppointmentCommand>
{
    private readonly IAppointmentRepository _repository;

    public ConfirmAppointmentHandler(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(ConfirmAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Rendez-vous avec l'ID {request.Id} introuvable.");

        appointment.Status = AppointmentStatus.Confirmed;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(appointment);
    }
}

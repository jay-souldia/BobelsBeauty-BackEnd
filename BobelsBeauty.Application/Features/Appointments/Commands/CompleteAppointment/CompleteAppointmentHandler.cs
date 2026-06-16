using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Domain.Enums;
using MediatR;

namespace BobelsBeauty.Application.Features.Appointments.Commands.CompleteAppointment;

public class CompleteAppointmentHandler : IRequestHandler<CompleteAppointmentCommand>
{
    private readonly IAppointmentRepository _repository;

    public CompleteAppointmentHandler(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(CompleteAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Rendez-vous avec l'ID {request.Id} introuvable.");

        appointment.Status = AppointmentStatus.Completed;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(appointment);
    }
}

using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Domain.Enums;
using MediatR;

namespace BobelsBeauty.Application.Features.Appointments.Commands.MarkAsNoShow;

public class MarkAsNoShowHandler : IRequestHandler<MarkAsNoShowCommand>
{
    private readonly IAppointmentRepository _repository;

    public MarkAsNoShowHandler(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(MarkAsNoShowCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Rendez-vous avec l'ID {request.Id} introuvable.");

        appointment.Status = AppointmentStatus.NoShow;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(appointment);
    }
}

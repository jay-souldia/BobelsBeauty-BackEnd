using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.Appointments.Commands.CompleteAppointment;

public record CompleteAppointmentCommand(Guid Id) : ICommand;

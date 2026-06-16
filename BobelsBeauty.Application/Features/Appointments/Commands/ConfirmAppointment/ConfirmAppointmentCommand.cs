using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.Appointments.Commands.ConfirmAppointment;

public record ConfirmAppointmentCommand(Guid Id) : ICommand;

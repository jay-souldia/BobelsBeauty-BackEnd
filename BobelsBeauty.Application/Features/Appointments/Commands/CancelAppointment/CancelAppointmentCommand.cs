using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.Appointments.Commands.CancelAppointment;

public record CancelAppointmentCommand(Guid Id, string? CancellationReason = null) : ICommand;

using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.Appointments.Commands.CancelAppointmentByToken;

public record CancelAppointmentByTokenCommand(
    string  ConfirmationToken,
    string? Reason = null
) : ICommand<CancellationResultDto>;

using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.Appointments.Commands.MarkAsNoShow;

public record MarkAsNoShowCommand(Guid Id) : ICommand;

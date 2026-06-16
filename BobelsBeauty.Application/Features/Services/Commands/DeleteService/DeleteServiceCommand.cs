using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.Services.Commands.DeleteService;

public record DeleteServiceCommand(Guid Id) : ICommand;

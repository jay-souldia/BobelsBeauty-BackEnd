using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Service;

namespace BobelsBeauty.Application.Features.Services.Commands.UpdateService;

public record UpdateServiceCommand(Guid Id, UpdateServiceDto Dto) : ICommand<ServiceDto>;

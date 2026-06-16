using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Service;

namespace BobelsBeauty.Application.Features.Services.Commands.CreateService;

public record CreateServiceCommand(CreateServiceDto Dto) : ICommand<ServiceDto>;

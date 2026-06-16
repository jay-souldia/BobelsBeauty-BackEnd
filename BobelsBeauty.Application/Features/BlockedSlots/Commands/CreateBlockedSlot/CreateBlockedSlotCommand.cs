using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.BlockedSlot;
using BobelsBeauty.Domain.Entities;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.BlockedSlots.Commands.CreateBlockedSlot;

public record CreateBlockedSlotCommand(CreateBlockedSlotDto Dto) : ICommand<BlockedSlotDto>;

public class CreateBlockedSlotHandler : IRequestHandler<CreateBlockedSlotCommand, BlockedSlotDto>
{
    private readonly IBlockedSlotRepository _blockedSlotRepository;
    private readonly IMapper _mapper;

    public CreateBlockedSlotHandler(IBlockedSlotRepository blockedSlotRepository, IMapper mapper)
    {
        _blockedSlotRepository = blockedSlotRepository;
        _mapper = mapper;
    }

    public async Task<BlockedSlotDto> Handle(CreateBlockedSlotCommand request, CancellationToken cancellationToken)
    {
        var blockedSlot = _mapper.Map<BlockedSlot>(request.Dto);
        var created = await _blockedSlotRepository.AddAsync(blockedSlot);
        return _mapper.Map<BlockedSlotDto>(created);
    }
}

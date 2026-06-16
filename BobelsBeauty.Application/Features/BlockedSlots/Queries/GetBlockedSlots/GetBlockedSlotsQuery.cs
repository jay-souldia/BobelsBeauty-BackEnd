using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.BlockedSlot;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.BlockedSlots.Queries.GetBlockedSlots;

public record GetBlockedSlotsQuery(DateTime? Start = null, DateTime? End = null) : IQuery<List<BlockedSlotDto>>;

public class GetBlockedSlotsHandler : IRequestHandler<GetBlockedSlotsQuery, List<BlockedSlotDto>>
{
    private readonly IBlockedSlotRepository _blockedSlotRepository;
    private readonly IMapper _mapper;

    public GetBlockedSlotsHandler(IBlockedSlotRepository blockedSlotRepository, IMapper mapper)
    {
        _blockedSlotRepository = blockedSlotRepository;
        _mapper = mapper;
    }

    public async Task<List<BlockedSlotDto>> Handle(GetBlockedSlotsQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<Domain.Entities.BlockedSlot> blockedSlots;

        if (request.Start.HasValue && request.End.HasValue)
        {
            blockedSlots = await _blockedSlotRepository.GetByDateRangeAsync(request.Start.Value, request.End.Value);
        }
        else
        {
            blockedSlots = await _blockedSlotRepository.GetAllAsync();
        }

        return _mapper.Map<List<BlockedSlotDto>>(blockedSlots);
    }
}

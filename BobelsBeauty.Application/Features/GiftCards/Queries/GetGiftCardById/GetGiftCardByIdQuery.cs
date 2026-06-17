using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.GiftCard;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.GiftCards.Queries.GetGiftCardById;

public record GetGiftCardByIdQuery(Guid Id) : IQuery<GiftCardDto?>;

public class GetGiftCardByIdHandler : IRequestHandler<GetGiftCardByIdQuery, GiftCardDto?>
{
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IMapper _mapper;

    public GetGiftCardByIdHandler(IGiftCardRepository giftCardRepository, IMapper mapper)
    {
        _giftCardRepository = giftCardRepository;
        _mapper = mapper;
    }

    public async Task<GiftCardDto?> Handle(GetGiftCardByIdQuery request, CancellationToken cancellationToken)
    {
        var giftCard = await _giftCardRepository.GetByIdAsync(request.Id);
        return giftCard is null ? null : _mapper.Map<GiftCardDto>(giftCard);
    }
}

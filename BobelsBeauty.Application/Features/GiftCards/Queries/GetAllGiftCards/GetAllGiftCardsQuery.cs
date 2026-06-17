using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.GiftCard;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.GiftCards.Queries.GetAllGiftCards;

public record GetAllGiftCardsQuery(bool ActiveOnly = true) : IQuery<List<GiftCardDto>>;

public class GetAllGiftCardsHandler : IRequestHandler<GetAllGiftCardsQuery, List<GiftCardDto>>
{
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IMapper _mapper;

    public GetAllGiftCardsHandler(IGiftCardRepository giftCardRepository, IMapper mapper)
    {
        _giftCardRepository = giftCardRepository;
        _mapper = mapper;
    }

    public async Task<List<GiftCardDto>> Handle(GetAllGiftCardsQuery request, CancellationToken cancellationToken)
    {
        var giftCards = request.ActiveOnly
            ? await _giftCardRepository.GetActiveAsync()
            : await _giftCardRepository.GetAllAsync();
        return _mapper.Map<List<GiftCardDto>>(giftCards);
    }
}

using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.GiftCard;
using BobelsBeauty.Domain.Entities;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.GiftCards.Commands.CreateGiftCard;

public record CreateGiftCardCommand(CreateGiftCardDto Dto) : ICommand<GiftCardDto>;

public class CreateGiftCardHandler : IRequestHandler<CreateGiftCardCommand, GiftCardDto>
{
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IMapper _mapper;

    public CreateGiftCardHandler(IGiftCardRepository giftCardRepository, IMapper mapper)
    {
        _giftCardRepository = giftCardRepository;
        _mapper = mapper;
    }

    public async Task<GiftCardDto> Handle(CreateGiftCardCommand request, CancellationToken cancellationToken)
    {
        var giftCard = _mapper.Map<GiftCard>(request.Dto);
        var created = await _giftCardRepository.AddAsync(giftCard);
        return _mapper.Map<GiftCardDto>(created);
    }
}

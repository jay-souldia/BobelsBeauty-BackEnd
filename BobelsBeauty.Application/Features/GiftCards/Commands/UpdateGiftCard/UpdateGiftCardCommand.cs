using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.GiftCard;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.GiftCards.Commands.UpdateGiftCard;

public record UpdateGiftCardCommand(Guid Id, UpdateGiftCardDto Dto) : ICommand<GiftCardDto?>;

public class UpdateGiftCardHandler : IRequestHandler<UpdateGiftCardCommand, GiftCardDto?>
{
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IMapper _mapper;

    public UpdateGiftCardHandler(IGiftCardRepository giftCardRepository, IMapper mapper)
    {
        _giftCardRepository = giftCardRepository;
        _mapper = mapper;
    }

    public async Task<GiftCardDto?> Handle(UpdateGiftCardCommand request, CancellationToken cancellationToken)
    {
        var giftCard = await _giftCardRepository.GetByIdAsync(request.Id);
        if (giftCard is null) return null;

        _mapper.Map(request.Dto, giftCard);
        giftCard.UpdatedAt = DateTime.UtcNow;

        await _giftCardRepository.UpdateAsync(giftCard);
        return _mapper.Map<GiftCardDto>(giftCard);
    }
}

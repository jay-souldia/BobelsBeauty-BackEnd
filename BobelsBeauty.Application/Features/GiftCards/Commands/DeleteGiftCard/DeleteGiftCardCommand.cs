using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using MediatR;

namespace BobelsBeauty.Application.Features.GiftCards.Commands.DeleteGiftCard;

public record DeleteGiftCardCommand(Guid Id) : ICommand<bool>;

public class DeleteGiftCardHandler : IRequestHandler<DeleteGiftCardCommand, bool>
{
    private readonly IGiftCardRepository _giftCardRepository;

    public DeleteGiftCardHandler(IGiftCardRepository giftCardRepository)
    {
        _giftCardRepository = giftCardRepository;
    }

    public async Task<bool> Handle(DeleteGiftCardCommand request, CancellationToken cancellationToken)
    {
        var exists = await _giftCardRepository.ExistsAsync(request.Id);
        if (!exists) return false;

        await _giftCardRepository.DeleteAsync(request.Id);
        return true;
    }
}

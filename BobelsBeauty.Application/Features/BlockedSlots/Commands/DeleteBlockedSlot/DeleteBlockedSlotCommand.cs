using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using MediatR;

namespace BobelsBeauty.Application.Features.BlockedSlots.Commands.DeleteBlockedSlot;

public record DeleteBlockedSlotCommand(Guid Id) : ICommand<bool>;

public class DeleteBlockedSlotHandler : IRequestHandler<DeleteBlockedSlotCommand, bool>
{
    private readonly IBlockedSlotRepository _blockedSlotRepository;

    public DeleteBlockedSlotHandler(IBlockedSlotRepository blockedSlotRepository)
    {
        _blockedSlotRepository = blockedSlotRepository;
    }

    public async Task<bool> Handle(DeleteBlockedSlotCommand request, CancellationToken cancellationToken)
    {
        var exists = await _blockedSlotRepository.ExistsAsync(request.Id);
        if (!exists) return false;

        await _blockedSlotRepository.DeleteAsync(request.Id);
        return true;
    }
}

using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.ContactRequest;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.ContactRequests.Commands.MarkContactRequestAsRead;

public record MarkContactRequestAsReadCommand(Guid Id) : ICommand<ContactRequestDto?>;

public class MarkContactRequestAsReadHandler : IRequestHandler<MarkContactRequestAsReadCommand, ContactRequestDto?>
{
    private readonly IContactRequestRepository _contactRequestRepository;
    private readonly IMapper _mapper;

    public MarkContactRequestAsReadHandler(IContactRequestRepository contactRequestRepository, IMapper mapper)
    {
        _contactRequestRepository = contactRequestRepository;
        _mapper = mapper;
    }

    public async Task<ContactRequestDto?> Handle(MarkContactRequestAsReadCommand request, CancellationToken cancellationToken)
    {
        var contactRequest = await _contactRequestRepository.GetByIdAsync(request.Id);
        if (contactRequest is null) return null;

        contactRequest.IsRead = true;
        contactRequest.UpdatedAt = DateTime.UtcNow;

        await _contactRequestRepository.UpdateAsync(contactRequest);
        return _mapper.Map<ContactRequestDto>(contactRequest);
    }
}

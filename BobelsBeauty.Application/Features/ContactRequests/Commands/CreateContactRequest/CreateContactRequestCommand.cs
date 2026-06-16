using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.ContactRequest;
using BobelsBeauty.Domain.Entities;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.ContactRequests.Commands.CreateContactRequest;

public record CreateContactRequestCommand(CreateContactRequestDto Dto) : ICommand<ContactRequestDto>;

public class CreateContactRequestHandler : IRequestHandler<CreateContactRequestCommand, ContactRequestDto>
{
    private readonly IContactRequestRepository _contactRequestRepository;
    private readonly IMapper _mapper;

    public CreateContactRequestHandler(IContactRequestRepository contactRequestRepository, IMapper mapper)
    {
        _contactRequestRepository = contactRequestRepository;
        _mapper = mapper;
    }

    public async Task<ContactRequestDto> Handle(CreateContactRequestCommand request, CancellationToken cancellationToken)
    {
        var contactRequest = _mapper.Map<ContactRequest>(request.Dto);
        var created = await _contactRequestRepository.AddAsync(contactRequest);
        return _mapper.Map<ContactRequestDto>(created);
    }
}

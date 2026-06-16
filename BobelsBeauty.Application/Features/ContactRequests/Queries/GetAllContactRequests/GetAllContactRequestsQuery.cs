using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.ContactRequest;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.ContactRequests.Queries.GetAllContactRequests;

public record GetAllContactRequestsQuery() : IQuery<List<ContactRequestDto>>;

public class GetAllContactRequestsHandler : IRequestHandler<GetAllContactRequestsQuery, List<ContactRequestDto>>
{
    private readonly IContactRequestRepository _contactRequestRepository;
    private readonly IMapper _mapper;

    public GetAllContactRequestsHandler(IContactRequestRepository contactRequestRepository, IMapper mapper)
    {
        _contactRequestRepository = contactRequestRepository;
        _mapper = mapper;
    }

    public async Task<List<ContactRequestDto>> Handle(GetAllContactRequestsQuery request, CancellationToken cancellationToken)
    {
        var contactRequests = await _contactRequestRepository.GetAllAsync();
        return _mapper.Map<List<ContactRequestDto>>(contactRequests);
    }
}

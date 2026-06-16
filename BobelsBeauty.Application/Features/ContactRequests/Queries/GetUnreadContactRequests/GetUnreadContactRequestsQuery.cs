using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.ContactRequest;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.ContactRequests.Queries.GetUnreadContactRequests;

public record GetUnreadContactRequestsQuery() : IQuery<List<ContactRequestDto>>;

public class GetUnreadContactRequestsHandler : IRequestHandler<GetUnreadContactRequestsQuery, List<ContactRequestDto>>
{
    private readonly IContactRequestRepository _contactRequestRepository;
    private readonly IMapper _mapper;

    public GetUnreadContactRequestsHandler(IContactRequestRepository contactRequestRepository, IMapper mapper)
    {
        _contactRequestRepository = contactRequestRepository;
        _mapper = mapper;
    }

    public async Task<List<ContactRequestDto>> Handle(GetUnreadContactRequestsQuery request, CancellationToken cancellationToken)
    {
        var unreadRequests = await _contactRequestRepository.GetUnreadAsync();
        return _mapper.Map<List<ContactRequestDto>>(unreadRequests);
    }
}

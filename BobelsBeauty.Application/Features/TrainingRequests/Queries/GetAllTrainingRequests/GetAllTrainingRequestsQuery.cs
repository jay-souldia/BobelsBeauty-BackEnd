using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.TrainingRequest;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.TrainingRequests.Queries.GetAllTrainingRequests;

public record GetAllTrainingRequestsQuery() : IQuery<List<TrainingRequestDto>>;

public class GetAllTrainingRequestsHandler : IRequestHandler<GetAllTrainingRequestsQuery, List<TrainingRequestDto>>
{
    private readonly ITrainingRequestRepository _trainingRequestRepository;
    private readonly IMapper _mapper;

    public GetAllTrainingRequestsHandler(ITrainingRequestRepository trainingRequestRepository, IMapper mapper)
    {
        _trainingRequestRepository = trainingRequestRepository;
        _mapper = mapper;
    }

    public async Task<List<TrainingRequestDto>> Handle(GetAllTrainingRequestsQuery request, CancellationToken cancellationToken)
    {
        var trainingRequests = await _trainingRequestRepository.GetAllWithDetailsAsync();
        return _mapper.Map<List<TrainingRequestDto>>(trainingRequests);
    }
}

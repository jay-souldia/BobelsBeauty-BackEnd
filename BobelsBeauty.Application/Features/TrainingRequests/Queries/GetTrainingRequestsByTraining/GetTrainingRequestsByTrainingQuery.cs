using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.TrainingRequest;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.TrainingRequests.Queries.GetTrainingRequestsByTraining;

public record GetTrainingRequestsByTrainingQuery(Guid TrainingId) : IQuery<List<TrainingRequestDto>>;

public class GetTrainingRequestsByTrainingHandler : IRequestHandler<GetTrainingRequestsByTrainingQuery, List<TrainingRequestDto>>
{
    private readonly ITrainingRequestRepository _trainingRequestRepository;
    private readonly IMapper _mapper;

    public GetTrainingRequestsByTrainingHandler(ITrainingRequestRepository trainingRequestRepository, IMapper mapper)
    {
        _trainingRequestRepository = trainingRequestRepository;
        _mapper = mapper;
    }

    public async Task<List<TrainingRequestDto>> Handle(GetTrainingRequestsByTrainingQuery request, CancellationToken cancellationToken)
    {
        var trainingRequests = await _trainingRequestRepository.GetByTrainingAsync(request.TrainingId);
        return _mapper.Map<List<TrainingRequestDto>>(trainingRequests);
    }
}

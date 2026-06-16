using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Training;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.Trainings.Queries.GetAllTrainings;

public record GetAllTrainingsQuery(bool ActiveOnly = true) : IQuery<List<TrainingDto>>;

public class GetAllTrainingsHandler : IRequestHandler<GetAllTrainingsQuery, List<TrainingDto>>
{
    private readonly ITrainingRepository _trainingRepository;
    private readonly IMapper _mapper;

    public GetAllTrainingsHandler(ITrainingRepository trainingRepository, IMapper mapper)
    {
        _trainingRepository = trainingRepository;
        _mapper = mapper;
    }

    public async Task<List<TrainingDto>> Handle(GetAllTrainingsQuery request, CancellationToken cancellationToken)
    {
        var trainings = request.ActiveOnly
            ? await _trainingRepository.GetActiveAsync()
            : await _trainingRepository.GetAllAsync();
        return _mapper.Map<List<TrainingDto>>(trainings);
    }
}

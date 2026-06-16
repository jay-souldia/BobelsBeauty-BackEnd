using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Training;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.Trainings.Queries.GetTrainingById;

public record GetTrainingByIdQuery(Guid Id) : IQuery<TrainingDto?>;

public class GetTrainingByIdHandler : IRequestHandler<GetTrainingByIdQuery, TrainingDto?>
{
    private readonly ITrainingRepository _trainingRepository;
    private readonly IMapper _mapper;

    public GetTrainingByIdHandler(ITrainingRepository trainingRepository, IMapper mapper)
    {
        _trainingRepository = trainingRepository;
        _mapper = mapper;
    }

    public async Task<TrainingDto?> Handle(GetTrainingByIdQuery request, CancellationToken cancellationToken)
    {
        var training = await _trainingRepository.GetByIdWithDetailsAsync(request.Id);
        return training is null ? null : _mapper.Map<TrainingDto>(training);
    }
}
